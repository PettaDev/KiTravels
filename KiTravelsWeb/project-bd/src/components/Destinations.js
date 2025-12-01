import React from 'react';

export function Destinations({ cards }) {
  return (
    <section id="destinos" className="section highlight">
      <div className="section-head">
        <p className="eyebrow">Destinos</p>
        <h2>Que tal fazer uma reserva?</h2>
      </div>
      <div className="grid four">
        {cards.map((card) => (
          <div key={card.name} className="card trip">
            <div className="trip-thumb" style={{ backgroundImage: `url(${card.image})` }} />
            <div className="trip-body">
              <div className="trip-title">{card.name}</div>
              <div className="trip-price">{card.price}</div>
              <div className="trip-location">{card.location}</div>
              <p className="trip-desc">{card.desc}</p>
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}

