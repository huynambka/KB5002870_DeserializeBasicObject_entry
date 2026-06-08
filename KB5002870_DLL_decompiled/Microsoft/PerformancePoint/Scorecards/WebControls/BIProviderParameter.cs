using System.ComponentModel;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class BIProviderParameter
{
	private readonly string _id;

	private readonly string _displayName;

	private readonly string _displayColumnName;

	private readonly PropertyDescriptorCollection _schema;

	private readonly bool _allowQueryFormula;

	public string Id => _id;

	public string DisplayName => _displayName;

	public string DisplayColumnName => _displayColumnName;

	public PropertyDescriptorCollection Schema => _schema;

	public bool AllowQueryFormula => _allowQueryFormula;

	public BIProviderParameter(string id, string displayName, string displayColumnName, PropertyDescriptorCollection schema, bool allowQueryFormula)
	{
		_id = id;
		_displayName = displayName;
		_displayColumnName = displayColumnName;
		_schema = schema;
		_allowQueryFormula = allowQueryFormula;
	}
}
