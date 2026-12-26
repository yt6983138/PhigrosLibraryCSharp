using PhigrosLibraryCSharp.CloudSave;
using PhigrosLibraryCSharp.CloudSave.HttpModels;
using PhigrosLibraryCSharp.CloudSave.Login;
using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace PhigrosLibraryCSharp.Tests;

[TestClass]
public class SaveTest
{
	private record class SaveCredentials(string Token);

	private Func<Save, HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> GetMockHandler(
		SaveCredentials cred,
		HttpRequestMessage expectedMessage,
		HttpResponseMessage response)
	{
		return Core;
		async Task<HttpResponseMessage> Core(Save save, HttpRequestMessage request, CancellationToken _)
		{
			Assert.AreEqual(expectedMessage.Method, request.Method);
			Assert.AreEqual(expectedMessage.RequestUri, request.RequestUri);
			Assert.AreSequenceEqual(expectedMessage.Headers.GetValues("X-LC-Id"), [LCHelper.ClientId]);
			Assert.AreSequenceEqual(expectedMessage.Headers.GetValues("X-LC-Key"), [LCHelper.AppKey]);
			Assert.AreSequenceEqual(expectedMessage.Headers.GetValues("X-LC-Session"), [cred.Token]);
			// ua is important to not trigger anti bot measures
			Assert.AreSequenceEqual(expectedMessage.Headers.GetValues("User-Agent"), ["LeanCloud-CSharp-SDK/1.0.3"]);

			using MemoryStream requestMemoryStream = new();
			using MemoryStream expectedMemoryStream = new();
			using Stream requestContentStream = request.Content?.ReadAsStream() ?? Stream.Null;
			using Stream expectedContentStream = expectedMessage.Content?.ReadAsStream() ?? Stream.Null;

			await requestContentStream.CopyToAsync(requestMemoryStream);
			await expectedContentStream.CopyToAsync(expectedMemoryStream);

			Assert.AreSequenceEqual(expectedMemoryStream.ToArray(), requestMemoryStream.ToArray());

			return response;
		}
	}
	private ExposedSave PrepareSave(out SaveCredentials creds)
	{
		string tokenString = new("testToken1234567890abcdef");

		creds = new(tokenString);

		// to stop the compiler from complaining about the closure capturing out var
		SaveCredentials credClone = creds;
		return new(tokenString);
	}

	[DataRow("cGhpZ3JvcyBvLw==", "2xn+1g7UNjkrRmEO7Cw/oA==")]
	[TestMethod]
	public async Task TestDefaultEncryption(string input, string expected)
	{
		ExposedSave save = this.PrepareSave(out SaveCredentials? creds);

		byte[] realInput = Convert.FromBase64String(input);
		byte[] realExpected = Convert.FromBase64String(expected);

		byte[] encrypted = await save.EncryptAsync(realInput);
		Assert.AreSequenceEqual(realExpected, encrypted);
		byte[] decrypted = await save.DecryptAsync(encrypted);
		Assert.AreSequenceEqual(realInput, decrypted);
	}

	[DataRow("bx6cP/eVyZULZpDFRPsehwW1hih+MLwNSV+51jcv8/I=", "bm9tIG5vbSBub20gbm9tIG1pc3VpIHl1bW15")]
	[TestMethod]
	public async Task TestDefaultDecryption(string input, string expected)
	{
		ExposedSave save = this.PrepareSave(out SaveCredentials? creds);

		byte[] realInput = Convert.FromBase64String(input);
		byte[] realExpected = Convert.FromBase64String(expected);

		byte[] decrypted = await save.DecryptAsync(realInput);
		Assert.AreSequenceEqual(realExpected, decrypted);
		byte[] encrypted = await save.EncryptAsync(decrypted);
		Assert.AreSequenceEqual(realInput, encrypted);
	}

