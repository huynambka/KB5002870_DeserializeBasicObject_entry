using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class MetadataProviderTypeAttribute : Attribute
{
	private Type m_providerType;

	public Type ProviderType => m_providerType;

	public MetadataProviderTypeAttribute(Type providerType)
	{
		m_providerType = providerType;
	}
}
