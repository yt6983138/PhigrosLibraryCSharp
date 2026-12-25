# Coding standard

These conventions describe the existing code. Apply them to new and changed code; do not reformat other code. Where the code is inconsistent, match the nearby code.

## Layout and style

- Tabs for indentation. Keep a file's existing line endings.
- File-scoped namespaces that match the folders, with `using` directives above them. Follow the file's existing order.
- Allman braces. Single-statement guards often omit them.
- Explicit types instead of `var`.
- Target-typed `new(...)` and collection expressions (`[]`) when the type is clear.
- `this.` on instance members, not on static ones.
- `#region` blocks group related members in larger types.
- PascalCase types and members, `I` prefix for interfaces, camelCase parameters and locals. Private fields are often `_camelCase`, but not everywhere.
- The projects target .NET 10. The library and tests use `LangVersion` `preview`; extension blocks and records are in use.

## Public API

- Give every public member XML docs; use `<inheritdoc/>` where it fits. Parts of `TapTapHelper.cs` and `SaveInfo.cs` suppress `CS1591` today; do not add more suppressions.
- Nullable is enabled. Use `EnsureNotNull` where a value must not be null.
- New asynchronous methods should take an optional `CancellationToken ct = default` last and pass it on. Gaps exist (`Save.GetUserObjectId` takes no token, nor does the `TapTapHelper.Proxy` delegate). The `Async` suffix is not used consistently. The library does not use `ConfigureAwait`.
- Throw specific exception types: `HttpRequestException` with the status code for failed cloud-save and LeanCloud login (`LCHelper`) requests, `RequestException` for `TapTapHelper` requests, and `ArgumentException` and its subclasses for bad input.
- Some platforms (such as WASM) lack AES, MD5 or full `HttpClient` support. Keep the replaceable delegates (`Decryptor`, `Encryptor`, `RequestHandler`, `GetMD5HashHexString`, `Proxy`) working.
- `HttpClient` instances are long-lived and static, created with a pooled connection lifetime.

## Serialization

- JSON uses System.Text.Json with source-generated contexts: `CloudSaveSerializationContext`, `LoginSerializationContext` and `LocalSaveSerializationContext`. Register new types there and pass the type info. The library is AOT-compatible, so do not use reflection-based serialization.
- Binary save data goes through `IPhigrosCustomSerialization<T>`. `Serialize` must write in the order `FromReader` reads, and sets `objectVersion` to `byte.MaxValue` for unversioned objects. Use the reader and writer helpers in `UtilityExtension`.

## Tests

- MSTest. Test method names start with `Test`.
- Internal members are visible to the test project.
- Unit tests replace the network through `RequestHandler` or `Proxy`.
- Tests that call live services go in `IntegrationTests/` with `[TestCategory("Manual")]`. Run tests only as [AGENTS.md](../AGENTS.md#verification) says.

## Releases

The version is set in the library's `.csproj`. The text in `CHANGELOG.MD` above the first `<RELEASE_NOTE_END>` marker becomes the package release notes.
