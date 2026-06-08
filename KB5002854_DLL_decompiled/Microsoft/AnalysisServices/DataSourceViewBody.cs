using System.Data;

namespace Microsoft.AnalysisServices;

internal class DataSourceViewBody : MajorObjectBody
{
	public string dataSourceID;

	public DataSet schema;

	public DataSourceViewBody(DataSourceView parent)
		: base((MajorObject)(object)parent)
	{
	}
}
