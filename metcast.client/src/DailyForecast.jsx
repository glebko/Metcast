import { useEffect, useState } from 'react';
import DayForecast from './DayForecast';

function DailyForecast() {
    const [forecast, setForecast] = useState(null);
    const [error, setError] = useState(null);

    if (error) {
        throw error;
    }

    useEffect(() => {
        async function populateWeatherData() {
            try {
                const response = await fetch('/api/WeatherForecast/DailyForecast');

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
            {forecast.map(day =>
                <div key={day.date}>
                    <p>{day.date}</p>
                    <DayForecast dayForecast={day} />
                </div>
            )}
        </div>
    );
}

export default DailyForecast;