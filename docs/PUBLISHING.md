# Publishing

## One-time setup

Releases use nuget.org trusted publishing, so no API key is stored anywhere.

1. On nuget.org, open your username menu > Trusted Publishing and add a policy: owner `duskozi`, repository `StrataUI`, workflow file `release.yml`.
2. In the GitHub repository, add the Actions secret `NUGET_USER` with your nuget.org username (profile name, not email).

## Release

1. Set `VersionPrefix` in `Directory.Build.props` and each `src/*/*.csproj`.
2. `git tag v0.1.1 && git push origin v0.1.1`
3. The `release` workflow builds, tests, packs and pushes all packages. nuget.org lists them after validation (5-15 minutes).

A published version can't be replaced, only unlisted; fixes need a new version.

## Manual alternative

```sh
dotnet test
dotnet pack -c Release
dotnet nuget push "artifacts/package/release/*.nupkg" --api-key <key from nuget.org > API Keys> --source https://api.nuget.org/v3/index.json --skip-duplicate
```
