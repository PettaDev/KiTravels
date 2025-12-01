import React from 'react';
import { FaPlane, FaBed, FaSearch } from 'react-icons/fa';
import { PiCameraDuotone } from 'react-icons/pi';
import { MdFastfood } from 'react-icons/md';

const iconMap = {
  bed: <FaBed />,
  camera: <PiCameraDuotone />,
  food: <MdFastfood />,
  plane: <FaPlane />,
};

export function Hero({ heroOptions, onOpenModal, background }) {
  return (
    <header id="inicio" className="hero" style={{ backgroundImage: `url(${background})` }}>
      <div className="hero-overlay">
        <div className="hero-content">
          <div className="hero-logo">KI TRAVELS</div>
          <div className="hero-card">
            <div className="hero-text">
              <h1>Bem vindo!</h1>
              <p>Com o que podemos te ajudar hoje?</p>
            </div>
            <div className="hero-search">
              {heroOptions.map((opt, idx) => (
                <button
                  key={opt.key}
                  className="hero-option"
                  onClick={() => onOpenModal(opt.key)}
                >
                  <span className="icon" aria-hidden="true">
                    {iconMap[opt.icon]}
                  </span>
                  <span>{opt.label}</span>
                  {idx < heroOptions.length - 1 && <span className="divider" aria-hidden="true" />}
                </button>
              ))}
              <button className="search-button" onClick={() => onOpenModal('viagens')}>
                <FaSearch />
              </button>
            </div>
          </div>
        </div>
      </div>
    </header>
  );
}

