using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[DataContract]
internal sealed class SPSubscriptionSettingsPropertySetResult
{
	[DataMember]
	private bool m_Exists;

	[DataMember]
	private Guid m_PropertySetId;

	[DataMember]
	private long m_Version;

	[DataMember]
	private string m_Xml;

	internal bool Exists => m_Exists;

	internal Guid PropertySetId => m_PropertySetId;

	internal long Version => m_Version;

	internal string Xml => m_Xml;

	internal SPSubscriptionSettingsPropertySetResult()
		: this(exists: false, Guid.Empty, 0L, null)
	{
	}

	internal SPSubscriptionSettingsPropertySetResult(bool exists, Guid propertySetId, long version, string xml)
	{
		m_Exists = exists;
		m_PropertySetId = propertySetId;
		m_Version = version;
		m_Xml = xml;
	}
}
