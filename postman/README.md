# Postman

Import `DotnetMvcFirst API.postman_collection.json` into Postman.

The collection pre-request script creates `X-App-Key`, `X-Timestamp`, and `X-Signature` before each signed request. The secret stays in the collection variable `secret_key` and is not sent.

Requests:

- `Get products` should return `200` and only `name` and `price`.
- `Get products without signature` should return `401`.

The app must be running on `http://localhost:5132`.
