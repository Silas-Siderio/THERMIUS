
import React, { useEffect, useState } from 'react';
import axios from 'axios';

function DeviceList() {
    const [devices, setDevices] = useState([]);

    useEffect(() => {
        axios.get('http://localhost:5000/api/device')
            .then(res => setDevices(res.data))
            .catch(err => console.error(err));
    }, []);

    return (
        <div>
            {devices.map(device => (
                <div key={device.id} className="p-2 border mb-2">
                    <h2 className="font-semibold">{device.name}</h2>
                    <p>Location: {device.location}</p>
                    <p>Status: {device.status}</p>
                </div>
            ))}
        </div>
    );
}

export default DeviceList;
