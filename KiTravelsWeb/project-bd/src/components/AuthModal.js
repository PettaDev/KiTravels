import React, { useState } from 'react';

const API_BASE = process.env.REACT_APP_API_BASE || 'http://localhost:5027/api';

export function AuthModal({ open, onClose }) {
  const [form, setForm] = useState({ nome: '', email: '', senha: '' });
  const [status, setStatus] = useState({ tone: '', message: '' });
  const [loading, setLoading] = useState(false);
  const [mode, setMode] = useState('login'); // login | register

  if (!open) return null;

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setStatus({ tone: '', message: '' });
    try {
      const path = mode === 'login' ? '/auth/login' : '/auth/registrar';
      const payload =
        mode === 'login'
          ? { email: form.email, senha: form.senha }
          : { nome: form.nome, email: form.email, senha: form.senha };

      const res = await fetch(`${API_BASE}${path}`, {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload),
      });
      const isJson = res.headers.get('content-type')?.includes('application/json');
      const data = isJson ? await res.json() : await res.text();
      if (!res.ok) {
        const msg = typeof data === 'string' ? data : data?.message || 'Falha no login';
        throw new Error(msg);
      }
      setStatus({
        tone: 'success',
        message: mode === 'login' ? 'Login realizado! Cookie JWT salvo.' : 'Cadastro concluído! Faça login.',
      });
    } catch (err) {
      setStatus({
        tone: 'error',
        message: err.message || (mode === 'login' ? 'Erro ao logar' : 'Erro ao registrar'),
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal auth-modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <div>
            <p className="eyebrow modal-eyebrow">{mode === 'login' ? 'Entrar' : 'Registrar'}</p>
            <h3 className="modal-title">
              {mode === 'login' ? 'Login com KiTravels API' : 'Criar conta no KiTravels'}
            </h3>
          </div>
          <button className="close" onClick={onClose}>
            ✕
          </button>
        </div>
        <div className="tabs compact">
          <button className={mode === 'login' ? 'tab active' : 'tab'} onClick={() => setMode('login')}>
            Login
          </button>
          <button className={mode === 'register' ? 'tab active' : 'tab'} onClick={() => setMode('register')}>
            Registrar
          </button>
        </div>
        <form className="form" onSubmit={handleSubmit}>
          {mode === 'register' && (
            <label>
              Nome
              <input
                name="nome"
                value={form.nome}
                onChange={handleChange}
                placeholder="Seu nome"
                required
              />
            </label>
          )}
          <label>
            Email
            <input
              type="email"
              name="email"
              value={form.email}
              onChange={handleChange}
              placeholder="usuario@email.com"
              required
            />
          </label>
          <label>
            Senha
            <input
              type="password"
              name="senha"
              value={form.senha}
              onChange={handleChange}
              placeholder="••••••"
              minLength={6}
              required
            />
          </label>
          <button type="submit" className="button primary" disabled={loading}>
            {loading ? 'Enviando...' : mode === 'login' ? 'Entrar' : 'Registrar'}
          </button>
          {status.message && (
            <p className={`feedback ${status.tone}`} style={{ marginTop: 10 }}>
              {status.message}
            </p>
          )}
        </form>
      </div>
    </div>
  );
}
