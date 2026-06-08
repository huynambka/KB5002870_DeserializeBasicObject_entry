namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingCompatibilityFilter : IDataModelingCompatibilityFilter
{
	private int compatibilityLevel;

	public bool IsAnythingInDataModelFiltered { get; private set; }

	public DataModelingCompatibilityFilter(int compatibilityLevel)
	{
		this.compatibilityLevel = compatibilityLevel;
	}

	public bool IsValid(IDataModelingCompatibilityObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj.CompatibilityLevel <= compatibilityLevel)
		{
			return true;
		}
		IsAnythingInDataModelFiltered = true;
		return false;
	}
}
