using projeto_PAM;
using System.ComponentModel.Design;
using System.Data.SqlClient;

 
gerenciadorRegistros pesssoa = new gerenciadorRegistros();
pesssoa.TestConnection();
Console.WriteLine("");

pesssoa.menu();