using PhigrosLibraryCSharp.CloudSave;
using PhigrosLibraryCSharp.CloudSave.Login;

namespace PhigrosLibraryCSharp.Examples;

internal class Program
{
	private static async Task Main(string[] args)
	{
		Console.CancelKeyPress += (object? _, ConsoleCancelEventArgs _2) => Environment.Exit(0);

		int number;
		if (args.Length == 0)
		{
			Console.WriteLine(
				"""
				Which example you wish to run:
				1. Get token
				2. Show misc user info
				3. Show best 5 score
				""");
			number = int.Parse(Console.ReadLine()!.Trim());
		}
		else
		{
			number = int.Parse(args[0]);
		}

		switch (number)
		{
			case 1:
				await GetToken();
				break;
			case 2:
				await ShowMiscInfo();
				break;
			case 3:
				await ShowBest5();
				break;
			default:
				Console.WriteLine($"We don't have example {number}!");
				return;
		}
	}

	private static async Task GetToken()
	{
		// taptap part
		CompleteQRCodeData qrcode = await TapTapHelper.RequestLoginQRCodeAsync();
		Console.WriteLine($"Please login using url {qrcode.Url}");
		Console.WriteLine($"Expires in {qrcode.ExpiresInSeconds} seconds");

		TapTapTokenData? data;
		while (true)
		{
			data = await TapTapHelper.CheckQRCodeResultAsync(qrcode);
			if (data is not null) break;

			await Task.Delay(3000);
		}
		Console.WriteLine($"Your taptap token: {data.Data.Token}");

		TapTapProfileData profile = await TapTapHelper.GetProfileAsync(data.Data);
		// lc part
		string token = await LCHelper.LoginAndGetTokenAsync(new(profile.Data, data.Data));
		Console.WriteLine($"Your phigros token: {token}");
	}
	private static async Task ShowMiscInfo()
	{
		Console.WriteLine("What is your phigros token? (can be acquired from example 1)");
		Save save = new(Console.ReadLine()!.Trim());

		SaveContext ctx = await save.GetSaveContextAsync(0);

		Console.WriteLine("Progress:");
		Console.WriteLine(ctx.ReadGameProgress().ToJson());
		Console.WriteLine("Settings:");
		Console.WriteLine(ctx.ReadGameSettings().ToJson());
		Console.WriteLine("Game user info:");
		Console.WriteLine(ctx.ReadGameUserInfo().ToJson());
		Console.WriteLine("User info:");
		Console.WriteLine((await save.GetPlayerInfoAsync()).ToJson());
		Console.WriteLine("Game key:");
		Console.WriteLine(ctx.ReadGameKey().ToJson());
	}
	private static async Task ShowBest5()
	{
		Console.WriteLine("What is your phigros token? (can be acquired from example 1)");
		Save save = new(Console.ReadLine()!.Trim());
		Console.WriteLine("Where is difficulty.tsv?");
		string tsvPath = Console.ReadLine()!;

		// parse tsv
		Dictionary<ChartConstantKey, float> difficulties = [];
		foreach (string line in File.ReadAllLines(tsvPath))
		{
			string[] splitted = line.Split('\t', 2);
			if (splitted.Length < 2) continue;
			string id = splitted[0].Trim();
			if (id[^2..] != ".0")
				id += ".0"; // Phigros_Resource does not save suffix

			float[] diffs = splitted[1]
					.Replace("\n", "")
					.Split('\t')
					.Select(x => float.Parse(x.Trim()))
					.ToArray();

			int j = 0;
			foreach (float item in diffs)
			{
				difficulties.Add(new ChartConstantKey(id, (Difficulty)j), item);
				j++;
			}
		}

		// scores
		SaveContext ctx = await save.GetSaveContextAsync(0);
		Console.WriteLine("Your summary:");
		Console.WriteLine(ctx.ReadSummary().ToJson());
		Console.WriteLine("Your top 5 scores:");
		GameRecord records = ctx.ReadGameRecord();

		int i = 0;
		Console.WriteLine(records.GetSortedListForRks(difficulties, new Dictionary<string, string>()) // empty name map, since we are not showing names
			.OtherScores.Take(5).Select(x => $"{++i}:\n{x.Score}, RKS: {x.Rks}").Join("\n\n"));
	}
}
