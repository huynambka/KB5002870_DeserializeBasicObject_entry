namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingCulture
{
	protected string _cultureName;

	public string CultureName => _cultureName.ToLower();

	protected DataModelingCulture(string name)
	{
		_cultureName = name;
	}
}
