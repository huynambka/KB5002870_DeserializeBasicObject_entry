using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Client;

[ClientCallableType(ServerTypeId = "0246b1ac-a881-4041-8588-6e17eba328d3", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public sealed class TypeInformation
{
	private Collection<PropertyInformation> m_properties;

	private Collection<MethodInformation> m_methods;

	[ClientCallableProperty(SetProperty = false)]
	public bool IsValueObject { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FullName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string BaseTypeFullName { get; set; }

	[ClientCallableProperty]
	public Collection<PropertyInformation> Properties
	{
		get
		{
			if (m_properties == null)
			{
				m_properties = new Collection<PropertyInformation>();
			}
			return m_properties;
		}
	}

	[ClientCallableProperty]
	public Collection<MethodInformation> Methods
	{
		get
		{
			if (m_methods == null)
			{
				m_methods = new Collection<MethodInformation>();
			}
			return m_methods;
		}
	}
}
