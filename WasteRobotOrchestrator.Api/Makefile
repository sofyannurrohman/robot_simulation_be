# ASP.NET Project Makefile
PORT := 5031
ENV := Development

run:
	dotnet run --urls=http://localhost:$(PORT) --environment=$(ENV)

run-dev:
	ASPNETCORE_ENVIRONMENT=Development dotnet run --urls=http://localhost:$(PORT)

run-prod:
	ASPNETCORE_ENVIRONMENT=Production dotnet run --urls=http://localhost:$(PORT)

stop:
	pkill -f "dotnet run" || true

test:
	curl http://localhost:$(PORT)/health

test-db:
	curl http://localhost:$(PORT)/health | grep -i database

build:
	dotnet build

clean:
	dotnet clean

db-connect:
	psql "host=localhost port=5432 dbname=waste_db user=postgres password=postgres" -c "SELECT version();"

.PHONY: run run-dev run-prod stop test test-db build clean db-connect