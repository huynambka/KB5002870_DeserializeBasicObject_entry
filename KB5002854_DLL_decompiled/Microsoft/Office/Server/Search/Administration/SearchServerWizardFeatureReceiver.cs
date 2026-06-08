using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SearchServerWizardFeatureReceiver : SPFeatureReceiver
{
	internal const string SearchAdminHelpCollectionName = "MSSCentralAdmin";

	private const string AddServersSystemId = "AddServersToFarm";

	private const string ConfigureSharedServicesSystemId = "ConfigureSharedServices";

	private const string AdminTaskSystemID = "SearchServerWizard";

	private const string SearchServerWizardPageName = "msswelcome.aspx";

	private const string ServerRelativeSearchServerWizardUrl = "/_admin/search/msswelcome.aspx?redirected=true";

	private const string SearchServerWizardWelcomePageContentsTemplate = "<%@ Page Language='C#' %>\r\n\r\n<%@ Register Tagprefix='SharePoint' Namespace='Microsoft.SharePoint.WebControls' Assembly='Microsoft.SharePointASSEMBLYFULLYQUALLIFIEDNAME' %> \r\n<%@ Import Namespace='Microsoft.SharePoint' %> \r\n\r\n<HTML dir='<%$Resources:Microsoft.Office.Server.Search, PageDirection%>' lang='<%$Resources:wss,language_value%>' Runat='server'>\r\n<script language='javascript'>window.location='PAGETOREDIRECT';</script>\r\n<body>\r\n    <SharePoint:EncodedLiteral runat='server' text='<%$Resources:Microsoft.Office.Server.Search, SearchWelcomePage_ScriptingDisabledMessage%>' EncodeMethod='HtmlEncodeAllowSimpleTextFormatting'/>\r\n</body>\r\n</HTML>";

	private static object classLock = new object();

	private static string searchServerWizardWelcomePageContents;

	private static string SearchServerWizardWelcomePageContents
	{
		get
		{
			if (searchServerWizardWelcomePageContents == null)
			{
				lock (classLock)
				{
					if (searchServerWizardWelcomePageContents == null)
					{
						string text = "<%@ Page Language='C#' %>\r\n\r\n<%@ Register Tagprefix='SharePoint' Namespace='Microsoft.SharePoint.WebControls' Assembly='Microsoft.SharePointASSEMBLYFULLYQUALLIFIEDNAME' %> \r\n<%@ Import Namespace='Microsoft.SharePoint' %> \r\n\r\n<HTML dir='<%$Resources:Microsoft.Office.Server.Search, PageDirection%>' lang='<%$Resources:wss,language_value%>' Runat='server'>\r\n<script language='javascript'>window.location='PAGETOREDIRECT';</script>\r\n<body>\r\n    <SharePoint:EncodedLiteral runat='server' text='<%$Resources:Microsoft.Office.Server.Search, SearchWelcomePage_ScriptingDisabledMessage%>' EncodeMethod='HtmlEncodeAllowSimpleTextFormatting'/>\r\n</body>\r\n</HTML>";
						text = text.Replace("'", "\"");
						text = text.Replace("ASSEMBLYFULLYQUALLIFIEDNAME", ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
						text = text.Replace("PAGETOREDIRECT", "/_admin/search/msswelcome.aspx?redirected=true");
						searchServerWizardWelcomePageContents = text;
						ULS.SendTraceTag(1731360050u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "msswelcome content: {0}.", searchServerWizardWelcomePageContents);
					}
				}
			}
			return searchServerWizardWelcomePageContents;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		if (SearchAdminUtils.IsSPFSKU() || SearchAdminUtils.IsMOSSSKU())
		{
			ULS.SendTraceTag(1684825137u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "This is not the Microsoft Search Server Product. Skipping activation code in the Search Server Wizard feature for the central admin site.");
			return;
		}
		SPSiteExtension.ActivateHelpCollection(val, "MSSCentralAdmin");
		ULS.SendTraceTag(1718973492u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Search Admin Help Collection.");
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905442u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			ULS.SendTraceTag(1684825136u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "This is a Basic deployment. Skipping activation code in the Search Server Wizard feature for the central admin site.");
		}
		else
		{
			SPWeb rootWeb = val.RootWeb;
			EnsureWelcomePage(rootWeb);
			ULS.SendTraceTag(1684825138u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Activated Search Server Wizard feature.");
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		if (!SearchAdminUtils.IsSPFSKU() && !SearchAdminUtils.IsMOSSSKU())
		{
			SPSiteExtension.DeactivateHelpCollection(val, "MSSCentralAdmin");
			ULS.SendTraceTag(1718973493u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivating Search Admin Help Collection.");
		}
		SPWeb rootWeb = val.RootWeb;
		RemoveWelcomePage(rootWeb);
		ULS.SendTraceTag(1684825139u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deactivated Search Server Wizard feature.");
	}

	internal static void RemoveWelcomePage(SPWeb web)
	{
		SPFolder rootFolder = web.RootFolder;
		if (string.Compare(rootFolder.WelcomePage, "msswelcome.aspx", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ULS.SendTraceTag(1684825140u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Setting the welcome page for site '{0}' to the system default (default.aspx).", "<PII web.Url>");
			rootFolder.WelcomePage = string.Empty;
			rootFolder.Update();
		}
		else
		{
			ULS.SendTraceTag(1684825141u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "The welcome page for site '{0}' is '{1}'. This is not the Search Server Wizard page.", "<PII web.Url>", "<PII folder.WelcomePage>");
		}
		try
		{
			SPFile fileInFolder = ContentIterator.GetFileInFolder(rootFolder, "msswelcome.aspx");
			ULS.SendTraceTag(1684825142u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Removing the Search Server Wizard welcome page for site '{0}' from the root folder.", "<PII web.Url>");
			fileInFolder.Delete();
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1684825143u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "The Search Server Wizard welcome page for site '{0}' does not exist in the root folder.", "<PII web.Url>");
		}
	}

	private static void EnsureWelcomePage(SPWeb web)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		SPFolder rootFolder = web.RootFolder;
		if (rootFolder.WelcomePage.Length != 0)
		{
			ULS.SendTraceTag(1684825144u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "The welcome page for site '{0}' is already customized to '{1}'. Skipping.", "<PII web.Url>", "<PII folder.WelcomePage>");
			return;
		}
		if ((int)SPServer.LocalServerRole == 1)
		{
			ULS.SendTraceTag(1684825145u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Skip customizing the welcome page to Search Server Wizard on WFE.");
			return;
		}
		try
		{
			SPFile fileInFolder = ContentIterator.GetFileInFolder(rootFolder, "msswelcome.aspx");
			ULS.SendTraceTag(1684825392u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Deleting the old Search Server Wizard welcome page for site '{0}'.", "<PII web.Url>");
			fileInFolder.Delete();
		}
		catch (ArgumentException)
		{
		}
		ULS.SendTraceTag(1684825393u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Creating a new Search Server Wizard welcome page for site '{0}'.", "<PII web.Url>");
		rootFolder.Files.Add("msswelcome.aspx", Encoding.Unicode.GetBytes(SearchServerWizardWelcomePageContents));
		ULS.SendTraceTag(1684825394u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "Setting a new Search Server Wizard welcome page for site '{0}'.", "<PII web.Url>");
		rootFolder.WelcomePage = "msswelcome.aspx";
		rootFolder.Update();
	}
}
