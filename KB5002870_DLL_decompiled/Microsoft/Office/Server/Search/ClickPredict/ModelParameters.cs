namespace Microsoft.Office.Server.Search.ClickPredict;

public class ModelParameters
{
	public double NoiseRatio { get; set; }

	public ushort MaxTimeDifference { get; set; }

	public ushort FeatureValueRemovalAge { get; set; }

	public double TauSquared { get; set; }

	public ModelParameters()
	{
		NoiseRatio = 1.0;
		MaxTimeDifference = ushort.MaxValue;
		TauSquared = 0.0;
		FeatureValueRemovalAge = 0;
	}
}
