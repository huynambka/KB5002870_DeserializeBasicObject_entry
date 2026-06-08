using System;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd.ConnectionHelper;

public class OleDbConnectionHelper : MarshalByRefObject
{
	public OleDbConnection CreateOleDbConnection(string connectionString)
	{
		return new OleDbConnection(connectionString);
	}
}
