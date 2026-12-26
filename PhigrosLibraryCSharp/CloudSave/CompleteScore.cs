namespace PhigrosLibraryCSharp.CloudSave;

/// <summary>
/// Key used to look up chart constant, which is used to calculate rks. Consists of song id and difficulty.
/// </summary>
/// <param name="SongId">The id of the song. (<i>Includes</i> <c>.0</c> or other numeric suffix)</param>
/// <param name="Difficulty">The difficulty of the song.</param>
public record struct ChartConstantKey(string SongId, Difficulty Difficulty);
/// <summary>
/// A complete score containing all the information needed to calculate RKS and display the score.
/// This was separated from <see cref="SongScore"/> to avoid having to store redundant information 
/// such as chart constant and song name.
/// The chart constant and song name are resolved once, at creation 
/// (usually by <see cref="GameRecord.GetCompleteScores"/>), so build new instances after a data update.
/// </summary>
/// <param name="Score">The core score information, which contains song id, difficulty, accuracy, status and other basic information.</param>
/// <param name="ChartConstant">The chart constant of the song, used to calculate the RKS.</param>
/// <param name="Name">The name of the song, or the song id if the name is unknown.</param>
public sealed record CompleteScore(SongScore Score, float ChartConstant, string Name) : IComparable<CompleteScore>
{
	/// <summary>
	/// The default instance of <see cref="CompleteScore"/>, with <see cref="SongScore.Default"/> as score,
	/// 0 as chart constant and <see cref="string.Empty"/> as name.
	/// 
	/// This is primarily used to pad the score list to a certain length, for example, when the player has less 
	/// than 3 <see cref="ScoreStatus.Phi"/> scores, we can fill the rest with default scores.
	/// </summary>
	public static CompleteScore Default => new(SongScore.Default, 0f, string.Empty);

	/// <summary>
	/// The rks given from the score.
	/// </summary>
	public double Rks =>
		this.Score.Accuracy < 70 ? 0 : Math.Pow((this.Score.Accuracy - 55) / 45, 2) * this.ChartConstant;

	/// <summary>
	/// Compares by <see cref="Rks"/> in descending order, so sorting puts the highest RKS first.
	/// </summary>
	/// <param name="other"><inheritdoc/></param>
	/// <returns><inheritdoc/></returns>
	public int CompareTo(CompleteScore? other)
	{
		if (other is null)
			return 1;

		return other.Rks.CompareTo(this.Rks);
	}
}
