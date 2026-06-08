namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AxesInfo
{
	private MDDatasetFormatter formatter;

	private OlapInfoAxisCollection axes;

	private OlapInfoAxis filterAxis;

	public OlapInfoAxisCollection Axes
	{
		get
		{
			if (axes == null)
			{
				axes = new OlapInfoAxisCollection(formatter);
			}
			return axes;
		}
	}

	public OlapInfoAxis FilterAxis
	{
		get
		{
			if (filterAxis == null && formatter.FilterAxis != null)
			{
				filterAxis = new OlapInfoAxis(formatter.FilterAxis);
			}
			return filterAxis;
		}
	}

	internal AxesInfo(MDDatasetFormatter formatter)
	{
		this.formatter = formatter;
	}
}
