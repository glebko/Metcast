import Table from 'react-bootstrap/Table';
import './App.css';

function DayForecast({ dayForecast }) {

    return <Table variant="dark" className="text-start align-middle">
        <tbody>
            <tr>
                <td><img src={dayForecast.conditionIcon} alt="ksdjfk"></img></td>
                <td>{dayForecast.temperature}</td>
            </tr>
            <tr>
                <td>Влажность</td>
                <td>{dayForecast.humidity}</td>
            </tr>
        </tbody>
    </Table>
}

export default DayForecast;