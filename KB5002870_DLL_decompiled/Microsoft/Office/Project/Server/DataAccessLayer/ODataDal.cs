using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.BusinessLayer.OData;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ODataDal : DAL.SubDal
{
	internal ODataDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public IProjectServerDataReader GetEntityData(OdataSqlCommand sqlCommand)
	{
		using SqlCommand sqlCommand2 = new SqlCommand(sqlCommand.CommandTextString);
		foreach (KeyValuePair<string, object> parameterValue in sqlCommand.ParameterValues)
		{
			sqlCommand2.Parameters.AddWithValue(parameterValue.Key, parameterValue.Value);
		}
		return ExecuteCommandDataReader(sqlCommand2);
	}
}
