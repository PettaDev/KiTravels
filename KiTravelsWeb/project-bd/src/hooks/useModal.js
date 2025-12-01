import { useEffect, useState } from 'react';

export function useModal(initialTab = 'viagens', viagens = []) {
  const [showModal, setShowModal] = useState(false);
  const [modalTab, setModalTab] = useState(initialTab);
  const [viagemSelecionada, setViagemSelecionada] = useState(null);
  const [roteiroSelecionado, setRoteiroSelecionado] = useState(null);
  const [categoriaFiltro, setCategoriaFiltro] = useState('TODAS');

  useEffect(() => {
    if (showModal && modalTab === 'viagens' && !viagemSelecionada) {
      setViagemSelecionada(viagens[0]?.id || null);
    }
  }, [showModal, modalTab, viagemSelecionada, viagens]);

  const setTab = (tab) => {
    setModalTab(tab);
    if (tab === 'viagens' && !viagemSelecionada) {
      setViagemSelecionada(viagens[0]?.id || null);
    }
  };

  return {
    showModal,
    setShowModal,
    modalTab,
    setTab,
    viagemSelecionada,
    setViagemSelecionada,
    roteiroSelecionado,
    setRoteiroSelecionado,
    categoriaFiltro,
    setCategoriaFiltro,
  };
}

