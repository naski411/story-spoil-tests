# Story Spoil API Tests

This solution contains ordered NUnit and RestSharp tests for the Story Spoil API.
The suite creates a unique test account during setup, authenticates it, and uses
the returned JWT for every story request. The final ordered test deletes the story
created by the suite.

## Run locally

```bash
dotnet restore StorySpoilTests.sln
dotnet test StorySpoilTests.sln
```

The API must be reachable at `http://144.91.123.158:100/api`.

## Continuous integration

The workflow in `.github/workflows/ci.yml` restores dependencies, builds the
solution, and runs all tests after every push to `main`.

## Submission

The public repository is available at
`https://github.com/naski411/story-spoil-tests`. The archive includes the same
URL in `repository-url.txt` and excludes the `bin` and `obj` folders.
