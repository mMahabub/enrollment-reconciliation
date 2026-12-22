# 1. One application with clear modules, not microservices

## Problem
I have to decide how to split the system before writing code.

## Options
1. Microservices: files, comparisons and mismatches as separate services.
2. One application with separate modules inside it.

## Decision
One application, with modules for Files, Comparisons and Mismatches.
The API and the Worker are two programs, but they share the same code.

## Why
- I am one developer. Several services means several pipelines,
  deployments and things to monitor, for no benefit yet.
- The modules talk to each other often. Between services, each of those
  calls becomes a network call that can fail.
- If the module boundaries are clean, splitting one out later is
  possible. Going the other way is much harder.

## Cost
- Everything is deployed together. A bug in one module can take down
  the others.
- I have to keep the boundaries clean myself. Nothing stops one module
  reaching into another's tables except discipline and a test.