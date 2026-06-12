import { useEffect, useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from './assets/vite.svg'
import heroImg from './assets/hero.png'
import './App.css'
import ContainerCard from './ContainerCard'

function App() {
  const [count, setCount] = useState(0)
  const [containers, setContainers] = useState<string[][]>([])

  useEffect(() => {
    fetch('http://localhost:5046/api/containers')
      .then(response => response.json())
      .then(data => setContainers(data.containers ?? []))
      .catch(error => console.error('Error fetching containers:', error));
  }, [])

  return (
    <>
      <section id="center">
        <div className="hero">
          <img src={heroImg} className="base" width="170" height="179" alt="" />
          <img src={reactLogo} className="framework" alt="React logo" />
          <img src={viteLogo} className="vite" alt="Vite logo" />
        </div>
        <div>
          <h1>Homely UI</h1>
          <p>
            Edit <code>src/App.tsx</code> and save to test <code>HMR</code>
          </p>
        </div>
        <button
          type="button"
          className="counter"
          onClick={() => setCount((count) => count + 1)}
        >
          Count is {count}
        </button>
        <div>
          {containers.map(([containerName]) => (
            <ContainerCard key={containerName} name={containerName} />
          ))}
        </div>
      </section>
    </>
  )
}

export default App
