namespace PhigrosLibraryCSharp.CloudSave;

/// <summary>
/// Defines methods for reading and saving player data such as summaries, records, settings, progress, keys, and user
/// information.
/// </summary>
public interface ISaveContext
{
	/// <summary>
	/// Modification of this save context in UTC time.
	/// </summary>
	/// <remarks>
	/// <see cref="SaveContext"/> takes this from <see cref="HttpModels.SaveInfo.ModifiedAt"/>.
	/// <see cref="HttpModels.SaveInfo.Simplify"/> uses <see cref="HttpModels.SaveInfo.UpdatedAt"/> for its
	/// modification time instead, so the two values can differ.
	/// </remarks>
	DateTime ModificationTimeUtc { get; }
	/// <summary>
	/// Creation of this save context in UTC time.
	/// </summary>
	DateTime CreationTimeUtc { get; }

	/// <summary>
	/// Reads the player's play summary.
	/// </summary>
	/// <returns>The player's summary.</returns>
	Summary ReadSummary();
	/// <summary>
	/// Read the player's game records.
	/// </summary>
	/// <returns>The player's game records.</returns>
	GameRecord ReadGameRecord();
	/// <summary>
	/// Reads the player's game settings.
	/// </summary>
	/// <returns>The player's game settings.</returns>
	GameSettings ReadGameSettings();
	/// <summary>
	/// Reads the player's game progress.
	/// </summary>
	/// <returns>The player's game progress.</returns>
	GameProgress ReadGameProgress();
	/// <summary>
	/// Reads the player's game key.
	/// </summary>
	/// <returns>The player's game key.</returns>
	GameKey ReadGameKey();
	/// <summary>
	/// Reads the player's game user info.
	/// </summary>
	/// <returns>Player's game user info.</returns>
	GameUserInfo ReadGameUserInfo();

	/// <summary>
	/// Saves the player's play summary to this context.
	/// </summary>
	/// <param name="summary">The player's play summary to save.</param>
	void SaveSummary(Summary summary);
	/// <summary>
	/// Saves the player's game record to this context.
	/// </summary>
	/// <param name="record">The player's game record to save.</param>
	void SaveGameRecord(GameRecord record);
	/// <summary>
	/// Saves the player's game settings to this context.
	/// </summary>
	/// <param name="settings">The player's game settings to save.</param>
	void SaveGameSettings(GameSettings settings);
	/// <summary>
	/// Saves the player's game progress to this context.
	/// </summary>
	/// <param name="progress">The player's game progress to save.</param>
	void SaveGameProgress(GameProgress progress);
	/// <summary>
	/// Saves the player's game key to this context.
	/// </summary>
	/// <param name="key">The player's game key to save.</param>
	void SaveGameKey(GameKey key);
	/// <summary>
	/// Saves the player's game user info to this context.
	/// </summary>
	/// <param name="userInfo">The player's game user info to save.</param>
	void SaveGameUserInfo(GameUserInfo userInfo);
}
