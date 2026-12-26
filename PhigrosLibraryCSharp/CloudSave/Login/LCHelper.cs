using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace PhigrosLibraryCSharp.CloudSave.Login;
/// <summary>
/// A helper to assist you login at LeanCloud service (for Phigros).
/// </summary>
public static class LCHelper
{
	#region Constants/Definiton
	// These are the game's public constants, not secrets.
	internal const string AppKey = @"Qr9AEqtuoSVS3zeD6iVbM4ZC0AtkJcQ89tywVyi0";
	internal const string ClientId = @"rAK3FfdieFob2Nn8Am";

	private static Task<string> MD5HashHexStringDefaultGetter(string input, CancellationToken ct)
		=> Task.FromResult(Convert.ToHexStringLower(MD5.HashData(Encoding.UTF8.GetBytes(input))));
	private static readonly HttpClient Client = new(SocketsHttpHandler.CreateFromLifeTime(TimeSpan.FromMinutes(2)))
	{
		BaseAddress = new(Save.CloudServerAddress)
	};
	#endregion

	/// <summary>
	/// A function to get MD5 hash string that can be changed if you are on unsupported platform (ex. WASM).
	/// </summary>
	/// <remarks>
	/// This is process-wide state and access to it is not synchronized. Set it once before making requests.
	/// The delegate must be safe to call concurrently.
	/// </remarks>
	public static Func<string, CancellationToken, Task<string>> GetMD5HashHexString { get; set; } = MD5HashHexStringDefaultGetter;

	/// <summary>
	/// Login with combined data of <see cref="TapTapHelper.GetProfileAsync(TapTapTokenData.TokenData, int, CancellationToken)"/>
	/// and <see cref="TapTapHelper.CheckQRCodeResultAsync(CompleteQRCodeData, CancellationToken)"/>. <br/>
	/// See also: <see cref="LCCombinedAuthData(TapTapProfileData.ProfileData, TapTapTokenData.TokenData)"/>
	/// </summary>
	/// <param name="data">
	/// Combined data of <see cref="TapTapHelper.GetProfileAsync(TapTapTokenData.TokenData, int, CancellationToken)"/>
	/// and <see cref="TapTapHelper.CheckQRCodeResultAsync(CompleteQRCodeData, CancellationToken)"/>. <br/>
	/// See also: <see cref="LCCombinedAuthData(TapTapProfileData.ProfileData, TapTapTokenData.TokenData)"/>
	/// </param>
	/// <param name="failOnNotExist">[Unknown]</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>A <see cref="Dictionary{TKey, TValue}"/> containing the logged user information.</returns>
	/// <exception cref="RequestException">The request failed.</exception>
	public static async Task<JsonNode> LoginWithAuthDataAsync(LCCombinedAuthData data, bool failOnNotExist = false, CancellationToken ct = default)
	{
		JsonObject authData = new()
		{
			{ "taptap", JsonSerializer.SerializeToNode(data, LoginSerializationContext.Default.LCCombinedAuthData) }
		};
		string path = failOnNotExist ? "users?failOnNotExist=true" : "users";
		JsonNode response = await Request<JsonNode, JsonObject>(
			path,
			HttpMethod.Post,
			LoginSerializationContext.Default.JsonNode,
			headers: new() { ["X-LC-Id"] = ClientId },
			data: (new JsonObject()
			{
				{ "authData", authData }
			}, LoginSerializationContext.Default.JsonObject),
			ct: ct
		);

		return response;
	}
	/// <summary>
	/// Login with combined data of <see cref="TapTapHelper.GetProfileAsync(TapTapTokenData.TokenData, int, CancellationToken)"/>
	/// and <see cref="TapTapHelper.CheckQRCodeResultAsync(CompleteQRCodeData, CancellationToken)"/>, then get the token. <br/>
	/// See also: <see cref="LCCombinedAuthData(TapTapProfileData.ProfileData, TapTapTokenData.TokenData)"/>
	/// </summary>
	/// <param name="data">
	/// Combined data of <see cref="TapTapHelper.GetProfileAsync(TapTapTokenData.TokenData, int, CancellationToken)"/>
	/// and <see cref="TapTapHelper.CheckQRCodeResultAsync(CompleteQRCodeData, CancellationToken)"/>. <br/>
	/// See also: <see cref="LCCombinedAuthData(TapTapProfileData.ProfileData, TapTapTokenData.TokenData)"/>
	/// </param>
	/// <param name="failOnNotExist">[Unknown]</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>The session token of the user.</returns>
	/// <exception cref="RequestException">The request failed.</exception>
	public static async Task<string> LoginAndGetTokenAsync(LCCombinedAuthData data, bool failOnNotExist = false, CancellationToken ct = default)
	{
		JsonNode authData = await LoginWithAuthDataAsync(data, failOnNotExist, ct);
		string authDataDebugInfo = authData.ToJsonString();

		return authData["sessionToken"].EnsureNotNull(authDataDebugInfo).GetValue<string>();
	}

	internal static async Task<TResponse> Request<TResponse, TRequest>(
		string path,
		HttpMethod method,
		JsonTypeInfo<TResponse> typeInfo,
		Dictionary<string, string>? headers = null,
		(TRequest, JsonTypeInfo<TRequest>)? data = null,
		Dictionary<string, string>? queryParams = null,
		bool withAPIVersion = true,
		CancellationToken ct = default)
	{
		string url = BuildUrl(path, queryParams!, withAPIVersion);
		using HttpRequestMessage request = new()
		{
			RequestUri = new Uri(url),
			Method = method,
		};

		await FillHeaders(request.Headers, headers, ct);

		string? content = null;
		if (data != null)
		{
			content = JsonSerializer.Serialize(data.Value.Item1, data.Value.Item2);
			StringContent requestContent = new(content);
			requestContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
			request.Content = requestContent;
		}

		using HttpResponseMessage response = TapTapHelper.Proxy is not null
			? await TapTapHelper.Proxy(Client, request, ct)
			: await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);

		string resultString = await response.Content.ReadAsStringAsync(ct);

		if (response.IsSuccessStatusCode)
		{
			TResponse ret = JsonSerializer.Deserialize(resultString, typeInfo).EnsureNotNull(resultString);
			return ret;
		}
		throw new RequestException(resultString, response.StatusCode, RequestException.FailingType.Unknown);
	}
	private static string BuildUrl(string path, Dictionary<string, string> queryParams, bool withAPIVersion)
	{
		StringBuilder urlSB = new(Save.CloudServerAddress);
		if (withAPIVersion)
			urlSB.Append("/1.1"); // https://github.com/leancloud/csharp-sdk/blob/master/Common/Common/LCCore.cs
		urlSB.Append($"/{path}");
		string url = urlSB.ToString();
		if (queryParams != null)
		{
			IEnumerable<string> queryPairs = queryParams
				.Where(kv => kv.Value != null)
				.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}");
			string queries = string.Join("&", queryPairs);
			url = $"{url}?{queries}";
		}
		return url;
	}
	private static async Task FillHeaders(HttpRequestHeaders headers, Dictionary<string, string>? reqHeaders = null, CancellationToken ct = default)
	{
		// 额外 headers
		if (reqHeaders != null)
		{
			foreach (KeyValuePair<string, string> kv in reqHeaders)
			{
				headers.Add(kv.Key, kv.Value);
			}
		}
		// 签名
		long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		string data = $"{timestamp}{AppKey}";
		string hash = await GetMD5HashHexString.Invoke(data, ct);
		string sign = $"{hash},{timestamp}";
		headers.Add("X-LC-Sign", sign);
	}

}
