namespace PhigrosLibraryCSharp.CloudSave;

/// <summary>
/// Difficulty unlock flag, used to store the unlock state of each difficulty of a song. 
/// Each bit represents a difficulty, 0 = locked, 1 = unlocked.
/// </summary>
[Flags]
public enum DifficultyUnlockFlag : byte
{
	/// <summary>
	/// <see cref="Difficulty.EZ"/> difficulty.
	/// </summary>
	EZ = 1 << 0,
	/// <summary>
	/// <see cref="Difficulty.HD"/> difficulty.
	/// </summary>
	HD = 1 << 1,
	/// <summary>
	/// <see cref="Difficulty.IN"/> difficulty.
	/// </summary>
	IN = 1 << 2,
	/// <summary>
	/// <see cref="Difficulty.AT"/> difficulty.
	/// </summary>
	AT = 1 << 3,
}
/// <summary>
/// Song <c>Random</c> unlocked version flag. If a bit is set, the corresponding version of <c>Random</c> is unlocked.
/// </summary>
[Flags]
public enum RandomVersionFlag : byte
{
	/// <summary>
	/// The normal version, always unlocked.
	/// </summary>
	Normal = 0,
	/// <summary>
	/// The <c>R</c> version.
	/// </summary>
	R = 1 << 0,
	/// <summary>
	/// The <c>A</c> version.
	/// </summary>
	A = 1 << 1,
	/// <summary>
	/// The <c>N</c> version.
	/// </summary>
	N = 1 << 2,
	/// <summary>
	/// The <c>D</c> version.
	/// </summary>
	D = 1 << 3,
	/// <summary>
	/// The <c>O</c> version.
	/// </summary>
	O = 1 << 4,
	/// <summary>
	/// The <c>M</c> version.
	/// </summary>
	M = 1 << 5,
}
/// <summary>
/// The flag of various song record status, used in various places.
/// </summary>
[Flags]
public enum SongRecordFlag : byte
{
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>You are the Miserable</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>YouaretheMiserableINSGrade</c>
	/// </summary>
	YATMINSGrade = 1 << 0,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>Stasis</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>StasisINSGrade</c>
	/// </summary>
	StasisINSGrade = 1 << 1,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>Shadow</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>ShadowINSGrade</c>
	/// </summary>
	ShadowINSGrade = 1 << 2,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>心之所向</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>心之所向INSGrade</c>
	/// </summary>
	XinZhiSuoXiangINSGrade = 1 << 3,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>Inferior</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>inferiorINSGrade</c>
	/// </summary>
	InferiorINSGrade = 1 << 4,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>DESTRUCTION 3,2,1</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>DESTRUCTION321INSGrade</c>
	/// </summary>
	Destruction321INSGrade = 1 << 5,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>Distorted Fate</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>DistortedFateINSGrade</c>
	/// </summary>
	DistortedFateINSGrade = 1 << 6,
}
/// <summary>
/// Chapter 8 unlock flag, used to store the unlock state of chapter 8.
/// </summary>
[Flags]
public enum Chapter8UnlockFlag : byte
{
	/// <summary>
	/// Nothing unlocked.
	/// </summary>
	None = 0,
	/// <summary>
	/// The player has entered chapter 8.
	/// </summary>
	UnlockBegin = 1 << 0,
	/// <summary>
	/// The second phase has been unlocked. Set together with the unlock of the three songs that end the first phase.
	/// </summary>
	UnlockSecondPhase = 1 << 1,
	/// <summary>
	/// Chapter 8 has been passed.
	/// Local key: <c>chapter8Passed</c>
	/// </summary>
	Passed = 1 << 2,
}
/// <summary>
/// Chapter 8 songs unlock flag. Each bit is a song, not a difficulty.
/// </summary>
/// <remarks>
/// The bit order comes from community data only and has not been confirmed with a real save.
/// </remarks>
[Flags]
public enum Chapter8SongUnlockFlag : byte
{
	/// <summary>
	/// Nothing has been unlocked.
	/// </summary>
	None = 0,
	/// <summary>
	/// <c>Crave Wave</c> has been unlocked.
	/// Local key: <c>C8CraveWaveUnlocked</c>
	/// </summary>
	CraveWaveUnlocked = 1 << 0,
	/// <summary>
	/// <c>The Chariot ~REVIIVAL~</c> has been unlocked.
	/// Local key: <c>C8TheChariotREVIIVALUnlocked</c>
	/// </summary>
	TheChariotReviivalUnlocked = 1 << 1,
	/// <summary>
	/// <c>Retribution</c> has been unlocked.
	/// Local key: <c>C8RetributionUnlocked</c>
	/// </summary>
	RetributionUnlocked = 1 << 2,
	/// <summary>
	/// <c>Luminescence</c> has been unlocked.
	/// Local key: <c>C8LuminescenceUnlocked</c>
	/// </summary>
	LuminescenceUnlocked = 1 << 3,
	/// <summary>
	/// <c>Distorted Fate</c> has been unlocked.
	/// Local key: <c>C8DistortedFateUnlocked</c>
	/// </summary>
	DistortedFateUnlocked = 1 << 4,
	/// <summary>
	/// <c>DESTRUCTION 3,2,1</c> has been unlocked.
	/// Local key: <c>C8DESTRUCTION321Unlocked</c>
	/// </summary>
	Destruction321Unlocked = 1 << 5,
}
/// <summary>
/// The song unlock flag for Takumi, used to store the unlock state of Takumi's songs.
/// </summary>
[Flags]
public enum TakumiUnlockFlag : byte
{
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>Cuvism</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>CuvismINSGrade</c>
	/// </summary>
	CuvismINSGrade = 1 << 0,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>iL-Artifact</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>iLArtifactINSGrade</c>
	/// </summary>
	ILArtifactINSGrade = 1 << 1,
	/// <summary>
	/// Indicates player has got <see cref="ScoreStatus.S"/> on <c>a truth seeker -Communication with Utopia will be lost-</c> on <see cref="Difficulty.IN"/> or not.
	/// Local key: <c>atruthseekerCommunicationwithUtopiawillbelostINSGrade</c>
	/// </summary>
	ATruthSeekerINSGrade = 1 << 2,
}

