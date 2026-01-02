# RealTime-SCADA-Simulation 🏭

![Status](https://img.shields.io/badge/status-Active-green.svg)
![Platform](https://img.shields.io/badge/stack-.NET%208.0%20%7C%20React-blue.svg)

**RealTime-SCADA-Simulation** is a high-performance simulation tool designed to emulate Supervisory Control and Data Acquisition (SCADA) systems. It generates realistic industrial telemetry data, simulates PLC behaviors, and serves as a modern **Industrial IoT Monitoring Dashboard** for real-time visualization.

This project demonstrates advanced **C#** and **React** capabilities, utilizing **SignalR** for instant data streaming and handling complex event-driven architectures typically found in industrial environments.

## 📸 Screenshots

![Dashboard Overview](images/dashboard-screenshot.png)

## ✨ Key Features

* **Real-Time Data Streaming:** Uses **SignalR** to push continuous streams of industrial data (Temperature) to the React frontend instantly.
* **PLC Logic Emulation:** Backend services written in **C#** mimic programmable logic controller behaviors and state changes.
* **Live Monitoring Dashboard:** A responsive **React** application that visualizes data instantly using dynamic charts and gauges.
* **Alarm & Event Handling:** Triggers alerts based on predefined thresholds using robust backend logic.
* **Data Persistence:** Logs critical events and historical data using **SQL Server**.

## 🛠️ Tech Stack

* **Backend:** C# / .NET 8.0
* **Frontend:** React.js
* **Database:** SQL Server (LocalDB)
* **Real-Time Communication:** SignalR
* **Architecture:** Layered Architecture / Event-Driven

## 🚀 Getting Started

Follow these instructions to get a copy of the project up and running on your local machine.

### Prerequisites

* **.NET 8.0 SDK**: Required to run the backend.
* **SQL Server (LocalDB)**: Installed automatically with Visual Studio, used for data persistence.
* **Node.js**: Required only as a build tool to install React packages (npm).

### Installation

1.  **Clone the repository**
    ```bash
    git clone https://github.com/OguzAnilAtes/RealTime-SCADA-Simulation.git
    cd RealTime-SCADA-Simulation
    ```

2.  **Backend Setup & Database**
    * Navigate to the backend folder:
        ```bash
        cd backend
        ```
    * Update the connection string in `appsettings.json` if necessary (Default is configured for LocalDB).
    * Run the application (Database will be initialized automatically if configured with EF Core migrations):
        ```bash
        dotnet restore
        dotnet run
        ```

3.  **Frontend Setup**
    * Navigate to the frontend folder:
        ```bash
        cd frontend
        ```
    * Install dependencies:
        ```bash
        npm install
        ```
    * Start the React application:
        ```bash
        npm start
        ```

## 📊 Usage Scenario

The system simulates a factory floor with multiple connected devices:
1.  **Start the Simulator:** The .NET API starts generating telemetry data.
2.  **Monitor:** Open `http://localhost:3000` (default React port) to watch live graphs update via **SignalR**.
3.  **Trigger Faults:** Manually inject anomalies to test the alarm system stored in SQL Server.

## 📧 Contact

**Oğuz Anıl ATEŞ** - [LinkedIn](https://www.linkedin.com/in/oguzanilates)

Project Link: [https://github.com/OguzAnilAtes/RealTime-SCADA-Simulation](https://github.com/OguzAnilAtes/RealTime-SCADA-Simulation)