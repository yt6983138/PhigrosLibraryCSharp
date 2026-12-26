using PhigrosLibraryCSharp.CloudSave;

namespace PhigrosLibraryCSharp.Tests;

[TestClass]
public class GameRecordTest
{
	[TestMethod]
	public void TestGameRecordGetCompleteScores()
	{
		List<SongScore> scores =
		[
			new(800000, 97f, "SongA.0", false, Difficulty.IN), // low rks
			new(1000000, 100f, "SongA.0", true, Difficulty.IN), // high rks (phi)
			new(970000, 97f, "SongB.0", true, Difficulty.EZ), // super low rks
		];
		GameRecord record = new(scores, 1);

		List<CompleteScore> complete = record.GetCompleteScores(DataModelTest._testConstantMap, DataModelTest._testNameMap).ToList();
		(List<CompleteScore> phis, List<CompleteScore> sorted, double rks) = record.GetSortedListForRks(DataModelTest._testConstantMap, DataModelTest._testNameMap);
		(_, double rks2) = record.GetSortedListForRksMerged(DataModelTest._testConstantMap, DataModelTest._testNameMap);

		Assert.HasCount(3, complete);
		Assert.AreEqual("Alpha", complete[0].Name);
		Assert.AreEqual("Alpha", complete[1].Name);
		Assert.AreEqual("Beta", complete[2].Name);

		Assert.IsGreaterThanOrEqualTo(sorted[1].Rks, sorted[0].Rks);
		Assert.IsGreaterThanOrEqualTo(sorted[2].Rks, sorted[1].Rks);
		Assert.AreEqual(15.0, sorted[0].Rks, 0.0001); // the phi score
		Assert.HasCount(1, phis);
		Assert.AreEqual(ScoreStatus.Phi, phis[0].Score.Status);

		Assert.AreEqual(rks, rks2);
	}

	[TestMethod]
	public void TestGameRecordFromReaderSkipsTrailingBytes()
	{
		byte[] data = BuildRecords(
			("SongA.0", [13, 0b0001, 0b0001, .. BitConverter.GetBytes(1000000), .. BitConverter.GetBytes(100f), 1, 2, 3]),
			("SongB.0", [10, 0b0010, 0, .. BitConverter.GetBytes(970000), .. BitConverter.GetBytes(97f)]));

		using BinaryReader reader = BinaryReader.FromArray(data, out _);
		GameRecord record = GameRecord.FromReader(reader, 1);

		Assert.HasCount(2, record.Records);
		Assert.AreEqual(1000000, record.Records[0].Score);
		Assert.AreEqual("SongB.0", record.Records[1].Id);
		Assert.AreEqual(970000, record.Records[1].Score);
		Assert.AreEqual(Difficulty.HD, record.Records[1].Difficulty);
		Assert.IsFalse(reader.HasMore);
	}

	[TestMethod]
	public void TestGameRecordFromReaderTooManyFlagsThrows()
	{
		byte[] data = BuildRecords(("SongA.0", [10, 0b0011, 0, .. BitConverter.GetBytes(970000), .. BitConverter.GetBytes(97f)]));

		using BinaryReader reader = BinaryReader.FromArray(data, out _);
		Assert.Throws<InvalidDataException>(() => GameRecord.FromReader(reader, 1));
	}

	[TestMethod]
	public void TestGameRecordFromReaderTooShortForFlagsThrows()
	{
		byte[] data = BuildRecords(("SongA.0", [1, 0]));

		using BinaryReader reader = BinaryReader.FromArray(data, out _);
		Assert.Throws<InvalidDataException>(() => GameRecord.FromReader(reader, 1));
	}

	[TestMethod]
	public void TestGameRecordFromReaderTruncatedThrows()
	{
		byte[] data = BuildRecords(("SongA.0", [10, 0b0001, 0, 1, 2]));

		using BinaryReader reader = BinaryReader.FromArray(data, out _);
		Assert.Throws<EndOfStreamException>(() => GameRecord.FromReader(reader, 1));
	}

	private static byte[] BuildRecords(params (string Id, byte[] Record)[] entries)
	{
		using MemoryStream ms = new();
		using BinaryWriter writer = new(ms);

		writer.Write7BitEncodedInt(entries.Length);
		foreach ((string id, byte[] record) in entries)
		{
			writer.Write(id);
			writer.Write(record);
		}

		return ms.ToArray();
	}