/// <summary>
/// Chapter 9 progress flag.
/// </summary>
[Flags]
public enum Chapter9UnlockFlag : byte
{
	/// <summary>
	/// Nothing has been done.
	/// </summary>
	None = 0,
	/// <summary>
	/// Has begin chapter 9 unlock.
	/// </summary>
	UnlockBegin = 1 << 0,
	/// <summary>
	/// The notice about a new life tier has not been shown yet. The tier itself is already unlocked.
	/// Local key: <c>C9SecretChallengePendingLifeUnlock</c>
	/// </summary>
	SecretChallengePendingLifeUnlock = 1 << 1,
}
/// <summary>
/// Chapter 9 songs unlock flag.
/// </summary>
[Flags]
public enum Chapter9SongUnlockFlag : byte
{
	/// <summary>
	/// Nothing has been unlocked.
	/// </summary>
	None = 0,
	/// <summary>
	/// <c>Implexrough</c> has been unlocked.
	/// Local key: <c>C9ImplexroughUnlocked</c>
	/// </summary>
	ImplexroughUnlocked = 1 << 0,
	/// <summary>
	/// <c>About The Universe</c> has been unlocked.
	/// Local key: <c>C9AboutTheUniverseUnlocked</c>
	/// </summary>
	AboutTheUniverseUnlocked = 1 << 1,
	/// <summary>
	/// <c>Evanescent</c> has been unlocked.
	/// Local key: <c>C9EvanescentUnlocked</c>
	/// </summary>
	EvanescentUnlocked = 1 << 2,
	/// <summary>
	/// <c>Exoplanetary Mirage</c> has been unlocked.
	/// Local key: <c>C9ExoplanetaryMirageUnlocked</c>
	/// </summary>
	ExoplanetaryMirageUnlocked = 1 << 3,
	/// <summary>
	/// <c>Entrance to the Chaos</c> has been unlocked.
	/// Local key: <c>C9EntranceToTheChaosUnlocked</c>
	/// </summary>
	EntranceToTheChaosUnlocked = 1 << 4,
	/// <summary>
	/// The hidden section, <c>True Home, True World</c>, has been unlocked.
	/// The ending song is <see cref="Chapter9Phase2SongUnlockFlag.HappyEndingUnlocked"/> instead,
	/// and the Rework version of <c>True Home, True World</c> has no bit.
	/// Local key: <c>C9S6Unlocked</c>
	/// </summary>
	S6Unlocked = 1 << 5,
}
/// <summary>
/// Songs unlock flag for the second phase of chapter 9.
/// The last four songs unlock together at the ending.
/// </summary>
[Flags]
public enum Chapter9Phase2SongUnlockFlag : byte
{
	/// <summary>
	/// Nothing has been unlocked.
	/// </summary>
	None = 0,
	/// <summary>
	/// <c>Ametrine</c> has been unlocked.
	/// Local key: <c>C9AmetrineUnlocked</c>
	/// </summary>
	AmetrineUnlocked = 1 << 0,
	/// <summary>
	/// <c>Petrichor</c> has been unlocked.
	/// Local key: <c>C9PetrichorUnlocked</c>
	/// </summary>
	PetrichorUnlocked = 1 << 1,
	/// <summary>
	/// <c>ハテ</c> has been unlocked.
	/// Local key: <c>C9HateUnlocked</c>
	/// </summary>
	HateUnlocked = 1 << 2,
	/// <summary>
	/// <c>Desultory Signals</c> has been unlocked.
	/// Local key: <c>C9DesultorySignalsUnlocked</c>
	/// </summary>
	DesultorySignalsUnlocked = 1 << 3,
	/// <summary>
	/// <c>Message</c> has been unlocked.
	/// Local key: <c>C9MessageUnlocked</c>
	/// </summary>
	MessageUnlocked = 1 << 4,
	/// <summary>
	/// The ending song has been unlocked.
	/// Local key: <c>C9HappyEndingUnlocked</c>
	/// </summary>
	HappyEndingUnlocked = 1 << 5,
}
/// <summary>
/// Progress flag for the second phase of chapter 9.
/// </summary>
[Flags]
public enum Chapter9Phase2UnlockFlag : byte
{
	/// <summary>
	/// Nothing has been done.
	/// </summary>
	None = 0,
	/// <summary>
	/// The second phase has begun.
	/// Local key: <c>Chapter9UnlockSecondPhaseBegin</c>
	/// </summary>
	Begin = 1 << 0,
	/// <summary>
	/// The second phase has been passed.
	/// Local key: <c>Chapter9Phase2Passed</c>
	/// </summary>
	Passed = 1 << 1,
	/// <summary>
	/// The baseline challenge has been reached.
	/// Local key: <c>C9BaselineChallengeReached</c>
	/// </summary>
	BaselineChallengeReached = 1 << 2,
}
/// <summary>
/// The step in the second phase of chapter 9. This is not a set of flags.
/// </summary>
public enum Chapter9Phase2Step : byte
{
	/// <summary>
	/// Entry of the second phase.
	/// </summary>
	Phase2Entry = 0,
	/// <summary>
	/// Waiting for <c>True Home, True World</c>.
	/// </summary>
	AwaitTrueHomeTrueWorld = 1,
	/// <summary>
	/// Waiting for <c>Ametrine</c>.
	/// </summary>
	AwaitAmetrine = 2,
	/// <summary>
	/// Waiting for <c>Petrichor</c>.
	/// </summary>
	AwaitPetrichor = 3,
	/// <summary>
	/// The baseline challenge. The step stays here after the ending.
	/// </summary>
	BaselineChallenge = 4,
}
