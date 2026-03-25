import React from "react";

const ErrorFallback = ({ error, resetErrorBoundary }) => {
    return (
        <div role="alert">
            <h6>Что-то пошло не так</h6>
            <pre style={{ color: 'red' }}>{error.message}</pre>
            <button onClick={resetErrorBoundary}>Перегрузить страницу</button>
        </div>
    );
};

export default ErrorFallback;
