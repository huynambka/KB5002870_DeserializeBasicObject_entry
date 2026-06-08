using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoHierarchy
{
	private DataTable hierarchyTable;

	private OlapInfoPropertyCollection properties;

	public string Name => hierarchyTable.TableName;

	public OlapInfoPropertyCollection HierarchyProperties
	{
		get
		{
			if (properties == null)
			{
				properties = new OlapInfoPropertyCollection(hierarchyTable);
			}
			return properties;
		}
	}

	internal OlapInfoHierarchy(DataTable hierarchyTable)
	{
		this.hierarchyTable = hierarchyTable;
		properties = null;
	}
}
