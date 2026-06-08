using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CommunityPortalFeatureReceiver : SPFeatureReceiver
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

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2381250u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityPortalFeatureReceiver.FeatureActivated: begin");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		SPWeb rootWeb = val.RootWeb;
		if (string.IsNullOrEmpty(rootWeb.Description))
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			try
			{
				SPUtility.SetThreadCulture(rootWeb);
				rootWeb.Description = StringResourceManager.GetStringWithCultureInfo((LocStringId)8094, rootWeb.UICulture);
				rootWeb.Update();
			}
			finally
			{
				SPUtility.SetThreadCulture(currentCulture, currentUICulture);
			}
		}
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(rootWeb.Site);
			PromotedSitesViewWorker.AddSiteLink(context, rootWeb.CurrentUser, rootWeb.Url, rootWeb.Title, rootWeb.Description, rootWeb.SiteLogoUrl);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2381251u, ULSCat.msoulscat_spx_general, ULSTraceLevel.Unexpected, "CommunityPortalFeatureReceiver.FeatureActivated: Unable to add promoted site for '{0}'. Details: {1}", rootWeb.Url, ex.ToString());
		}
		EnsureSharedWithEveryone(rootWeb);
		ULS.SendTraceTag(2381252u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityPortalFeatureReceiver.FeatureActivated: end");
	}

	private void EnsureSharedWithEveryone(SPWeb web)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web", "SPWeb argument cannot be null.");
		}
		Log.InfoTag(2467840u, "EnsureSharedWithEveryone Start");
		string allUsersLoginName;
		try
		{
			allUsersLoginName = UserProfileGlobal.GetAllUsersLoginName(web);
			if (!string.IsNullOrEmpty(allUsersLoginName))
			{
				SPRoleAssignment val = new SPRoleAssignment(allUsersLoginName, (string)null, (string)null, (string)null);
				SPRoleDefinition byType = web.RoleDefinitions.GetByType((SPRoleType)2);
				val.RoleDefinitionBindings.Add(byType);
				((SPSecurableObject)web).RoleAssignments.Add(val);
				Log.DebugTag(2467841u, "EnsureSharedWithEveryone - visitors group updated.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2381253u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "CommunityPortalFeatureReceiver.EnsureSharedWithEveryone:Exception", ex.ToString());
			throw;
		}
		if (string.IsNullOrEmpty(allUsersLoginName))
		{
			ULS.SendTraceTag(2381254u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "CommunityPortalFeatureReceiver.EnsureSharedWithEveryone:Exception - Unable to share the community portal with all users.");
			throw new ArgumentException("allUsersLoginName");
		}
		Log.InfoTag(2467842u, "EnsureSharedWithEveryone End");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2381255u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityPortalFeatureReceiver.FeatureDeactivating: begin");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		ULS.SendTraceTag(2381256u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityPortalFeatureReceiver.FeatureDeactivating: end");
	}
}
