import React from 'react';

export function Blog({ posts }) {
  return (
    <section id="blog" className="section">
      <div className="section-head">
        <p className="eyebrow">Blog</p>
        <h2>Mini blog de viagens</h2>
        <p>Insights rápidos, roteiros e dicas que cabem no seu planejamento.</p>
      </div>
      <div className="blog-grid">
        {posts.map((post) => (
          <div key={post.title} className="card blog-card">
            <p className="news-date">{post.date}</p>
            <h3>{post.title}</h3>
            <p>{post.excerpt}</p>
            <a className="link" href="#contato">
              Ler mais
            </a>
          </div>
        ))}
      </div>
    </section>
  );
}

