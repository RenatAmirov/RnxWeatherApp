import React, { useState, useEffect } from 'react';
import './App.css';

export const WeatherApp = () => {
  const [weather, setWeather] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const fetchWeather = async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await fetch('http://localhost:5000/api/weather');
      if (!response.ok) {
        throw new Error('Не удалось загрузить данные погоды');
      }
      const data = await response.json();
      setWeather(data);
    } catch (err) {
      setError(err.message || 'Произошла ошибка при загрузке');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchWeather();
  }, []);

  const formatTime = (timeStr) => {
    if (!timeStr) return '';
    const date = new Date(timeStr);
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  };

  const formatDate = (dateStr) => {
    if (!dateStr) return '';
    const date = new Date(dateStr);
    return date.toLocaleDateString('ru-RU', { weekday: 'short', day: 'numeric', month: 'short' });
  };

  if (loading) {
    return (
      <div className="container center-screen">
        <div className="spinner"></div>
        <p className="loading-text">Загрузка погоды в Москве...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="container center-screen">
        <div className="error-card">
          <div className="error-icon">⚠️</div>
          <h2>Ошибка загрузки</h2>
          <p>{error}</p>
          <button className="retry-btn" onClick={fetchWeather}>
            🔄 Повторить запрос
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="container">
      <header className="header">
        <h1>{weather.current.city}</h1>
        <p className="subtitle">Фиксированный регион: Москва</p>
      </header>

      <section className="current-card">
        <div className="current-main">
          <img src={`https:${weather.current.conditionIcon}`} alt={weather.current.conditionText} className="weather-icon-large" />
          <div>
            <div className="temp-large">{Math.round(weather.current.tempC)}°C</div>
            <div className="condition">{weather.current.conditionText}</div>
          </div>
        </div>
        <div className="current-details">
          <div className="detail-item">
            <span>Ощущается как</span>
            <strong>{Math.round(weather.current.feelsLikeC)}°C</strong>
          </div>
          <div className="detail-item">
            <span>Влажность</span>
            <strong>{weather.current.humidity}%</strong>
          </div>
          <div className="detail-item">
            <span>Ветер</span>
            <strong>{weather.current.windKph} км/ч</strong>
          </div>
        </div>
      </section>

      <section className="section">
        <h3>Почасовой прогноз (Остаток дня и завтра)</h3>
        <div className="hourly-scroll">
          {weather.hourly.map((item, idx) => (
            <div key={idx} className="hourly-card">
              <span className="hourly-time">{formatTime(item.time)}</span>
              <img src={`https:${item.conditionIcon}`} alt={item.conditionText} />
              <span className="hourly-temp">{Math.round(item.tempC)}°C</span>
            </div>
          ))}
        </div>
      </section>

      <section className="section">
        <h3>Прогноз на 3 дня</h3>
        <div className="daily-list">
          {weather.daily.map((item, idx) => (
            <div key={idx} className="daily-card">
              <span className="daily-date">{formatDate(item.date)}</span>
              <div className="daily-condition">
                <img src={`https:${item.conditionIcon}`} alt={item.conditionText} />
                <span>{item.conditionText}</span>
              </div>
              <div className="daily-temp">
                <span className="max">{Math.round(item.maxTempC)}°C</span>
                <span className="min">{Math.round(item.minTempC)}°C</span>
              </div>
            </div>
          ))}
        </div>
      </section>
    </div>
  );
};