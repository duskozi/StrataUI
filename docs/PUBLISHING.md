# Publishing

## One-time setup

1. Create a nuget.org account and an API key (scope: Push new packages and versions, glob `StrataUI.Themes*`).
2. Uncomment `PackageProjectUrl`, `RepositoryUrl` and `RepositoryType` in `Directory.Build.props` and set the GitHub URL.
3. In the GitHub repository, add the key as the Actions secret `NUGET_API_KEY`.

## Release

1. Set `VersionPrefix` in `Directory.Build.props` and each `src/*/*.csproj`.
2. `git tag v0.1.0 && git push origin v0.1.0`
3. The `release` workflow builds, tests, packs and pushes all packages. nuget.org lists them after validation (5-15 minutes).

A published version can't be replaced, only unlisted; fixes need a new version.

## Manual alternative

```sh
dotnet test
dotnet pack -c Release
dotnet nuget push "artifacts/package/release/*.nupkg" --api-key <key> --source https://api.nuget.org/v3/index.json --skip-duplicate
```
