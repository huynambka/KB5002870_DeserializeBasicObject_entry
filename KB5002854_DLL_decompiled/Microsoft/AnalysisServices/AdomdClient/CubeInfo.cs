namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CubeInfo
{
	private MDDatasetFormatter formatter;

	private OlapInfoCubeCollection theCubes;

	public OlapInfoCubeCollection Cubes
	{
		get
		{
			if (theCubes == null)
			{
				theCubes = new OlapInfoCubeCollection(formatter);
			}
			return theCubes;
		}
	}

	internal CubeInfo(MDDatasetFormatter formatter)
	{
		this.formatter = formatter;
		theCubes = null;
	}
}
