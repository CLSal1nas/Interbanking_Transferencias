using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using RestSharp;
using Interbanking;
using System.IO;
using Microsoft.Data.SqlClient;
using System.Data;

string customerid = "";
string datesince = "";
string dateuntil = "";
string access_token = "";
string TRANSFER_credit_account_number = "";
string TRANSFER_credit_account_type = "";
int TRANSFER_credit_bank_number = 0;
string TRANSFER_credit_currency = "";
string TRANSFER_debit_account_number = "";
string TRANSFER_debit_account_type = "";
int TRANSFER_debit_bank_number = 0;
string TRANSFER_debit_currency = "";

//string conector_a_base = "server=172.16.1.121\\axsqlexpress;uid=Axoft;pwd=Axoft;database=SIANE_PRODUCCION;trustservercertificate=true";
//string conector_a_base = "server=DESKTOP-9SV1LC7\\SQLEXPRESS;uid=sa;pwd=20012023;database=SIANE_PRODUCCION;trustservercertificate=true";
string conector_a_base = "server=172.30.9.81; uid=Axoft; pwd=Axoft; database=SIANE_PRODUCCION; trustservercertificate=true"; //"server=172.16.1.121\\axsqlexpress;uid=Axoft;pwd=Axoft;database=SIANE_PRODUCCION;trustservercertificate=true";

string cadena = "SELECT customerid,[date-since] as desde,[date-until] as hasta,access_token,[TRANSFER_credit-account-number],[TRANSFER_credit-account-type],[TRANSFER_credit-bank-number],[TRANSFER_credit-currency],[TRANSFER_debit-account-number],[TRANSFER_debit-account-type],[TRANSFER_debit-bank-number],[TRANSFER_debit-currency]  FROM [dbo].[TA_SIANE_IB_PARAM]";
/*
string cadena = @$"SELECT
  customerid,
  [date-since]  AS desde,
  [date-until]  AS hasta,
  access_token,
  [TRANSFER_credit-account-number] AS TRANSFER_credit-account-number,
  [TRANSFER_credit-account-type]   AS TRANSFER_credit-account-type,
  [TRANSFER_credit-bank-number]    AS TRANSFER_credit-bank-number,
  [TRANSFER_credit-currency]       AS TRANSFER_credit-currency,
  [TRANSFER_debit-account-number]  AS TRANSFER_debit-account-number,
  [TRANSFER_debit-account-type]    AS TRANSFER_debit-account-type,
  [TRANSFER_debit-bank-number]     AS TRANSFER_debit-bank-number,
  [TRANSFER_debit-currency]        AS TRANSFER_debit-currency
FROM dbo.TA_SIANE_IB_PARAM;";
*/
SqlConnection myconnection = new SqlConnection(conector_a_base);
myconnection.Open();

if (myconnection.State != ConnectionState.Open)
{
    throw new InvalidOperationException("Database connection is not open.");
}

SqlCommand mycommand = new SqlCommand(cadena, myconnection);
SqlDataReader data = null;
try
{   
    mycommand.CommandTimeout = 100000; // Aumentar el tiempo de espera a 100 segundos
    data = mycommand.ExecuteReader();
}
catch (Exception ex)
{
    Console.WriteLine("Error al establecer el tiempo de espera del comando: " + ex.Message);
}


while (data.Read())
{
    
    TRANSFER_credit_account_number = data.GetString("TRANSFER_credit-account-number");//ok
    TRANSFER_credit_account_type = data.GetString("TRANSFER_credit-account-type");//ok
    TRANSFER_credit_bank_number = data.GetInt32("TRANSFER_credit-bank-number");//ok
    TRANSFER_credit_currency = data.GetString("TRANSFER_credit-currency");//ok
    TRANSFER_debit_account_number = data.GetString("TRANSFER_debit-account-number");//ok
    TRANSFER_debit_account_type = data.GetString("TRANSFER_debit-account-type");//ok
    TRANSFER_debit_bank_number = data.GetInt32("TRANSFER_debit-bank-number");//ok
    TRANSFER_debit_currency = data.GetString("TRANSFER_debit-currency");
    
    customerid = data.GetString("customerid"); //ok
    datesince = data.GetString("desde"); //ok
    dateuntil = data.GetString("hasta"); //ok
    access_token = data.GetString("access_token");
}


string direccion = "";
direccion = "/transfers/details?&customer-id=" + customerid + "&date-since=" + datesince + "&date-until=" + dateuntil;
//direccion = "/transfers/vouchers?&customer-id=" + customerid + "&date-since=" + datesince + "&date-until=" + dateuntil;
if (TRANSFER_credit_account_number != "")
{
    direccion = direccion + "&credit-account-number=" + TRANSFER_credit_account_number;
}

