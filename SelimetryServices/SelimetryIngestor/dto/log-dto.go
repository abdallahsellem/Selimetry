package dto

import "time"

type LogsDTO struct {
	ServiceName string            `json:"serviceName" binding:"required"`
	Level       string            `json:"level"`
	Message     string            `json:"message" binding:"required"`
	Timestamp   time.Time         `json:"timestamp" binding:"required"`
	Environment string            `json:"environment" binding:"required"`
	Exception   *string           `json:"exception,omitempty"`
	Metadata    map[string]string `json:"metadata,omitempty"`
}
