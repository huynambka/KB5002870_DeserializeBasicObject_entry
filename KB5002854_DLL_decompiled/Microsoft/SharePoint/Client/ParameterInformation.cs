using System;

namespace Microsoft.SharePoint.Client;

[ClientCallableType(ServerTypeId = "e5f1c7ba-713a-4685-a6d0-236c18923b28", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public sealed class ParameterInformation
{
	private object m_defaultValue = DBNull.Value;

	[ClientCallableProperty(SetProperty = false)]
	public string Name { get; set; }

	public RESTfulParameterSource RESTfulParameterSource { get; set; }

	public Type ParameterType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ParameterTypeFullName { get; set; }

	public ODataType ParameterODataType { get; set; }

	public bool IsOptional { get; set; }

	public object DefaultValue
	{
		get
		{
			return m_defaultValue;
		}
		set
		{
			m_defaultValue = value;
		}
	}
}
