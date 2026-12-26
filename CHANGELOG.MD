# 6.0.0
This release removes international server support and contains many breaking changes. All consumers need to update their code and recompile.
- **Removed international server support.** Only the China endpoints remain.
    - `Save`: the constructor is now `Save(string sessionToken)`. Removed `IsInternational`, `InternationalCloudServerAddress` and `GetCloudServerAddress(bool)` (use `CloudServerAddress`).
    - `LCHelper`: removed the `useChinaEndpoint` parameter from both login methods.
        - **Warning:** `LoginAndGetTokenAsync(data, true)` still compiles, but the `true` now binds to `failOnNotExist`. The same applies to `LoginWithAuthDataAsync(data, true)`. Remove the old argument.
    - `TapTapHelper`: removed the `useChinaEndpoint` parameter from `GenerateCallbackLoginUrl`, `HandleCallbackLoginAsync`, `RequestLoginQRCodeAsync`, `CheckQRCodeResultAsync` and `GetProfileAsync`.
    - `TapTapHelper`: removed `WebHost`, `AccountHost`, `ApiHost`, `CodeUrl`, `TokenUrl`, `AccountUrl`, `GetWebHost`, `GetAccountHost`, `GetApiHost`, `GetCodeUrl`, `GetTokenUrl`, `GetAccountUrl`, `GetProfileUrl` and `GetInternationalProfileUrl`. Use the `China*` members and `GetChinaProfileUrl`, which are unchanged.
- **Renamed methods.** All public asynchronous methods now end in `Async`.
    - `TapTapHelper.HandleCallbackLogin` to `HandleCallbackLoginAsync`
    - `TapTapHelper.RequestLoginQrCode` to `RequestLoginQRCodeAsync`
    - `TapTapHelper.CheckQRCodeResult` to `CheckQRCodeResultAsync`
    - `TapTapHelper.GetProfile` to `GetProfileAsync`
    - `LCHelper.LoginWithAuthData` to `LoginWithAuthDataAsync`
    - `LCHelper.LoginAndGetToken` to `LoginAndGetTokenAsync`
    - `Save.Decrypt` to `DecryptAsync`
    - `Save.Encrypt` to `EncryptAsync`
    - `Save.GetUserObjectId` to `GetUserObjectIdAsync`, which now also accepts a `CancellationToken`.
- **Renamed types and properties.**
    - `LocalSave.LocalSave` (class) to `LocalSaveHelper`. The namespace `PhigrosLibraryCSharp.LocalSave` and `DecryptLocalSaveStringNew` keep their names.
    - `ExportScore.ID` to `Id`
    - `CompleteQRCodeData.DeviceID` to `DeviceId`
    - `LCCombinedAuthData.OpenID` to `OpenId`, `UnionID` to `UnionId` (JSON names are unchanged).
    - `ISaveContext`/`SaveContext`: `CreationTimeUTC` to `CreationTimeUtc`, `ModificationTimeUTC` to `ModificationTimeUtc`
    - `SimplifiedSaveInfo.CreationDate` to `CreationTime`
    - The default JSON property names of `ExportScore.Id`, `SimplifiedSaveInfo.CreationTime` and `CompleteQRCodeData.DeviceId` change with the properties. Update anything that reads previously written JSON by name.
- **Other signature changes.**
    - `TapTapHelper.Proxy` is now `Func<HttpClient, HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>?`. It is also used by `LCHelper`.
    - The `queries` parameter of `Save.GetSaveInfoFromCloudAsync` and `Save.GetSaveContextAsync` is now `IReadOnlyCollection<KeyValuePair<string, string>>?` instead of `ICollection<...>?`.
    - Removed `ScoreHelper.DifficultyStringToIndex`. Use `(byte)Enum.Parse<Difficulty>(value, ignoreCase: true)` for trusted input. It also accepts numeric strings (`"7"`) and comma-separated names, and throws `ArgumentException` for unknown names (the removed method threw `InvalidOperationException`). For untrusted input, first check `Enum.GetNames<Difficulty>().Contains(value, StringComparer.OrdinalIgnoreCase)`, which accepts only the names, as before (`Enum.IsDefined` on the parsed value still lets `"0"` through).
- **`CompleteScore` is redesigned.**
    - It is now `sealed record CompleteScore(SongScore Score, float ChartConstant, string Name)` instead of a struct. `default(CompleteScore)` is now `null`; use `CompleteScore.Default` for padding.
    - The constructor no longer takes the constant and name maps, and the properties are init-only. Values are resolved once, so create new instances after your data is updated.
    - Removed `NameOrDefault`. `Name` now holds the song id if the name is unknown, instead of throwing.
    - `CompareTo` takes `CompleteScore?`, and `IEqualityOperators` is no longer declared (`==` and `!=` still compare by value).
    - A record without a chart constant now causes `KeyNotFoundException`, including records below 70 accuracy. `GameRecord.GetCompleteScores` is lazy, so it throws during enumeration; `GetSortedListForRks` and `GetSortedListForRksMerged` throw when called.
