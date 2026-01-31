
using ControleDeFuncionarios.Entities;
using System.Xml.Serialization;

namespace ControleDeFuncionarios.UseCases {

    /// <summary>
    /// Classe que define os serviços de funcionário.
    /// </summary>
    public class FuncionarioUseCase {

        public void CadastrarFuncionario(Funcionario funcionario) {

            var xml = new XmlSerializer(typeof(Funcionario));

            var writer = new StreamWriter(@"c:\temp\funcionario-" + funcionario.Id + ".xml");

            xml.Serialize(writer, funcionario);

            writer.Close();


        }

        public string ConsultarFuncionario(Guid id) {
            var reader = new StreamReader(@"c:\temp\funcionario-" + id + ".xml");
            var xml = reader.ReadToEnd();
            reader.Close();

            return xml;
        }

    }
}
