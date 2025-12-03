#!/bin/sh
set -e

BOOTSTRAP="${KAFKA_BOOTSTRAP:-kafka-server:9092}"

echo "Waiting for Kafka at $BOOTSTRAP ..."

# retry loop
n=0
until kafka-broker-api-versions --bootstrap-server "$BOOTSTRAP" >/dev/null 2>&1; do
  n=$((n+1))
  echo "Attempt $n: Kafka not ready at $BOOTSTRAP. Sleeping 3s..."
  sleep 3
done

echo "Kafka is ready at $BOOTSTRAP — starting EventDispatcher"
exec "$@"
