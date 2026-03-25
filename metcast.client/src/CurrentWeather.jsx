import { useEffect, useState } from 'react';
import './App.css';
import Table from 'react-bootstrap/Table';

const CurrentWeather = () => {
    const [forecast, setForecast] = useState(null);
    const [error, setError] = useState(null);

    if (error) {
        throw error;
    }

    useEffect(() => {
        async function populateWeatherData() {
            try {
                const response = await fetch('/api/WeatherForecast/CurrentWeather');
                
                if (!response.ok) {
                    throw new Error(`Прогноз не загружен! Код ошибки ${response.status} ${response.statusText}`);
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
            <p>Данные на {forecast.date}</p>
            <Table variant="dark" className="text-start align-middle">
                <tbody>
                    <tr>
                        <td><img src={forecast.conditionIcon} alt="ksdjfk"></img></td>
                        <td>{forecast.temperature}</td>
                    </tr>
                    <tr>
                        <td>Ощущается</td>
                        <td>{forecast.feelsLike}</td>
                    </tr>
                    <tr>
                        <td>Давление</td>
                        <td>{forecast.pressure}</td>
                    </tr>
                    <tr>
                        <td>Влажность</td>
                        <td>{forecast.humidity}</td>
                    </tr>
                </tbody>
            </Table>
        </div>
    );
}

export default CurrentWeather;