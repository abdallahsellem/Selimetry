package kafka

import (
	"context"
	"log"
	"sync"
	"time"

	"github.com/segmentio/kafka-go"
	"github.com/segmentio/kafka-go/snappy"
)

var (
	Writer   *kafka.Writer
	LogQueue chan []byte
	wg       sync.WaitGroup
)

func InitKafkaProducer() {
	LogQueue = make(chan []byte, 500_0000) // buffer for bursts

	Writer = kafka.NewWriter(kafka.WriterConfig{
		Brokers:          []string{"localhost:19092"},
		Topic:            "logs-topic",
		Async:            true,
		CompressionCodec: snappy.NewCompressionCodec(),
		BatchSize:        50,
		BatchBytes:       1e5,
		BatchTimeout:     100 * time.Millisecond,
		RequiredAcks:     1,
		Balancer:         &kafka.LeastBytes{},
	})

	StartProducerWorker()
}

func StartProducerWorker() {
	wg.Add(1)
	go func() {
		defer wg.Done()

		buffer := make([]kafka.Message, 0, 50)
		ticker := time.NewTicker(100 * time.Millisecond)
		defer ticker.Stop()
		log.Println("Starting producer worker")
		flush := func() {
			if len(buffer) > 0 {
				if err := Writer.WriteMessages(context.Background(), buffer...); err != nil {
					log.Println("Kafka write error:", err)
				}
				buffer = buffer[:0]
			}
		}

		for {
			select {
			case msg, ok := <-LogQueue:
				if !ok {
					flush() // Flush remaining messages on close
					return
				}
				buffer = append(buffer, kafka.Message{Value: msg})
				if len(buffer) >= 50 {
					log.Println("Flushing buffer with", len(buffer), "messages")
					flush()
				}
			case <-ticker.C:
				flush()
			}
		}
	}()
}

func Close() {
	log.Println("Closing Kafka producer...")
	close(LogQueue)
	wg.Wait()
	if err := Writer.Close(); err != nil {
		log.Println("Error closing Kafka writer:", err)
	}
	log.Println("Kafka producer closed")
}
