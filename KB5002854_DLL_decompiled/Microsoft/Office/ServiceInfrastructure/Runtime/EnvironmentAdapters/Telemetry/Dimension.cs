namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.Telemetry;

public class Dimension
{
	public string Name { get; }

	public string Value { get; }

	public bool IsIdentity => IdentityType.HasValue;

	public DimensionIdentityType? IdentityType { get; }

	public Dimension(string name, string value, DimensionIdentityType? identityType = null)
	{
		Name = name;
		Value = value;
		IdentityType = identityType;
	}
}