- **`SongScore` is now an immutable record.**
    - `Score`, `Accuracy`, `Id` and `Difficulty` are init-only. Use a `with` expression to create a modified copy.
    - `Status` no longer has a setter. Use the new `IsFc` property, the full combo flag stored in the save.
    - Only records can derive from it.
    - `IEqualityOperators` is no longer declared (`==` and `!=` still compare by value).
    - `ToString` now returns the record format.
    - Serialized scores gain `IsFc`. JSON written by 5.x only has `Status`, so readers must set `IsFc` from it (`true` for `Fc` or `Phi`), or the full combo is lost.
- **Exceptions.**
    - `RequestException` now derives from `HttpRequestException`; read the status from `StatusCode`. A `catch (RequestException)` block placed after `catch (HttpRequestException)` no longer compiles. `RequestException.Failing` and `RequestException.FailingType` are now public.
    - Failed `Save` and `LCHelper` requests now throw `RequestException` (`Failing` is `Unknown`) instead of a plain `HttpRequestException`.
    - `TapTapHelper.CheckQRCodeResultAsync` now throws `RequestException` with `Failing == Denied` when the user denies the login, instead of returning `null`.
    - Truncated or malformed save data now throws `InvalidDataException` or `EndOfStreamException`, instead of index or range exceptions or silently reading wrong data. This affects the `GameRecord`, `GameKey` and `GameKeyFlag` parsers, the `GameKeyFlag` constructors, and all enum reads.
    - `LocalSaveHelper.DecryptLocalSaveStringNew` throws `InvalidDataException` for data with an invalid length or padding.
    - `new Save(null)` throws `ArgumentNullException`.
- **Behaviour changes.**
    - `LocalSaveHelper.DecryptLocalSaveStringNew(byte[])` no longer modifies its argument.
    - `Save.IsSemanticallyValidToken` accepts only ASCII letters and digits (the constructor uses the same check), and returns `false` for `null` instead of throwing.
    - Query strings of `Save.GetSaveInfoFromCloudAsync` are now form-url-encoded, so spaces are sent as `+` instead of `%20` (visible in `Save.RequestHandler`).
- **`gameProgress` v6 support.** 5.2.x dropped the v6 bytes when a v6 save was read and saved again.
    - The `GameProgressNodeVersion5` constructor has a new last parameter `node6`, stored in the new `Node6` property.
    - Added `GameProgressNodeVersion6`, `Chapter9Phase2SongUnlockFlag`, `Chapter9Phase2UnlockFlag` and `Chapter9Phase2Step`.
    - `GameProgressNodeVersion3.Chapter8SongUnlockFlag` (property and constructor parameter) is now the new `Chapter8SongUnlockFlag` enum instead of `DifficultyUnlockFlag`.
    - Added `Chapter8UnlockFlag.Passed`. `Chapter9UnlockFlag` and `Chapter9SongUnlockFlag` are now marked `[Flags]`.
- **Additions.**
    - `Save.DecryptDefaultAsync` and `Save.EncryptDefaultAsync`: static, need no token, and can be passed as `SaveContext.CipherFunction`.
    - The constructors of `MaxValueArgumentOutOfRangeException` are public.
    - A missing entry in `SaveContext` still throws `KeyNotFoundException`, now with a message naming the entry.
    - The package now ships with a symbol package.

<RELEASE_NOTE_END>

# 5.2.1
- Added abstraction for `Save` and `SaveContext` to allow users to implement their own cloud save logic. Corresponding interfaces: `ISave` and `ISaveContext`.

# 5.2.0
- Fix `GameRecord` serialization not ordering the scores correctly.
- `Money.Equals` is now overridable.
- Remade entire test suite (no visible changes in the public API for this).
- Added support for 4.0.0 save files (`gameProgress` v5).

# 5.1.0
- Improve AOT support. All serializations should have been fixed to work with AOT compilation. As side effect, some internal types are now public, like `PartialTapTapQRCodeData`.
- Make `PlayerInfo` properties nullable to handle missing nickname.
- Make `GameFile` property in `SaveInfo` nullable to handle corrupt/missing game file data. Trying to fetch context with a `SaveInfo` that has null `GameFile` will throw an exception.

# 5.0.1
- Add cancellation token for `FromZipAsync` `byte[]` overload.
- Reduce allocation and dispose some types properly in `TapTapHelper`.
- Fix scores serialization relying on order.
- Fix `BuildQueryString` not appending ampersand for custom `GetSaveInfoFromCloudAsync` filters.
- Improve exception messages for internal null checks, now they throw `DebugArgumentNullException` with an option to include additional debug data.
    - Note: Only print the `DebugArgumentNullException` with additional message to the backend or log, never to user. As they may contain sensitive information.

# 5.0.0
- Bump to .NET 10.
- Replace custom binary serializers with BCL `BinaryReader`/`BinaryWriter`.
- Use short-lived `SocketsHttpHandler`s for static `HttpClient`s to avoid DNS caching/ineffective DNS changes.
- Refactor and add `virtual`/`protected` modifiers to some methods/properties/fields to allow easier subclassing for `Save`.
- Use singleton shared `HttpClient` for `Save` class to avoid socket exhaustion and DNS caching issues.

