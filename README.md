# Olha e diz

```
1
11          um 1
21          dois 1
1211        um 2, um 1
111221      um 1, um 2, dois 1
312211      tres 1, dois 2, um 1
13112221
...
```

Cada termo descreve o anterior em voz alta. É a sequência *look-and-say*, que
John Conway estudou em 1986. Ele provou que o comprimento cresce, termo a termo,
por um fator que tende a **λ = 1,3035772690...**, a raiz de um polinômio de grau
71, a constante de Conway.

Este repositório gera os termos **até o 70**, que tem **179.691.598
algarismos**, por dois caminhos, e mede o que eles mostram: os comprimentos, a
razão contra λ, os algarismos e as corridas, e todas as sementes de 1 a 9999.

## Como rodar

```bash
dotnet test testes/OlhaEDiz.Testes/OlhaEDiz.Testes.csproj -c Release
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- comprimentos
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- conway
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- algarismos
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- sementes
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz
```

O termo 70 ocupa 180 MB; o medidor inteiro roda em uns 3 segundos.

## Os dois geradores

- **`Sequencia`** escreve cada termo por extenso, um algarismo por byte. Conta as
  corridas numa primeira passada para alocar uma vez só.
- **`Corridas`**, o juiz, nunca escreve o termo. Guarda só a lista de corridas
  (quantos, qual). O termo seguinte é "quantos, qual, quantos, qual...", e as
  corridas dele saem direto dessa leitura, juntando vizinhos iguais.

```
por bytes contra por corridas, termos 1 a 60 partindo de 1: 0 divergencias
770 sementes, 25 termos cada: 0 divergencias
comprimentos dos termos 1 a 70 contra a A005341: 70 de 70 batem
```

## A razão contra a constante de Conway

```
 n   L(n)/L(n-1)     algarismos certos de 1,3035772690...
10   1,4285714286    1
20   1,3362831858    2
30   1,3085043988    3
40   1,3042346623    3
50   1,3031605806    4
60   1,3035509096    5
65   1,3036053638    4
70   1,3036002669    4
```

## O termo 70

```
179.691.598 algarismos em 117.120.893 corridas
  1:    88.959.717  (49,5069%)
  2:    57.571.828  (32,0392%)
  3:    33.160.053  (18,4539%)
em todos os termos de 1 a 70: maior algarismo 3, maior corrida 3
primeiro termo com 111: 5, com 222: 7, com 333: nunca
```

## As sementes de 1 a 9999

```
sementes de 1 a 9999, 20 termos cada
  nao mudam nunca: 22
  termo 20 mais curto: semente 1, 302 algarismos
  termo 20 mais comprido: semente 3030, 1.500 algarismos
  com algarismo de 4 a 9 no termo 20: 9.747
```

## O que isto mediu

1. **Os 70 comprimentos batem com a A005341, e o termo 70 tem 179.691.598
   algarismos.** As 117.120.893 corridas dele, vezes 2, dão os 234.241.786 do termo
   71, também da OEIS, sem gerar o 71.
2. **A razão não converge em linha reta para a constante de Conway.** No termo 60
   ela acerta 5 algarismos (1,30355), e nos termos 65 e 70 volta a acertar só 4
   (1,30360). Passou de λ e ficou do outro lado.
3. **No termo 70, 49,51% dos algarismos são 1, 32,04% são 2 e 18,45% são 3.** Em
   nenhum dos 70 termos aparece algarismo acima de 3 nem a corrida `333`. O `111`
   aparece no termo 5, e o `222` no termo 7.
4. **De 1 a 9999, a única semente que nunca muda é o 22.** Nenhuma tem termo 20
   mais curto que o da semente 1 (302 algarismos). O mais comprido é o da semente
   3030, com 1.500. Em 9.747 das 9.999 sementes, algum algarismo de 4 a 9 chega
   vivo ao termo 20.

## O que as medidas me corrigiram

Nada quebrou. Os dois geradores e a OEIS bateram de primeira.

## Licença

MIT.
