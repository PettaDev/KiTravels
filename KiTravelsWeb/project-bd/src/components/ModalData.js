import React, { useEffect } from 'react';
import { FiX } from 'react-icons/fi';

export function ModalData({
  dbData,
  modalTab,
  setTab,
  showModal,
  setShowModal,
  viagemSelecionada,
  setViagemSelecionada,
  roteiroSelecionado,
  setRoteiroSelecionado,
  categoriaFiltro,
  setCategoriaFiltro,
}) {
  const roteiroAtivo = dbData.roteiros.find((r) => r.id === roteiroSelecionado);
  const viagemParaFiltro = roteiroAtivo ? roteiroAtivo.viagemId : viagemSelecionada;

  useEffect(() => {
    // Ao trocar de viagem, selecionar automaticamente o primeiro roteiro ligado a ela
    const firstRoteiro = dbData.roteiros.find((r) => r.viagemId === viagemSelecionada);
    if (viagemSelecionada && firstRoteiro) {
      setRoteiroSelecionado(firstRoteiro.id);
    }
  }, [viagemSelecionada, dbData.roteiros, setRoteiroSelecionado]);

  if (!showModal) return null;

  return (
    <div className="modal-backdrop" onClick={() => setShowModal(false)}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <div>
            <p className="eyebrow modal-eyebrow">Dados do KiTravels (demo)</p>
            <h3 className="modal-title">
              {modalTab === 'viagens' && 'Viagens cadastradas'}
              {modalTab === 'roteiros' && 'Roteiros e Itens'}
              {modalTab === 'voos' && 'Voos da viagem'}
              {modalTab === 'gastos' && 'Categorias e Gastos'}
            </h3>
          </div>
          <button className="close" onClick={() => setShowModal(false)}>
            <FiX />
          </button>
        </div>

        <div className="tabs">
          <button className={modalTab === 'viagens' ? 'tab active' : 'tab'} onClick={() => setTab('viagens')}>
            Viagens
          </button>
          <button className={modalTab === 'roteiros' ? 'tab active' : 'tab'} onClick={() => setTab('roteiros')}>
            Roteiros & Itens
          </button>
          <button className={modalTab === 'voos' ? 'tab active' : 'tab'} onClick={() => setTab('voos')}>
            Voos
          </button>
          <button className={modalTab === 'gastos' ? 'tab active' : 'tab'} onClick={() => setTab('gastos')}>
            Gastos/Categorias
          </button>
        </div>

        <div className="modal-grid pretty">
          {modalTab === 'viagens' && (
            <div className="card-list surface card-grid minimal">
              <h4>Viagens</h4>
              <div className="trip-cards">
                {dbData.viagens.map((v) => (
                  <button
                    key={v.id}
                    className={`mini-card ${viagemSelecionada === v.id ? 'active' : ''}`}
                    onClick={() => setViagemSelecionada(v.id)}
                  >
                    <p className="mini-title">{v.titulo}</p>
                    <p className="muted mini-desc">
                      {v.descricao} [{v.moeda}]
                    </p>
                    <span className="pill-badge">Selecionar</span>
                  </button>
                ))}
              </div>
              {viagemSelecionada && (
                <div className="relations-panel">
                  <h4>Relacionados</h4>
                  <div className="rel-grid">
                    <div className="rel-column">
                      <p className="rel-label">Roteiros</p>
                      <div className="chip-row">
                        {dbData.roteiros
                          .filter((r) => r.viagemId === viagemSelecionada)
                          .map((r) => (
                            <button
                              key={r.id}
                              className={roteiroSelecionado === r.id ? 'pill-btn active' : 'pill-btn'}
                              onClick={() => setRoteiroSelecionado(r.id)}
                            >
                              {r.nome}
                            </button>
                          ))}
                      </div>
                    </div>
                    <div className="rel-column">
                      <p className="rel-label">Voos</p>
                      <ul>
                        {dbData.voos
                          .filter((v) => v.viagemId === viagemParaFiltro)
                          .map((v) => (
                            <li key={v.numero}>
                              <strong>{v.numero}</strong>
                              <span className="muted">
                                {' '}
                                {v.origem} → {v.destino} ({v.companhia})
                              </span>
                            </li>
                          ))}
                      </ul>
                    </div>
                    <div className="rel-column">
                      <p className="rel-label">Itens do roteiro</p>
                      {roteiroSelecionado ? (
                        <ul>
                          {dbData.itens
                            .filter((i) => i.roteiroId === roteiroSelecionado)
                            .map((i) => (
                              <li key={i.titulo}>
                                <strong>{i.titulo}</strong>
                                <span className="muted">
                                  {' '}
                                  — {i.tipo} — {i.data}
                                </span>
                              </li>
                            ))}
                        </ul>
                      ) : (
                        <p className="muted">Selecione um roteiro ao lado.</p>
                      )}
                    </div>
                    <div className="rel-column">
                      <p className="rel-label">Gastos</p>
                      <ul>
                        {dbData.gastos
                          .filter((g) => g.viagemId === viagemParaFiltro)
                          .map((g, idx) => (
                            <li key={idx}>
                              <strong>{g.descricao}</strong>
                              <span className="muted">
                                {' '}
                                — {g.valor} {g.moeda} ({g.categoria})
                              </span>
                            </li>
                          ))}
                      </ul>
                    </div>
                  </div>
                </div>
              )}
            </div>
          )}

          {modalTab === 'roteiros' && (
            <div className="modal-grid two">
              <div className="card-list surface">
                <h4>Roteiros</h4>
                <ul>
                  {dbData.roteiros.map((r) => (
                    <li key={r.id}>
                      <button
                        className={roteiroSelecionado === r.id ? 'pill-btn active' : 'pill-btn'}
                        onClick={() => setRoteiroSelecionado(r.id)}
                      >
                        <strong>{r.nome}</strong>
                        <span className="muted"> ({r.viagem})</span>
                      </button>
                    </li>
                  ))}
                </ul>
              </div>
              <div className="card-list surface">
                <h4>Itens do roteiro</h4>
                {roteiroSelecionado ? (
                  <ul>
                    {dbData.itens
                      .filter((i) => i.roteiroId === roteiroSelecionado)
                      .map((i) => (
                        <li key={i.titulo}>
                          <strong>{i.titulo}</strong>
                          <span className="muted">
                            {' '}
                            — {i.tipo} — {i.data}
                          </span>
                        </li>
                      ))}
                  </ul>
                ) : (
                  <p className="muted">Selecione um roteiro ao lado.</p>
                )}
              </div>
            </div>
          )}

          {modalTab === 'voos' && (
            <div className="card-list surface">
              <h4>Voos</h4>
              <ul>
                {dbData.voos.map((v) => (
                  <li key={v.numero}>
                    <strong>{v.numero}</strong>
                    <span className="muted">
                      {' '}
                      {v.origem} → {v.destino} ({v.companhia})
                    </span>
                  </li>
                ))}
              </ul>
            </div>
          )}

          {modalTab === 'gastos' && (
            <div className="modal-grid two">
              <div className="card-list surface">
                <h4>Categorias</h4>
                <div className="chip-row">
                  <button
                    className={categoriaFiltro === 'TODAS' ? 'pill-btn active' : 'pill-btn'}
                    onClick={() => setCategoriaFiltro('TODAS')}
                  >
                    Todas
                  </button>
                  {dbData.categorias.map((c) => (
                    <button
                      key={c.codigo}
                      className={categoriaFiltro === c.codigo ? 'pill-btn active' : 'pill-btn'}
                      onClick={() => setCategoriaFiltro(c.codigo)}
                    >
                      {c.codigo}
                    </button>
                  ))}
                </div>
              </div>
              <div className="card-list surface">
                <h4>Gastos</h4>
                <ul>
                  {dbData.gastos
                    .filter((g) => categoriaFiltro === 'TODAS' || g.categoria === categoriaFiltro)
                    .map((g, idx) => (
                      <li key={idx}>
                        <strong>{g.descricao}</strong>
                        <span className="muted">
                          {' '}
                          — {g.valor} {g.moeda}
                        </span>
                      </li>
                    ))}
                </ul>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
