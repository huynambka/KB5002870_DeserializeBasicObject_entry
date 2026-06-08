using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.SoapServer;

internal class CContentDatabaseChange : CChange, IDisposable
{
	private static string s_SPContentDatabase = "SPContentDatabase";

	private SPContentDatabase m_ContentDb;

	private SPChangeToken m_changeToken;

	private SPUrlZone m_urlZone;

	private bool m_readOnlyIntent;

	internal override SPChangeToken CurrentChangeToken
	{
		get
		{
			if (m_changeToken == (SPChangeToken)null)
			{
				m_changeToken = m_ContentDb.LatestChangeToken(m_readOnlyIntent);
			}
			return m_changeToken;
		}
	}

	internal CContentDatabaseChange(SPContentDatabase contentDb, SPUrlZone urlZone, SiteDataImpl siteData)
		: base(null, ((SPPersistedObject)contentDb).Id.ToString("B"), siteData)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		m_ContentDb = contentDb;
		m_urlZone = urlZone;
		m_strId = m_ID;
		Uri contextUri = SPAlternateUrl.ContextUri;
		int num = ((!(contextUri.Scheme == Uri.UriSchemeHttps)) ? 80 : 443);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(contextUri.Scheme);
		stringBuilder.Append("://");
		stringBuilder.Append(contextUri.Host);
		if (contextUri.Port != num)
		{
			stringBuilder.Append(":");
			stringBuilder.Append(contextUri.Port);
		}
		m_strDisplayUrl = stringBuilder.ToString();
		stringBuilder.Length = 0;
		stringBuilder.Append("/contentdbid=");
		stringBuilder.Append(m_strId);
		m_strInternalUrl = stringBuilder.ToString();
		m_strServerUrl = m_strDisplayUrl;
		m_readOnlyIntent = true;
		if (SPKillSwitch.IsActivated(new Guid("2026708B-C5BA-43A9-871B-E75E0EC0000C"), "2018/03/05", "CheckReadOnlyIntentForSearch"))
		{
			m_readOnlyIntent = false;
		}
	}

	public void Dispose()
	{
		foreach (CChange value in m_dtChildren.Values)
		{
			if (value is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	internal override SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, long numChanges)
	{
		ULS.SendTraceTag(36499490u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "GetChanges will be called with readonlyintent ({0})", new object[1] { m_readOnlyIntent });
		return m_ContentDb.GetChanges(changeToken, changeTokenEnd, true, numChanges, true, m_readOnlyIntent);
	}

	internal CSiteChange GetSite(string strID, bool fDeleteEvent)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		CSiteChange retrVal = null;
		if (CChange.TryGetChangeAs<CSiteChange>(m_dtChildren, strID, out retrVal))
		{
			retrVal.CheckDB();
		}
		else
		{
			retrVal = new CSiteChange(this, strID, fDeleteEvent, m_changeToken, m_urlZone);
			m_dtChildren.Add(retrVal.ID, retrVal);
		}
		return retrVal;
	}

	internal override void WriteChanges(XmlTextWriter w)
	{
		w.WriteStartElement(s_SPContentDatabase);
		base.WriteChanges(w);
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
		try
		{
			if ((SPPersistedObject)(object)m_ContentDb != (SPPersistedObject)null && base.GetMetadata)
			{
				SiteDataImpl.ExecuteXmlWriteWithRollback(w, delegate(XmlTextWriter writer)
				{
					SiteDataImpl.GetContentDatabaseXml(writer, m_ContentDb, fEnumerate: false, (SPUrlZone)0, m_changeToken);
				});
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			string text = "Exception writing XML for contentDB ID = " + ((SPPersistedObject)m_ContentDb).Id.ToString("B") + " " + ex2.Message;
			w.WriteStartElement(SiteDataImpl.s_ContentDatabase);
			w.WriteStartElement(CChange.s_Exception);
			w.WriteAttributeString(CChange.s_ExMessage, text);
			ULS.SendTraceTag(959474021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "{0}", new object[1] { text });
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
