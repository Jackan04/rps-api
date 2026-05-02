# Rock Paper Scissors API

REST API built with ASP.NET Core for a two-player Rock Paper Scissors game with in-memory state management and structured error handling

## Setup

```bash
dotnet restore

dotnet build

dotnet run
```

## Routes

| Method | Route                | Body                           |
| ------ | -------------------- | ------------------------------ |
| POST   | /api/games           | { name: string }               |
| POST   | /api/games/{id}/join | { name: string }               |
| POST   | /api/games/{id}/move | { name: string, move: string } |
| GET    | /api/games/{id}      |                                |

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
