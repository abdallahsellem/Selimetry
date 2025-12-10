# Build Stage
FROM golang:bullseye AS builder

WORKDIR /app

# Install librdkafka for confluent-kafka-go
RUN apt-get update && apt-get install -y \
    build-essential \
    librdkafka-dev \
    && rm -rf /var/lib/apt/lists/*

COPY go.mod go.sum ./
RUN go mod download

COPY . .

# Must enable CGO
ENV CGO_ENABLED=1
ENV GOOS=linux

RUN go build -o ingestor main.go


# --- Runtime Image ---
FROM debian:bullseye-slim

# install runtime library needed for librdkafka
RUN apt-get update && apt-get install -y \
    librdkafka1 \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=builder /app/ingestor .

EXPOSE 8081
CMD ["./ingestor"]
