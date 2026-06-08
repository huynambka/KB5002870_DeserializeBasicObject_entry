using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[DataContract]
internal sealed class SPSubscriptionSettingsPropertySet
{
	[DataMember]
	private Guid m_PropertySetId;

	[DataMember]
	private Guid m_TypeId;

	[DataMember]
	private long m_Version;

	[DataMember]
	private string m_Xml;

	internal Guid PropertySetId => m_PropertySetId;

	internal Guid TypeId => m_TypeId;

	internal long Version => m_Version;

	internal string Xml => m_Xml;

	internal SPSubscriptionSettingsPropertySet(Guid propertySetId, Guid typeId, long version, string xml)
	{
		m_PropertySetId = propertySetId;
		m_TypeId = typeId;
		m_Version = version;
		m_Xml = xml;
	}
}
