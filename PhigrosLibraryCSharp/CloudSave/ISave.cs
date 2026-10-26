using PhigrosLibraryCSharp.CloudSave.HttpModels;

namespace PhigrosLibraryCSharp.CloudSave;

/// <summary>
/// Defines methods for accessing and managing user save data.
/// </summary>
public interface ISave : IDisposable
{
	/// <summary>
	/// Get the <see cref="PlayerInfo"/> of the user.
	/// </summary>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns><see cref="PlayerInfo"/> of the user.</returns>
	Task<PlayerInfo> GetPlayerInfoAsync(CancellationToken ct = default);
	/// <summary>
	/// Retrieves the save for the specified index.
	/// </summary>
	/// <param name="index">The index of the save to retrieve.</param>
	/// <param name="ct">The cancellation token to cancel the operation.</param>
	/// <returns>A <see cref="SaveContext"/> object containing the save data.</returns>
	/// <exception cref="MaxValueArgumentOutOfRangeException">
	/// Thrown if the specified index is out of range.
	/// </exception>
	Task<ISaveContext> GetSaveContextAsync(int index, CancellationToken ct = default);
}
