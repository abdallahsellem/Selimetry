package kafka

import (
	"context"
	"log"
	"time"

	"github.com/segmentio/kafka-go"
	"github.com/segmentio/kafka-go/snappy"
)

var (
	Writer   *kafka.Writer
	LogQueue chan []byte
)

func InitKafkaProducer() {
	LogQueue = make(chan []byte, 500_000) // buffer for bursts

	Writer = kafka.NewWriter(kafka.WriterConfig{
		Brokers:          []string{"localhost:29092"},
		Topic:            "logs-topic",
		Async:            true,
		CompressionCodec: snappy.NewCompressionCodec(),
		BatchSize:        50,
		BatchBytes:       1e3,
		BatchTimeout:     5 * time.Millisecond,
		RequiredAcks:     1,
		Balancer:         &kafka.LeastBytes{},
	})

	StartProducerWorker()
}

func StartProducerWorker() {
	go func() {
		buffer := make([]kafka.Message, 0, 50)
		for msg := range LogQueue {
			buffer = append(buffer, kafka.Message{Value: msg})
			if len(buffer) >= 50 {
				err := Writer.WriteMessages(context.Background(), buffer...)
				if err != nil {
					log.Println("Kafka write error:", err)
				}
				buffer = buffer[:0]
			}
		}
	}()
}
