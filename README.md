# MQTT.POC

Este repositório contém uma prova de conceito (POC) de um sistema de mensagens baseado em MQTT, com um produtor e um consumidor de mensagens, utilizando .NET 8. O sistema é totalmente containerizado com Docker e monitorado com Prometheus e Grafana.

## Visão Geral

O projeto consiste em dois serviços principais:

-   **MQTT.Producer.POC**: Um worker .NET que produz mensagens MQTT em um tópico específico.
-   **MQTT.Consumer.POC**: Um worker .NET que consome mensagens de um tópico MQTT e as armazena em um banco de dados MongoDB.

A comunicação entre o produtor e o consumidor é intermediada por um broker MQTT (EMQX). As métricas dos workers e do broker são coletadas pelo Prometheus e visualizadas no Grafana.

## Tecnologias Utilizadas

-   **.NET 8**: Plataforma de desenvolvimento para os workers de produtor e consumidor.
-   **MQTTnet**: Biblioteca C# para comunicação MQTT.
-   **Docker**: Para containerização dos serviços.
-   **Docker Compose**: Para orquestração dos containers.
-   **EMQX**: Broker MQTT para intermediar a comunicação.
-   **MongoDB**: Banco de dados NoSQL para armazenar as mensagens consumidas.
-   **Prometheus**: Para coleta de métricas.
-   **Grafana**: Para visualização das métricas em dashboards.
-   **OpenTelemetry**: Para instrumentação e exportação de métricas dos workers .NET.

## Arquitetura

O fluxo de dados no sistema é o seguinte:

1.  O `MQTT.Producer.POC` gera mensagens de produção de linha (simuladas) em formato JSON.
2.  As mensagens são publicadas no tópico `producao/linha1` do broker EMQX.
3.  O `MQTT.Consumer.POC` está inscrito no tópico `producao/linha1`.
4.  Ao receber uma mensagem, o consumidor a desserializa e a insere em uma coleção no MongoDB.
5.  O Prometheus coleta métricas do EMQX, do produtor e do consumidor.
6.  O Grafana exibe as métricas em um dashboard, permitindo a monitoração do sistema em tempo real.

## Como Usar

### Pré-requisitos

-   Docker
-   Docker Compose

### Executando o Projeto

1.  Clone o repositório:

    ```bash
    git clone https://github.com/seu-usuario/MQTT.POC.git
    cd MQTT.POC
    ```

2.  Inicie todos os serviços com o Docker Compose:

    ```bash
    docker-compose up -d
    ```

    Este comando irá construir as imagens dos workers e iniciar todos os containers definidos no `docker-compose.yaml`.

### Acessando os Serviços

-   **Grafana**: Acesse `http://localhost:3000`.
    -   **Usuário**: admin
    -   **Senha**: admin
    -   O dashboard "Eudorya – Pipeline de Produção" já estará importado.
-   **Prometheus**: Acesse `http://localhost:9090`.
-   **EMQX Dashboard**: Acesse `http://localhost:18083`.
-   **MongoDB**: Conecte-se em `mongodb://localhost:27018`.

### Parando o Projeto

Para parar todos os serviços, execute:

```bash
docker-compose down
```

## Detalhes dos Serviços

### MQTT.Producer.POC

-   **Função**: Gera e envia mensagens para o broker MQTT.
-   **Tópico**: `producao/linha1`
-   **Formato da Mensagem**: JSON, contendo `setor`, `maquina`, `quantidade`, `tempoCiclo` e `timestamp`.
-   **Métricas**: Expõe métricas do .NET Runtime e de instrumentação customizada na porta `9090`.

### MQTT.Consumer.POC

-   **Função**: Consome mensagens do broker MQTT e as salva no MongoDB.
-   **Tópico**: `producao/linha1`
-   **Banco de Dados**: `fabrica`, coleção `eventos`.
-   **Métricas**: Expõe métricas do .NET Runtime e de instrumentação customizada na porta `9090`.

### Monitoramento

O `docker-compose.yaml` configura os serviços do Prometheus e do Grafana.

-   **Prometheus**: O arquivo `prometheus.yaml` define os alvos de scrape:
    -   `emqx`: Para métricas do broker MQTT.
    -   `producer`: Para métricas do worker produtor.
    -   `consumer`: Para métricas do worker consumidor.
-   **Grafana**: O arquivo `grafana.json` contém a definição do dashboard, que é provisionado automaticamente. O dashboard exibe:
    -   Taxa de mensagens produzidas e consumidas.
    -   Número de mensagens no broker.
    -   Uso de CPU e memória dos workers.
    -   Contagem de threads e coletas de lixo (GC) do .NET.
