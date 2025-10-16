#!/bin/sh

# Aplicar migrations do PropostaService
echo "Aplicando migrations do PropostaService..."
cd PropostaService
dotnet ef database update --project src/adapters/secondary/PropostaService.Infra.Data --startup-project src/adapters/primary/PropostaService.API --context PropostaDbContext
cd ..

# Aplicar migrations do ContratacaoService
echo "Aplicando migrations do ContratacaoService..."
cd ContratacaoService
dotnet ef database update --project src/adapters/secondary/ContratacaoService.Infra.Data --startup-project src/adapters/primary/ContratacaoService.API --context ContratacaoDbContext
cd ..

echo "Migrations aplicadas com sucesso!"
