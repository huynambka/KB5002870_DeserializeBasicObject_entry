using System.Configuration;

namespace Microsoft.AnalysisServices.Streaming.Configuration;

public sealed class ServersConfigCollection : ConfigurationElementCollection
{
	public override ConfigurationElementCollectionType CollectionType => ConfigurationElementCollectionType.AddRemoveClearMap;

	protected override ConfigurationElement CreateNewElement()
	{
		return new ServerConfigElement();
	}

	protected override ConfigurationElement CreateNewElement(string elementName)
	{
		return new ServerConfigElement(elementName);
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		return ((ServerConfigElement)element).Server;
	}
}
