# Rock Paper Scissors API

## Setup

I've used .NET 10

```bash
dotnet restore

dotnet build

dotnet run
```

## Routes

| Method | Route | Body |
|---|---|---|
| POST | /api/games | { name: string } |
| POST | /api/games/{id}/join | { name: string } |
| POST | /api/games/{id}/move | { name: string, move: string } |
| GET | /api/games/{id} |  |

## Using the API

Use the _example-requests.rest_ file to try it out (install VS Code extension [Rest Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client)).

Below is an example

```
# create new game
POST http://localhost:5129/api/games
Content-Type: application/json

{
    "name": "lisa"
}

###

# join an existing game
POST http://localhost:5129/api/games/<Generated gameId>/join
Content-Type: application/json

{
    "name": "matt"
}

###

# make first move
POST http://localhost:5129/api/games/<Generated gameId>/move
Content-Type: application/json

{
    "name": "lisa",
    "move": "paper"
}

###

# make second move
POST http://localhost:5129/api/games/<Generated gameId>/move
Content-Type: application/json

{
    "name": "matt",
    "move": "rock"
}

###

# get game details
GET http://localhost:5129/api/games/<Generated gameId>
Content-Type: application/json
```

When both players have moved the game completes and the response includes the winner and player moves. A tie is a accepted outcome, but without a winner set.

## Technical choices

**ASP.NET Core**

I chose C# with ASP.NET Core since it's the stack I have the most experience with out of the two options. The project uses the controller-based setup instead of Minimal APIs. Controllers felt more appropriate as it's the setup I have previous experience with.

**Storage** 

Games are stored in a `ConcurrentDictionary<string, Game>` in `GameService`. Each game has a unique `Guid` as its key, making lookups O(1) and allowing the collection to grow dynamically as games are added. I chose `ConcurrentDictionary` over a regular `Dictionary` because `GameService` is registered as a singleton, this means the same instance and dictionary is shared for all requests. Under simultaneous load (like both players making a request at the same time) a regular `Dictionary` could be corrupted. So `ConcurrentDictionary` is the safer option since it handles simultaneous access. 

**Project structure**

Models manages their own individual states. `GameService` manages all active games, decides on winners, handeles edge cases etc. Controllers deal with network related things, like parsing requests, calling the service, and returning the right status and data to the client.

**Singleton for GameService**

Since the state lives in memory inside `GameService`, it needs to be a singleton. Otherwise the state would reset on every new request.

**GameServiceResult**

Instead of throwing exceptions for expected failures like `GameNotFound` or `AlreadyMoved`, the methods in `GameService` returns a `GameServiceResult` instance, it contains an `Outcome` enum and optional game instance. The controller then decides on what to do depending on the outcome to send the correct response back.

**Data Transfer Objects**

Used to control what request and response objects should look like. For example `JoinGameRequest` only needs a name for the player since the id comes from the url.

Responses are transformed to display fields like `status` as strings. The player moves are not displayed until the game is completed.

## Potential improvements

**API versioning**: implementing support for versioning `/api/v1` would make future changes easier to manage without affecting existing users

**GetAllGames method**: a method to retrive all games could be a useful addition

**Game expiration**: games currently live in memory forever. A way to clean up completed games should be added

**Player ID**: currently the game identifies players by name, so two players with the same name in the same game could cause problems. An improvement would be to assign each player a unique `Guid` when creating and use that for checking instead of relying on the name. It would benefit methods like `JoinGame` or `MakeMove`.

**Design patterns**: a future improvement could be to check whether certain design patterns would be worth adding. The current implementation is kept simple given the project, but a larger one built on this would probably benefit from it.

## Use of AI

I used _Claude_ on the web as a learning tool throughout this project and occasionally _Copilot_ built in Visual Studio Code for troubleshooting. My last time with C# was in a course about eight months ago, and more recently i've only worked within the JavaScript ecosystem (Express, React etc) so I used it to revisit C# and .NET before starting. I went through concepts & syntax, some best practices, project setup & structure, .NET controllers, dependency injection etc.

**Toubleshooting**: help to troubleshoot bugs, mainly to talk through problems and find the cause

**PlayerMoveExtension**: the dictonary based win condition lookup was suggested by AI. I made sure to understand the logic and then implemented it.

**DTOs**: Used AI to learn about DTOs as I wasn't familiar with the concept.

**Cleanup**: AI helped me review error messages for clarity and flagged a few inconsistencies around `var` vs explicit types. It also found a couple of minor bugs that I wasn't aware of.
