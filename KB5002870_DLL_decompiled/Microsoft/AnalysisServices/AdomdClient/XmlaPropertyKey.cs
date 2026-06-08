namespace Microsoft.AnalysisServices.AdomdClient;

internal class XmlaPropertyKey : IXmlaPropertyKey
{
	private string propertyName;

	private string propertyNamespace;

	public string Name
	{
		get
		{
			return propertyName;
		}
		set
		{
			propertyName = value;
		}
	}

	public string Namespace
	{
		get
		{
			return propertyNamespace;
		}
		set
		{
			propertyNamespace = value;
		}
	}

	internal XmlaPropertyKey(string propertyName, string propertyNamespace)
	{
		this.propertyName = propertyName;
		this.propertyNamespace = propertyNamespace;
	}
}
