using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.SoapServer;

internal class CListChange : CChange
{
	private SPList m_spList;

	private Dictionary<Guid, SPListItem> m_dtItemCache;

	private bool m_bItemCacheInited;

	private bool m_bInitAttempted;

	private Dictionary<int, CChange> m_dtIds;

	private static string s_SPList = "SPList";

	private SPChangeToken m_currentToken;

	private int m_iMaxItemSizeInKB = int.MaxValue;

	internal override SPChangeToken CurrentChangeToken
	{
		get
		{
			if (m_currentToken == (SPChangeToken)null)
			{
				m_currentToken = m_spList.CurrentChangeToken;
			}
			return m_currentToken;
		}
	}

	internal SPList List => m_spList;

	internal override bool IgnoreChildren
	{
		get
		{
			if (!m_fIgnoreChildren)
			{
				return m_spList == null;
			}
			return true;
		}
	}

	internal CListChange(CChange parentChange, string strID, bool fDeleteEvent, Dictionary<string, Dictionary<int, CChange>> listToItemIdDict)
		: base(parentChange, strID)
	{
		if (!fDeleteEvent)
		{
			CheckDB();
		}
		if (listToItemIdDict != null)
		{
			CWebChange cWebChange = m_ParentChange as CWebChange;
			Guid guid = new Guid(m_ID);
			string key = cWebChange.Web.Site.ID.ToString("B") + guid.ToString("B");
			if (!listToItemIdDict.TryGetValue(key, out m_dtIds))
			{
				m_dtIds = null;
			}
		}
	}

	internal void SetMaxItemSizeInKB(int iMaxItemSize)
	{
		m_iMaxItemSizeInKB = iMaxItemSize;
	}

	internal void CheckDB()
	{
		//IL_0058: Expected O, but got Unknown
		if (m_bInitAttempted)
		{
			return;
		}
		m_bInitAttempted = true;
		CWebChange cWebChange = m_ParentChange as CWebChange;
		try
		{
			m_spList = cWebChange.Web.Lists.GetList(new Guid(m_ID), true, true);
		}
		catch (FileNotFoundException)
		{
			m_spList = null;
			return;
		}
		catch (ArgumentException)
		{
			m_spList = null;
			return;
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			if (ex4.ErrorCode == -2130575322)
			{
				m_spList = null;
				return;
			}
			throw;
		}
		if (SiteDataImpl.IsListExcluded(m_spList))
		{
			m_spList = null;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(cWebChange.InternalUrl);
		stringBuilder.Append("listid=");
		stringBuilder.Append(List.ID.ToString("B"));
		stringBuilder.Append('/');
		m_strInternalUrl = stringBuilder.ToString();
		m_strDisplayUrl = m_spList.DefaultViewUrl;
		m_strServerUrl = m_ParentChange.ServerUrl;
		m_crc32 = SiteDataImpl.GetCRC(List);
	}

	internal override SPChangeCollection GetChanges(SPChangeToken start, SPChangeToken end, long numChanges)
	{
		return m_spList.GetChanges(start, end, true, numChanges);
	}

	internal void InitItemCache()
	{
		if (m_spList == null || m_bItemCacheInited)
		{
			return;
		}
		if (m_dtIds != null)
		{
			m_dtItemCache = new Dictionary<Guid, SPListItem>();
			int num = 1;
			int num2 = 1;
			StringBuilder stringBuilder = new StringBuilder(m_dtIds.Keys.Count * 40);
			foreach (int key in m_dtIds.Keys)
			{
				if (num2 == 1)
				{
					stringBuilder.Length = 0;
					stringBuilder.Append("<Where><In><FieldRef Name=\"ID\"/><Values>");
				}
				bool flag = (long)num2 == 15 || num == m_dtIds.Count;
				AddIdToQuery(stringBuilder, key, flag);
				num2 = (flag ? 1 : (num2 + 1));
				num++;
			}
		}
		m_bItemCacheInited = true;
	}

	internal void AddIdToQuery(StringBuilder sbQuery, int id, bool bExecute)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		sbQuery.Append("<Value Type=\"Number\">");
		sbQuery.Append(id);
		sbQuery.Append("</Value>");
		if (!bExecute)
		{
			return;
		}
		try
		{
			sbQuery.Append("</Values></In></Where><OrderBy><FieldRef Name=\"ID\" /></OrderBy>");
			SPQuery val = new SPQuery();
			val.Query = sbQuery.ToString();
			val.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
			val.MeetingInstanceId = -2;
			val.DatesInUtc = true;
			val.RowLimit = 15u;
			val.QueryThrottleMode = (SPQueryThrottleOption)1;
			val.QueryOpt = (SPQueryOpt)74;
			if (m_iMaxItemSizeInKB == 0)
			{
				val.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ScopeId\" />";
			}
			if (base.SchemaVersion >= SchemaVersion.O15)
			{
				val.ExpandUserField = true;
			}
			SPListItemCollection items = m_spList.GetItems(val);
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val2 = item;
				m_dtItemCache.Add(val2.UniqueId, val2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17637908u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "AddIdToQuery: threw an exception running a list item query. ListId: {0} Query: {1} Exception: {2}", new object[3]
			{
				m_spList.ID,
				sbQuery.ToString(),
				ex.Message
			});
			throw;
		}
	}

