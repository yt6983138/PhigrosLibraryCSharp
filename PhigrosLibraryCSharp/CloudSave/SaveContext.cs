using PhigrosLibraryCSharp.CloudSave.HttpModels;
using System.IO.Compression;

namespace PhigrosLibraryCSharp.CloudSave;
/// <summary>
/// Represents the context of a save file, including decrypted data.
/// </summary>
/// <remarks>
/// Instances are not thread-safe. Synchronize access if one is shared between threads.
/// </remarks>
public class SaveContext : ISaveContext
{
	/// <summary>
	/// Function to encrypt or decrypt data. The input is the raw data, and the output is the processed data.
	/// </summary>
	/// <param name="data">The data to be processed.</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>The processed data.</returns>
	public delegate Task<byte[]> CipherFunction(byte[] data, CancellationToken ct = default);
	/// <summary>
	/// An entry of the decrypted save data, containing the object version and the decrypted data bytes.
	/// </summary>
	public struct Entry
	{
		/// <summary>
		/// The version of the save file.
		/// </summary>
		public byte ObjectVersion { get; set; }
		/// <summary>
		/// The decrypted data bytes of the save entry.
		/// </summary>
		public byte[] Data { get; set; }

		/// <summary>
		/// Constructs a new instance of the <see cref="Entry"/> struct with the specified object version and decrypted data.
		/// </summary>
		/// <param name="objectVersion">The version of the save file.</param>
		/// <param name="data">The decrypted data bytes of the save entry.</param>
		public Entry(byte objectVersion, byte[] data)
		{
			this.ObjectVersion = objectVersion;
			this.Data = data;
		}
	}

	/// <summary>
	/// The raw summary data extracted from the save.
	/// </summary>
	public byte[] RawSummary { get; set; }

	/// <summary>
	/// The original save info object.
	/// </summary>
	public SaveInfo OriginalCloudObject { get; set; }

	/// <summary>
	/// A dictionary containing decrypted data entries corresponding to the raw data entries.
	/// </summary>
	public Dictionary<string, Entry> DecryptedDataEntries { get; }

	/// <summary>
	/// Gets the decrypted game record entry.
	/// </summary>
	public Entry DecryptedGameRecord { get => this.GetEntry("gameRecord"); set => this.DecryptedDataEntries["gameRecord"] = value; }

	/// <summary>
	/// Gets the decrypted game progress entry.
	/// </summary>
	public Entry DecryptedGameProgress { get => this.GetEntry("gameProgress"); set => this.DecryptedDataEntries["gameProgress"] = value; }

	/// <summary>
	/// Gets the decrypted game key entry.
	/// </summary>
	public Entry DecryptedGameKey { get => this.GetEntry("gameKey"); set => this.DecryptedDataEntries["gameKey"] = value; }

	/// <summary>
	/// Gets the decrypted game settings entry.
	/// </summary>
	public Entry DecryptedGameSettings { get => this.GetEntry("settings"); set => this.DecryptedDataEntries["settings"] = value; }

	/// <summary>
	/// Gets the decrypted user information entry.
	/// </summary>
	public Entry DecryptedGameUserInfo { get => this.GetEntry("user"); set => this.DecryptedDataEntries["user"] = value; }

	/// <inheritdoc />
	public DateTime CreationTimeUtc => this.OriginalCloudObject.CreatedAt;
	/// <inheritdoc />
	public DateTime ModificationTimeUtc => this.OriginalCloudObject.ModifiedAt.Time;

