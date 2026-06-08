namespace Cobalt;

public class MetricsPropertyBag : Metrics
{
	private readonly string _displayName;

	public PropertyBag Properties { get; private set; }

	public override string DisplayName => _displayName;

	public MetricsPropertyBag(string displayName)
	{
		_displayName = displayName;
		Properties = new PropertyBag();
	}

	public MetricsPropertyBag(string displayName, PropertyBag propertyBag)
	{
		_displayName = displayName;
		Properties = propertyBag;
	}

	public override object Clone()
	{
		return new MetricsPropertyBag(_displayName, (PropertyBag)Properties.Clone());
	}

	public override object ToDiagnosticDump()
	{
		return Properties.ToDiagnosticDump();
	}
}
