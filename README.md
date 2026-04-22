# 🛡️ SentinelKit

> **AI-powered Mini Cybersecurity Toolkit for Developers & Students**

SentinelKit is a lightweight yet powerful cybersecurity assistant that not only scans systems but also **analyzes security risks and provides intelligent recommendations using AI**.

---

## 🚀 Features

### 🌐 Smart Port Scanner

* Fast multi-threaded port scanning
* Detects common services (HTTP, SSH, MySQL, etc.)
* Supports flexible scan modes:
  * `--quick`
  * `--full`
  * `--ports`

---

### 🔐 Password Analyzer

* Evaluates password strength
* Detects weak/common patterns
* Provides estimated security level

---

### 🔑 Hashing Tool

* Supports:
  * MD5
  * SHA256
  * SHA512
* Hash generation and verification

---

### 🧠 Security Advisor

* Converts raw scan data into:
  * Risk levels
  * Actionable recommendations

---

### 🤖 AI-Powered Analysis (OpenAI)

* Uses OpenAI to generate:
  * System-wide security assessment
  * Real-world attack insights
  * Professional recommendations

---

### 📊 JSON Report Generator

* Exports scan results to structured JSON
* Useful for:
  * Logging
  * Further analysis
  * Integration with other tools

---

## 💻 Usage

### 🔹 Basic Scan

```bash
scan 127.0.0.1
```

### 🔹 Quick Scan

```bash
scan 127.0.0.1 --quick
```

### 🔹 Full Scan

```bash
scan 127.0.0.1 --full
```

### 🔹 Custom Ports

```bash
scan 127.0.0.1 --ports 22,80,443
```

---

### 🔐 Password Analysis

```bash
password mypassword123
```

---

### 🔑 Hashing

```bash
hash sha256 hello
```

---

## 📁 Project Structure

```
SentinelKit/
│
├── SentinelKit.CLI           # Command-line interface
├── SentinelKit.Core          # Business logic
├── SentinelKit.Infrastructure# Utilities & logging
├── SentinelKit.Tests         # Unit tests (optional)
```

---

## 🧠 How It Works

1. Scan target system for open ports
2. Analyze detected services
3. Generate security findings
4. Send results to AI (OpenAI)
5. Produce intelligent recommendations

---

## 🔐 Environment Setup

Set your OpenAI API key:

**Windows**

```bash
setx OPENAI_API_KEY "your_api_key_here"
```

---

## 📊 Example Output

```
--- SECURITY REPORT ---

Port: 22 (SSH)
Risk: Medium
Advice: Use SSH keys instead of password login

=== AI ANALYSIS ===

The system is vulnerable to brute-force attacks due to exposed SSH service.

Recommendations:
- Disable password authentication
- Enable firewall rules
```

---

## 🎯 Why This Project?

Most beginner projects only display raw data.

**SentinelKit goes further:**

* Interprets results
* Explains risks
* Suggests real solutions
* Integrates AI for deeper insights

---

## 🛠️ Tech Stack

* C# (.NET)
* Async Programming
* TCP Networking
* OpenAI API
* JSON Serialization

---

## ⚠️ Disclaimer

This tool is intended for **educational and ethical use only**.
Do not scan systems without permission.

---

## 👤 Author

Developed by a Computer Engineering student focused on building practical and intelligent systems.

---

## ⭐ Contribute / Support

If you like this project:

* ⭐ Star the repo
* 🛠️ Suggest improvements
* 🍴 Fork and build your own version

---

## 🔥 Future Improvements

* GUI version (MAUI)
* Advanced vulnerability detection
* Local AI (offline mode)
* Report visualization dashboard
