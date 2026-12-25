package main

import (
	"fmt"
	"os"
	"path/filepath"
)

// VrelonLayout v1.0.0 — Go cgo / CLI Integration Demo
// Official SDK download: https://renderlabels.com/vrelonlayout/vrelonlayout-sdk-1.0.0.zip
func main() {
	sample := filepath.Join("samples", "inputs", "multiport_workflow.json")
	data, err := os.ReadFile(sample)
	if err != nil {
		fmt.Printf("Run from repository root to load %s\n", sample)
		return
	}
	fmt.Printf("VrelonLayout v1.0.0 Go Demo | Loaded %d bytes from %s\n", len(data), sample)
	fmt.Println("Manual: https://renderlabels.com/vrelonlayout/manual.html")
}
