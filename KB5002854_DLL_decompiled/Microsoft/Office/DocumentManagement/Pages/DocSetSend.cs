using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.RecordsManagement.Controls;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocSetSend : LayoutsPageBase
{
	protected RadioButtonList availableRCs;

	protected Button btnSend;

	private string m_strSource;

	protected string SourcePage
	{
		get
		{
			if (m_strSource == null)
			{
				NameValueCollection queryString = ((Page)this).Request.QueryString;
				m_strSource = queryString["Source"];
				if (m_strSource == null)
				{
					m_strSource = ((UnsecuredLayoutsPageBase)this).Web.Url;
				}
			}
			return m_strSource;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPSite site = contextWeb.Site;
		btnSend.Enabled = false;
		ICollection<SPOfficialFileHost> officialFileHosts = CommonUtility.GetOfficialFileHosts(site);
		foreach (SPOfficialFileHost item in officialFileHosts)
		{
			if (item.ShowOnSendToMenu)
			{
				availableRCs.Items.Add(item.OfficialFileName);
				btnSend.Enabled = true;
			}
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			availableRCs.SelectedIndex = 0;
		}
	}

	private static string GetDocumentUrl(string strMoreInfo)
	{
		if (strMoreInfo.StartsWith("<Info>", StringComparison.OrdinalIgnoreCase))
		{
			XmlDocument xmlDocument = new XmlDocument();
			CommonUtility.LoadXmlString(xmlDocument, strMoreInfo);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//Url");
			if (xmlNode != null)
			{
				return HttpUtility.HtmlDecode(xmlNode.InnerText);
			}
		}
		return strMoreInfo;
	}

	protected void SendToRecordCenter(object o, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected I4, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		OfficialFileResult val = (OfficialFileResult)2;
		string text = "SendToOfficialFileError";
		string additionalInfo = null;
		int selectedIndex = availableRCs.SelectedIndex;
		string selectedValue = availableRCs.SelectedValue;
		SPWeb web = SPContext.Current.Web;
		SPList list = web.Lists.GetList(new Guid(((Page)this).Request.QueryString.GetValues("List")[0]), true);
		SPListItem itemById = list.GetItemById(Convert.ToInt32(((Page)this).Request.QueryString.GetValues("ID")[0], CultureInfo.InvariantCulture));
		SPFolder folder = itemById.Folder;
		string text2 = folder.ParentFolder.ServerRelativeUrl;
		SPLongOperation val2 = new SPLongOperation((Page)(object)this);
		try
		{
			val2.Begin();
			if (selectedIndex >= 0 && !string.IsNullOrEmpty(selectedValue))
			{
				SPOfficialFileHost val3 = FindOfficialFileTarget(web.Site, selectedValue, selectedIndex);
				if (val3 == null)
				{
					val = (OfficialFileResult)13;
				}
				else
				{
					SPUser currentUser = web.CurrentUser;
					DocumentSet documentSet = DocumentSet.GetDocumentSet(folder, itemById);
					val = EcmDocumentRouter.SubmitDocset15(documentSet, val3, (SPOfficialFileSubmissionMode)0, (currentUser != null) ? ((SPPrincipal)currentUser).LoginName : string.Empty, out additionalInfo);
				}
			}
			OfficialFileResult val4 = val;
			switch ((int)val4)
			{
			case 0:
			{
				string text6 = GetDocumentUrl(additionalInfo);
				if (string.IsNullOrEmpty(text6))
				{
					text6 = folder.Url;
				}
				string redirectToMessagePage = RouteFileButton.GetRedirectToMessagePage(((UnsecuredLayoutsPageBase)this).Web, "Success", text6, text6, folder.Name, text2, null, skipV4Check: true, isDocSet: true);
				SPUtility.Redirect(redirectToMessagePage, (SPRedirectFlags)0, ((Control)(object)this).Context);
				return;
			}
			case 14:
			{
				string text3 = ((UnsecuredLayoutsPageBase)this).Web.Url.TrimEnd('/');
				if (text2.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Substring(text3.Length);
				}
				string text4 = SPResource.GetString(CultureInfo.CurrentCulture, "FileExistsSendToOfficialFile", new object[0]);
				SPUtility.TransferToSuccessPage(text4, text2, folder.Url, folder.Url);
				return;
			}
			case 1:
			{
				string text5 = GetDocumentUrl(additionalInfo);
				if (text5.IndexOf("&Source=", StringComparison.OrdinalIgnoreCase) < 0)
				{
					text5 = text5 + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
				}
				SPUtility.Redirect(text5, (SPRedirectFlags)1, ((Control)(object)this).Context);
				return;
			}
			case 4:
				text = "SendToOfficialFileErrorFileRejected";
				break;
			case 2:
				text = "SendToOfficialFileErrorInvalidConfig";
				break;
			case 3:
				text = "SendToOfficialFileErrorNotFound";
				break;
			case 5:
				text = "OfficialFileSubmissionFileCheckedOut";
				break;
			case 13:
				text = "OfficialFileSubmissionTargetNotFoundError";
				break;
			case 8:
				text = "SendToOfficialFileRouterError";
				break;
			case 11:
				text = "RequestAccessMessage1";
				break;
			default:
				if (text == null)
				{
					text = "SendToOfficialFileError";
				}
				break;
			}
			SPUtility.TransferToErrorPage(SPResource.GetString(CultureInfo.CurrentCulture, text, new object[2] { selectedValue, additionalInfo }));
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static SPOfficialFileHost FindOfficialFileTarget(SPSite site, string displayName, int index)
	{
		if (index < 0)
		{
			return null;
		}
		ICollection<SPOfficialFileHost> officialFileHosts = CommonUtility.GetOfficialFileHosts(site);
		SPOfficialFileHost result = null;
		int count = officialFileHosts.Count;
		if (count > 0 && index < count)
		{
			foreach (SPOfficialFileHost item in officialFileHosts)
			{
				if (string.Compare(item.OfficialFileName, displayName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}
}
