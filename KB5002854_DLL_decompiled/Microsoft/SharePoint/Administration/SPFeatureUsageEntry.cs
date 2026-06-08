using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_FeatureId;

	private string m_SiteUrl;

	private string m_FeatureName;

	public override Type ParentType => typeof(SPFeatureUsageDefinition);

	public Guid FeatureId
	{
		get
		{
			return m_FeatureId;
		}
		set
		{
			m_FeatureId = value;
		}
	}

	public string FeatureName
	{
		get
		{
			return m_FeatureName;
		}
		set
		{
			m_FeatureName = value;
		}
	}

	public string SiteUrl
	{
		get
		{
			return m_SiteUrl;
		}
		set
		{
			m_SiteUrl = value;
		}
	}

	internal SPFeatureUsageEntry()
	{
	}

	internal SPFeatureUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<Guid>("FeatureId", out m_FeatureId);
		info.TryGetValue<string>("SiteUrl", out m_SiteUrl);
		info.TryGetValue<string>("FeatureName", out m_FeatureName);
	}

	public SPFeatureUsageEntry(object[] value)
		: base(value)
	{
		m_FeatureId = (Guid)value[SPUsageEntry.CommonColumnCount];
		m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_FeatureName = (string)value[SPUsageEntry.CommonColumnCount + 2];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("FeatureId", m_FeatureId);
		info.AddValue("SiteUrl", m_SiteUrl);
		info.AddValue("FeatureName", m_FeatureName);
	}
}
