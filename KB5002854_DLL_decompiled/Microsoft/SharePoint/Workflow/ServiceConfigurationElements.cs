using System.Configuration;

namespace Microsoft.SharePoint.Workflow;

internal sealed class ServiceConfigurationElements : ConfigurationElementCollection
{
	public ServiceConfigurationElement this[int index]
	{
		get
		{
			return (ServiceConfigurationElement)BaseGet(index);
		}
		set
		{
			if (BaseGet(index) != null)
			{
				BaseRemoveAt(index);
			}
			BaseAdd(index, value);
		}
	}

	protected override string ElementName => "WorkflowService";

	public override ConfigurationElementCollectionType CollectionType => ConfigurationElementCollectionType.BasicMap;

	protected override object GetElementKey(ConfigurationElement element)
	{
		ServiceConfigurationElement serviceConfigurationElement = element as ServiceConfigurationElement;
		return serviceConfigurationElement.Class + serviceConfigurationElement.Assembly;
	}

	protected override ConfigurationElement CreateNewElement()
	{
		return new ServiceConfigurationElement();
	}
}
