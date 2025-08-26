#!/bin/bash



# Extrai host e porta da string de conexão
CONN_STR="${ConnectionStrings__DefaultConnection:-$CONNECTIONSTRINGS__DEFAULTCONNECTION}"
HOST=$(echo "$CONN_STR" | sed -n 's/.*Host=\([^;]*\).*/\1/p')
PORT=$(echo "$CONN_STR" | sed -n 's/.*Port=\([0-9]*\).*/\1/p')
PORT=${PORT:-5432}

echo "Aguardando PostgreSQL em $HOST:$PORT ficar disponível..."
while ! (echo > /dev/tcp/$HOST/$PORT) >/dev/null 2>&1; do
  sleep 0.5
done
echo "PostgreSQL está pronto!"

cd /app

# Rodar as migrações
echo "Executando as migrações do banco de dados..."
export PATH="$PATH:/root/.dotnet/tools"

# Build explícito para mostrar erros, se houver
dotnet build src/API || { echo "Erro na build"; exit 1; }

dotnet-ef database update --project src/Infrastructure --startup-project src/API || {
  echo "Erro ao rodar migrações"
  exit 1
}
# dotnet-ef database update --project src/Infrastructure --startup-project src/API


# Iniciar a API
echo "Iniciando a API..."
dotnet API.dll