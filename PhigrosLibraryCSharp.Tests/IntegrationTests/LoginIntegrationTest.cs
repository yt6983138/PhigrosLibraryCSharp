using PhigrosLibraryCSharp.CloudSave.Login;
using System.Diagnostics;

namespace PhigrosLibraryCSharp.Tests.IntegrationTests;

[TestClass]
[TestCategory("Manual")]
public class LoginIntegrationTest
{
	private TapTapTokenData? _data;
	private TapTapProfileData? _profile;
	private string? _token;

	[TestMethod]
	public async Task TestChinaMode()
	{
		await this.TestTapTapHelper();
		await this.TestLCHelper();
	}

	private async Task TestTapTapHelper()
	{
		CompleteQRCodeData qrcode = await TapTapHelper.RequestLoginQRCodeAsync();
		Console.WriteLine("Raw qrcode:");
		Console.WriteLine(qrcode.ToJson());

		// open url
		Process.Start(
			new ProcessStartInfo(qrcode.Url)
			{
				UseShellExecute = true
			});

		while ((this._data = await TapTapHelper.CheckQRCodeResultAsync(qrcode)) is null)
		{
			await Task.Delay(3000);
		}

		Console.WriteLine("Token:");
		Console.WriteLine(this._data.ToJson());

		Console.WriteLine("Profile:");
		Console.WriteLine((this._profile = await TapTapHelper.GetProfileAsync(this._data.Data)).ToJson());
	}
	private async Task TestLCHelper()
	{
		this._token = await LCHelper.LoginAndGetTokenAsync(new(this._profile!.Data, this._data!.Data));
		Console.WriteLine($"Token: {this._token}");
	}
}
