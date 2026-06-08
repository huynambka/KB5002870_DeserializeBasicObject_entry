namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoAxis
{
	private IDSFDataSet axisDataSet;

	private OlapInfoHierarchyCollection hierarchies;

	public string Name => axisDataSet.DataSetName;

	public OlapInfoHierarchyCollection Hierarchies
	{
		get
		{
			if (hierarchies == null)
			{
				hierarchies = new OlapInfoHierarchyCollection(axisDataSet);
			}
			return hierarchies;
		}
	}

	internal OlapInfoAxis(IDSFDataSet axisDataSet)
	{
		this.axisDataSet = axisDataSet;
	}
}
