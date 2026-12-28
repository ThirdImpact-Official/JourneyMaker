import { useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'
import {BrowserRoute,Routes,Route} from "react-router-dom"

function App() {
  const [count, setCount] = useState(0)
  const AppRoute= [];
  return (
    <>
      <BrowserRouter>
        <Routes>
          
        </Routes>
      <BrowserRoter/>
    </>
  )
}

export default App
