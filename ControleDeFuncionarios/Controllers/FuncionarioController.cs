
using ControleDeFuncionarios.Entities;
using ControleDeFuncionarios.Enums;
using ControleDeFuncionarios.UseCases;
using System.Globalization;

namespace ControleDeFuncionarios.Controllers {

    /// <summary>
    /// Controlador para entrada de dados de funcionário.
    /// </summary>
    public class FuncionarioController {

        public void GerenciarFuncionarios() {

            Console.WriteLine("\n ===== SISTEMA PARA GERENCIAMENTO DE FUNCIONÁRIOS =====\n");

            Console.WriteLine("(1) CADASTRAR FUNCIONÁRIO");
            Console.WriteLine("(2) CONSULTAR FUNCIONÁRIO");

            Console.Write("\nINFORME A OPÇÃO DESEJADA: ");
            var opcao = Console.ReadLine();


            switch (opcao) {
                case "1":
                    RealizarCadastro();
                    break;

                case "2":
                    RealizarConsulta();
                    break;

                default:
                    Console.WriteLine("\nOPÇÃO INVÁLIDA!");
                    return;

            }
        }

        private void RealizarCadastro() {

            Console.WriteLine("\n ===== CADASTRO DE FUNCIONÁRIO =====\n");

            var funcionario = new Funcionario();
            funcionario.Empresa = new Empresa();

            Console.WriteLine("\n\tDADOS DO FUNCIONÁRIO");

            Console.Write("\nNOME......................: ");
            funcionario.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("\nCPF.......................: ");
            funcionario.Cpf = Console.ReadLine() ?? string.Empty;

            Console.Write("\nDATA DE ADMISSÃO..........: ");
            funcionario.DataAdmissao = DateOnly.Parse(Console.ReadLine() ?? string.Empty);

            Console.Write("\nSALÁRIO...................: ");
            funcionario.Salario = decimal.Parse(Console.ReadLine() ?? string.Empty, CultureInfo.InvariantCulture);

            Console.WriteLine("\n\tDADOS DA EMPRESA");

            Console.Write("\nNOME FANTASIA.............: ");
            funcionario.Empresa.NomeFantasia = Console.ReadLine() ?? string.Empty;

            Console.Write("\nRAZÃO SOCIAL..............: ");
            funcionario.Empresa.RazaoSocial = Console.ReadLine() ?? string.Empty;

            Console.Write("\nCNPJ......................: ");
            funcionario.Empresa.Cnpj = Console.ReadLine() ?? string.Empty;

            Console.Write("\nTIPO DE CONTRATAÇÃO.......: ");
            funcionario.TipoContratacao = Enum.Parse<TipoContratacao>(Console.ReadLine() ?? string.Empty);

            var funcionarioUseCase = new FuncionarioUseCase();
            funcionarioUseCase.CadastrarFuncionario(funcionario);

            Console.WriteLine("\nFUNCIONÁRIO CADASTRADO COM SUCESSO!");

        }

        private void RealizarConsulta() {

            Console.WriteLine("\n ===== CONSULTA DE FUNCIONÁRIO =====\n");
            Console.Write("\nINFORME O ID DO FUNCIONÁRIO: ");
            var id = Guid.Parse(Console.ReadLine() ?? string.Empty);
            var funcionarioUseCase = new FuncionarioUseCase();
            Console.WriteLine();
            Console.WriteLine(funcionarioUseCase.ConsultarFuncionario(id));
        }

    }

}
