print("====================================")
print(" SISTEMA EMPRESARIAL INTEGRADO ")
print("====================================")

usuario_admin = "admin"
empresa = "Tech Solutions"
funcionario_especial  = []


funcionarios = ["Carlos", "Ana", "Mariana", "Pedro"]


idades = [25, 30, 28, 41]


salarios = [2500, 3200, 4100, 2800]


setores = ["TI", "RH", "Financeiro", "Marketing"]


projetos = ["Sistema Web", "App Mobile", "Banco de Dados"]


print("\nFuncionários cadastrados:")
print(funcionarios)


print("\nSetores disponíveis:")
print(setores)


print("\nProjetos ativos:")
print(projetos)


indice = int(input("\nDigite o índice do funcionário: "))-1


print("\nFuncionário selecionado:")
print(funcionarios[indice])


print("\nIdade do funcionário:")
print(idades[indice])


print("\nSalário atual:")
print(salarios[indice])


novo_salario = float(input("\nDigite o novo salário: "))


bonus = novo_salario * 0.15


print("\nBônus calculado:")
print(bonus)


media_salarial = sum(salarios) / len(salarios)


print("\nMédia salarial:")
print(media_salarial)


print("\nConsultando usuário administrador...")
print(usuario_admin)


if novo_salario > 5000:
    print("Funcionário possui salário elevado")


print("\nConsultando setor...")
print(setores[3])


print("\nCalculando produtividade")


tarefas = int(input("Digite quantidade de tarefas: "))
horas = int(input("Digite quantidade de horas: "))

horas = max(horas,1) # Evitar divisão por zero


produtividade = tarefas / horas


print("Produtividade:", produtividade)


print("\nCalculando aumento salarial")


aumento = salarios[indice] + 500


print(aumento)


print("\nListando projetos")


for i in range(3):
    print(projetos[i])


print("\nVerificando funcionário especial")


print(funcionario_especial)


print("\nConversão de idade")


idade_convertida = int(20)


print(idade_convertida)


print("\nSistema encerrado")
