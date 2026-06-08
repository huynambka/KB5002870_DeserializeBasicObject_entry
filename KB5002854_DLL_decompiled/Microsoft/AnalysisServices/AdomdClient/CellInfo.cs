using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CellInfo
{
	private DataTable cellsTable;

	private OlapInfoPropertyCollection properties;

	public OlapInfoPropertyCollection CellProperties
	{
		get
		{
			if (properties == null)
			{
				properties = new OlapInfoPropertyCollection(cellsTable);
			}
			return properties;
		}
	}

	internal CellInfo(MDDatasetFormatter formatter)
	{
		cellsTable = formatter.CellTable;
		properties = null;
	}
}
