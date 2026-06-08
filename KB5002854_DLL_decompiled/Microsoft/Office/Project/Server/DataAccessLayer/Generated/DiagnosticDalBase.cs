using System.Data;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class DiagnosticDalBase : DAL.SubDal
{
	internal DiagnosticDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet GetAnalyticsData()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_ANALYTICS_GetData");
		return dataSet;
	}

	public IProjectServerDataReader GetDiagnosticsData()
	{
		return ExecuteStoredProcedureDataReader("MSP_DIAGNOSTICS_GetData");
	}
}
