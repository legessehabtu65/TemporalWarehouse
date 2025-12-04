# Temporal Warehouse Frontend

React TypeScript frontend for the Temporal Warehouse application.

## Setup

1. Install dependencies:
```bash
npm install
```

2. Start the development server:
```bash
npm run dev
```

The frontend will run on `http://localhost:3000` and proxy API requests to `http://localhost:5183`.

## Features

- User authentication (Login/Register)
- Product listing with pagination
- Product detail view
- Stock adjustments (Add/Remove)
- Protected routes
- Responsive design

## Project Structure

```
src/
  components/     # Reusable components
  contexts/       # React contexts (Auth)
  pages/          # Page components
  services/       # API service layer
  types/          # TypeScript type definitions
  utils/          # Utility functions
```

## Environment

The frontend is configured to proxy API requests to the backend running on port 5183. Make sure the backend is running before starting the frontend.

