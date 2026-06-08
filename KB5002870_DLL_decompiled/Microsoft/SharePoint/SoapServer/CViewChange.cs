using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

internal class CViewChange : CChange
{
	private SPView m_spView;

	private bool m_bInitAttempted;

	private static string s_SPView = "SPView";

	internal SPView View => m_spView;

	internal override bool IgnoreChildren
	{
		get
		{
			if (!m_fIgnoreChildren)
			{
				return m_spView == null;
			}
			return true;
		}
	}

	internal CViewChange(CChange parentChange, string strID, bool fDeleteEvent)
		: base(parentChange, strID)
	{
		if (!fDeleteEvent)
		{
			CheckDB();
		}
	}

	internal void CheckDB()
	{
		//IL_0056: Expected O, but got Unknown
		if (m_bInitAttempted)
		{
			return;
		}
		m_bInitAttempted = true;
		CListChange cListChange = (CListChange)m_ParentChange;
		try
		{
			m_spView = cListChange.List.Views[new Guid(m_ID)];
		}
		catch (FileNotFoundException)
		{
			m_spView = null;
			return;
		}
		catch (ArgumentException)
		{
			m_spView = null;
			return;
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			if (ex4.ErrorCode == -2130575320)
			{
				m_spView = null;
				return;
			}
			throw;
		}
		if (SiteDataImpl.IsViewExcluded(m_spView))
		{
			m_spView = null;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(cListChange.InternalUrl);
		stringBuilder.Append("viewid=");
		stringBuilder.Append(m_spView.ID.ToString("B"));
		stringBuilder.Append('/');
		m_strInternalUrl = stringBuilder.ToString();
		m_strDisplayUrl = m_spView.ServerRelativeUrl;
		m_strServerUrl = m_ParentChange.ServerUrl;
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
				m_strParentId = View.ParentList.ID.ToString("B");
				m_siteSubscriptionId = ((View.ParentList.ParentWeb.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(View.ParentList.ParentWeb.Site.SiteSubscription.Id) : Guid.Empty);
			}
		}
	}

	internal override void WriteChanges(XmlTextWriter w)
	{
		w.WriteStartElement(s_SPView);
		base.WriteChanges(w);
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
		w.WriteEndElement();
		if (base.SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(Environment.NewLine);
		}
	}
}
