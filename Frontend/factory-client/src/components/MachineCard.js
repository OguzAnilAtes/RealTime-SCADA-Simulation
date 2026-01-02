import React from 'react';

const MachineCard = ({ data }) => {
    // Renk Mantığı: 90 dereceden büyükse Kırmızı, yoksa Yeşil
    const isDanger = data.temperature > 90;
    
    const cardStyle = {
        backgroundColor: isDanger ? '#ffcccc' : '#ccffcc', // Açık Kırmızı veya Açık Yeşil
        border: isDanger ? '2px solid red' : '2px solid green',
        borderRadius: '10px',
        padding: '20px',
        margin: '10px',
        width: '200px',
        textAlign: 'center',
        boxShadow: '0 4px 8px rgba(0,0,0,0.1)',
        transition: 'all 0.3s ease'
    };

    return (
        <div style={cardStyle}>
            <h3>{data.machineName}</h3>
            <h1 style={{ color: isDanger ? 'red' : 'green' }}>
                {data.temperature}°C
            </h1>
            <p>Durum: <strong>{data.status}</strong></p>
            <small>{new Date(data.createdAt).toLocaleTimeString()}</small>
        </div>
    );
};

export default MachineCard;