namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPUnassignedStrategicImpactValidation : PDPStrategicImpactValidation
{
	public static PDPStrategicImpactValidation GetInstance()
	{
		return new PDPUnassignedStrategicImpactValidation();
	}

	protected PDPUnassignedStrategicImpactValidation()
		: base(string.Empty, string.Empty)
	{
	}
}
