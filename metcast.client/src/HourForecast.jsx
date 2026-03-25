const HourForecast = ({ hourForecast }) => {
    return (
        <tr>
            <td>{hourForecast.time}</td>
            <td><img src={hourForecast.conditionIcon}></img></td>
            <td>{hourForecast.temperature}</td>
            <td>{hourForecast.pressure}</td>
            <td>{hourForecast.humidity}</td>
        </tr>
    );
};

export default HourForecast;