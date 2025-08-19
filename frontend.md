# Frontend Integration Guide

## Authentication
- Uses JWT bearer tokens (planned, placeholder).
- CORS policy defined in /Configuration/CorsConfig.cs.

## API Endpoints
- Prescriber Enrollment:
    POST /api/prescribers/enroll
    Request: JSON payload with NPI, name, address.
- Prescription Submission:
    POST /api/prescriptions
    Request: JSON payload with patient, drug, dosage.

## Error Handling
- All endpoints return standardized error payloads:
    {
      "message": "Validation failed",
      "errors": ["field1: error1", "field2: error2"]
    }

## Development Flow
- Get API base URL from backend team.
- Use Swagger UI or Postman collection provided by backend.
- For CORS, ensure frontend origin is added to Cors:AllowedOrigins in backend config.
