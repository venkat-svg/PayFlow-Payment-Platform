import React, { useState } from "react";
import { api } from "./api.js";

function Section({ title, children }) {
  return (
    <div style={{ border: "1px solid #ddd", borderRadius: 12, padding: 16, marginBottom: 16 }}>
      <h2 style={{ marginTop: 0 }}>{title}</h2>
      {children}
    </div>
  );
}

function randomKey() {
  return Math.random().toString(36).slice(2) + "-" + Date.now().toString(36);
}

export default function App() {
  const [mode, setMode] = useState("login");
  const [name, setName] = useState("");
  const [email, setEmail] = useState("demo@payflow.com");
  const [password, setPassword] = useState("Passw0rd!");
  const [me, setMe] = useState(null);
  const [error, setError] = useState("");

  const [amount, setAmount] = useState("25.00");
  const [currency, setCurrency] = useState("USD");
  const [payments, setPayments] = useState([]);
  const [selected, setSelected] = useState(null);

  const [refundAmount, setRefundAmount] = useState("25.00");
  const [refunds, setRefunds] = useState([]);

  async function refreshPayments() {
    const list = await api("/api/payments");
    setPayments(list);
  }

  async function refreshRefunds() {
    const list = await api("/api/refunds/mine");
    setRefunds(list);
  }

  async function refreshAll() {
    await Promise.all([refreshPayments(), refreshRefunds()]);
  }

  async function register() {
    setError("");
    const res = await api("/api/auth/register", {
      method: "POST",
      body: JSON.stringify({ name, email, password })
    });
    localStorage.setItem("token", res.token);
    setMe(res);
    await refreshAll();
  }

  async function login() {
    setError("");
    const res = await api("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({ email, password })
    });
    localStorage.setItem("token", res.token);
    setMe(res);
    await refreshAll();
  }

  function logout() {
    localStorage.removeItem("token");
    setMe(null);
    setPayments([]);
    setSelected(null);
    setRefunds([]);
  }

  async function createPayment() {
    setError("");
    await api("/api/payments", {
      method: "POST",
      body: JSON.stringify({
        amount: Number(amount),
        currency,
        idempotencyKey: randomKey()
      })
    });
    await refreshPayments();
  }

  async function loadDetails(id) {
    setError("");
    const details = await api(`/api/payments/${id}`);
    setSelected(details);
    if (details?.amount) setRefundAmount(String(details.amount));
  }

  async function requestRefund() {
    setError("");
    if (!selected) return;
    await api("/api/refunds", {
      method: "POST",
      body: JSON.stringify({ paymentId: selected.id, amount: Number(refundAmount) })
    });
    await refreshAll();
    await loadDetails(selected.id);
  }

  return (
    <div style={{ maxWidth: 980, margin: "30px auto", fontFamily: "system-ui, Arial" }}>
      <h1 style={{ marginBottom: 6 }}>PayFlow</h1>
      <div style={{ color: "#555", marginBottom: 16 }}>3‑Tier: React UI → .NET Web API → PostgreSQL</div>

      {error && (
        <div style={{ background: "#ffecec", border: "1px solid #f5c2c2", padding: 12, borderRadius: 10, marginBottom: 16 }}>
          {error}
        </div>
      )}

      {!me ? (
        <Section title="Login / Register">
          <div style={{ display: "flex", gap: 12, marginBottom: 12 }}>
            <button onClick={() => setMode("login")}>Login</button>
            <button onClick={() => setMode("register")}>Register</button>
          </div>

          {mode === "register" && (
            <div style={{ display: "grid", gap: 8, marginBottom: 12 }}>
              <input placeholder="Name" value={name} onChange={e => setName(e.target.value)} />
            </div>
          )}

          <div style={{ display: "grid", gap: 8, marginBottom: 12 }}>
            <input placeholder="Email" value={email} onChange={e => setEmail(e.target.value)} />
            <input placeholder="Password" type="password" value={password} onChange={e => setPassword(e.target.value)} />
          </div>

          {mode === "login" ? (
            <button onClick={() => login().catch(e => setError(e.message))}>Login</button>
          ) : (
            <button onClick={() => register().catch(e => setError(e.message))}>Register</button>
          )}
        </Section>
      ) : (
        <>
          <Section title={`Signed in as ${me.name} (${me.email})`}>
            <button onClick={logout}>Logout</button>
            <button style={{ marginLeft: 8 }} onClick={() => refreshAll().catch(e => setError(e.message))}>Refresh</button>
          </Section>

          <Section title="Create Payment">
            <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
              <input style={{ width: 160 }} value={amount} onChange={e => setAmount(e.target.value)} />
              <input style={{ width: 100 }} value={currency} onChange={e => setCurrency(e.target.value.toUpperCase())} />
              <button onClick={() => createPayment().catch(e => setError(e.message))}>Create</button>
            </div>
            <div style={{ color: "#666" }}>Demo: payment is marked <b>Succeeded</b> instantly.</div>
          </Section>

          <Section title="My Payments">
            <ul>
              {payments.map(p => (
                <li key={p.id} style={{ marginBottom: 6 }}>
                  <b>#{p.id}</b> — {p.amount} {p.currency} — <i>{p.status}</i>{" "}
                  <button style={{ marginLeft: 8 }} onClick={() => loadDetails(p.id).catch(e => setError(e.message))}>Details</button>
                </li>
              ))}
            </ul>
          </Section>

          <Section title="Payment Details + Refund">
            {!selected ? (
              <div>Select a payment and click <b>Details</b>.</div>
            ) : (
              <>
                <div style={{ marginBottom: 10 }}>
                  <div><b>Payment:</b> #{selected.id}</div>
                  <div><b>Status:</b> {selected.status}</div>
                  <div><b>Amount:</b> {selected.amount} {selected.currency}</div>
                </div>

                <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
                  <input style={{ width: 160 }} value={refundAmount} onChange={e => setRefundAmount(e.target.value)} />
                  <button onClick={() => requestRefund().catch(e => setError(e.message))}>Request refund</button>
                </div>

                <div style={{ marginBottom: 10 }}>
                  <b>Transactions</b>
                  <ul>
                    {(selected.transactions || []).map(t => (
                      <li key={t.id}>{t.type} — {t.status} — {t.notes}</li>
                    ))}
                  </ul>
                </div>

                <div>
                  <b>Refunds</b>
                  <ul>
                    {(selected.refunds || []).map(r => (
                      <li key={r.id}>{r.amount} — {r.status}</li>
                    ))}
                  </ul>
                </div>
              </>
            )}
          </Section>

          <Section title="My Refunds">
            <ul>
              {refunds.map(r => (
                <li key={r.id}>Refund #{r.id} — Payment #{r.paymentId} — {r.amount} — {r.status}</li>
              ))}
            </ul>
          </Section>
        </>
      )}
    </div>
  );
}
