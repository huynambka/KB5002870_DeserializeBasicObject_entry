using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteHostFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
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
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		Log.InfoTag(2454791u, "Activating My Site Host Feature");
		if (properties != null && properties.Feature != null)
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val != null)
			{
				SPWeb rootWeb = val.RootWeb;
				rootWeb.NoCrawl = true;
				rootWeb.AllProperties["SRCH_TRAGET_RESULTS_PAGE"] = UrlUtility.EnsureTrailingSlash(SPUtility.GetLayoutsFolder(val)) + "OSSSearchResults.aspx";
				Log.InfoTag(2454792u, "Granting all users read access permission My Site host.");
				SPRoleDefinition byType = rootWeb.RoleDefinitions.GetByType((SPRoleType)2);
				string allUsersLoginName = MySiteDocumentLibraryUtil.GetAllUsersLoginName(rootWeb);
				SPRoleAssignment val2 = new SPRoleAssignment(allUsersLoginName, (string)null, (string)null, (string)null);
				val2.RoleDefinitionBindings.Add(byType);
				((SPSecurableObject)rootWeb).RoleAssignments.Add(val2);
				rootWeb.HideSiteContentsLink = true;
				DoMySiteHost_CreateMySiteRedirectPageDefaultPage(val, rootWeb, Log);
				rootWeb.Update();
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
	}

	internal static void DoMySiteHost_CreateMySiteRedirectPageDefaultPage(SPSite site, SPWeb web, SPLog log)
	{
		SPFile file = web.GetFile("MySiteRedirect.aspx");
		if (file.Exists)
		{
			if (web.WebTemplateId == MySiteConstants.MySiteHostWebTemplateId)
			{
				SPFolder rootFolder = web.RootFolder;
				if (rootFolder != null)
				{
					rootFolder.WelcomePage = "mysiteredirect.aspx";
					rootFolder.Update();
					log.InfoTag(0u, "WelcomePage successfully updated for SPSite Url=" + site.Url + ".");
				}
				else
				{
					log.InfoTag(5572678u, "Root folder is null for SPSite Url=" + site.Url + ".");
				}
			}
			else
			{
				log.InfoTag(5572679u, "Web template is not " + MySiteConstants.MySiteHostWebTemplateId + " for SPSite Url=" + site.Url + ".");
			}
		}
		else
		{
			log.InfoTag(5572680u, "MySiteRedirect.aspx does not exist for SPSite Url=" + site.Url + ".");
		}
	}
}
