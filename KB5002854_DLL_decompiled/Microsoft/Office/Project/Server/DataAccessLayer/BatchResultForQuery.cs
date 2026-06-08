using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Exceptions;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

public class BatchResultForQuery<DS> : BatchResultForNonQuery where DS : DataSet
{
	private DS _dataSet;

	public DS DataSet
	{
		get
		{
			if (_dataSet == null)
			{
				throw new SqlBatchStillPendingException();
			}
			return _dataSet;
		}
	}

	public void SetData(DS dataSet, SqlParameterCollection parameters)
	{
		_dataSet = dataSet;
		SetData(parameters);
	}
}
