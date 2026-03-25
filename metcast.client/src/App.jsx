import React, { useState } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import CurrentWeather from './CurrentWeather';
import HourlyForecast from './HourlyForecast';
import DailyForecast from './DailyForecast';
import ErrorFallback from './ErrorFallback';

const App = () => {
    const [activeView, setActiveView] = useState("current")

    const handleReset = () => {
        window.location.reload();
    };

    const renderView = () => {
        switch (activeView) {
            case "current": return <CurrentWeather />;
            case "hourly": return <HourlyForecast />;
            case "daily": return <DailyForecast />;
            default: return <CurrentWeather />;
        }
    };

    return (
        <div>
            <h1 id="tableLabel">Прогноз погоды в Москве</h1>
            <ErrorBoundary FallbackComponent={ErrorFallback} onReset={handleReset}>
                <div>
                    <nav>
                        <button onClick={() => setActiveView('current')}>Фактическая погода</button>
                        <button onClick={() => setActiveView('hourly')}>Почасовой прогноз</button>
                        <button onClick={() => setActiveView('daily')}>Прогноз на три дня</button>
                    </nav>
                    <br />
                    <main>{renderView()}</main>
                </div>
            </ErrorBoundary>
        </div>
    );
}

export default App;