	[TestMethod]
	public void TestConstructorNullToken()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => new Save(null!));
	}

	[DataRow("")]
	[DataRow("tooShort")]
	[DataRow("some@sus#symbols!=)()*&&#")]
	[TestMethod]
	public void TestConstructorInvalidToken(string token)
	{
		Assert.ThrowsExactly<ArgumentException>(() => new Save(token));
	}

	[TestMethod]
	public void TestTokenSemantics()
	{
		Assert.IsFalse(Save.IsSemanticallyValidToken("not  validvalidvalidvalid"));
		Assert.IsFalse(Save.IsSemanticallyValidToken("too1loooooooooooooooooooog"));
		Assert.IsFalse(Save.IsSemanticallyValidToken("too1shoooooooooooooooort"));
		Assert.IsFalse(Save.IsSemanticallyValidToken("some@sus#symbols!=)()*&&#"));
		Assert.IsFalse(Save.IsSemanticallyValidToken(null));
		// non-ASCII letter (U+00E9) and digit (U+0661), 25 chars each
		Assert.IsFalse(Save.IsSemanticallyValidToken("\u00e9ullyValidTokenTokenToken"));
		Assert.IsFalse(Save.IsSemanticallyValidToken("\u0661234567890123456789012345"));

		Assert.IsTrue(Save.IsSemanticallyValidToken("FullyValidTokenTokenToken"));
		Assert.IsTrue(Save.IsSemanticallyValidToken("1234567890123456789012345"));
		Assert.IsTrue(Save.IsSemanticallyValidToken("a1B2c3D4dasdad65ASDtttttt"));
	}

	[DataRow("GET", "http://test.com")]
	[DataRow("POST", "https://example.com")]
	[DataRow("DELETE", "https://www.google.com/search")]
	[TestMethod]
	public void TestInternalDefaultMessage(string method, string url)
	{
		ExposedSave save = this.PrepareSave(out SaveCredentials? creds);

		HttpMethod realMethod = HttpMethod.Parse(method);
		Uri realUrl = new(url);

		HttpRequestMessage request = save.CreateDefaultRequest(realMethod, url);
		Assert.AreSequenceEqual(request.Headers.GetValues("X-LC-Id"), [LCHelper.ClientId]);
		Assert.AreSequenceEqual(request.Headers.GetValues("X-LC-Key"), [LCHelper.AppKey]);
		Assert.AreSequenceEqual(request.Headers.GetValues("X-LC-Session"), [creds.Token]);
		Assert.AreSequenceEqual(request.Headers.GetValues("Accept"), ["application/json"]);
		Assert.AreSequenceEqual(request.Headers.GetValues("User-Agent"), ["LeanCloud-CSharp-SDK/1.0.3"]);
		Assert.AreEqual(request.Method, realMethod);
		Assert.AreEqual(request.RequestUri, realUrl);
	}


	private ExposedSave PrepareGetPlayerInfoSave(string objectId, string? nickname, string username, DateTime createdAt, DateTime updatedAt)
	{
		ExposedSave save = this.PrepareSave(out SaveCredentials? creds);
		// default message already tested, so we can just trust it
		HttpRequestMessage expected = save.CreateDefaultRequest(HttpMethod.Get, save.GetAddress(Save.CloudMeAddress));

		// bruh json colorization doesn't work with interpolated raw string literal
		save.RequestHandler = this.GetMockHandler(creds, expected, HttpResponseMessage.CreateJson($$"""
			{
				"objectId": "{{objectId}}",
				{{(nickname is null ? "" : $"\"nickname\": \"{nickname}\",")}}
				"username": "{{username}}",
				"createdAt": "{{createdAt:O}}",
				"updatedAt": "{{updatedAt:O}}"
			}
			"""));
		return save;
	}
	private async Task TestGetPlayerInfo(string objectId, string? nickname, string username, DateTime createdAt, DateTime updatedAt)
	{
		ExposedSave save = this.PrepareGetPlayerInfoSave(objectId, nickname, username, createdAt, updatedAt);
		PlayerInfo info = await save.GetPlayerInfoAsync();

		Assert.AreEqual(objectId, info.ObjectId);
		Assert.AreEqual(nickname, info.NickName);
		Assert.AreEqual(username, info.UserName);
		Assert.AreEqual(createdAt, info.CreationTime);
		Assert.AreEqual(updatedAt, info.ModificationTime);
		Assert.AreEqual(save.CachedUserId, objectId);
	}
	[TestMethod]
	public async Task TestGetPlayerInfoWithNickname()
	{
		await this.TestGetPlayerInfo("testObjectId", "test nick name", "testUsername", DateTime.Parse("2026/05/04 05:23"), DateTime.Parse("2026/08/01 13:10"));
	}
	[TestMethod]
	public async Task TestGetPlayerInfoWithoutNickname()
	{
		await this.TestGetPlayerInfo("obj_id", null, "user 123", DateTime.Parse("2023/06/04 05:23"), DateTime.Parse("2024/08/01 13:10"));
	}

	[TestMethod]
	public async Task TestGetUserObjectIdNoCache()
	{
		string expected = "testObjectId";
		ExposedSave save = this.PrepareGetPlayerInfoSave(expected, "test nick name", "testUsername", DateTime.Parse("2026/05/04 05:23"), DateTime.Parse("2026/08/01 13:10"));
		string objectId = await save.GetUserObjectIdAsync();

		Assert.AreEqual(expected, objectId);
		Assert.AreEqual(expected, save.CachedUserId);
	}
	[TestMethod]
	public async Task TestGetUserObjectIdCached()
	{
		string expected = "testObjectId";
		ExposedSave save = this.PrepareGetPlayerInfoSave(expected, "test nick name", "testUsername", DateTime.Parse("2026/05/04 05:23"), DateTime.Parse("2026/08/01 13:10"));
		await save.GetPlayerInfoAsync();

		save.RequestHandler = (_, _, _) => throw new InvalidOperationException("Request handler should not be called when user object id is cached");
		string objectId = await save.GetUserObjectIdAsync();

		Assert.AreEqual(expected, objectId);
	}

	private ExposedSave PrepareGetSaveInfoSave(string userObjectId, IReadOnlyCollection<KeyValuePair<string, string>> queries, [StringSyntax(StringSyntaxAttribute.Json)] string? response = null)
	{
		response ??= """
			{
				"results": [
					{
						"createdAt": "2026-06-08T06:34:40.864Z",
						"gameFile": {
							"__type": "File",
							"bucket": "example_bucket",
							"createdAt": "2026-06-08T06:34:38.630Z",
							"key": "gamesaves/example_key/.save",
							"metaData": {
								"_checksum": "00000000000000000000000000000000",
								"prefix": "gamesaves",
								"size": 69420
							},
							"mime_type": "application/octet-stream",
							"name": ".save",
							"objectId": "example_file_object1",
							"provider": "qiniu",
							"updatedAt": "2026-06-08T06:34:38.630Z",
							"url": "https://phigros.test/1"
						},
						"modifiedAt": {
							"__type": "Date",
							"iso": "2026-06-08T06:34:28.393Z"
						},
						"name": ".save",
						"objectId": "example_object_id",
						"summary": "BVoBW65xQVEQ5re35LmxLUNvbmZ1c2lvbmYAWQBFAIQASgAcAMYATwAVAA0AAQABAA==",
						"updatedAt": "2026-06-08T06:34:40.864Z",
						"user": {
							"__type": "Pointer",
							"className": "_User",
							"objectId": "{{userid}}"
						}
					},
					{
						"createdAt": "2026-06-02T06:34:40.864Z",
						"gameFile": null,
						"modifiedAt": {
							"__type": "Date",
							"iso": "2026-06-02T06:34:28.393Z"
						},
						"name": ".save",
						"objectId": "example_object_id",
						"summary": "BVoBW65xQVEQ5re35LmxLUNvbmZ1c2lvbmYAWQBFAIQASgAcAMYATwAVAA0AAQABAA==",
						"updatedAt": "2026-06-02T06:34:40.864Z",
						"user": {
							"__type": "Pointer",
							"className": "_User",
							"objectId": "{{userid}}"
						}
					}
				]
			}
			""".Replace("{{userid}}", userObjectId); // sorry but i dont wanna lose colorization

		ExposedSave save = this.PrepareSave(out SaveCredentials? creds);
		// the query is compared as decoded pairs here, so the mock handler only gets the address without it
		HttpRequestMessage expected = save.CreateDefaultRequest(HttpMethod.Get, save.GetAddress(Save.CloudGameSaveAddress));
		Func<Save, HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> mockHandler =
			this.GetMockHandler(creds, expected, HttpResponseMessage.CreateJson(response));
		save.RequestHandler = (sender, request, ct) =>
		{
			Uri requestUri = request.RequestUri!;
			Assert.AreEqual(queries.Count != 0, requestUri.OriginalString.Contains('?'));

			IEnumerable<KeyValuePair<string, string>> actual = requestUri.Query
				.TrimStart('?')
				.Split('&', StringSplitOptions.RemoveEmptyEntries)
				.Select(x => x.Split('=', 2))
				.Select(x => new KeyValuePair<string, string>(WebUtility.UrlDecode(x[0]), WebUtility.UrlDecode(x[1])));
			Assert.AreSequenceEqual(queries, actual);

			request.RequestUri = new(requestUri.GetLeftPart(UriPartial.Path));
			return mockHandler(sender, request, ct);
		};

		save.CachedUserId = userObjectId;
		return save;
	}
	[TestMethod]
	public async Task TestGetSaveInfoDefaultQuery()
	{
		string objectId = "testing object id";
		ExposedSave save = this.PrepareGetSaveInfoSave(objectId,
			new Dictionary<string, string>() { ["where"] = $"{{\"user\":{{\"__type\":\"Pointer\",\"className\":\"_User\",\"objectId\":\"{objectId}\"}}}}" });

		SaveInfoContainer container = await save.GetSaveInfoFromCloudAsync();

		// asserting only important things here
		Assert.HasCount(2, container.Results);
		Assert.AreEqual("https://phigros.test/1", container.Results[0].GameFile?.Url);
		Assert.IsNull(container.Results[1].GameFile);
	}
	[TestMethod]
	public async Task TestGetSaveInfoMultipleQuery()
	{
		string objectId = "testing object id2";
		Dictionary<string, string> queries = new()
		{
			["where"] = $"{{\"user\":{{\"__type\":\"Pointer\",\"className\":\"_User\",\"objectId\":\"{objectId}\"}}}}",
			["limit"] = "10",
			["order"] = "-createdAt" // just an example, don't use this
		};
		ExposedSave save = this.PrepareGetSaveInfoSave(objectId, queries);

		SaveInfoContainer container = await save.GetSaveInfoFromCloudAsync(queries);
		// skip asserting the content of the container, only tests the query construction and request sending
	}

	[TestMethod]
	public async Task TestGetSaveInfoRepeatedQueryKey()
	{
		List<KeyValuePair<string, string>> queries = [new("order", "-createdAt"), new("limit", "10"), new("order", "updatedAt"), new("Limit", "20"), new("limit", "30")];
		ExposedSave save = this.PrepareGetSaveInfoSave("obj_id", queries);

		await save.GetSaveInfoFromCloudAsync(queries);
	}
	[TestMethod]
	public async Task TestGetSaveInfoReservedCharacterQuery()
	{
		Dictionary<string, string> queries = new()
		{
			["a&b=c+d e"] = "f&g=h+i j",
			["\u00e9"] = "\u4e2d\u6587 %20#?",
		};
		ExposedSave save = this.PrepareGetSaveInfoSave("obj_id", queries);

		await save.GetSaveInfoFromCloudAsync(queries);
	}
	[TestMethod]
	public async Task TestGetSaveInfoEmptyQuery()
	{
		ExposedSave save = this.PrepareGetSaveInfoSave("obj_id", []);

		await save.GetSaveInfoFromCloudAsync([]);
	}

	private ExposedSave PrepareGetRawSave(string url, out byte[] data)
	{
		data = Enumerable.Range(Random.Shared.Next(0, 255), Random.Shared.Next(5, 20)).Select(x => (byte)x).ToArray();
		ExposedSave save = this.PrepareSave(out SaveCredentials? creds);
		save.RequestHandler = this.GetMockHandler(creds, save.CreateDefaultRequest(HttpMethod.Get, url), new() { Content = new ByteArrayContent(data) });
		return save;
	}

	[TestMethod]
	public async Task TestGetRaw()
	{
		string url = "https://phigros.local/test3";
		ExposedSave save = this.PrepareGetRawSave(url, out byte[]? data);
		Assert.AreSequenceEqual(data, await save.GetRawAddressAsync(url));
	}

	[TestMethod]
	public async Task TestGetZipCloudObj()
	{
		string url = "https://phigros.local/test4";
		ExposedSave save = this.PrepareGetRawSave(url, out byte[]? data);
		Assert.AreSequenceEqual(data, await save.GetSaveZipAsync(new PhiCloudObj() { Url = url }));
	}
	[TestMethod]
	public async Task TestGetZipSimplified()
	{
		string url = "https://phigros.local/test5";
		ExposedSave save = this.PrepareGetRawSave(url, out byte[]? data);
		Assert.AreSequenceEqual(data, await save.GetSaveZipAsync(new SimplifiedSaveInfo()
		{
			CreationTime = DateTime.Parse("2025/04/02 16:00"),
			ModificationTime = DateTime.Parse("2025/04/03 12:00"),
			Summary = "this shouldn't care about summary",
			GameSave = new() { Url = url }
		}));
	}

	[TestMethod]
	public async Task TestGetSaveContextOutOfRange()
	{
		string objectId = "testing object id";
		ExposedSave save = this.PrepareGetSaveInfoSave(objectId,
			new Dictionary<string, string>() { ["where"] = $"{{\"user\":{{\"__type\":\"Pointer\",\"className\":\"_User\",\"objectId\":\"{objectId}\"}}}}" });

		MaxValueArgumentOutOfRangeException ex = await Assert.ThrowsAsync<MaxValueArgumentOutOfRangeException>(async () =>
		{
			await save.GetSaveContextAsync(20);
		});
		Assert.AreEqual(2, ex.MaxValue);
		Assert.AreEqual(20, ex.ActualValue);
		Assert.AreEqual("index", ex.ParamName);
		Assert.Contains("(max value: 2).", ex.Message);
		Assert.Contains("20", ex.Message);
	}

	[TestMethod]
	public async Task TestGetSaveContext()
	{
		string objectId = "testing object id";
		ExposedSave save = this.PrepareGetSaveInfoSave(objectId,
			new Dictionary<string, string>() { ["where"] = $"{{\"user\":{{\"__type\":\"Pointer\",\"className\":\"_User\",\"objectId\":\"{objectId}\"}}}}" });
		byte[] zip = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "CloudSaveExample1.zip"));
		Func<Save, HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> saveInfoHandler = save.RequestHandler;
		save.RequestHandler = (sender, request, ct) => request.RequestUri == new Uri("https://phigros.test/1")
			? Task.FromResult(new HttpResponseMessage() { Content = new ByteArrayContent(zip) })
			: saveInfoHandler(sender, request, ct);

		SaveContext context = await save.GetSaveContextAsync(0);

		Assert.AreEqual(DateTime.Parse("2026-06-08T06:34:28.393Z").ToUniversalTime(), context.ModificationTimeUtc.ToUniversalTime());
		Assert.IsNotNull(context.ReadSummary());
		Assert.IsNotNull(context.ReadGameRecord());
	}

	[TestMethod]
	public async Task TestFailedRequestsThrow()
	{
		ExposedSave save = this.PrepareSave(out _);
		save.RequestHandler = (_, _, _) => Task.FromResult(HttpResponseMessage.CreateJson("{}", HttpStatusCode.Unauthorized));

		Func<Task>[] requests =
		[
			() => save.GetPlayerInfoAsync(),
			() => save.GetSaveInfoFromCloudAsync([]),
			() => save.GetRawAddressAsync("https://phigros.local/fail"),
		];
		foreach (Func<Task> request in requests)
		{
			RequestException ex = await Assert.ThrowsExactlyAsync<RequestException>(request);
			Assert.AreEqual(RequestException.FailingType.Unknown, ex.Failing);
			Assert.AreEqual(HttpStatusCode.Unauthorized, ex.StatusCode);
		}
	}

	[TestMethod]
	public async Task TestRequestHandlerReceivesCancellationToken()
	{
		using CancellationTokenSource cts = new();
		List<CancellationToken> received = [];
		ExposedSave save = this.PrepareSave(out _);
		save.RequestHandler = (_, _, ct) =>
		{
			received.Add(ct);
			return Task.FromResult(HttpResponseMessage.CreateJson("""
				{
					"objectId": "obj_id",
					"username": "user",
					"createdAt": "2026-05-04T05:23:00Z",
					"updatedAt": "2026-08-01T13:10:00Z",
					"results": []
				}
				"""));
		};

		// no cached user id, so this requests the user info first
		await save.GetSaveInfoFromCloudAsync(ct: cts.Token);

		Assert.AreSequenceEqual([cts.Token, cts.Token], received);
	}

	// TODO: more tests for get save context
}
