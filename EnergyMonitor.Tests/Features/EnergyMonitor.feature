# language: pt
Funcionalidade: Monitoramento de Eficiência Energética (ESG)
  Como um gestor de sustentabilidade
  Eu quero monitorar o consumo dos sensores de energia
  Para garantir o compliance com as metas de baixo consumo e identificar falhas de eficiência.

  @positivo @api
  Cenário: Cadastro de novo sensor de energia com sucesso
    Dado que eu envio os dados de um novo sensor com código "DEV-123" e localização "Prédio A"
    Quando a requisição POST for enviada para "/api/energy"
    Então o sistema deve retornar o status code 201
    E o corpo da resposta deve conter o ID gerado para o novo sensor

  @negativo @api
  Cenário: Tentativa de cadastrar sensor com código duplicado
    Dado que já existe um sensor cadastrado com o código "DEV-123" no banco de dados
    Quando eu tento cadastrar um novo sensor com o mesmo código "DEV-123"
    Então o sistema deve retornar o status code 409
    E a mensagem de erro deve ser "Dispositivo já cadastrado."

  @positivo @compliance @esg
  Cenário: Filtrar sensores em conformidade (Compliance Ambiental)
    Dado que existem sensores cadastrados com consumo de 30kW e 150kW
    Quando eu busco o relatório de compliance em "/api/energy/compliance"
    Então o sistema deve retornar apenas sensores com consumo menor que 50kW
    E a estrutura do JSON deve ser validada conforme o contrato JSON Schema