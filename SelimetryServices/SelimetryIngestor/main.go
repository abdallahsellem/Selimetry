package main

import (
	"Ingestor/dto"
	"Ingestor/kafka"
	"encoding/json"
	"log"
	"net/http"

	"os"
	"os/signal"
	"syscall"

	"github.com/gin-gonic/gin"
)

func addLogs(c *gin.Context) {
	var newLog dto.LogsDTO

	if err := c.BindJSON(&newLog); err != nil {
		return
	}
	msg, _ := json.Marshal(newLog)
	kafka.LogQueue <- msg
	c.IndentedJSON(http.StatusCreated, newLog)
}
func main() {
	// Initialize Kafka producer and worker
	kafka.InitKafkaProducer()
	log.Println("🚀 Kafka producer started")

	// Start HTTP server (this blocks)
	router := gin.Default()
	router.POST("/logs", addLogs)

	go func() {
		if err := router.Run("localhost:8081"); err != nil {
			log.Fatalf("Server failed: %v", err)
		}
	}()

	// Graceful shutdown
	quit := make(chan os.Signal, 1)
	signal.Notify(quit, syscall.SIGINT, syscall.SIGTERM)
	<-quit
	log.Println("Shutting down server...")

	kafka.Close()
}
