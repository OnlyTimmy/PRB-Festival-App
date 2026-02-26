# Festival Management – C# Console Application

Console-based festival management system developed in C# with a strong focus on object-oriented design, structured architecture, and clean separation of responsibilities.

## Overview

This project was developed as a base assignment and later extended with financial functionality and additional interfaces.
The emphasis was placed on maintainable code structure, entity management, and controlled data processing rather than only functional output.

## Architecture & Design

* Object-Oriented Design
* Entity abstraction using interfaces
* Dictionary-based entity registration for O(1) lookup
* Clear separation between:

  * Domain entities
  * Application logic
  * Scanning system
  * POS import logic
* Defensive programming principles

## Core Features (Base Version)

* Infrastructure management (Stage, Booth, Camping)
* Visitor registration
* Unique ID enforcement
* Dictionary-based entity lookup
* Entry/exit scanning system
* Structured console menu system

## Extended Features

* Financial abstraction via `IProfitable` and `IFinanceable`
* Profit and cost tracking logic
* Improved infrastructure handling
* Extended domain behavior

## Technical Stack

* C#
* .NET Console Application
* Dictionary collections
* Interface-based abstraction
* Transaction-style import validation

## Versioning Strategy

* `main` → Base implementation
* `uitbreiding` → Financial extension branch

This project demonstrates structured incremental development and disciplined Git branching strategy.

---

Author: Tim Harmsen