	internal SPListItem GetCachedItem(Guid uniqueId)
	{
		InitItemCache();
		if (m_dtItemCache != null)
		{
			SPListItem value = null;
			if (!m_dtItemCache.TryGetValue(uniqueId, out value))
			{
				return null;
			}
			return value;
		}
		return null;
	}

	internal override void ProcessChange(SPChangeType spChangeType, DateTime changeTime)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ChangeType changeType = m_ChangeType;
		base.ProcessChange(spChangeType, changeTime);
		if (m_ChangeType != changeType)
		{
			m_strId = m_ID;
			if (m_ChangeType != ChangeType.Delete)
			{
				m_strParentId = List.ParentWeb.ID.ToString("B");
				m_siteSubscriptionId = ((List.ParentWeb.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(List.ParentWeb.Site.SiteSubscription.Id) : Guid.Empty);
			}
		}
	}

	internal CItemChange GetItem(string strID, bool fDeleteEvent, bool removeInvalidXmlChars, bool fGetListItemFromStoreIfNull = false, bool fDeepChange = false)
	{
		CItemChange retrVal = null;
		if (CChange.TryGetChangeAs<CItemChange>(m_dtChildren, strID, out retrVal))
		{
			retrVal.CheckDB();
		}
		else
		{
			retrVal = new CItemChange(this, strID, fDeleteEvent, removeInvalidXmlChars, m_iMaxItemSizeInKB, fGetListItemFromStoreIfNull, fDeepChange);
			m_dtChildren.Add(retrVal.ID, retrVal);
		}
		return retrVal;
	}

	internal CViewChange GetView(string strID, bool fDeleteEvent)
	{
		CViewChange retrVal = null;
		if (CChange.TryGetChangeAs<CViewChange>(m_dtChildren, strID, out retrVal))
		{
			retrVal.CheckDB();
		}
		else
		{
			retrVal = new CViewChange(this, strID, fDeleteEvent);
			m_dtChildren.Add(retrVal.ID, retrVal);
		}
		return retrVal;
	}

	internal override void WriteChanges(XmlTextWriter w)
	{
		w.WriteStartElement(s_SPList);
		base.WriteChanges(w);
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
		try
		{
			if (m_spList != null && base.GetMetadata)
			{
				SiteDataImpl.ExecuteXmlWriteWithRollback(w, delegate(XmlTextWriter writer)
				{
					m_siteDataImpl.GetListXml(writer, m_spList.ParentWeb, m_spList, base.IgnoreSecurityIfInherit);
				});
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			string text = "Exception writing XML for list ID = " + m_spList.ID.ToString("B") + ". " + ex2.Message;
			w.WriteStartElement(CChange.s_List);
			w.WriteStartElement(CChange.s_Exception);
			w.WriteAttributeString(CChange.s_ExMessage, text);
			ULS.SendTraceTag(959474023u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "{0}", new object[1] { text });
			w.WriteEndElement();
			if (base.SchemaVersion == SchemaVersion.O12)
			{
				w.WriteRaw(Environment.NewLine);
			}
			w.WriteEndElement();
		}
		base.WriteChildren(w);
		w.WriteEndElement();
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
	}

	internal override void RefreshCache(Dictionary<string, Dictionary<int, CChange>> listToItemIdDict)
	{
		if (listToItemIdDict != null)
		{
			CWebChange cWebChange = m_ParentChange as CWebChange;
			Guid guid = new Guid(m_ID);
			string key = cWebChange.Web.Site.ID.ToString("B") + guid.ToString("B");
			if (!listToItemIdDict.TryGetValue(key, out m_dtIds))
			{
				m_dtIds = null;
			}
			m_bItemCacheInited = false;
			m_dtItemCache = null;
		}
	}
}
