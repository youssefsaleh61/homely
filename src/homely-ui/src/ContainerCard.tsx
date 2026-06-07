import { useEffect, useState } from 'react';

interface ContainerCardProps {
    name: string;
}

interface ContainerStats {
    CpuPercentage: number;
    MemoryUsageBytes: number;
    MemoryLimitBytes: number;
    MemoryPercentage: number;
}

function ContainerCard(props: ContainerCardProps) {
    const [stats, setStats] = useState<ContainerStats | null>(null);

    useEffect(() => {
        const eventSource = new EventSource(`http://localhost:5046/api/container/stats/${props.name}`);

        eventSource.onmessage = (event) => {
            try {
                console.log(event.data)
                const parsedData = JSON.parse(event.data)
                console.log(parsedData)
                setStats(parsedData)
            }
            catch (err) {
                console.error(err)
            }
        };

        return () => {
            eventSource.close();
        };
    }, [props.name])

    const startContainer = async () => {
        const request = {
            ContainerId: props.name
        }
        try {
            const response = await fetch('http://localhost:5046/api/container/start', {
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
                const response = await fetch('http://localhost:5046/api/container/stop', {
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
            </div>
        </>
    )
}

export default ContainerCard