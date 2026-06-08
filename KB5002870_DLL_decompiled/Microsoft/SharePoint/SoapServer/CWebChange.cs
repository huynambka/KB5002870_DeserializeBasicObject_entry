using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.SoapServer;

internal class CWebChange : CChange
{
	private static readonly Guid DenyPermissionMaskKillSwitch = new Guid("67007197-6249-483e-a51f-52ba251f9ad0");

	private SPWeb m_spWeb;

	private static string s_SPWeb = "SPWeb";

	private bool m_bInitAttempted;

	private SPChangeToken m_currentToken;

	internal SPWeb Web => m_spWeb;

	internal override bool IgnoreChildren
	{
		get
		{
			if (!m_fIgnoreChildren)
			{
				return m_spWeb == null;
			}
			return true;
		}
	}

	internal override SPChangeToken CurrentChangeToken
	{
		get
		{
			if (m_currentToken == (SPChangeToken)null)
			{
				m_currentToken = m_spWeb.CurrentChangeToken;
			}
			return m_currentToken;
		}
	}

	internal CWebChange(CChange parentChange, string strID, bool fDeleteEvent)
		: base(parentChange, strID)
	{
		if (!fDeleteEvent)
		{
			CheckDB();
		}
	}

	internal override SPChangeCollection GetChanges(SPChangeToken start, SPChangeToken end, long numChanges)
	{
		return m_spWeb.GetChanges(start, end, true, numChanges);
	}

	internal void CheckDB()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I8
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I8
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I8
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I8
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I8
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Invalid comparison between Unknown and I8
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Invalid comparison between Unknown and I8
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I8
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Invalid comparison between Unknown and I8
		if (m_bInitAttempted)
		{
			return;
		}
		m_bInitAttempted = true;
		CSiteChange cSiteChange = m_ParentChange as CSiteChange;
		try
		{
			m_spWeb = cSiteChange.OpenSPWeb(new Guid(cSiteChange.ID), new Guid(m_ID));
			if (!SPKillSwitch.IsActivated(DenyPermissionMaskKillSwitch, "11/18/2016", "SNAP_SearchCrawl") && ((long)(Web.Site.DenyPermissionsMask & 1) == 1 || (long)(Web.Site.DenyPermissionsMask & 0x20) == 32 || (long)(Web.Site.DenyPermissionsMask & 0x40) == 64 || (long)(Web.Site.DenyPermissionsMask & 0x1000) == 4096 || (long)(Web.Site.DenyPermissionsMask & 0x10000) == 65536 || (long)(Web.Site.DenyPermissionsMask & 0x20000) == 131072 || (long)(Web.Site.DenyPermissionsMask & 0x200000) == 2097152 || (long)(Web.Site.DenyPermissionsMask & 0x4000000) == 67108864 || (long)(Web.Site.DenyPermissionsMask & 0x8000000) == 134217728))
			{
				throw new UnauthorizedAccessException();
			}
			m_spWeb.SetMondoProcHint(16384);
			if (m_spWeb.Title == null)
			{
				throw new FileNotFoundException();
			}
		}
		catch (FileNotFoundException)
		{
			m_spWeb = null;
			return;
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(20760772u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "CWebChange: CheckDB: Unauthorized! SiteId: {0} and WebId: {1}. Error: {2}", new object[3] { cSiteChange.ID, m_ID, ex2.Message });
			m_spWeb = null;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(cSiteChange.InternalUrl);
		stringBuilder.Append("weburl=");
		if (Web.ServerRelativeUrl.Length > Web.Site.ServerRelativeUrl.Length)
		{
			string text = Web.ServerRelativeUrl.Substring(Web.Site.ServerRelativeUrl.Length);
			if (!string.IsNullOrEmpty(text) && text[0] == '/')
			{
				text = text.Substring(1);
			}
			stringBuilder.Append(text);
		}
		stringBuilder.Append("/webid=");
		stringBuilder.Append(Web.ID.ToString("B"));
		stringBuilder.Append('/');
		m_strInternalUrl = stringBuilder.ToString();
		m_strDisplayUrl = Web.ServerRelativeUrl;
		m_strServerUrl = m_ParentChange.ServerUrl;
		m_crc32 = SiteDataImpl.GetCRC(Web);
	}

	internal override void ProcessChange(SPChangeType spChangeType, DateTime changeTime)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ChangeType changeType = m_ChangeType;
		base.ProcessChange(spChangeType, changeTime);
		if (m_ChangeType == changeType)
		{
			return;
		}
		m_strId = m_ID;
		if (m_ChangeType != ChangeType.Delete)
		{
			if (Web.ServerRelativeUrl.Length == Web.Site.ServerRelativeUrl.Length)
			{
				m_strParentId = Web.Site.ID.ToString("B");
			}
			else
			{
				m_strParentId = Web.ParentWeb.ID.ToString("B");
			}
			m_siteSubscriptionId = ((Web.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(Web.Site.SiteSubscription.Id) : Guid.Empty);
		}
	}

	internal CListChange GetList(string strID, bool fDeleteEvent, Dictionary<string, Dictionary<int, CChange>> listToItemIdDict)
	{
		CListChange retrVal = null;
		if (CChange.TryGetChangeAs<CListChange>(m_dtChildren, strID, out retrVal))
		{
			retrVal.CheckDB();
		}
		else
		{
			retrVal = new CListChange(this, strID, fDeleteEvent, listToItemIdDict);
			m_dtChildren.Add(retrVal.ID, retrVal);
		}
		return retrVal;
	}

	internal CFPChange GetFPChange(string strID, bool fIsFolder, bool fDeleteEvent)
	{
		CFPChange retrVal = null;
		if (CChange.TryGetChangeAs<CFPChange>(m_dtChildren, strID, out retrVal))
		{
			retrVal.CheckDB(fIsFolder);
		}
		else
		{
			retrVal = new CFPChange(this, strID, fIsFolder, fDeleteEvent);
			m_dtChildren.Add(retrVal.ID, retrVal);
		}
		return retrVal;
	}

	internal override void WriteChanges(XmlTextWriter w)
	{
		w.WriteStartElement(s_SPWeb);
		base.WriteChanges(w);
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
		try
		{
			if (m_spWeb != null && base.GetMetadata)
			{
				SiteDataImpl.ExecuteXmlWriteWithRollback(w, delegate(XmlTextWriter writer)
				{
					m_siteDataImpl.GetWebXml(writer, m_spWeb, fEnumerate: false, base.IgnoreSecurityIfInherit);
				});
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			string text = "Exception writing XML for web ID = " + m_spWeb.ID.ToString("B") + " " + ex2.Message;
			w.WriteStartElement(CChange.s_Web);
			w.WriteStartElement(CChange.s_Exception);
			w.WriteAttributeString(CChange.s_ExMessage, text);
			ULS.SendTraceTag(959474022u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "{0}", new object[1] { text });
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
