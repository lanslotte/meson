![.NET Version](https://img.shields.io/badge/.NET-8.0%2B-purple)

**Meson** is an RPA+AI automation system designed for desktop environments. It integrates basic Windows operations, browser automation via CDP, and deep integration of AI + TMS systems. Combined with the decision-making capabilities of large language models (which can be deployed locally), it allows users to orchestrate automation tasks through a visual designer, and also enables the model to autonomously design workflows, operate terminals, and present results.

## Key Features

- 📊 **Secure and Controllable Tool Calls**  
  Built-in tools for various Windows API operations, with support for extensible CLI tools.

- 🤖 **Browser Automation**  
  Communicates with modern browsers via WebSocket using the Chrome DevTools Protocol (CDP) to achieve browser automation.

- 🧠 **AI Decision Integration**  
  Supports local/remote deployment of large language models. Extracted data can be sent to the model for analysis, and subsequent operations can be automatically executed based on the analysis results.

- ⚙ **User Private Data Management**  
  Maintainable user private data, solving login issues encountered by large language models.

- 🎨 **Visual Workflow Designer**  
  Leverages WPF forms for more efficient GUI-based workflow drawing, providing a drag-and-drop node orchestration interface. Users can build complex automation workflows without coding.

- 🔁 **Data Sharing Capability**  
  Supports JSON format data export, matching large language model tool call formats, enabling task sharing between different users and devices.

- 🐞 **Debugging and Monitoring**  
  Built-in execution logs, node status highlighting, and exception capture mechanisms to help developers quickly locate issues.

## Tech Stack

- **Frontend UI**: Windows Forms / WPF
- **Automation Engine**: Windows API / CDP Communication
- **AI Integration**: LLamaSharp / Phi-3-mini-4k-instruct-q4, Qwen2.5-7B-Instruct-Q4_K_M, etc.
- **Workflow Execution Engine**: Custom lightweight runtime supporting node graph traversal and dataflow-driven execution, as well as large language model tool calls
- **Data Persistence**: JSON serialization (workflow definition), SQLite (task data), structured large language model context

## Quick Start

### Requirements

- Windows 10 or higher
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Edge/Chrome browser (if using ChromeDriver)

### Installation and Execution

1. Clone this repository:
   ```bash
   git clone https://gitee.com/lanslotte2/meson.git
2. For more information, please contact：
   zhangrui@usesoon.com.