	[TestMethod]
	[DataRow(95f)]
	[DataRow(50f)]
	public void TestGameRecordGetCompleteScoresUnknownChartThrows(float accuracy)
	{
		List<SongScore> scores =
		[
			new(950000, 95f, "SongA.0", false, Difficulty.IN),
			new(950000, accuracy, "SongA.0", false, Difficulty.AT), // known song, unknown chart
		];
		GameRecord record = new(scores, 1);

		KeyNotFoundException ex = Assert.Throws<KeyNotFoundException>(
			() => record.GetCompleteScores(DataModelTest._testConstantMap, DataModelTest._testNameMap).ToList());

		Assert.Contains("SongA.0", ex.Message);
		Assert.Contains("AT", ex.Message);
		Assert.Throws<KeyNotFoundException>(
			() => record.GetSortedListForRks(DataModelTest._testConstantMap, DataModelTest._testNameMap));
	}

	[TestMethod]
	public void TestGameRecordGetCompleteScoresEmpty()
	{
		GameRecord record = new([], 1);

		List<CompleteScore> complete = record.GetCompleteScores(DataModelTest._testConstantMap, DataModelTest._testNameMap).ToList();
		(List<CompleteScore> phis, List<CompleteScore> sorted, double rks) = record.GetSortedListForRks(DataModelTest._testConstantMap, DataModelTest._testNameMap);

		Assert.IsEmpty(complete);
		Assert.AreEqual(0.0, rks);
		Assert.IsEmpty(phis);
		Assert.IsEmpty(sorted);
	}

	[TestMethod]
	public void TestGameRecordGetSortedListForRksMoreThan3Phis()
	{
		List<SongScore> scores =
		[
			new(1000000, 100f, "SongA.0", true, Difficulty.IN),   // rks 15
			new(1000000, 100f, "SongB.0", true, Difficulty.EZ),     // rks 5
			new(1000000, 100f, "SongC.0", true, Difficulty.AT),    // rks 16.5
			new(1000000, 100f, "SongA.0", true, Difficulty.EZ),    // rks 10
		];
		GameRecord record = new(scores, 1);

		(List<CompleteScore> phis, List<CompleteScore> sorted, double rks) = record.GetSortedListForRks(DataModelTest._testConstantMap, DataModelTest._testNameMap);

		Assert.AreEqual(phis.Concat(sorted).Sum(x => x.Rks / 30f), rks, 0.0001);
		Assert.HasCount(3, phis);
	}

	[TestMethod]
	public void TestGameRecordGetSortedListForRksNoPhis()
	{
		List<SongScore> scores =
		[
			new(950000, 95f, "SongA.0", false, Difficulty.IN),  // rks = (40/45)^2 * 15 = 11.851...
		];
		GameRecord record = new(scores, 1);

		(List<CompleteScore> phis, List<CompleteScore> sorted, double rks) = record.GetSortedListForRks(DataModelTest._testConstantMap, DataModelTest._testNameMap);

		Assert.IsEmpty(phis);
		Assert.AreEqual(sorted[0].Rks / 30.0, rks, 0.0001);
	}

	[TestMethod]
	public void TestGameRecordGetSortedListForRksMergedPadsPhis()
	{
		List<SongScore> scores =
		[
			new(1000000, 100f, "SongA.0", true, Difficulty.IN),  // phi, rks 15
		];
		GameRecord record = new(scores, 1);

		(List<CompleteScore> merged, double rks) = record.GetSortedListForRksMerged(DataModelTest._testConstantMap, DataModelTest._testNameMap);

		Assert.IsGreaterThanOrEqualTo(4, merged.Count);
		Assert.AreEqual(15.0, merged[0].Rks, 0.0001);
		Assert.AreEqual(0.0, merged[1].Rks, 0.0001);
		Assert.AreEqual(0.0, merged[2].Rks, 0.0001);
		Assert.AreEqual(15.0, merged[3].Rks, 0.0001);
	}

	[TestMethod]
	public void TestGameRecordGetSortedListForRksMergedNoPhis()
	{
		List<SongScore> scores =
		[
			new(950000, 95f, "SongA.0", false, Difficulty.IN),
		];
		GameRecord record = new(scores, 1);

		(List<CompleteScore> merged, double rks) = record.GetSortedListForRksMerged(DataModelTest._testConstantMap, DataModelTest._testNameMap);

		Assert.HasCount(4, merged);
		Assert.AreEqual(0.0, merged[0].Rks, 0.0001);
		Assert.AreEqual(0.0, merged[1].Rks, 0.0001);
		Assert.AreEqual(0.0, merged[2].Rks, 0.0001);
	}
}
