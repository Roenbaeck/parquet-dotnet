# parquet-dotnet: a source fork kept for parqueter

This repository is a **source fork of [Parquet.Net](https://www.nuget.org/packages/Parquet.Net)** (Apache Parquet for .NET). It
exists so that the exact source of the library used by [parqueter](https://github.com/Roenbaeck/parqueter) can always be found,
verified, built and, if a real bug turns up, fixed.

## Why this fork exists

Parquet.Net was written and maintained by Ivan Gavryliuk ([@aloneguid](https://github.com/aloneguid)). He retired it on
2026-11-10, made its GitHub repository private and took the source download offline. The NuGet packages remain available.

parqueter writes every Parquet file through Parquet.Net 6.1.0. As long as the library works there is nothing to do. If a real bug
is found, or a future .NET version breaks the library, a fix can be made and built from this fork instead of waiting for an upstream
that no longer exists. See "Dependencies" in the [parqueter README](https://github.com/Roenbaeck/parqueter#dependencies).

**This is not a continuation of Parquet.Net.** No packages are published from here and the fork is not supported for general use.
For anything else, use the original package from nuget.org.

## What is in this repository

| Ref | What it is |
|---|---|
| tag `6.1.0` | commit `c179d97bd2549b5f44a9241e729f869d4947ee59`, the commit the 6.1.0 package on nuget.org was built from (it is recorded in the package metadata) |
| branch `upstream-final` | commit `6cdd7de0ff93d1af6819b16d7a7f3c61063df28e`, the original author's last code commit (2026-08-25), nine commits after 6.1.0, unchanged. The same hash is found in independent public forks |
| branch `parqueter-fork` (the default) | `upstream-final` plus this README, nothing else |
| branch `main` | what was found in an earlier public fork (mukunku/parquet-dotnet), kept as it was found. Not verified by us |

## Verifying the source

The tag points at the commit that the nuget.org package says it was built from:

```
git rev-parse "6.1.0^{commit}"        # c179d97bd2549b5f44a9241e729f869d4947ee59
```

The package metadata (the `repository` element, `commit` attribute) is at
`https://api.nuget.org/v3-flatcontainer/parquet.net/6.1.0/parquet.net.nuspec`. A git commit hash covers the whole tree and its
history, so any copy of this commit is the same source.

## If a fix is needed

Branch from `parqueter-fork`, keep each fix small and in its own commit, and use the result in parqueter through a project reference.
Do not publish a package under the name Parquet.Net.

## License and credit

MIT, copyright Ivan Gavryliuk and contributors, see [LICENSE](LICENSE). The original documentation is in [docs/README.md](docs/README.md).