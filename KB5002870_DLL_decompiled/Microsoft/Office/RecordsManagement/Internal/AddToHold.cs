using System;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.OfficialFileWSProxy;
using Microsoft.Office.RecordsManagement.SearchAndProcess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddToHold : IProcessAndSendEmail, IProcess, IDisposable
{
	private enum ParameterEnumeration
	{
		itemwebid,
		holdid,
		holdcomment,
		holdwebid,
		holdsiteid,
		localorexport,
		searchquery,
		searchScopeUrl,
		officialfilewslocation,
		holdurl
	}

	private enum LogSeverity
	{
		Success,
		Warning,
		Error
	}

	private const int MaxErrorsInEmail = 100;

	private bool m_bIsExport;

	private SPSite m_holdSite;

	private SPWeb m_holdWeb;

	private SPListItem m_hold;

	private int m_iErrors;

	private int m_iItemsProcessed;

	private StringBuilder m_sbErrorTable;

	private OfficialFileProxy m_officialfileProxy;

	private string m_officialfileWsUrl;

	private string m_searchQuery;

	private string m_searchContextualScope;

	private bool m_bIsSearchQuerySent;

	private bool m_bInitialized;

	public void Dispose()
	{
		if (m_holdWeb != null)
		{
			m_holdWeb.Close();
		}
		if (m_holdSite != null)
		{
			m_holdSite.Close();
		}
		if (m_officialfileProxy != null)
		{
			m_officialfileProxy.Dispose();
		}
	}

	public bool ProcessItem(SPListItem item, string[] rgstrOtherArgs, out string strMessage)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (rgstrOtherArgs == null)
		{
			throw new ArgumentNullException("rgstrOtherArgs");
		}
		if (rgstrOtherArgs.Length < 5)
		{
			throw new ArgumentException("rgstrOtherArgs");
		}
		if (!m_bInitialized)
		{
			bool bIsExport = false;
			if (rgstrOtherArgs.Length >= 6 && rgstrOtherArgs[5] == Hold.HoldProcessingType.export.ToString())
			{
				bIsExport = true;
			}
			m_bIsExport = bIsExport;
			m_searchQuery = rgstrOtherArgs[6];
			m_searchContextualScope = rgstrOtherArgs[7];
			m_bInitialized = true;
		}
		bool flag = false;
		LogSeverity logSeverity = LogSeverity.Error;
		try
		{
			if (!m_bIsExport)
			{
				flag = PutItemOnLocalHold(item, rgstrOtherArgs, out strMessage);
				if (flag)
				{
					logSeverity = LogSeverity.Success;
					if (IsLink(item))
					{
						strMessage = Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_LinkOnHoldWarning);
						logSeverity = LogSeverity.Warning;
					}
				}
			}
			else if (!CheckIfExportBlocked(item))
			{
				CommonUtility.EnsureSiteUsers(item);
				flag = ExportItemForHolding(item, rgstrOtherArgs, out strMessage);
				if (flag)
				{
					logSeverity = LogSeverity.Success;
				}
			}
			else
			{
				ULS.SendTraceTag(1633760568u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Error : Cannot export these list items : {0}", SPUrlUtility.CombineUrl(item.Web.Url, item.Path.DecodedUrl));
				strMessage = Utility.GetResourceString(PolicyResourceManager.Ids.ItemCannotBeExported);
				logSeverity = LogSeverity.Warning;
			}
		}
		catch (AlreadyOnHoldException ex)
		{
			flag = true;
			strMessage = ex.Message;
			m_iErrors++;
		}
		catch (InvalidOperationException ex2)
		{
			strMessage = ex2.Message;
			m_iErrors++;
		}
		catch (Exception)
		{
			strMessage = Utility.GetResourceString(PolicyResourceManager.Ids.OperationFailed);
			m_iErrors++;
		}
		m_iItemsProcessed++;
		if (logSeverity != LogSeverity.Success && m_iErrors <= 100)
		{
			AddErrorInEmail(item, strMessage, logSeverity);
		}
		return flag;
	}

	private bool ExportItemForHolding(SPListItem item, string[] rgstrOtherArgs, out string strMessage)
	{
		bool flag = false;
		strMessage = string.Empty;
		if (rgstrOtherArgs.Length < 7)
		{
			throw new ArgumentException();
		}
		string holdDisplayUrl = rgstrOtherArgs[9];
		string holdIdString = rgstrOtherArgs[1];
		if (m_officialfileProxy == null)
		{
			m_officialfileWsUrl = rgstrOtherArgs[8];
			m_officialfileProxy = new OfficialFileProxy(m_officialfileWsUrl);
			m_officialfileProxy.Credentials = CredentialCache.DefaultCredentials;
		}
		string holdSearchQuery = string.Empty;
		if (!m_bIsSearchQuerySent)
		{
			holdSearchQuery = m_searchQuery;
			m_bIsSearchQuerySent = true;
		}
		return Hold.SendFile(m_officialfileWsUrl, item, holdDisplayUrl, holdIdString, rgstrOtherArgs[2], holdSearchQuery, m_searchContextualScope, out strMessage);
	}

	private bool PutItemOnLocalHold(SPListItem item, string[] rgstrOtherArgs, out string strMessage)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		if (m_hold == null)
		{
			int holdID = int.Parse(rgstrOtherArgs[1], CultureInfo.InvariantCulture);
			Guid guid = new Guid(string.Format(CultureInfo.InvariantCulture, rgstrOtherArgs[3]));
			Guid guid2 = new Guid(string.Format(CultureInfo.InvariantCulture, rgstrOtherArgs[4]));
			if (item.Web.Site.ID != guid2)
			{
				m_holdSite = new SPSite(guid2);
				m_holdWeb = m_holdSite.OpenWeb(guid);
			}
			else
			{
				m_holdWeb = item.Web.Site.OpenWeb(guid);
			}
			m_hold = Hold.GetHold(m_holdWeb, holdID);
		}
		Hold.SetHoldInternal(item, m_hold, rgstrOtherArgs[2], validate: false);
		strMessage = Utility.GetResourceString(PolicyResourceManager.Ids.ItemAddedToHold);
		return true;
	}

	private static bool IsLink(SPListItem item)
	{
		bool result = false;
		if (item.File != null && item.Properties.ContainsKey(CommonUtility.StubPropertyKey))
		{
			result = true;
		}
		return result;
	}

	private static bool CheckIfExportBlocked(SPListItem item)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Folder) || item.File == null || (item.File.Name != null && item.File.Name.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase)))
		{
			result = true;
		}
		return result;
	}

	internal static bool AnalyzeSubmissionResult(XmlDocument xmldData, out string strMessage)
	{
		strMessage = Utility.GetResourceString(PolicyResourceManager.Ids.OperationFailed);
		bool result = false;
		if (xmldData != null && !string.IsNullOrEmpty(xmldData.InnerText))
		{
			ULS.SendTraceTag(1647931000u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "AnalyzeSubmissionResult : XML result is not empty. Now processing the result. Obtained XML = {0}", xmldData.InnerText);
			XmlNode xmlNode = xmldData.SelectSingleNode("//" + Hold.SubmitFileHoldResult);
			string innerText = xmlNode.InnerText;
			if (!string.IsNullOrEmpty(innerText))
			{
				Hold.HoldProcessingResult holdProcessingResult = Utility.EnumParse<Hold.HoldProcessingResult>(innerText);
				ULS.SendTraceTag(1647931001u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "AnalyzeSubmissionResult : Hold Processing result is : {0}", holdProcessingResult.ToString());
				switch (holdProcessingResult)
				{
				case Hold.HoldProcessingResult.Success:
					strMessage = Utility.GetResourceString(PolicyResourceManager.Ids.ItemAddedToHold);
					result = true;
					break;
				case Hold.HoldProcessingResult.InDropOffZone:
					strMessage = Utility.GetResourceString(PolicyResourceManager.Ids.ItemAddedToHold);
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void AddErrorInEmail(SPListItem item, string strErrorMessage, LogSeverity severity)
	{
		if (m_sbErrorTable == null)
		{
			m_sbErrorTable = SearchAndProcessWIJD.EmailBodyTableStart();
		}
		string text = item.Name;
		if (string.IsNullOrEmpty(text))
		{
			text = item.Path.DecodedUrl;
		}
		string strItem = "<A HREF='" + SPHttpUtility.UrlPathEncode(item.Web.Site.MakeFullUrl(item.Path.DecodedUrl), true, true) + "'>" + SPHttpUtility.HtmlEncode(text) + "</A>";
		string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Error);
		if (severity == LogSeverity.Warning)
		{
			resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndProcess_Warning);
		}
		SearchAndProcessWIJD.EmailBodyTableAddRow(m_sbErrorTable, strItem, resourceString, strErrorMessage, m_iErrors % 2);
	}

	private void AddEmailHeaders(StringBuilder sbEmail)
	{
		if (!m_bIsExport)
		{
			Utility.EmailBodyHeaderAddField(sbEmail, Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_Action), Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_Action_Inplace));
			Utility.EmailBodyHeaderAddField(sbEmail, Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_Hold), GetHtmlTaggedName(m_hold));
		}
		else
		{
			Utility.EmailBodyHeaderAddField(sbEmail, Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_Action), Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_Action_Export));
			Utility.EmailBodyHeaderAddField(sbEmail, Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_DestinationLocation), HttpUtility.HtmlEncode(m_officialfileWsUrl));
		}
	}

	private static string GetHtmlTaggedName(SPListItem item)
	{
		string text = item.Name;
		if (string.IsNullOrEmpty(text))
		{
			text = item.Path.DecodedUrl;
		}
		return "<A HREF='" + SPHttpUtility.HtmlEncode(item.Web.Site.MakeFullUrl(item.ParentList.DefaultViewUrl)) + "'>" + text + "</A>";
	}

	public void StartEmail(StringBuilder sbEmail, string[] args)
	{
		CommonUtilities.ConfirmNotNull((object)sbEmail, "sbEmail");
		CommonUtilities.ConfirmNotNull((object)args, "args");
		AddEmailHeaders(sbEmail);
	}

	public void EndEmail(StringBuilder sbEmail, string[] args)
	{
		CommonUtilities.ConfirmNotNull((object)sbEmail, "sbEmail");
		CommonUtilities.ConfirmNotNull((object)args, "args");
		if (m_iItemsProcessed <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		Utility.EmailBodyHeaderFrameStart(stringBuilder);
		if (!m_bIsExport)
		{
			try
			{
				if (!string.IsNullOrEmpty(m_searchQuery))
				{
					Hold.AddSearchQueryToHold(m_hold, m_searchQuery, m_searchContextualScope, DateTime.Now);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946745703u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to add the Search Query {0} to hold {1}. Exception: {2}", m_searchQuery, m_hold.Title, ex.Message);
			}
			string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_HoldReportMessage);
			Utility.EmailInsertTableText(stringBuilder, resourceString);
			if (m_holdWeb != null)
			{
				SPList holdReportsList = Hold.GetHoldReportsList(m_holdWeb);
				resourceString = "<A HREF='" + SPHttpUtility.HtmlEncode(holdReportsList.ParentWeb.Site.MakeFullUrl(holdReportsList.RootFolder.Path.DecodedUrl)) + "'>" + Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_ViewHoldReportLibrary) + "</A>";
				Utility.EmailInsertTableBulletedText(stringBuilder, new string[1] { resourceString });
			}
			else
			{
				ULS.SendTraceTag(1630631028u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Unable to get hold list since hold web is null");
			}
		}
		if (m_sbErrorTable != null)
		{
			string resourceString = ((m_iErrors <= 100) ? Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_FewErrors) : Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_ExceededMAxErrors));
			Utility.EmailInsertTableText(stringBuilder, resourceString);
			Utility.EmailBodyHeaderFrameEnd(stringBuilder);
			sbEmail.Append(stringBuilder.ToString());
			sbEmail.Append(m_sbErrorTable.ToString());
		}
		else
		{
			string resourceString = Utility.GetResourceString(PolicyResourceManager.Ids.SearchandProcessEmail_SuccessMessage);
			Utility.EmailInsertTableText(stringBuilder, resourceString);
			Utility.EmailBodyHeaderFrameEnd(stringBuilder);
			sbEmail.Append(stringBuilder.ToString());
		}
	}
}
