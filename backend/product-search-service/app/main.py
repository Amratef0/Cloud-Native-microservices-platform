import time
from contextlib import asynccontextmanager
from fastapi import FastAPI, Request, Response
from fastapi.middleware.cors import CORSMiddleware
from prometheus_client import Counter, Histogram, generate_latest, CONTENT_TYPE_LATEST
from app.config import settings
from app.database import connect_to_mongo, close_mongo_connection
from app.routes import product, category

REQUESTS = Counter("http_requests_total", "Total HTTP requests", ["method", "route", "status_code"])
DURATION = Histogram("http_request_duration_seconds", "HTTP request duration in seconds",
                     ["method", "route", "status_code"],
                     buckets=[0.05, 0.1, 0.3, 0.5, 1, 2, 5])

@asynccontextmanager
async def lifespan(app: FastAPI):
    await connect_to_mongo()
    yield
    await close_mongo_connection()

app = FastAPI(
    title="Product & Search Microservice",
    description="Catalog management, dynamic search filters, and category services",
    version="1.0.0",
    lifespan=lifespan
)

@app.middleware("http")
async def metrics_middleware(request: Request, call_next):
    start = time.perf_counter()
    response = await call_next(request)
    route = request.scope.get("route")
    path = route.path if route else request.url.path
    labels = (request.method, path, str(response.status_code))
    REQUESTS.labels(*labels).inc()
    DURATION.labels(*labels).observe(time.perf_counter() - start)
    return response

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

app.include_router(product.router)
app.include_router(category.router)

@app.get("/health")
async def health_check():
    return {
        "status": "healthy",
        "service": "product-search-service",
        "port": settings.PORT
    }

@app.get("/metrics")
async def metrics():
    return Response(generate_latest(), media_type=CONTENT_TYPE_LATEST)

if __name__ == "__main__":
    import uvicorn
    uvicorn.run("app.main:app", host=settings.HOST, port=settings.PORT, reload=settings.DEBUG)
