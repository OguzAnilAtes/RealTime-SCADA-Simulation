import React, { useEffect, useState } from 'react';
import { HubConnectionBuilder } from '@microsoft/signalr';
import axios from 'axios';
import MachineCard from './components/MachineCard';
import './App.css';

function App() {
  const [machines, setMachines] = useState([]);
  
  // SENİN PORT NUMARAN BURAYA! (JSON gördüğün linkin başı)
  const BASE_URL = "https://localhost:7216"; 

useEffect(() => {
    // 1. ADIM: Sayfa açılır açılmaz son durumu çek (Boş ekranı engelle)
    const fetchInitialData = async () => {
      try {
        const response = await axios.get(`${BASE_URL}/api/machine/latest`);
        // Gelen veriyi direkt basabiliriz, çünkü sayfa yeni açıldı
        setMachines(response.data); 
      } catch (err) {
        console.error("Başlangıç verisi çekilemedi:", err);
      }
    };

    fetchInitialData(); // Fonksiyonu çalıştır

    // 2. ADIM: Canlı yayını başlat (SignalR)
    const connection = new HubConnectionBuilder()
      .withUrl(`${BASE_URL}/dashboardHub`)
      .withAutomaticReconnect()
      .build();

    connection.start()
      .then(() => {
        console.log("SignalR Bağlantısı Başarılı! 🟢");

        connection.on("ReceiveMetrics", (newLog) => {
          setMachines(prevMachines => {
            const existingMachineIndex = prevMachines.findIndex(m => m.machineName === newLog.machineName);
            if (existingMachineIndex !== -1) {
              const updatedMachines = [...prevMachines];
              updatedMachines[existingMachineIndex] = newLog;
              // Makine ismine göre sıralı kalmasını istersek opsiyonel sort eklenebilir
              return updatedMachines.sort((a, b) => a.machineName.localeCompare(b.machineName)); 
            } else {
              return [...prevMachines, newLog].sort((a, b) => a.machineName.localeCompare(b.machineName));
            }
          });
        });
      })
      .catch(err => console.error("SignalR Bağlantı Hatası: 🔴", err));

    return () => {
      connection.stop();
    };
  }, []);

  return (
    <div className="App">
      <header style={{ backgroundColor: '#282c34', color: 'white', padding: '20px', textAlign: 'center' }}>
        <h1>🏭 FactoryWatch: Canlı İzleme Paneli</h1>
        <p>Anlık Makine Verileri ve Alarm Durumu</p>
      </header>
      
      <div style={{ display: 'flex', flexWrap: 'wrap', justifyContent: 'center', padding: '20px' }}>
        {machines.map((machine) => (
          // Her veri için bir kart oluşturuyoruz
          <MachineCard key={machine.id} data={machine} />
        ))}
      </div>
    </div>
  );
}

export default App;