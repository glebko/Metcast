import Table from 'react-bootstrap/Table';
import HourForecast from './HourForecast';

const DayHourlyForecast = ({ dayHoursForecast }) => {
    return (
        <Table variant="dark" className="text-start align-middle">
            <tbody>
                {dayHoursForecast.map(hour =>
                    (<HourForecast key={hour.time} hourForecast={hour} />)
                )}
            </tbody>
        </Table>
    );
}

export default DayHourlyForecast;