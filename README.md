# CICD_Test

Small WPF (.NET 8) calculator app used to try out CI/CD with GitHub Actions.

- `src/CICD_Test.App` – WPF app (`Calculator` logic + `MainWindow`)
- `tests/CICD_Test.Tests` – xUnit tests
- `.github/workflows/ci.yml` – restore, build and test on `windows-latest`

```
dotnet build
dotnet test
dotnet run --project src/CICD_Test.App
```
