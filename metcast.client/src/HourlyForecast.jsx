import { useEffect, useState } from 'react';
import './App.css';
import DayHourlyForecast from './DayHourlyForecast';

function HourlyForecast() {
    const [forecast, setForecast] = useState(null);
    const [error, setError] = useState(null);

    if (error) {
        throw error;
    }

    useEffect(() => {
        async function populateWeatherData() {
            try {
                const response = await fetch('/api/WeatherForecast/HourlyForecast');

                if (!response.ok) {
                    throw new Error("Прогноз не загружен!");
                }
                const data = await response.json();
                setForecast(data);
            } catch (err) {
                setError(err);
            }
        }

        populateWeatherData();
    }, []);

    if (!forecast) {
        return "";
    }
    return forecast === undefined ? "" : (
        <div>
            <h5>Сегодня</h5>
            <DayHourlyForecast dayHoursForecast={forecast.today} />
            <h5>Завтра</h5>
            <DayHourlyForecast dayHoursForecast={forecast.tomorrow} />
        </div>
    );
}

export default HourlyForecast;