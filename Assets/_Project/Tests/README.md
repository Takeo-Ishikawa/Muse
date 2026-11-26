# Testes

## EditMode (Unity Test Runner)

1. No Unity, abra **Window > General > Test Runner**.
2. Aba **EditMode**, clique em **Run All**.
3. Cobertura atual (`GoblinLogicTests.cs`):
   - slime morre em 2 golpes no nível 1 (dano 6 x HP 10);
   - curva de essência 20 x 1,35^(nível-1);
   - escala de onda +12% de HP por onda;
   - chefe a cada 5 ondas.

## Checagem de lógica sem Unity

`Tools/LogicCheck.cs` é C# puro (sem UnityEngine). Com `mcs` ou `dotnet`:

```sh
mcs Tools/LogicCheck.cs -out:/tmp/LogicCheck.exe && mono /tmp/LogicCheck.exe
# ou, com dotnet script / csc disponível, compile e rode o mesmo arquivo.
```

Ele repete as mesmas contas dos testes: TTK do slime e curva de essência.
