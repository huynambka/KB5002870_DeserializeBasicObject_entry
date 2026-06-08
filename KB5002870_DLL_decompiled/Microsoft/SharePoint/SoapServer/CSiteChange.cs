using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class CSiteChange : CChange, IDisposable
{
	private SPSite m_spSite;

	private bool m_createdSite;

	private SPUrlZone m_urlZone;

	private List<SPChangeMessage> m_Messages = new List<SPChangeMessage>();

	private Dictionary<Guid, string> m_webIdToUrl = new Dictionary<Guid, string>();

	private bool m_bInitAttempted;

	private SPChangeToken m_changeToken;

	private static string s_SPSite = "SPSite";

	private bool m_IsDeletedForMigration;

	internal List<SPChangeMessage> Messages => m_Messages;

	internal override SPChangeToken CurrentChangeToken
	{
		get
		{
			if (m_changeToken == (SPChangeToken)null)
			{
				m_changeToken = m_spSite.CurrentChangeToken;
			}
			return m_changeToken;
		}
	}

	internal SPSite Site => m_spSite;

	internal override bool IgnoreChildren
	{
		get
		{
			if (!m_fIgnoreChildren)
			{
				return m_spSite == null;
			}
			return true;
		}
	}

	internal CSiteChange(CChange parentChange, string strID, bool fDeleteEvent, SPChangeToken changeToken, SPUrlZone urlZone)
		: base(parentChange, strID)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		m_urlZone = urlZone;
		m_changeToken = changeToken;
		if (!fDeleteEvent && strID != Guid.Empty.ToString("B"))
		{
			CheckDB();
		}
	}

	public void Dispose()
	{
		if (m_spSite != null && m_createdSite)
		{
			m_spSite.Close();
		}
		m_spSite = null;
	}

	internal void CheckDB()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		if (m_bInitAttempted)
		{
			return;
		}
		m_bInitAttempted = true;
		try
		{
			Guid guid = new Guid(m_ID);
			if (base.ChangeType == ChangeType.RenameMove)
			{
				SPSite.InvalidateCacheEntry(new Uri(m_strServerUrl), guid);
			}
			bool flag = true;
			if (SPKillSwitch.IsActivated(new Guid("D0EE9BA4-61E3-45C0-B203-3CCFF3AF32BD"), "2018/03/05", "ReadOnlyIntentForcedForSearch"))
			{
				flag = false;
			}
			ULS.SendTraceTag(24150284u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "The spsite will be opened with readonlyintent ({0})", new object[1] { flag });
			m_spSite = new SPSite(guid, m_urlZone, SPSecurity.GetDefaultUserToken(), flag);
			m_createdSite = true;
		}
		catch (FileNotFoundException)
		{
			m_spSite = null;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("/siteurl=");
		stringBuilder.Append(Site.ServerRelativeUrl.Substring(1));
		stringBuilder.Append("/siteid=");
		stringBuilder.Append(Site.ID.ToString("B"));
		stringBuilder.Append('/');
		m_strInternalUrl = stringBuilder.ToString();
		m_strDisplayUrl = Site.ServerRelativeUrl;
		Uri uri = new Uri(Site.Url);
		m_strServerUrl = uri.GetLeftPart(UriPartial.Authority);
	}

	internal override SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, long numChanges)
	{
		return m_spSite.GetChanges(changeToken, changeTokenEnd, true, numChanges, true);
	}

	internal override void ProcessChange(SPChangeType spChangeType, DateTime changeTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ProcessChange(spChangeType, changeTime, false);
	}

	internal void ProcessChange(SPChangeType spChangeType, DateTime changeTime, bool? IsDeletedForMigration)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ChangeType changeType = m_ChangeType;
		m_IsDeletedForMigration = IsDeletedForMigration == true;
		base.ProcessChange(spChangeType, changeTime);
		if (m_ChangeType != changeType)
		{
			m_strId = m_ID;
			if (m_ChangeType != ChangeType.Delete)
			{
				m_strParentId = base.ParentChange.ID;
			}
			if (base.ChangeType == ChangeType.RenameMove)
			{
				m_bInitAttempted = false;
				CheckDB();
			}
			m_siteSubscriptionId = ((Site != null && Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(Site.SiteSubscription.Id) : Guid.Empty);
		}
	}

	internal SPWeb OpenSPWeb(Guid gSiteId, Guid gWebId)
	{
		string value = null;
		if (!m_webIdToUrl.TryGetValue(gWebId, out value))
		{
			SPSqlCommand val = SPStoredProceduresContent.proc_GetWebUrlFromId((Guid?)gSiteId, (Guid?)gWebId);
			try
			{
				using SqlDataReader sqlDataReader = m_spSite.SqlSession.ExecuteReader(SPSqlCommand.op_Implicit(val));
				if (sqlDataReader.Read())
				{
					value = "/" + sqlDataReader.GetString(0);
					m_webIdToUrl.Add(gWebId, value);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (value == null)
		{
			ULS.SendTraceTag(1667642481u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Could not get web URL for web Id {0}", new object[1] { gWebId });
			throw new FileNotFoundException();
		}
		return m_spSite.OpenWeb(value);
	}

	internal CWebChange GetWeb(string strID, bool fDeleteEvent)
	{
		CWebChange retrVal = null;
		if (CChange.TryGetChangeAs<CWebChange>(m_dtChildren, strID, out retrVal))
		{
			retrVal.CheckDB();
		}
		else
		{
			retrVal = new CWebChange(this, strID, fDeleteEvent);
			m_dtChildren.Add(retrVal.ID, retrVal);
		}
		return retrVal;
	}

	internal override void WriteChanges(XmlTextWriter w)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		w.WriteStartElement(s_SPSite);
		base.WriteChanges(w);
		if (base.SchemaVersion >= SchemaVersion.O15)
		{
			if (m_ChangeType == ChangeType.Unchanged)
			{
				w.WriteAttributeString(CChange.s_Id, base.ID);
			}
			if (m_ChangeType == ChangeType.Delete)
			{
				w.WriteAttributeString(CChange.s_IsDeletedForMigration, m_IsDeletedForMigration.ToString());
			}
		}
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
		w.WriteStartElement(CChange.s_Messages);
		foreach (SPChangeMessage message in m_Messages)
		{
			if (message.m_ex == null)
			{
				continue;
			}
			w.WriteStartElement(CChange.s_Message);
			w.WriteAttributeString(CChange.s_ChangeToken, ((object)message.m_token).ToString());
			w.WriteAttributeString(CChange.s_ChangeObject, message.m_changeObjectType.ToString());
			w.WriteAttributeString(CChange.s_ChangeType, Enum.GetName(typeof(SPChangeType), message.m_changeType));
			w.WriteStartElement(CChange.s_Exception);
			w.WriteString(message.m_ex.Message);
			w.WriteEndElement();
			if (base.SchemaVersion == SchemaVersion.O12)
			{
				w.WriteRaw(Environment.NewLine);
			}
			if (message.m_changeInfoAttribValues.Count > 0)
			{
				w.WriteStartElement(CChange.s_ChangeInfo);
				for (int i = 0; i < message.m_changeInfoAttribValues.Count; i++)
				{
					w.WriteAttributeString(message.m_changeInfoAttribNames[i], message.m_changeInfoAttribValues[i]);
				}
				w.WriteEndElement();
				if (base.SchemaVersion == SchemaVersion.O12)
				{
					w.WriteRaw(Environment.NewLine);
				}
			}
			w.WriteEndElement();
			if (base.SchemaVersion == SchemaVersion.O12)
			{
				w.WriteRaw(Environment.NewLine);
			}
		}
		w.WriteEndElement();
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
		try
		{
			if (m_spSite != null && base.GetMetadata)
			{
				SiteDataImpl.ExecuteXmlWriteWithRollback(w, delegate(XmlTextWriter writer)
				{
					m_siteDataImpl.GetSiteXml(writer, m_spSite, fEnumerate: false, m_changeToken, base.IgnoreSecurityIfInherit);
				});
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			string text = "Exception writing XML for site ID = " + m_spSite.ID.ToString("B") + " " + ex2.Message;
			w.WriteStartElement(CChange.s_Site);
			w.WriteStartElement(CChange.s_Exception);
			w.WriteAttributeString(CChange.s_ExMessage, text);
			ULS.SendTraceTag(1635149881u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "{0}", new object[1] { text });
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
		base.RefreshCacheChildren(listToItemIdDict);
	}
}
