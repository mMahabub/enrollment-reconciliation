# 4. Use Aspire to run the system on my machine

## Problem
The finished system has many parts: an API, a worker, a web app, a
database, a queue, a cache and file storage. I need a simple way to
start them together while I develop, and to see what each one is doing.

## Options
1. Start each part by hand, in its own terminal.
2. Docker Compose.
3. Aspire, with an AppHost project that lists the parts in C#.

## Decision
Option 3. The AppHost starts everything with one command. For now it
starts only the API. Each new part is added when a slice needs it.

The AppHost is for development. It contains no business rules, and the
API does not depend on it.

## Why
- By hand, I have to remember the right order and settings every time.
  With seven parts that will go wrong.
- Docker Compose works, but my own .NET code would have to be built
  into containers, which makes changing and debugging it slower.
- Aspire runs my .NET code directly and can run things like PostgreSQL
  and RabbitMQ in containers next to it.
- It comes with a dashboard that shows what is running, whether it is
  healthy, and its logs.

## Cost
- One more tool to learn, and it changes quickly. Version 17 already
  adds .NET projects in a different way than older versions, so many
  examples online are out of date.
- It brings in many packages of its own. One of them (YamlDotNet) had a
  known vulnerability, so I set a fixed version by hand. That line has
  to be removed later.
- The shared logging and tracing project that Aspire suggests
  (ServiceDefaults) is left out until the worker exists. Until then the
  dashboard shows logs, but no traces or metrics from the API.
