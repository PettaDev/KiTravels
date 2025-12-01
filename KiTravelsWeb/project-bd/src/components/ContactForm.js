import React, { useState } from 'react';

export function ContactForm() {
  const [form, setForm] = useState({ nome: '', email: '', mensagem: '' });
  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    // Placeholder de envio
    alert('Mensagem enviada! (demo)');
    setForm({ nome: '', email: '', mensagem: '' });
  };

  return (
    <section id="contato" className="section contact">
      <div className="section-head">
        <p className="eyebrow">Contato</p>
        <h2>Fale com a gente</h2>
        <p>Envie uma mensagem para o time KiTravels.</p>
      </div>
      <div className="card contact-card">
        <form className="form" onSubmit={handleSubmit}>
          <label>
            Nome
            <input name="nome" value={form.nome} onChange={handleChange} placeholder="Seu nome" required />
          </label>
          <label>
            Email
            <input
              type="email"
              name="email"
              value={form.email}
              onChange={handleChange}
              placeholder="email@exemplo.com"
              required
            />
          </label>
          <label>
            Mensagem
            <textarea
              name="mensagem"
              value={form.mensagem}
              onChange={handleChange}
              rows={4}
              placeholder="Como podemos ajudar?"
              required
            />
          </label>
          <button type="submit" className="button primary">
            Enviar
          </button>
        </form>
      </div>
    </section>
  );
}

