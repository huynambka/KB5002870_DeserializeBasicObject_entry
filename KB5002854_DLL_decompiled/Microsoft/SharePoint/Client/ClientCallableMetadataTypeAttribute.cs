using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false)]
public class ClientCallableMetadataTypeAttribute : ClientCallableTypeAttribute
{
	private Type m_metadataTypeFor;

	public Type MetadataTypeFor
	{
		get
		{
			return m_metadataTypeFor;
		}
		set
		{
			m_metadataTypeFor = value;
		}
	}
}
