using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

internal class CFPChange : CChange
{
	private string m_strUrl;

	private SPFolder m_spFolder;

	private SPFile m_spFile;

	private bool m_fIsFolder;

	private bool m_bInitAttempted;

	private static string s_SPFolder = "SPFolder";

	private static string s_SPFile = "SPFile";

	private static string s_URL = "Url";

	internal SPFolder Folder => m_spFolder;

	internal SPFile File => m_spFile;

	internal CFPChange(CChange parentChange, string strID, bool fIsFolder, bool fDeleteEvent)
		: base(parentChange, strID)
	{
		if (!fDeleteEvent)
		{
			CheckDB(fIsFolder);
		}
	}

	internal void CheckDB(bool fIsFolder)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		if (m_bInitAttempted)
		{
			return;
		}
		m_bInitAttempted = true;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			CWebChange cWebChange = m_ParentChange as CWebChange;
			if (fIsFolder)
			{
				m_fIsFolder = true;
				m_spFolder = cWebChange.Web.GetFolder(new Guid(m_ID));
				m_strUrl = m_spFolder.Url;
			}
			else
			{
				m_fIsFolder = false;
				m_spFile = cWebChange.Web.GetFile(new Guid(m_ID));
				m_strUrl = m_spFile.Url;
			}
			if (!string.IsNullOrEmpty(m_strUrl) && m_strUrl[0] == '/')
			{
				m_strUrl = m_strUrl.Substring(1);
			}
		}
		catch (FileNotFoundException)
		{
			m_spFolder = null;
			m_spFile = null;
		}
		catch (UnauthorizedAccessException)
		{
			m_spFolder = null;
			m_spFile = null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (fIsFolder && m_spFolder != null && SiteDataImpl.IsFolderExcluded(m_spFolder))
		{
			m_spFolder = null;
			m_spFile = null;
		}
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
			CWebChange cWebChange = m_ParentChange as CWebChange;
			string text = string.Empty;
			int num = m_strUrl.LastIndexOf('/');
			if (num != -1)
			{
				text = m_strUrl.Substring(0, num);
				SPFolder folder = cWebChange.Web.GetFolder(text);
				m_strParentId = folder.UniqueId.ToString("B");
			}
			else
			{
				m_strParentId = cWebChange.Web.ID.ToString("B");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(cWebChange.InternalUrl);
			stringBuilder.Append("fpfolder=");
			if (m_fIsFolder)
			{
				stringBuilder.Append(m_strUrl);
				stringBuilder.Append('/');
			}
			else
			{
				string value = ((num == -1) ? m_strUrl : m_strUrl.Substring(1 + num));
				stringBuilder.Append(text);
				stringBuilder.Append("/fpitemid=");
				stringBuilder.Append(value);
			}
			m_strInternalUrl = stringBuilder.ToString();
			m_strDisplayUrl = m_strUrl;
			m_strServerUrl = m_ParentChange.ServerUrl;
			m_siteSubscriptionId = ((cWebChange.Web.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(cWebChange.Web.Site.SiteSubscription.Id) : Guid.Empty);
		}
	}

	internal override void WriteChanges(XmlTextWriter w)
	{
		if (m_fIsFolder)
		{
			w.WriteStartElement(s_SPFolder);
		}
		else
		{
			w.WriteStartElement(s_SPFile);
		}
		base.WriteChanges(w);
		if (m_strUrl != null)
		{
			w.WriteAttributeString(s_URL, m_strUrl);
		}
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
