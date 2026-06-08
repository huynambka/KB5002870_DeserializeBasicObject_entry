namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfo
{
	private MDDatasetFormatter formatter;

	private CubeInfo theCubeInfo;

	private AxesInfo theAxesInfo;

	private CellInfo theCellInfo;

	public CubeInfo CubeInfo
	{
		get
		{
			if (theCubeInfo == null)
			{
				theCubeInfo = new CubeInfo(formatter);
			}
			return theCubeInfo;
		}
	}

	public AxesInfo AxesInfo
	{
		get
		{
			if (theAxesInfo == null)
			{
				theAxesInfo = new AxesInfo(formatter);
			}
			return theAxesInfo;
		}
	}

	public CellInfo CellInfo
	{
		get
		{
			if (theCellInfo == null)
			{
				theCellInfo = new CellInfo(formatter);
			}
			return theCellInfo;
		}
	}

	internal OlapInfo(MDDatasetFormatter formatter)
	{
		this.formatter = formatter;
	}
}
