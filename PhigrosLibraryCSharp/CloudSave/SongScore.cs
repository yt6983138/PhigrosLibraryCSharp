namespace PhigrosLibraryCSharp.CloudSave;

/// <summary>
/// Score with version-independent properties (no chart constant, name, and RKS)
/// </summary>
public record class SongScore
{
	/// <summary>
	/// The default empty score. Note: this returns a new instance each time. Instances are immutable,
	/// use a <see langword="with"/> expression to create a modified copy.
	/// </summary>
	public static SongScore Default => new(0, 0, "", Difficulty.EZ, ScoreStatus.False);

	/// <summary>
	/// Scores, 0 ~ 1000000
	/// </summary>
	public int Score { get; init; }
	/// <summary>
	/// Accuracy, 0 ~ 100
	/// </summary>
	public float Accuracy { get; init; }
	/// <summary>
	/// ex. <c>Stasis.Maozon.0</c>
	/// </summary>
	public string Id { get; init; }
	/// <summary>
	/// ex. AT
	/// </summary>
	public Difficulty Difficulty { get; init; }
	/// <summary>
	/// The full combo flag stored in the save.
	/// </summary>
	public bool IsFc { get; init; }
	/// <summary>
	/// ex. ScoreStatus.A. Computed from <see cref="Score"/>, <see cref="Accuracy"/> and <see cref="IsFc"/>.
	/// </summary>
	public ScoreStatus Status => ScoreHelper.ParseStatus(this.Score, this.Accuracy, this.IsFc);

	/// <summary>
	/// Constructs with raw scores.
	/// </summary>
	/// <param name="score">Score</param>
	/// <param name="acc">Accuracy</param>
	/// <param name="id">Song id, ex. <c>Stasis.Maozon.0</c></param>
	/// <param name="difficulty">Difficulty id</param>
	/// <param name="status">Score status. It only decides <see cref="IsFc"/>: <see langword="true"/> for
	/// <see cref="ScoreStatus.Fc"/>, or for <see cref="ScoreStatus.Phi"/> with a score of 1000000 and an
	/// accuracy of 100 or more, otherwise <see langword="false"/>.</param>
	public SongScore(
		int score,
		float acc,
		string id,
		Difficulty difficulty,
		ScoreStatus status)
	{
		this.Score = score;
		this.Accuracy = acc;
		this.Id = id;
		this.IsFc = status == ScoreStatus.Fc
			|| (status == ScoreStatus.Phi && score == 1000000 && acc >= 100f);
		this.Difficulty = difficulty;
	}
	/// <summary>
	/// Constructs with raw scores.
	/// </summary>
	/// <param name="score">Score</param>
	/// <param name="acc">Accuracy</param>
	/// <param name="id">Song id, ex. <c>Stasis.Maozon.0</c></param>
	/// <param name="isFc">Has player full combo'ed this chart or not.</param>
	/// <param name="difficulty">Difficulty id</param>
	public SongScore(int score, float acc, string id, bool isFc, Difficulty difficulty)
	{
		this.Score = score;
		this.Accuracy = acc;
		this.Id = id;
		this.IsFc = isFc;
		this.Difficulty = difficulty;
	}
}