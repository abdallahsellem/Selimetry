package dto

import "time"

type LogsDTO struct {
	ServiceName string            `json:"serviceName" validate:"required"`
	Level       string            `json:"level"`
	Message     string            `json:"message" validate:"required"`
	Timestamp   time.Time         `json:"timestamp" validate:"required"`
	Environment string            `json:"environment" validate:"required"`
	Exception   *string           `json:"exception,omitempty"`
	Metadata    map[string]string `json:"metadata,omitempty"`
}
