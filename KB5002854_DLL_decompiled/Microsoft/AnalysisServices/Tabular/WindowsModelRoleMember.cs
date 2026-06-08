namespace Microsoft.AnalysisServices.Tabular;

public class WindowsModelRoleMember : ModelRoleMember
{
	internal override MetadataObject CreateObjectOfSameType()
	{
		return new WindowsModelRoleMember();
	}
}
