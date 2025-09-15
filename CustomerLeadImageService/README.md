CustomerLeadImageService
Purpose

This project is a simple .NET 8 Web API that allows uploading, listing, and deleting images for Customer and PotentialCustomer profiles.
Each profile can have a maximum of 10 images. Images are stored as Base64 strings in an EF Core InMemory database, which makes the solution easy to run and test without additional setup.

Setup & Run

Clone the repository:
git clone <your-repo-url>
cd CustomerLeadImageService

Install dependencies (NuGet packages are restored automatically by Visual Studio or dotnet restore).

Run the application:
dotnet run

Open Swagger UI in the browser:
http://localhost:5000/swagger

(Port may vary depending on your environment.)

API Endpoints
Customer Endpoints

Upload (POST)
POST /api/customers/{customerId}/images

Sample request:
{
"images": [
{
"fileName": "tiny.png",
"contentType": "image/png",
"base64Data": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottwAAAABJRU5ErkJggg=="
}
]
}

List (GET)
GET /api/customers/{customerId}/images

Sample response:
[
{
"id": 1,
"fileName": "tiny.png",
"contentType": "image/png",
"base64Data": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottwAAAABJRU5ErkJggg==",
"createdAt": "2025-09-15T20:13:14Z"
}
]

Delete (DELETE)
DELETE /api/customers/{customerId}/images/{imageId}
Response: 204 No Content

PotentialCustomer Endpoints

Upload (POST)
POST /api/potential-customers/{pcId}/images

Sample request:
{
"images": [
{
"fileName": "tiny.png",
"contentType": "image/png",
"base64Data": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottwAAAABJRU5ErkJggg=="
}
]
}

List (GET)
GET /api/potential-customers/{pcId}/images

Sample response:
[
{
"id": 1,
"fileName": "tiny.png",
"contentType": "image/png",
"base64Data": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottwAAAABJRU5ErkJggg==",
"createdAt": "2025-09-15T20:13:14Z"
}
]

Delete (DELETE)
DELETE /api/potential-customers/{pcId}/images/{imageId}
Response: 204 No Content

Rules

A Customer or PotentialCustomer cannot have more than 10 images.

If you try to upload the 11th image, the API will return an error.

Deleted images free up slots (you can upload again until the limit is reached).

Technologies Used

.NET 9 Web API

Entity Framework Core (InMemory provider)

Swagger / Swashbuckle

C# 12

Notes

The solution uses InMemoryDatabase, so no SQL Server setup is required.

Swagger provides interactive testing for all endpoints.

In a real-world scenario, images should be stored in an external storage (e.g., Azure Blob, AWS S3) and only metadata in the database.