# 4.4.1
- Make `Money` implement `IEquatable<Money>`, `IComparable<Money>` and override equality related methods. Added `Money.Zero` property that returns an empty instance of `Money`.

# 4.4.0
- Added custom query parameter to `GetSaveInfoFromCloudAsync()` and `GetSaveContextAsync()` methods, allowing users to specify additional query parameters when requesting save info from the cloud. 
    - By default, it filters out save files that are not uploaded by the current user.
    - Users should recompile after upgrading to prevent `MethodNotFoundException`s.

# 4.3.0
- Made all async apis in `Save`, `SaveContext`, `TapTapHelper`, and `LCHelper` classes cancellable by accepting `CancellationToken` parameters. Users should recompile to prevent `MethodNotFoundException`s.

# 4.2.0
- Made `GameFileMetaData` properties nullable to handle missing data in some save files, as early versions of the sdk does not write those. Users depending on those properties should recompile.

# 4.1.1
- Improved quality of some comments in `Save` and `SaveContext` class
- Removed redundant session token null check in all methods of `Save` class
- Added `RequestHandler` property to `Save` class, allowing you to intercept (and modify) requests before they are sent, and responses before they are processed
- `Save` class now properly dispose `HttpResponseMessage` objects after done with them

# 4.1.0
- Made `SongScore` and `CompleteScore` implement equality related interfaces and override equality related methods.
- Added `CompleteScore.Default` property that returns an empty instance of `CompleteScore`.
- Started writing release note

# 4.0.0
In v4,the entire library's namespace structure has been reorganized, and added *partial* save write-back support (You can serialize but cannot upload).
Nearly every public type has moved, been renamed, or had its signature changed:
 - `PhigrosLibraryCSharp` (for `Save`, `SaveContext`, `LocalSave`) to `PhigrosLibraryCSharp.CloudSave` / `PhigrosLibraryCSharp.LocalSave`
 - `PhigrosLibraryCSharp.GameRecords` to `PhigrosLibraryCSharp.CloudSave`
 - `PhigrosLibraryCSharp.Cloud.Login` to `PhigrosLibraryCSharp.CloudSave.Login`
 - `PhigrosLibraryCSharp.Cloud.RawData` to `PhigrosLibraryCSharp.CloudSave.HttpModels`
## Request/Http model changes
They are renamed due to clarity issues:
 - `RawSave` to `SaveInfo`
 - `RawSaveContainer` to `SaveInfoContainer`
 - `SimplifiedSave` to `SimplifiedSaveInfo`
 - `UserInfo` to `PlayerInfo` (moved to `PhigrosLibraryCSharp.CloudSave.HttpModels`)
Furthermore, their corresponding operation name has also changed:
 - `GetRawSaveFromCloudAsync()` is renamed to `GetSaveInfoFromCloudAsync()`, and now returns `SaveInfoContainer`.
 - `GetSaveRawZipAsync(...)` is renamed to `GetSaveZipAsync(...)`.
 - `GetUserInfoAsync()` is renamed to `GetPlayerInfoAsync()`
 - `GetSaveContextAsync(RawSave)` now accepts `SaveInfo`.

## Save and SaveContext api .changes
`Save` class:
 - The AES delegate `CustomDecrypter Decrypter` is renamed to `AESCipherFunction Decryptor`. 
 - A symmetric `Encryptor` property of the same delegate type has also been added for write-back scenarios.
 - `Save` is now IDisposable, call Dispose() or wrap it in a using block to properly release the underlying `HttpClient`.
 - The `HttpClient Client` property is now public, allowing you to inspect or modify headers and handlers if needed.
`SaveContext` class:
 - You should now construct it using static async factory methods (`FromZipAsync(...)`)
 - `RawEntries` and its corresponding abstraction properties (`RawGameRecord`...) been removed.
 - `DecryptedEntries` now maps to `SaveContext.Entry`, which stores the decrypted data and version of the game file.
 - The property `RawSave OriginalData` is now `SaveInfo OriginalCloudObject`.
 - Save methods have been implemented (`SaveGameRecord`...), and now can be saved back to zip (`SaveToZipAsync(...)`)
## Save file model changes
Score processing:
 - `CompleteScore` now points to another type, original type is renamed to `SongScore`
 - Chart constant and name is now handled in `CompleteScore`, and `RKS` property has moved to this type.
 - `SongScore` is no longer comparable.
 - `SongScore.Id` **has numeric suffix now**, example: originally `Stasis.Maozon`, now `Stasis.Mazon.0`
 - `GameRecord.Summary` has been removed.
 - `GameRecord.Records` now stores `List<SongScore>` instead, use `GetCompleteScores(...)` method to get complete scores.
 - `GameRecord` **now parses legacy scores and no longer remove `Introduction` scores.**
Other models:
 - Added `GameKey` class, for processing game key files.
 - Other model classes are no longer records, their properties are now settable.
 - Many raw byte flags were converted to enum flags to ensure type safety.