	/// <summary>
	/// Initializes a new instance of the <see cref="SaveContext"/> class. Recommend to use
	/// static factory methods like <see cref="FromZipAsync(byte[], SaveInfo, CipherFunction, CancellationToken)"/> to 
	/// construct the object instead of calling this constructor directly.
	/// </summary>
	/// <param name="decryptedEntries">The decrypted entries.</param>
	/// <param name="originalData">The original save info object.</param>
	public SaveContext(Dictionary<string, Entry> decryptedEntries, SaveInfo originalData)
	{
		this.DecryptedDataEntries = decryptedEntries;
		this.OriginalCloudObject = originalData;
		this.RawSummary = Convert.FromBase64String(originalData.Summary);
	}
	/// <summary>
	/// Creates a new instance of the <see cref="SaveContext"/> class by reading and decrypting the provided zip data. 
	/// </summary>
	/// <param name="rawZip">Zip buffer containing encrypted entries.</param>
	/// <param name="originalData">The original save info object.</param>
	/// <param name="decryptor">A function to decrypt the raw data entries.</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>A task that represents the asynchronous operation. The task result contains the created <see cref="SaveContext"/> instance.</returns>
	public static async Task<SaveContext> FromZipAsync(byte[] rawZip, SaveInfo originalData, CipherFunction decryptor, CancellationToken ct = default) =>
		await FromZipAsync(new MemoryStream(rawZip), originalData, decryptor, ct);
	/// <summary>
	/// Creates a new instance of the <see cref="SaveContext"/> class by reading and decrypting the provided zip data. 
	/// </summary>
	/// <param name="rawZip">Zip stream containing encrypted entries.</param>
	/// <param name="originalData">The original save info object.</param>
	/// <param name="decryptor">A function to decrypt the raw data entries.</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>A task that represents the asynchronous operation. The task result contains the created <see cref="SaveContext"/> instance.</returns>
	public static async Task<SaveContext> FromZipAsync(Stream rawZip, SaveInfo originalData, CipherFunction decryptor, CancellationToken ct = default)
	{
		Dictionary<string, Entry> decryptedEntries = [];

		using ZipArchive archive = new(rawZip, ZipArchiveMode.Read, leaveOpen: true);
		foreach (ZipArchiveEntry item in archive.Entries)
		{
			using Stream stream = item.Open();
			byte[] decompressed = new byte[item.Length];
			await stream.ReadExactlyAsync(decompressed, ct);
			decryptedEntries.Add(item.Name, new(decompressed[0], await decryptor.Invoke(decompressed[1..], ct)));
		}

		return new(decryptedEntries, originalData);
	}
	/// <summary>
	/// Encrypt and saves the decrypted data entries to the provided zip archive. 
	/// The entries will be encrypted using the provided encryptor function before being written to the archive.
	/// </summary>
	/// <param name="archive">The zip archive to save the encrypted entries to.</param>
	/// <param name="encryptor">A function to encrypt the data entries.</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	public async Task SaveToZipAsync(ZipArchive archive, CipherFunction encryptor, CancellationToken ct = default)
	{
		foreach (KeyValuePair<string, Entry> item in this.DecryptedDataEntries)
		{
			ZipArchiveEntry entry = archive.CreateEntry(item.Key);
			using Stream stream = entry.Open();
			byte[] encryptedData = await encryptor.Invoke(item.Value.Data, ct);
			stream.WriteByte(item.Value.ObjectVersion);
			await stream.WriteAsync(encryptedData, ct);
		}
	}
	/// <summary>
	/// Encrypt and saves the decrypted data entries to the provided zip archive. 
	/// The entries will be encrypted using the provided encryptor function before being written to the archive.
	/// </summary>
	/// <param name="zipStream">The stream to save the encrypted entries to. This method will leave it open.</param>
	/// <param name="encryptor">A function to encrypt the data entries.</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>A task that represents the asynchronous operation.</returns>
	public async Task SaveToStreamAsync(Stream zipStream, CipherFunction encryptor, CancellationToken ct = default)
	{
		using ZipArchive archive = new(zipStream, ZipArchiveMode.Create, leaveOpen: true);
		await this.SaveToZipAsync(archive, encryptor, ct);
	}

	#region Read operations
	/// <inheritdoc />
	public Summary ReadSummary()
		=> Deserialize<Summary>(this.RawSummary, 0);
	/// <inheritdoc />
	public GameRecord ReadGameRecord()
		=> Deserialize<GameRecord>(this.DecryptedGameRecord);
	/// <inheritdoc />
	public GameSettings ReadGameSettings()
		=> Deserialize<GameSettings>(this.DecryptedGameSettings);
	/// <inheritdoc />
	public GameProgress ReadGameProgress()
		=> Deserialize<GameProgress>(this.DecryptedGameProgress);
	/// <inheritdoc />
	public GameKey ReadGameKey()
		=> Deserialize<GameKey>(this.DecryptedGameKey);
	/// <inheritdoc />
	public GameUserInfo ReadGameUserInfo()
		=> Deserialize<GameUserInfo>(this.DecryptedGameUserInfo);
	#endregion

	#region Save operations
	/// <inheritdoc />
	/// <remarks>
	/// This updates <see cref="RawSummary"/> only. <see cref="SaveInfo.Summary"/> of <see cref="OriginalCloudObject"/>
	/// is left as it was.
	/// </remarks>
	public void SaveSummary(Summary summary)
		=> this.RawSummary = Serialize(summary).Data;
	/// <inheritdoc />
	public void SaveGameRecord(GameRecord record)
		=> this.DecryptedGameRecord = Serialize(record);
	/// <inheritdoc />
	public void SaveGameSettings(GameSettings settings)
		=> this.DecryptedGameSettings = Serialize(settings);
	/// <inheritdoc />
	public void SaveGameProgress(GameProgress progress)
		=> this.DecryptedGameProgress = Serialize(progress);
	/// <inheritdoc />
	public void SaveGameKey(GameKey key)
		=> this.DecryptedGameKey = Serialize(key);
	/// <inheritdoc />
	public void SaveGameUserInfo(GameUserInfo userInfo)
		=> this.DecryptedGameUserInfo = Serialize(userInfo);
	#endregion

	#region Helpers
	private Entry GetEntry(string name)
		=> this.DecryptedDataEntries.TryGetValue(name, out Entry entry)
			? entry
			: throw new KeyNotFoundException($"The save has no '{name}' entry.");

	private static T Deserialize<T>(Entry entry) where T : IPhigrosCustomSerialization<T>
		=> Deserialize<T>(entry.Data, entry.ObjectVersion);
	private static T Deserialize<T>(byte[] data, byte objectVersion) where T : IPhigrosCustomSerialization<T>
	{
		using BinaryReader reader = BinaryReader.FromArray(data, out _);
		return T.FromReader(reader, objectVersion);
	}

	private static Entry Serialize<T>(T value) where T : IPhigrosCustomSerialization<T>
	{
		using MemoryStream stream = new();

		byte version;
		using (BinaryWriter writer = new(stream))
		{
			value.Serialize(writer, out version);
		}
		return new(version, stream.ToArray());
	}
	#endregion
}