if (TRANSFER_credit_account_type != "")
{
    direccion = direccion + "&credit-account-type=" + TRANSFER_credit_account_type;
}

if (TRANSFER_credit_bank_number != 0)
{
    direccion = direccion + "&credit-bank-number=" + TRANSFER_credit_bank_number;
}

if (TRANSFER_credit_currency != "")
{
    direccion = direccion + "&credit-currency=" + TRANSFER_credit_currency;
}

if (TRANSFER_debit_account_number != "")
{
    direccion = direccion + "&debit-account-number=" + TRANSFER_debit_account_number;
}
if (TRANSFER_debit_bank_number != 0)
{
    direccion = direccion + "&debit-bank-number=" + TRANSFER_debit_bank_number;
}
if (TRANSFER_debit_account_type != "")
{
    direccion = direccion + "&debit-account-type=" + TRANSFER_debit_account_type;
}
if (TRANSFER_debit_currency != "")
{
    direccion = direccion + "&debit-currency=" + TRANSFER_debit_currency;
}

direccion = direccion + "&limit=10000";
myconnection.Close();

//https://api-gw.interbanking.com.ar/api/prod/v1/accounts/REPLACE_ACCOUNT-NUMBER/movements/REPLACE_MOVEMENT-TYPE? bank-number=065&
var options = new RestClientOptions("https://api-gw.interbanking.com.ar/api/prod/v1")
{
    MaxTimeout = -1,
};
var client_saldo = new RestClient(options);
var request_saldo = new RestRequest(direccion, Method.Get);
request_saldo.AddHeader("Accept", "application/json");
request_saldo.AddHeader("Content-Type", "application/json");
request_saldo.AddHeader("client_id", "fLaDw1D1WoQdCeRCFBTrKL7S4DBPCYCC4LnS");
request_saldo.AddHeader("Authorization", "Bearer " + access_token);

RestResponse response_saldo = await client_saldo.ExecuteAsync(request_saldo);
response_saldo.ContentType = "application/json";
FileStream ostrm;
StreamWriter writer;
TextWriter oldOut = Console.Out;

if (File.Exists(@"c:/SianeApp/temp/transferencia.json"))
{
    File.Delete(@"c:/SianeApp/temp/transferencia.json");
}

try
{

    ostrm = new FileStream("c:/SianeApp/temp/transferencia.json", FileMode.OpenOrCreate, FileAccess.Write);
    writer = new StreamWriter(ostrm);
}
catch (Exception e)
{
    Console.WriteLine("No se puede utilizar el archivo");
    Console.WriteLine(e.Message);
    return;
}


var sw = new StringWriter();
Console.SetOut(sw);
Console.SetError(sw);
Console.WriteLine(response_saldo.Content);
//
writer.Close();
ostrm.Close();
//

string result = sw.ToString();

var t = result;
var obj = Newtonsoft.Json.JsonConvert.DeserializeObject(t);
var resultado = Newtonsoft.Json.JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.Indented);

try
{
    myconnection.Open();
    SqlCommand sql_cmnd = new SqlCommand("SP_SIANE_JSON_TRANSF", myconnection);//[SP_SIANE_JSON_TRANSF_GESTION]
    //SqlCommand sql_cmnd = new SqlCommand("SP_SIANE_JSON_TRANSF_GESTION", myconnection);
    sql_cmnd.CommandType = CommandType.StoredProcedure;
    //sql_cmnd.Parameters.AddWithValue("@VAR", SqlDbType.Text).Value = System.IO.File.ReadAllText(@"c:/SianeApp/temp/movimientos.json");
    sql_cmnd.Parameters.Add("@Jsonstring", SqlDbType.Text);
    sql_cmnd.CommandTimeout = 100000;
    //JsonConvert.SerializeObject(this, Formatting.Indented);
    sql_cmnd.Parameters["@Jsonstring"].Value = resultado;//JsonConvert.SerializeObject(result, Formatting.Indented); 
    sql_cmnd.ExecuteNonQuery();
}
catch (SqlException ex)
{
    // Captura las excepciones SQL y muestra los detalles
    Console.WriteLine("SQL Error: " + ex.Message);
    foreach (SqlError error in ex.Errors)
    {
        Console.WriteLine($"Error Code: {error.Number}, Message: {error.Message}, Procedure: {error.Procedure}, Line: {error.LineNumber}");
    }
}
catch (Exception ex)
{
    // Captura cualquier otra excepción
    Console.WriteLine("General Error: " + ex.Message);
}
finally
{
    // Asegura que la conexión se cierre
    if (myconnection.State == ConnectionState.Open)
    {
        myconnection.Close();
    }
}