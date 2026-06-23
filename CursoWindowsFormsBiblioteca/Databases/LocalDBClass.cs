using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Runtime.Remoting.Messaging;

namespace CursoWindowsFormsBiblioteca.Databases
{
    public class LocalDBClass
    {
        public string stringConn;
        public SqlConnection connDB;

        public LocalDBClass() //esse é o construtor. tem o mesmo nome da classe;
            //aqui que se faz a conexão
        {
            try
            {
                stringConn = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\Databases\\Fichario.mdf;Integrated Security=True";
                connDB = new SqlConnection(stringConn);
                connDB.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao conectar com o banco de dados: " + ex.Message);
            }

        }
        //Método que vai retornar dados
        public DataTable SQLQuery(string SQL)
        {
            DataTable dt = new DataTable(); //essa variável dt é a tabela que vai receber os dados do banco de dados.
                                            //Ela é do tipo DataTable, que é uma classe do .NET que representa uma tabela de dados em memória.
                                            //Ela tem várias propriedades e métodos para manipular os dados, como por exemplo, Rows, Columns, Load,
                                            //etc. Nesse caso, ela vai ser preenchida com os dados retornados pela consulta SQL que será executada
                                            //no banco de dados.
            try
            {
                var myCommand = new SqlCommand(SQL, connDB);
                myCommand.CommandTimeout = 0; //não há timeout
                var myReader = myCommand.ExecuteReader();
                dt.Load(myReader);

            }
            catch (Exception ex)
            {

                throw new Exception("Erro ao conectar com o banco de dados: " + ex.Message);
            }
            return dt;
        }
        
        //Vai executar um comando SQL
        public string SQLCommand(string SQL)
        {
            try
            {
                var myCommand = new SqlCommand(SQL, connDB);
                myCommand.CommandTimeout = 0; //não há timeout
                var myReader = myCommand.ExecuteReader();
                return "";

            }
            catch (Exception ex)
            {
               throw new Exception(ex.Message);
            }

        }

        //Método para fechar a conexão com o banco de dados
        public void CloseConnection()
        {
            if (connDB != null && connDB.State == ConnectionState.Open)
            {
                connDB.Close();
            }
        }
    }
}