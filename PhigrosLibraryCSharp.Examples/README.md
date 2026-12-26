# Examples
A small console program showing how to use PhigrosLibraryCSharp. It contacts the live TapTap and Phigros servers (China only).

Run it and type the example number, or pass the number as an argument:
```
dotnet run --project PhigrosLibraryCSharp.Examples -- 1
```

| Number | What it does | Input |
| --- | --- | --- |
| 1 | QR code login, prints your TapTap token and Phigros session token | None, open the printed URL and log in |
| 2 | Prints game progress, settings, user info, player info and game key of the latest save | Phigros session token |
| 3 | Prints the save summary and the top 5 scores by RKS | Phigros session token and the path to `difficulty.tsv` |

`difficulty.tsv` is a tab-separated file with one song per line: the song id, then the chart constants in 
difficulty order (EZ, HD, IN and optionally AT). The `.0` suffix of the song id is added if missing.
It needs a chart constant for every chart in your save.

Your session token gives access to your account, do not share it.
