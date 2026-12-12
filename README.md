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

Before submission, publish this folder as a public GitHub repository and replace
the placeholder in `repository-url.txt` with its final URL. Confirm that the
latest Actions run succeeds, then create the submission archive without `bin`
or `obj` folders.
