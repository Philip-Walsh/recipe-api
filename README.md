# recipe-api

A small recipes REST API in ASP.NET Core 8, used as a reference for a complete
delivery path: source, container image, Helm chart and Harness CI/CD, all in
one repository.

## Stack

- .NET 8, ASP.NET Core Web API, Entity Framework Core (in-memory provider, seeded)
- Swagger UI in Development
- Docker multi-stage build (`mcr.microsoft.com/dotnet/sdk:8.0` to `aspnet:8.0`)
- Helm chart in `charts/recipe-api`
- Harness pipelines in `.harness/`

## Run locally

```bash
dotnet run
# Swagger: http://localhost:5122/swagger
```

With Docker:

```bash
docker build -t recipe-api .
docker run --rm -p 8080:8080 recipe-api
curl http://localhost:8080/v1/recipes
```

## API

| Method | Path | Notes |
| --- | --- | --- |
| GET | `/v1/recipes` | Optional filters: `ingredient`, `category`, `cuisine` |
| GET | `/v1/recipes/random` | One random recipe |
| GET | `/v1/recipes/{id}` | Recipe by id |
| POST | `/v1/recipes` | Create; id generated when omitted |
| PATCH | `/v1/recipes/{id}` | Partial update of scalar fields |
| DELETE | `/v1/recipes/{id}` | Delete |
| GET | `/healthz` | Liveness and readiness probe target |

Example requests are in `RecipeApi.http`.

## Deploy with Helm

```bash
helm install recipe-api charts/recipe-api \
  --set image.repository=philipwalsh/recipe-api \
  --set image.tag=<commit-sha>
```

Key values: `image.repository`, `image.tag`, `image.containerPort` (8080),
`service.port` (80), `ingress.enabled`, `resources`. Probes hit `/healthz`.

## CI/CD with Harness

The pipelines under `.harness/` are exported Harness definitions. Identifiers
(`projectIdentifier`, connector refs `pwgh1` and `dockerhub`, environment
`envtest`) must match the Harness project they are imported into.

| Pipeline | What it does |
| --- | --- |
| `fullcicd` / `build-image.yaml` | Builds the image from the repository and pushes `latest` and the commit SHA to Docker Hub. |
| `publishhelmchart` | Restore, format check, test and Release build; push image; package and push the Helm chart to an OCI registry; rolling deploy to the `envtest` Kubernetes environment with rollback on failure. |

The chart publish and deploy stages still reference the former
`recipe-api-helm` repository. After this consolidation they should clone this
repository and use `folderPath: charts/recipe-api`.

## Delivery path

```mermaid
flowchart LR
    A[Push to main] --> B[Harness CI: restore, format, test, build]
    B --> C[Build image and push to Docker Hub]
    C --> D[Package chart and push to OCI registry]
    D --> E[K8s rolling deploy to envtest]
    E -->|failure| F[Stage rollback]
```

## Repository layout

```text
Controllers/V1/   API controllers
Data/             EF Core DbContext and seed data
Models/           Entities
charts/recipe-api Helm chart
.harness/         Harness pipeline, environment and input-set YAML
Dockerfile        Multi-stage image build
```

## License

MIT. See [LICENSE](LICENSE).
