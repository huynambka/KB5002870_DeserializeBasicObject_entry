using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.SoapServer;

internal abstract class CChange
{
	protected string m_ID;

	protected ChangeType m_ChangeType;

	protected bool m_fUpdateSecurity;

	protected bool m_fUpdateSecurityScope;

	protected CChange m_ParentChange;

	protected Dictionary<string, CChange> m_dtChildren = new Dictionary<string, CChange>();

	protected int m_lAllChildrenCount;

	protected bool m_fIgnoreChildren;

	protected string m_strId = string.Empty;

	protected string m_strParentId = string.Empty;

	protected string m_strInternalUrl = string.Empty;

	protected string m_strDisplayUrl = string.Empty;

	protected string m_strServerUrl = string.Empty;

	protected DateTime m_ChangeTime;

	protected uint m_crc32;

	protected bool m_ignoreSecurityIfInherit;

	protected SiteDataImpl m_siteDataImpl;

	internal static long SequenceCounter = 0L;

	protected long m_sequenceNumber = -1L;

	protected Guid m_siteSubscriptionId = Guid.Empty;

	protected bool m_fDeepChange;

	internal static string s_Change = "Change";

	internal static string s_UpdateSecurity = "UpdateSecurity";

	internal static string s_UpdateSecurityScope = "UpdateSecurityScope";

	internal static string s_Id = "Id";

	internal static string s_ParentId = "ParentId";

	internal static string s_InternalUrl = "InternalUrl";

	internal static string s_DisplayUrl = "DisplayUrl";

	internal static string s_ServerUrl = "ServerUrl";

	internal static string s_CRC = "CRC";

	internal static string s_ItemCount = "ItemCount";

	internal static string s_Messages = "Messages";

	internal static string s_Message = "Message";

	internal static string s_ChangeToken = "ChangeToken";

	internal static string s_ChangeObject = "ChangeObject";

	internal static string s_ChangeType = "ChangeType";

	internal static string s_ChangeInfo = "ChangeInfo";

	internal static string s_Site = "Site";

	internal static string s_Web = "Web";

	internal static string s_List = "List";

	internal static string s_Exception = "Exception";

	internal static string s_ExMessage = "ExMessage";

	internal static string s_SequenceNumber = "SequenceNumber";

	internal static string s_SiteSubscriptionId = "SiteSubscriptionId";

	internal static string s_ChangeTime = "ChangeTime";

	internal static string s_IsDeletedForMigration = "IsDeletedForMigration";

	private static readonly Guid AllowFolderDeepChangeKillSwitch = new Guid("634A6D4E-8CA1-4ED9-9AB5-16864DFF4BEC");

	internal SchemaVersion SchemaVersion => m_siteDataImpl.SchemaVersion;

	internal string ID => m_ID;

	internal DateTime ChangeTime
	{
		get
		{
			return m_ChangeTime;
		}
		set
		{
			m_ChangeTime = value;
		}
	}

	internal ChangeType ChangeType
	{
		get
		{
			return m_ChangeType;
		}
		set
		{
			m_ChangeType = value;
		}
	}

	internal CChange ParentChange => m_ParentChange;

	internal string InternalUrl => m_strInternalUrl;

	internal string ServerUrl => m_strServerUrl;

	internal int AllChildrenCount
	{
		get
		{
			return m_lAllChildrenCount;
		}
		set
		{
			int num = value - m_lAllChildrenCount;
			m_lAllChildrenCount = value;
			if (m_ParentChange != null)
			{
				m_ParentChange.AllChildrenCount += num;
			}
		}
	}

	internal Dictionary<string, CChange> Children => m_dtChildren;

	internal virtual bool IgnoreChildren => m_fIgnoreChildren;

	internal bool IgnoreSecurityIfInherit
	{
		get
		{
			if (ParentChange != null)
			{
				return ParentChange.IgnoreSecurityIfInherit;
			}
			return m_ignoreSecurityIfInherit;
		}
		set
		{
			m_ignoreSecurityIfInherit = value;
		}
	}

