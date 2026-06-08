using System;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class CItemChange : CChange
{
	public const int UpdateViewsAddedItems = 10;

	private SPListItem m_spListItem;

	private string m_strUrl;

	private bool m_bInitAttempted;

	private static string s_URL = "Url";

	private static string s_SPListItem = "SPListItem";

	private static string s_ListItem = "ListItem";

	private SPChunkedStringBuffer m_listItemXml;

	private SPChunkedStringBuffer m_permxml;

	private bool m_removeInvalidXmlChars;

	private int m_iMaxItemSizeInKB = int.MaxValue;

	private bool m_fGetListItemFromStoreIfNull;

	internal static readonly Guid PreventThrowingForNullItemsKillSwitch = new Guid("e7212e22-f3e2-4d0a-bdc9-b0439c5fa4c1");

	internal SPListItem ListItem => m_spListItem;

	internal CItemChange(CChange parentChange, string strID, bool fDeleteEvent, bool removeInvalidXmlChars, int iMaxItemSize, bool fGetListItemFromStoreIfNull, bool bDeepChange)
		: this(parentChange, strID, fDeleteEvent, removeInvalidXmlChars, iMaxItemSize, fGetListItemFromStoreIfNull)
	{
		m_fDeepChange = bDeepChange;
	}

	internal CItemChange(CChange parentChange, string strID, bool fDeleteEvent, bool removeInvalidXmlChars, int iMaxItemSize, bool fGetListItemFromStoreIfNull = false)
		: base(parentChange, strID)
	{
		m_removeInvalidXmlChars = removeInvalidXmlChars;
		m_iMaxItemSizeInKB = iMaxItemSize;
		m_fGetListItemFromStoreIfNull = fGetListItemFromStoreIfNull;
		if (!fDeleteEvent)
		{
			CheckDB();
		}
	}

	internal void CheckDB()
	{
		if (m_bInitAttempted)
		{
			return;
		}
		m_bInitAttempted = true;
		try
		{
			CListChange cListChange = m_ParentChange as CListChange;
			Guid guid = new Guid(m_ID);
			m_spListItem = cListChange.GetCachedItem(guid);
			if (m_spListItem == null && m_fGetListItemFromStoreIfNull)
			{
				m_spListItem = cListChange.List.Search_GetItemByUniqueId(guid, false);
			}
			if (m_spListItem != null)
			{
				string text = cListChange.List.RootFolder.ServerRelativeUrl.ToString();
				string text2 = ((SPItem)m_spListItem)["FileRef"].ToString();
				m_strUrl = text2.Substring(1 + text.Length);
			}
		}
		catch (FileNotFoundException)
		{
			m_spListItem = null;
		}
		catch (ArgumentException)
		{
			m_spListItem = null;
		}
	}

	internal override void ProcessChange(SPChangeType spChangeType, DateTime changeTime)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Invalid comparison between Unknown and I4
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Expected O, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		ChangeType changeType = m_ChangeType;
		base.ProcessChange(spChangeType, changeTime);
		if (m_ChangeType == changeType)
		{
			return;
		}
		m_strId = m_ID;
		if (m_ChangeType == ChangeType.Delete)
		{
			return;
		}
		CListChange cListChange = (CListChange)m_ParentChange;
		string text = cListChange.List.RootFolder.ServerRelativeUrl.ToString();
		string text2 = string.Empty;
		bool flag = !SPKillSwitch.IsActivated(PreventThrowingForNullItemsKillSwitch, "06/14/2017", "SNAP_SearchCrawl");
		int num = -1;
		num = ((!flag) ? m_strUrl.LastIndexOf('/') : ((m_strUrl != null) ? m_strUrl.LastIndexOf('/') : (-1)));
		if (num != -1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			text2 = m_strUrl.Substring(0, num);
			string text3 = text.Substring(1) + "/" + text2;
			SPQuery val = new SPQuery();
			stringBuilder.Append("<Where>");
			stringBuilder.Append("<Eq><FieldRef Name=\"FileRef\"/><Value Type=\"Text\">");
			stringBuilder.Append(text3);
			stringBuilder.Append("</Value></Eq>");
			stringBuilder.Append("</Where>");
			val.RowLimit = 1u;
			val.ViewFields = string.Empty;
			val.QueryThrottleMode = (SPQueryThrottleOption)1;
			val.Query = stringBuilder.ToString();
			val.QueryOpt = (SPQueryOpt)320;
			if (base.SchemaVersion >= SchemaVersion.O15)
			{
				val.ExpandUserField = true;
			}
			val.ViewAttributes = "Scope=\"RecursiveAll\" ";
			if (SPMeeting.IsMeetingWorkspaceWeb(cListChange.List.ParentWeb))
			{
				val.ViewAttributes += " IncludeRootFolder=\"TRUE\" ";
			}
			val.DatesInUtc = true;
			SPListItemCollection items = cListChange.List.GetItems(val);
			if (((SPBaseCollection)items).Count == 0)
			{
				ULS.SendTraceTag(1667642484u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Could not get CItemChange parentId for {0}.", new object[1] { text3 });
				m_strParentId = cListChange.ID + "_";
			}
			else
			{
				m_strParentId = new Guid(((SPItem)items[0])["UniqueId"].ToString()).ToString("B");
			}
		}
		else
		{
			m_strParentId = cListChange.ID + "_";
		}
		m_strServerUrl = m_ParentChange.ServerUrl;
		m_siteSubscriptionId = ((cListChange.List.ParentWeb.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(cListChange.List.ParentWeb.Site.SiteSubscription.Id) : Guid.Empty);
		if (flag && (!flag || m_spListItem == null))
		{
			return;
		}
		bool flag2 = ((SPItem)m_spListItem)["FSObjType"].ToString() == "1";
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append(cListChange.InternalUrl);
		stringBuilder2.Append("folderurl=");
		if (flag2)
		{
			stringBuilder2.Append(m_strUrl);
			stringBuilder2.Append("/?/itemid=");
			stringBuilder2.Append(((SPItem)m_spListItem)["ID"].ToString());
		}
		else
		{
			stringBuilder2.Append(text2);
			stringBuilder2.Append("/itemid=");
			stringBuilder2.Append(((SPItem)m_spListItem)["ID"].ToString());
		}
		m_strInternalUrl = stringBuilder2.ToString();
		if (flag2 || (int)cListChange.List.BaseType == 1)
		{
			m_strDisplayUrl = ((SPItem)m_spListItem)["FileRef"].ToString();
		}
		else
		{
			stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(SiteDataImpl.GetDefaultViewItemUrl(cListChange.List));
			stringBuilder2.Append("?ID=");
			stringBuilder2.Append(((SPItem)m_spListItem)["ID"].ToString());
			m_strDisplayUrl = stringBuilder2.ToString();
		}
		try
		{
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				XmlHelperFlags val3 = (XmlHelperFlags)1600;
				val3 = XmlHelperFlagsExtensions.SetFlag(val3, (XmlHelperFlags)32, base.SchemaVersion >= SchemaVersion.O15);
				val3 = XmlHelperFlagsExtensions.SetFlag(val3, (XmlHelperFlags)128, m_removeInvalidXmlChars);
				m_listItemXml = m_spListItem.GetXmlInternal(val3);
				if (!base.IgnoreSecurityIfInherit || HasUniqueRoleAssignments(cListChange.List, m_spListItem))
				{
					m_permxml = ((SPSecurableObject)m_spListItem).RoleAssignments.GetXml((GetXmlFlags)1);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch
		{
			if (m_listItemXml != null)
			{
				m_listItemXml.Dispose();
			}
			if (m_permxml != null)
			{
				m_permxml.Dispose();
			}
			throw;
		}
	}

	private bool HasUniqueRoleAssignments(SPList list, SPListItem item)
	{
		string text = (string)((SPItem)item)["ScopeId"];
		if (!string.IsNullOrEmpty(text) && ((SPSecurableObject)list).SecurableObjectImpl.ScopeId == new Guid(text))
		{
			return false;
		}
		return ((SPSecurableObject)item).HasUniqueRoleAssignments;
	}

	internal override void WriteChanges(XmlTextWriter w)
	{
		w.WriteStartElement(s_SPListItem);
		base.WriteChanges(w);
		if (m_strUrl != null)
		{
			w.WriteAttributeString(s_URL, m_strUrl);
		}
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
		if (m_spListItem != null)
		{
			int num = 0;
			if (m_listItemXml != null)
			{
				num += ((SPChunkedArrayList<char>)(object)m_listItemXml).Length;
			}
			if (m_permxml != null)
			{
				num += ((SPChunkedArrayList<char>)(object)m_permxml).Length;
			}
			if (m_iMaxItemSizeInKB == int.MaxValue || num / 1024 <= m_iMaxItemSizeInKB)
			{
				w.WriteStartElement(s_ListItem);
				if (m_listItemXml != null)
				{
					try
					{
						m_listItemXml.WriteRaw((XmlWriter)w);
					}
					finally
					{
						m_listItemXml.Dispose();
						m_listItemXml = null;
					}
				}
				if (m_permxml != null)
				{
					try
					{
						m_permxml.WriteRaw((XmlWriter)w);
					}
					finally
					{
						m_permxml.Dispose();
						m_permxml = null;
					}
				}
				w.WriteEndElement();
			}
		}
		w.WriteEndElement();
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
	}
}
