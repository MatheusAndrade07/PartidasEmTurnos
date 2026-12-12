# Partidas em Turnos

API de jogo da velha em desenvolvimento. Dois jogadores entram na sala e enviam jogadas alternadas. O SQL Server persiste o tabuleiro e protege a partida contra atualizações concorrentes.

## Executar no Windows

Com o SDK .NET 10, Node.js com npm e SQL Server Express LocalDB instalados, execute na raiz do repositório em PowerShell:

```powershell
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project src/Partidas.Api
dotnet run --project src/Partidas.Api
```

## Jogar em duas janelas

1. Acesse [a tela do jogo](http://localhost:5273), informe um apelido e crie a sala.
2. Copie o link de convite e cole em uma nova janela anônima do mesmo computador. Informe o apelido do convidado.
3. O anfitrião começa com X. Ao clicar em uma casa, os dois tabuleiros são atualizados.
4. Recarregue a página durante a partida para retomar com o mesmo símbolo. A chave fica na sessão da aba. O link de convite contém apenas o identificador da sala.

O build restaura o cliente JavaScript do SignalR usando npm. A API serve a interface e a biblioteca no mesmo endereço.

## Jogar pelo PowerShell 7

Cada participante recebe uma chave no cabeçalho da resposta ao criar a sala ou entrar nela. Guarde essa chave para enviar as próximas jogadas. Salas criadas antes da migração de acessos continuam disponíveis para consulta. Crie uma nova para jogar.

```powershell
$salas = "http://localhost:5273/salas"
$sala = Invoke-RestMethod $salas -Method Post -ContentType "application/json" -Body '{"apelido":"Torre"}' -ResponseHeadersVariable anfitriao
$urlSala = "$salas/$($sala.id)"
Invoke-RestMethod "$urlSala/convidado" -Method Post -ContentType "application/json" -Body '{"apelido":"Bispo"}' -ResponseHeadersVariable convidado
Invoke-RestMethod "$urlSala/jogadas" -Method Post -Headers @{'X-Chave-Jogador' = $anfitriao['X-Chave-Jogador'][0]} -ContentType "application/json" -Body '{"casa":1}'
Invoke-RestMethod "$urlSala/jogadas" -Method Post -Headers @{'X-Chave-Jogador' = $convidado['X-Chave-Jogador'][0]} -ContentType "application/json" -Body '{"casa":5}'
Invoke-RestMethod $urlSala
```

As casas vão de 1 a 9, da esquerda para a direita e de cima para baixo. O anfitrião joga com X e o convidado com O. Chave ausente ou inválida retorna HTTP 401. Casa fora do intervalo retorna 400. Jogada fora da vez, casa ocupada ou partida encerrada retorna 409.

## Acompanhar uma partida em tempo real

Conecte um cliente SignalR a `/hubs/partidas` e registre um handler para o evento `SalaAlterada(salaId)`. Depois de conectar, invoque `AcompanharSala(salaId, chave)` e consulte `GET /salas/{id}` para carregar o tabuleiro inicial.

Quando o convidado entra ou uma jogada é salva, os participantes conectados recebem o ID da sala. Consulte a sala novamente para obter o estado persistido. Ao reconectar, repita a inscrição e a consulta para recuperar jogadas ocorridas durante a desconexão.

## Testes

```powershell
dotnet test -c Release
```