	internal bool GetMetadata => m_siteDataImpl.GetMetadata;

	internal virtual SPChangeToken CurrentChangeToken => null;

	internal CChange(CChange parentChange, string ID, SiteDataImpl siteData)
	{
		m_ParentChange = parentChange;
		m_ID = ID;
		m_siteDataImpl = siteData;
	}

	internal CChange(CChange parentChange, string ID)
	{
		m_ParentChange = parentChange;
		m_ID = ID;
		if (m_ParentChange != null)
		{
			m_siteDataImpl = m_ParentChange.m_siteDataImpl;
		}
	}

	internal static string ChangeTypeToString(ChangeType type)
	{
		return type switch
		{
			ChangeType.Unchanged => "Unchanged", 
			ChangeType.Add => "Add", 
			ChangeType.Delete => "Delete", 
			ChangeType.UpdateShallow => "UpdateShallow", 
			ChangeType.UpdateDeep => "UpdateDeep", 
			ChangeType.UpdateSecurity => "UpdateSecurity", 
			ChangeType.UpdateSecurityScope => "UpdateSecurityScope", 
			ChangeType.RenameMove => "RenameMove", 
			_ => null, 
		};
	}

	internal void RemoveAllChildren()
	{
		if (m_ParentChange != null)
		{
			m_ParentChange.AllChildrenCount -= m_lAllChildrenCount;
		}
		m_lAllChildrenCount = 0;
		foreach (CChange value in m_dtChildren.Values)
		{
			if (value is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		m_dtChildren.Clear();
	}

	internal virtual void WriteChanges(XmlTextWriter w)
	{
		w.WriteAttributeString(s_Change, ChangeTypeToString(m_ChangeType));
		w.WriteAttributeString(s_ItemCount, m_lAllChildrenCount.ToString());
		if (m_ChangeType != ChangeType.Unchanged)
		{
			w.WriteAttributeString(s_ChangeTime, ChangeTime.ToString("u"));
			w.WriteAttributeString(s_UpdateSecurity, m_fUpdateSecurity.ToString());
			if (SchemaVersion > SchemaVersion.O12)
			{
				w.WriteAttributeString(s_UpdateSecurityScope, m_fUpdateSecurityScope.ToString());
			}
			w.WriteAttributeString(s_Id, m_strId);
			w.WriteAttributeString(s_ParentId, m_strParentId);
			w.WriteAttributeString(s_InternalUrl, m_strInternalUrl);
			w.WriteAttributeString(s_DisplayUrl, m_strDisplayUrl);
			w.WriteAttributeString(s_ServerUrl, m_strServerUrl);
			w.WriteAttributeString(s_CRC, m_crc32.ToString());
			w.WriteAttributeString(s_SequenceNumber, m_sequenceNumber.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString(s_SiteSubscriptionId, m_siteSubscriptionId.ToString());
		}
	}

	internal virtual void WriteChildren(XmlTextWriter w)
	{
		foreach (CChange value in m_dtChildren.Values)
		{
			value.WriteChanges(w);
		}
	}

	internal virtual void RefreshCache(Dictionary<string, Dictionary<int, CChange>> listToItemIdDict)
	{
	}

	internal virtual SPChangeCollection GetChanges(SPChangeToken start, SPChangeToken end, long numChanges)
	{
		return null;
	}

	internal virtual void RefreshCacheChildren(Dictionary<string, Dictionary<int, CChange>> listToItemIdDict)
	{
		foreach (CChange value in m_dtChildren.Values)
		{
			value.RefreshCache(listToItemIdDict);
		}
	}

	internal virtual void ProcessChange(SPChangeType spChangeType, DateTime changeTime)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Invalid comparison between Unknown and I4
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Invalid comparison between Unknown and I4
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Invalid comparison between Unknown and I4
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Invalid comparison between Unknown and I4
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Invalid comparison between Unknown and I4
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Invalid comparison between Unknown and I4
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Invalid comparison between Unknown and I4
		ChangeTime = changeTime;
		m_sequenceNumber = SequenceCounter++;
		if (SequenceCounter > 9223372036854775307L)
		{
			SequenceCounter = 0L;
		}
		if (m_ChangeType == ChangeType.Unchanged && m_ParentChange != null)
		{
			m_ParentChange.AllChildrenCount++;
		}
		if ((int)spChangeType == 3)
		{
			m_ChangeType = ChangeType.Delete;
		}
		else if ((int)spChangeType == 1)
		{
			m_ChangeType = ChangeType.Add;
		}
		else if ((int)spChangeType == 4 || (int)spChangeType == 6)
		{
			if (m_ChangeType != ChangeType.Add)
			{
				m_ChangeType = ChangeType.RenameMove;
			}
		}
		else if ((int)spChangeType == 7)
		{
			if (m_ChangeType != ChangeType.Add && m_ChangeType != ChangeType.RenameMove)
			{
				m_ChangeType = ChangeType.UpdateDeep;
			}
		}
		else if ((int)spChangeType == 2 || (int)spChangeType == 15)
		{
			if (m_ChangeType == ChangeType.Unchanged || m_ChangeType == ChangeType.UpdateSecurity || m_ChangeType == ChangeType.UpdateSecurityScope || m_ChangeType == ChangeType.Delete)
			{
				m_ChangeType = ChangeType.UpdateShallow;
			}
			else if (!SPKillSwitch.IsActivated(AllowFolderDeepChangeKillSwitch, "08/21/2017", "IP_FolderCmplianceTag") && (int)spChangeType == 15 && m_fDeepChange)
			{
				m_ChangeType = ChangeType.UpdateDeep;
			}
		}
		else if ((int)spChangeType == 9 || (int)spChangeType == 10 || (int)spChangeType == 11 || (int)spChangeType == 12 || (int)spChangeType == 13 || (int)spChangeType == 14)
		{
			if (SchemaVersion > SchemaVersion.O12)
			{
				if (m_ChangeType == ChangeType.Unchanged)
				{
					m_ChangeType = ChangeType.UpdateSecurityScope;
					m_fUpdateSecurityScope = true;
				}
				else if (m_ChangeType == ChangeType.UpdateShallow || m_ChangeType == ChangeType.UpdateSecurity)
				{
					m_fUpdateSecurityScope = true;
				}
			}
			else
			{
				if (m_ChangeType == ChangeType.Unchanged || m_ChangeType == ChangeType.UpdateShallow)
				{
					m_fUpdateSecurity = true;
				}
				if (m_ChangeType == ChangeType.Unchanged)
				{
					m_ChangeType = ChangeType.UpdateSecurity;
				}
			}
		}
		else if (((int)spChangeType == 17 || (int)spChangeType == 18) && SchemaVersion > SchemaVersion.O12)
		{
			if (m_ChangeType == ChangeType.Unchanged || m_ChangeType == ChangeType.UpdateSecurityScope)
			{
				m_ChangeType = ChangeType.UpdateSecurity;
				m_fUpdateSecurity = true;
			}
			else if (m_ChangeType == ChangeType.UpdateShallow)
			{
				m_fUpdateSecurity = true;
			}
		}
		if (m_ChangeType == ChangeType.Delete || m_ChangeType == ChangeType.Add || m_ChangeType == ChangeType.RenameMove || m_ChangeType == ChangeType.UpdateDeep)
		{
			m_fIgnoreChildren = true;
			m_fUpdateSecurity = false;
			m_fUpdateSecurityScope = false;
			RemoveAllChildren();
		}
	}

	internal static bool TryGetChangeAs<TChangeType>(IDictionary<string, CChange> iDict, string key, out TChangeType retrVal) where TChangeType : class
	{
		retrVal = null;
		CChange value = null;
		if (iDict.TryGetValue(key, out value))
		{
			retrVal = value as TChangeType;
			if (retrVal != null)
			{
				return true;
			}
		}
		return false;
	}
}
