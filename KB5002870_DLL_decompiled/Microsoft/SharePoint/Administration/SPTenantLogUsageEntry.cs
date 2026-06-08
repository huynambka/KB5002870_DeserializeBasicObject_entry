using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPTenantLogUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private int m_CategoryId;

	private string m_Message;

	private int m_Source;

	public override Type ParentType => typeof(SPTenantLogUsageDefinition);

	public int CategoryId
	{
		get
		{
			return m_CategoryId;
		}
		set
		{
			m_CategoryId = value;
		}
	}

	public string Message
	{
		get
		{
			return m_Message;
		}
		set
		{
			m_Message = value;
		}
	}

	public int Source
	{
		get
		{
			return m_Source;
		}
		set
		{
			m_Source = value;
		}
	}

	internal SPTenantLogUsageEntry()
	{
	}

	internal SPTenantLogUsageEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<int>("CategoryId", out m_CategoryId);
		info.TryGetValue<string>("Message", out m_Message);
		info.TryGetValue<int>("Source", out m_Source);
	}

	public SPTenantLogUsageEntry(object[] objArray)
		: base(objArray)
	{
		int commonColumnCount = SPUsageEntry.CommonColumnCount;
		m_CategoryId = (int)objArray[commonColumnCount];
		m_Message = (string)objArray[commonColumnCount + 1];
		m_Source = (int)objArray[commonColumnCount + 2];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("CategoryId", m_CategoryId);
		info.AddValue("Message", m_Message);
		info.AddValue("Source", m_Source);
	}
}
