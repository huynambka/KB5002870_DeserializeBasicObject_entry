using System.Configuration;

namespace Microsoft.SharePoint.Client;

internal class ClientServiceHostElementCollection : ConfigurationElementCollection
{
	public override ConfigurationElementCollectionType CollectionType => ConfigurationElementCollectionType.AddRemoveClearMap;

	protected override ConfigurationElement CreateNewElement()
	{
		return new ClientServiceHostElement();
	}

	protected override object GetElementKey(ConfigurationElement element)
	{
		return ((ClientServiceHostElement)element).Type;
	}
}
