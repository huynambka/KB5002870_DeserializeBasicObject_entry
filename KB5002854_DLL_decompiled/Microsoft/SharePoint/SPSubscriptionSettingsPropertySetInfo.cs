using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[DataContract]
internal sealed class SPSubscriptionSettingsPropertySetInfo
{
	[DataMember]
	private Guid m_PropertySetId;

	[DataMember]
	private long m_Version;

	internal Guid PropertySetId => m_PropertySetId;

	internal long Version => m_Version;

	internal SPSubscriptionSettingsPropertySetInfo(Guid propertySetId, long version)
	{
		m_PropertySetId = propertySetId;
		m_Version = version;
	}
}
