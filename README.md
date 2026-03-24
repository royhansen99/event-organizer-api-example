### event-organizer-api-example

Technology:  
- Framework: ASP.NET Core Web API  
- Language: C#  
- Database: sqlite  

This is an example API I created to demonstrate how I structure my backend code.  

It is not a feature-complete API and is not intended to be that either, it is an example to demonstrate ability and understanding.  

This repo consists of two projects:  
1. The API itself (EventOrganizerApi).    
2. A test suite (EventOrganizerApi.Tests).  

Instead of creating a Repository layer, as I've seen and done myself a lot, im treating Models/entities as the repository and avoiding a separate layer.

I have a service-layer, which im only using for larger pieces of logic. Currently I've only used the service-layer for the POST/submission endpoint, which has larger pieces of logic. For the smaller GET endpoints which are simply json-parsing entities from the database, I simply put that logic directly in controllers.

I've also got a Validators layer, in addition to Requests DTO's (data annotations).


# The domain/usecase 

The API was modelled to support a usecase of serving as a booking system for a hypothetical organization that organizes conferences, with optional workshops and food choices within the conference.

Workshops can have a limited number of slots or can be unlimited.  
In cases where slots is limited we must make 100% sure no customer is able to order past the limit.  
I achieved this by sending a single atomic sql-statement (with write-lock) to the database, essentially making the database do slots reservation by itself. 

Pricing is set on the conference/event itself, with optional workshops or food choices not having any impact on the price.

An illustration of the database structure:  
![illustration](illustration.png)


# Install/usage (API)

Make sure you are in the correct sub-directory when running these commands:  
./EventOrganizerApi

Install dotnet (MacOS):  
`> brew install --cask dotnet-sdk`

Install entity framework:  
`> dotnet tool install --global dotnet-ef`

Seed the database with an example event:  
`> dotnet ef database update`

Run the API service:  
`> dotnet run`

The API will listen on URL: `http://localhost:5090`  

API documentation and a testing client is available on this URL:  
`http://localhost:5090/scalar/`

`EventController` endpoints ("admin") require a header token, as you will see specified in the documentation. `SubmissionController` endpoint does not require a token since they are "public".

The token is set to: `very-secret!`


# Tests 

Make sure you are in the correct sub-directory when running these commands:  
./EventOrganizerApi.Tests

To run unit-tests:  
`dotnet test`


# TODO

I may or may not do these things.. 

Add refund logic to allow customers to cancel their submission and have a percentage of their submission fee refunded, depending on how much time is left until the event starts (100% >= 3 days, 50% >= 1 days, 0% < 1 days). 
