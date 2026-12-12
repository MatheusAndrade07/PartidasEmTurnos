"use strict";

const elemento = id => document.getElementById(id);
const salaId = new URLSearchParams(location.search).get("sala");
const armazenamento = "partida:" + salaId;
const sessao = JSON.parse(sessionStorage.getItem(armazenamento) || "null");
const casas = [];
let sala;
let conectado = false;
let enviando = false;
let consultaAtual = 0;

function avisar(texto) {
    elemento("aviso").textContent = texto;
}

async function solicitar(url, opcoes) {
    const resposta = await fetch(url, { cache: "no-store", ...opcoes });
    if (!resposta.ok) {
        const mensagem = await resposta.json().catch(() => null);
        throw new Error(typeof mensagem === "string" ? mensagem : "Não foi possível concluir a solicitação.");
    }
    return resposta;
}

function enviar(url, dados, chave) {
    const headers = { "Content-Type": "application/json" };
    if (chave) headers["X-Chave-Jogador"] = chave;
    return solicitar(url, { method: "POST", headers, body: JSON.stringify(dados) });
}

for (let numero = 1; numero <= 9; numero++) {
    const casa = document.createElement("button");
    casa.className = "casa";
    casa.disabled = true;
    casa.setAttribute("aria-label", "Casa " + numero);
    casa.onclick = () => jogar(numero);
    elemento("tabuleiro").append(casa);
    casas.push(casa);
}

function exibir() {
    if (!sala) return;
    const nome = simbolo => simbolo === "X" ? sala.anfitriao : sala.convidado;
    let turno;
    if (sala.vencedor) turno = nome(sala.vencedor) + " venceu!";
    else if (sala.empate) turno = "A partida empatou.";
    else if (!sala.convidado) turno = "Aguardando o segundo jogador";
    else turno = sala.proximoSimbolo === sessao.simbolo ? "Sua vez de jogar" : "Vez de " + nome(sala.proximoSimbolo);
    elemento("turno").textContent = turno;
    elemento("anfitriao").textContent = sala.anfitriao + (sessao.simbolo === "X" ? " (você)" : "");
    elemento("convidado").textContent = (sala.convidado || "Vaga aberta") + (sessao.simbolo === "O" ? " (você)" : "");
    casas.forEach((casa, indice) => {
        const marca = sala.tabuleiro[indice];
        casa.textContent = marca === "." ? "" : marca;
        casa.dataset.simbolo = marca;
        casa.setAttribute("aria-label", "Casa " + (indice + 1) + ", " + (marca === "." ? "livre" : marca));
        casa.disabled = enviando || !conectado || marca !== "." || sala.proximoSimbolo !== sessao.simbolo;
    });
}

async function atualizar() {
    const ordem = ++consultaAtual;
    const resposta = await solicitar("/salas/" + salaId);
    const estado = await resposta.json();
    if (ordem === consultaAtual) {
        sala = estado;
        exibir();
    }
}

async function jogar(casa) {
    if (enviando) return;
    enviando = true;
    exibir();
    try {
        await enviar("/salas/" + salaId + "/jogadas", { casa }, sessao.chave);
        avisar("");
    } catch (erro) {
        avisar(erro.message);
    } finally {
        try { await atualizar(); } catch (erro) { avisar(erro.message); }
        enviando = false;
        exibir();
    }
}

async function acompanhar() {
    elemento("entrada").hidden = true;
    elemento("partida").hidden = false;
    elemento("convite").value = location.href;
    const conexao = new signalR.HubConnectionBuilder().withUrl("/hubs/partidas").withAutomaticReconnect().build();
    async function inscrever() {
        await conexao.invoke("AcompanharSala", salaId, sessao.chave);
        await atualizar();
        conectado = true;
        exibir();
        avisar("");
    }
    function desconectar(mensagem) {
        conectado = false;
        exibir();
        avisar(mensagem);
    }
    conexao.on("SalaAlterada", () => atualizar().catch(erro => avisar(erro.message)));
    conexao.onreconnecting(() => desconectar("Reconectando à partida…"));
    conexao.onreconnected(() => inscrever().catch(erro => desconectar(erro.message + " Recarregue a página.")));
    conexao.onclose(() => desconectar("Conexão encerrada. Recarregue a página para retomar."));
    await conexao.start();
    await inscrever();
}

elemento("entrada").onsubmit = async evento => {
    evento.preventDefault();
    const apelido = elemento("apelido").value.trim();
    elemento("entrar").disabled = true;
    try {
        const rota = salaId ? "/salas/" + salaId + "/convidado" : "/salas";
        const resposta = await enviar(rota, { apelido });
        const estado = await resposta.json();
        sessionStorage.setItem("partida:" + estado.id, JSON.stringify({
            simbolo: salaId ? "O" : "X",
            chave: resposta.headers.get("X-Chave-Jogador")
        }));
        location.assign("/?sala=" + estado.id);
    } catch (erro) {
        avisar(erro.message);
        elemento("entrar").disabled = false;
    }
};

elemento("copiar").onclick = async () => {
    try {
        await navigator.clipboard.writeText(elemento("convite").value);
        avisar("Link copiado.");
    } catch {
        elemento("convite").select();
        avisar("Copie o link selecionado.");
    }
};

if (sessao && salaId) acompanhar().catch(erro => avisar(erro.message + " Recarregue a página para retomar."));
else if (salaId) {
    elemento("instrucao").textContent = "Escolha seu apelido para entrar na sala.";
    elemento("entrar").textContent = "Entrar na sala";
}
