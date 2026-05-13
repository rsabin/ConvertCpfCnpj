# ConvertCpfCnpj

Windows Forms app to convert lines in a text file into CPF (11 chars) or CNPJ (14 chars) padded with leading zeros.

Build & run:

```powershell
dotnet build
dotnet run --project ConvertCpfCnpj.csproj
```

Usage:
- Select Original File (must exist). Allowed selection filter: `.txt` or `*`.
- Destination is suggested as `OriginalFileName.dest` but you can change it.
- Choose `CPF` or `CNPJ` and the line break behavior (`LF`, `CRLF`, `Keep Original`).
- Click `Convert`.
