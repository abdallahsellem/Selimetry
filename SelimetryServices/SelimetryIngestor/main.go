package main

import (
	"Ingestor/dto"
	"Ingestor/kafka"
	"encoding/json"
	"log"
	"net/http"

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
	router.Run("localhost:8081")
}
