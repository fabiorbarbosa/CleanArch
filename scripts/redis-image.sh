#!/usr/bin/env bash
set -euo pipefail

image="cleanarch-redis"
tag="latest"
container="cleanarch-redis"
port="6379:6379"
volume="cleanarch-redis-data:/data"
dockerfile="docker/redis/Dockerfile"
context="docker/redis"
do_build="false"

while [[ $# -gt 0 ]]; do
  case "$1" in
    --build) do_build="true"; shift ;;
    --help)
      echo "Usage: scripts/redis-image.sh [--build]"
      exit 0
      ;;
    *) echo "Unknown option: $1"; exit 1 ;;
  esac
done

if [[ "$do_build" == "true" ]]; then
  docker build -t "${image}:${tag}" -f "$dockerfile" "$context"
fi

if docker ps -a --format '{{.Names}}' | grep -qx "$container"; then
  docker rm -f "$container" >/dev/null
fi
docker run -d \
  --name "$container" \
  -p "$port" \
  -v "$volume" \
  "${image}:${tag}"
