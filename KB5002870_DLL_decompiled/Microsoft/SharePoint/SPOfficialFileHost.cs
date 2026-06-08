using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPOfficialFileHost : SPAutoSerializingObject
{
	private const string propRoot = "root";

	private const string propOfficialFileName = "name";

	private const string propOfficialFileUrl = "url";

	private const string propOfficialFileId = "id";

	private const string propOfficialAction = "act";

	private const string propShow = "show";

	private const string propExplanation = "exp";

	private const string webserviceUrl = "/_vti_bin/officialfile.asmx";

	private const string webServiceExtn = ".asmx";

	[Persisted]
	private string m_OfficialFileName = string.Empty;

	[Persisted]
	private string m_OfficialFileUrl = string.Empty;

	[Persisted]
	private bool m_ShowOnSendToSubMenu;

	[Persisted]
	private string m_Explanation = string.Empty;

	[Persisted]
	private SPOfficialFileAction m_action;

	[Persisted]
	private string m_UniqueId = string.Empty;

	public string OfficialFileName
	{
		get
		{
			return m_OfficialFileName;
		}
		set
		{
			m_OfficialFileName = value;
		}
	}

	public Uri OfficialFileUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_OfficialFileUrl))
			{
				return null;
			}
			return new Uri(m_OfficialFileUrl);
		}
		set
		{
			if (value != null)
			{
				m_OfficialFileUrl = ConvertToServiceUrl(value.AbsoluteUri);
			}
			else
			{
				m_OfficialFileUrl = string.Empty;
			}
		}
	}

	public bool ShowOnSendToMenu
	{
		get
		{
			return m_ShowOnSendToSubMenu;
		}
		set
		{
			m_ShowOnSendToSubMenu = value;
		}
	}

	public string Explanation
	{
		get
		{
			return m_Explanation;
		}
		set
		{
			m_Explanation = value;
		}
	}

	public SPOfficialFileAction Action
	{
		get
		{
			return m_action;
		}
		set
		{
			m_action = value;
		}
	}

	public Guid UniqueId
	{
		get
		{
			if (string.IsNullOrEmpty(m_UniqueId))
			{
				return Guid.Empty;
			}
			return new Guid(m_UniqueId);
		}
	}

	public SPOfficialFileHost()
	{
		m_UniqueId = Guid.NewGuid().ToString();
	}

	public SPOfficialFileHost(bool bCreateUniqueId)
	{
		if (bCreateUniqueId)
		{
			m_UniqueId = Guid.NewGuid().ToString();
		}
	}

	internal SPOfficialFileHost(string serializedHost)
	{
		if (string.IsNullOrEmpty(serializedHost))
		{
			return;
		}
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(serializedHost));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read() && !xmlTextReader.EOF)
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element)
			{
				switch (xmlTextReader.LocalName)
				{
				case "name":
					m_OfficialFileName = xmlTextReader.ReadString();
					break;
				case "url":
					m_OfficialFileUrl = xmlTextReader.ReadString();
					break;
				case "id":
					m_UniqueId = xmlTextReader.ReadString();
					break;
				case "act":
					m_action = GetActionFromString(xmlTextReader.ReadString());
					break;
				case "show":
					m_ShowOnSendToSubMenu = bool.Parse(xmlTextReader.ReadString());
					break;
				case "exp":
					m_Explanation = xmlTextReader.ReadString();
					break;
				}
			}
		}
	}

	public void CopyFrom(SPOfficialFileHost srcHost)
	{
		if (srcHost != null)
		{
			OfficialFileName = srcHost.OfficialFileName;
			OfficialFileUrl = srcHost.OfficialFileUrl;
			ShowOnSendToMenu = srcHost.ShowOnSendToMenu;
			Explanation = srcHost.Explanation;
			Action = srcHost.Action;
		}
	}

	internal static string ConvertToServiceUrl(string officialFileUrl)
	{
		if (string.IsNullOrEmpty(officialFileUrl))
		{
			return string.Empty;
		}
		string result = officialFileUrl;
		if (!officialFileUrl.EndsWith(".asmx", StringComparison.OrdinalIgnoreCase))
		{
			result = SPUrlUtility.CombineUrl(officialFileUrl, "/_vti_bin/officialfile.asmx");
		}
		return result;
	}

	internal string SerializeHost()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
		{
			xmlTextWriter.WriteStartElement("root");
			xmlTextWriter.WriteElementString("name", m_OfficialFileName);
			xmlTextWriter.WriteElementString("url", m_OfficialFileUrl);
			xmlTextWriter.WriteElementString("id", m_UniqueId);
			xmlTextWriter.WriteElementString("act", OfficialFile.OfficialFileActionAsString[(int)m_action]);
			xmlTextWriter.WriteElementString("show", m_ShowOnSendToSubMenu.ToString());
			xmlTextWriter.WriteElementString("exp", m_Explanation);
			xmlTextWriter.WriteEndElement();
		}
		return stringWriter.ToString();
	}

	private static SPOfficialFileAction GetActionFromString(string action)
	{
		if (string.IsNullOrEmpty(action))
		{
			return SPOfficialFileAction.Copy;
		}
		return action switch
		{
			"Copy" => SPOfficialFileAction.Copy, 
			"Move" => SPOfficialFileAction.Move, 
			"Link" => SPOfficialFileAction.Link, 
			_ => SPOfficialFileAction.Copy, 
		};
	}

	public static SPOfficialFileHost GetHostById(SPSite site, Guid id)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPOfficialFileHost sPOfficialFileHost = OfficialFile.FindOfficialFileTarget(site.WebApplication.OfficialFileHosts, id);
		if (sPOfficialFileHost == null && site.SiteSubscription != null)
		{
			SPServiceContext context = SPServiceContext.GetContext(site);
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
			if (settings != null)
			{
				string subscriptionConnectionsString = SubscriptionSendToConnectionsCache.GetSubscriptionConnectionsString(settings);
				Collection<SPOfficialFileHost> collection = OfficialFile.DeserializeConnections(subscriptionConnectionsString);
				if (collection != null && collection.Count > 0)
				{
					sPOfficialFileHost = OfficialFile.FindOfficialFileTarget(collection, id);
				}
			}
		}
		return sPOfficialFileHost;
	}

	public OfficialFileResult PrepareForSubmission(SPFile file, SPOfficialFileSubmissionMode submissionMode, out string strAdditionalInfo)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		OfficialFileResult result = OfficialFileResult.Success;
		SPWeb web = file.Web;
		int maximumFileSize = web.Site.WebApplication.MaximumFileSize;
		maximumFileSize = ((maximumFileSize > 2047) ? int.MaxValue : (maximumFileSize * 1048576));
		bool flag = Action == SPOfficialFileAction.Copy;
		if (file.CheckOutType != SPFile.SPCheckOutType.None && ((submissionMode != SPOfficialFileSubmissionMode.ExpirationPolicy && !flag) || !file.CheckedOutByUser.Sid.Equals(web.Site.SystemAccount.Sid, StringComparison.OrdinalIgnoreCase)))
		{
			result = OfficialFileResult.FileCheckedOut;
			strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionFileCheckedOut");
		}
		else if (file.Length > maximumFileSize)
		{
			result = OfficialFileResult.FileRejected;
			strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionTooBig");
		}
		else
		{
			strAdditionalInfo = null;
		}
		return result;
	}

	public List<RecordsRepositoryProperty> GetPropertiesForSubmission(SPListItem item, bool bIncludeAuditHistory, bool? bUseFieldGuid)
	{
		return GetPropertiesForSubmission(item, Action, bIncludeAuditHistory, bUseFieldGuid);
	}

	public static List<RecordsRepositoryProperty> GetPropertiesForSubmission(SPListItem item, SPOfficialFileAction action, bool bIncludeAuditHistory, bool? bUseFieldGuid)
	{
		return OfficialFile.RgofpFromListItem(item, action, bIncludeAuditHistory, bUseFieldGuid);
	}

	public string RunStandardPostProcessor(SPFile file, SPOfficialFileSubmissionMode submissionMode, string submitter, XmlDocument submissionResult)
	{
		return OfficialFile.DefaultPostProcessor(file, this, submitter, submissionMode, submissionResult);
	}

	public OfficialFileResult RunPostProcessing(string resultXmlFragment, SPFile.CustomFileSubmissionPostProcessing customProcessor, out string strAdditionalInfo)
	{
		strAdditionalInfo = string.Empty;
		if (!string.IsNullOrEmpty(resultXmlFragment))
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<root>" + resultXmlFragment + "</root>");
			OfficialFileResult officialFileResult = OfficialFile.ProcessSubmissionResult(xmlDocument, out strAdditionalInfo);
			if (officialFileResult == OfficialFileResult.Success || officialFileResult == OfficialFileResult.MoreInformation)
			{
				customProcessor?.Invoke(xmlDocument);
			}
			return officialFileResult;
		}
		return OfficialFileResult.UnknownError;
	}

	public OfficialFileResult RunStandardPostProcessing(SPFile file, SPOfficialFileSubmissionMode submissionMode, string submitter, string resultXmlFragment, out string strAdditionalInfo)
	{
		string strTempAdditionalInfo = string.Empty;
		OfficialFileResult result = RunPostProcessing(resultXmlFragment, delegate(XmlDocument submissionResult)
		{
			strTempAdditionalInfo = RunStandardPostProcessor(file, submissionMode, submitter, submissionResult);
		}, out strAdditionalInfo);
		if (!string.IsNullOrEmpty(strTempAdditionalInfo))
		{
			strAdditionalInfo = strTempAdditionalInfo;
		}
		return result;
	}
}
