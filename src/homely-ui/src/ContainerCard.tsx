import { useEffect, useState, useRef } from 'react';
import './ContainerCard.css'

interface ContainerCardProps {
    name: string;
}

interface ContainerStats {
    CpuPercentage: number;
    MemoryUsageBytes: number;
    MemoryLimitBytes: number;
    MemoryPercentage: number;
}

interface ContainerLogs {
    LogData: string;
}

function ContainerCard(props: ContainerCardProps) {
    const terminalBodyRef = useRef<HTMLDivElement>(null);

    const [stats, setStats] = useState<ContainerStats | null>(null);
    const [logs, setLogs] = useState<ContainerLogs[]>([]);
    const [isContainerRunning, setIsContainerRunning] = useState<boolean>(false);

useEffect(() => {
    const eventSource = new EventSource(`http://localhost:5046/api/containers/stats/${props.name}`);

    eventSource.onmessage = (event) => {
        try {
            const parsedData = JSON.parse(event.data);
            setStats(parsedData);

            // Check if memory usage is higher than 0
            if (parsedData && parsedData.MemoryUsageBytes > 0) {
                setIsContainerRunning(true);
            } else {
                setIsContainerRunning(false);
            }
        }
        catch (err) {
            console.error(err);
            setIsContainerRunning(false); // Assume stopped if stream errors out
        }
    };

    return () => {
        eventSource.close();
    };
}, [props.name]);

useEffect(() => {
    // If memory is 0 or container isn't running, do not open the log stream
    if (!isContainerRunning) return;

    const eventSource = new EventSource(`http://localhost:5046/api/containers/logs/${props.name}`);

    eventSource.onmessage = (event) => {
        try {
            if (!event.data || event.data.trim() === "") return;
            
            const logMessage = event.data;
            setLogs(prevLogs => [...prevLogs, { LogData: logMessage }]);
        }
        catch (err) {
            console.error(err);
        }
    };

    eventSource.onerror = () => {
        eventSource.close();
    };

    return () => {
        eventSource.close();
    };
}, [props.name, isContainerRunning]); // <-- Only reconnects when running status changes

useEffect(() => {
    const terminal = terminalBodyRef.current;
    if (terminal) {
        // Instantly sets the scroll top to the maximum height of the element
        terminal.scrollTop = terminal.scrollHeight;
    }
}, [logs]);

    const startContainer = async () => {
        const request = {
            ContainerId: props.name
        }
        try {
            const response = await fetch('http://localhost:5046/api/containers/start', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(request),
            }

            )
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
        }
        catch {

        }
    }
    const stopContainer = async () => {
        const request = {
            ContainerId: props.name
        }
        try {
                const response = await fetch('http://localhost:5046/api/containers/stop', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(request),
            }

            )
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
        }
        catch {

        }
    }
    return (
        <>
            <div>
                <h2>Container {props.name}</h2>
                <button onClick={startContainer}>
                    Start
                </button>
                <button onClick={stopContainer}>
                    Stop
                </button>
                <h2>{stats?.CpuPercentage} {stats?.MemoryUsageBytes}</h2>
            <div className="terminal-container">
                    <div className="terminal-header">
                        <span className="terminal-button close"></span>
                        <span className="terminal-button minimize"></span>
                        <span className="terminal-button maximize"></span>
                        <span className="terminal-title">container-logs ~ bash</span>
                    </div>
                    <div className="terminal-body">
                        {logs.map((log, index) => (
                            <div key={index} className="terminal-line">
                                <span className="terminal-prompt">$</span> {log.LogData}
                            </div>
                        ))}
                    </div>
                </div>
            </div>
        </>
    )
}

export default ContainerCard