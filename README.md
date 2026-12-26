# PhigrosLibraryCSharp
This is a C# implementation of [PhigrosLibrary](https://github.com/7aGiven/PhigrosLibrary), 
allowing you to integrate Phigros login workflow and process your scores nicely.

Now available in [NuGet](https://www.nuget.org/packages/PhigrosLibraryCSharp/)!

[![NuGet](https://img.shields.io/nuget/v/PhigrosLibraryCSharp)](https://www.nuget.org/packages/PhigrosLibraryCSharp/)

```
dotnet add package PhigrosLibraryCSharp
```
The library targets `net10.0`. 4.0.0 save files are supported.
Only the China servers are supported. See the [changelog](CHANGELOG.MD) when upgrading.

# API Usage
AI generated wiki: [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/yt6983138/PhigrosLibraryCSharp)
## Local save (Reading from PlayerPrefv2.xml)
1. Parse the xml and get the key and value string pair, the string should look like `xaHiFItVgoS6CBFNHTR2%2BA%3D%3D`
2. URL decode it using `System.Net.WebUtility.UrlDecode`, to get the Base64 string (ex. `xaHiFItVgoS6CBFNHTR2+A==`)
3. Decrypt it using static function 
   `LocalSaveHelper.DecryptLocalSaveStringNew(string base64EncryptedString)`, there is also a model for score (`RawScore`, 
   can be converted into a more dev-friendly format by calling `ToSongScore` method)
   - Example: `LocalSaveHelper.DecryptLocalSaveStringNew("eSB6QJlXU1vwHjVx7kcpb4/jdk9o5j4Wiatn+jrJ+etI2KFMlPDyH8s7I8zM+qlW")`
   - Decrypted score string pair would be something like `MARENOL.LeaF.0.Record.HD` and `{"s":992580,"a":99.17559051513672,"c":1}`.
   - Note: the PlayerPrefv2.xml also contains other misc data, so you need to pick scores.
4. Once decrypted, you can do anything to the score data. <br/>
Full example code:
```cs
public static SongScore ExampleDecryptLocal(string key, string data)
{
	string decryptedKey = LocalSaveHelper.DecryptLocalSaveStringNew(WebUtility.UrlDecode(key));
	string decryptedData = LocalSaveHelper.DecryptLocalSaveStringNew(WebUtility.UrlDecode(data));

	string[] splitted = decryptedKey.Split(".");
	string id = string.Join(".", splitted.Take(3));
	return RawScore.FromJson(decryptedData).ToSongScore(id, Enum.Parse<Difficulty>(splitted[^1]));
}

// somewhere else in ur code...
ExampleDecryptLocal(@"Cgw4SttKwRFIjb68TF8z5EC%2FLwVpK8KjKmjcm9T3M78%3D", @"eSB6QJlXU1vwHjVx7kcpb4%2Fjdk9o5j4Wiatn%2BjrJ%2BetI2KFMlPDyH8s7I8zM%2BqlW");
```
## Cloud Save
Common examples can be found [there](/PhigrosLibraryCSharp.Examples/Program.cs).
### TapTap integration
[See this](/PhigrosLibraryCSharp.Examples/Program.cs) for QRCode login example.
There is also a callback login implementation, however it is limited since you can only callback to localhost 
(which means you cannot use this when you are hosting a server like a Discord bot.)
### Fetching scores and other user info
Here is a short example of how to read scores from cloud save:
```cs
Save save = new("your phigros token");

// if you are using it in wasm project then you need to replace the decrypt function since
// aes doesn't work in browser environment:
// save.Decryptor = async (byte[] key, byte[] iv, byte[] data, CancellationToken ct) => { /* your decrypting function here */ };
SaveContext context = await save.GetSaveContextAsync(0); // save index, 0 for the latest save

Dictionary<ChartConstantKey, float> difficulties = []; // fill with chart constants, every played chart needs one
Dictionary<string, string> names = []; // song id to song name, the id is used if missing
(List<CompleteScore> phis, List<CompleteScore> scores, double rks) =
	context.ReadGameRecord().GetSortedListForRks(difficulties, names); // scores contains all scores

Summary summary = context.ReadSummary(); // summary info like challenge rank, rks, avatar, etc.
GameUserInfo userInfo = context.ReadGameUserInfo(); // in-game user info
// there's also other functions for reading different data, check the documentation for more info.
```
`difficulties` parameter should be a `IReadOnlyDictionary<ChartConstantKey, float>`, 
the `ChartConstantKey` would be song id and difficulty combined together, and the float is the chart constants.<br/>
Example difficulty value pair: `{ new ChartConstantKey("Credits.Frums.0", Difficulty.IN), 14.0f }`

For more info, please check the common examples. <br/>

### `ISave` and `ISaveContext`
`Save` implements `ISave`, and `SaveContext` implements `ISaveContext`. Depend on the interfaces if you want to
provide your own cloud save logic or a test double.
```cs
using ISave save = new Save("your phigros token");

PlayerInfo player = await save.GetPlayerInfoAsync();
ISaveContext context = await save.GetSaveContextAsync(0);
GameProgress progress = context.ReadGameProgress();
```
`PlayerInfo` is in the `PhigrosLibraryCSharp.CloudSave.HttpModels` namespace.

# Contributing and AI-Usage Disclosure
Since 2026/12/25, this repo now accepts AI-assisted contributions. Before this date, all code and documentation was manually written by human contributors.

If you are contributing to this repo, please review the [AI-Assisted Contributions Policy](AI_POLICY.md) before contributing.
