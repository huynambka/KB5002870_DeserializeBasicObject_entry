using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ProfileAdminPage : LayoutsPageBase
{
	protected StringValue PageTitle1;

	protected StringValue PageHeader1;

	internal ICollection m_userSubtypeCollection;

	internal ICollection m_orgSubtypeCollection;

	internal static string ManageUserProfileServiceApplicationPage => "ManageUserProfileServiceApplication.aspx?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", ((SPPersistedObject)CurrentApplication).Id.ToString());

	internal static string ProfileSyncRunningErrorMessage => StringResourceManager.GetString((LocStringId)8038);

	internal static string ProfileSyncExternalErrorMessage => StringResourceManager.GetString((LocStringId)8039);

	internal static string ProfileSyncNotRunningErrorMessage => StringResourceManager.GetString((LocStringId)8040);

	internal static string NoILMUsedErrorMessage => StringResourceManager.GetString((LocStringId)3569);

	internal static UserProfileApplication CurrentApplication
	{
		get
		{
			UserProfileApplication userProfileApplication = null;
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(HttpContext.Current.Request, "ApplicationID");
			Microsoft.Office.Server.Administration.UserProfileService value2 = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value2 && value.HasValue)
			{
				foreach (UserProfileApplication item in (SPPersistedObjectCollection<UserProfileApplication>)(object)value2.Applications)
				{
					if (value.Value == ((SPPersistedObject)item).Id)
					{
						userProfileApplication = item;
						break;
					}
				}
			}
			if ((SPPersistedObject)(object)userProfileApplication == (SPPersistedObject)null)
			{
				throw new UserProfileApplicationNotAvailableException();
			}
			return userProfileApplication;
		}
	}

	internal static UserProfileApplicationProxy CurrentApplicationProxy
	{
		get
		{
			UserProfileApplicationProxy userProfileApplicationProxy = null;
			userProfileApplicationProxy = ((!IsTenantAdmin) ? UserProfileApplicationProxy.GetProxy(CurrentApplication) : UserProfileApplicationProxy.GetProxy(SPServiceContext.Current));
			if ((SPPersistedObject)(object)userProfileApplicationProxy == (SPPersistedObject)null)
			{
				throw new UserProfileApplicationNotAvailableException(StringResourceManager.GetString((LocStringId)8054));
			}
			return userProfileApplicationProxy;
		}
	}

	internal static Guid CurrentPartitionId
	{
		get
		{
			Guid subscriptionID = SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId);
			return CurrentApplicationProxy.GetRawPartitionID(subscriptionID);
		}
	}

	internal static SPServiceContext CurrentApplicationServiceContext
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			Guid currentPartitionId = CurrentPartitionId;
			SPSiteSubscriptionIdentifier val = (SPSiteSubscriptionIdentifier)((!(currentPartitionId != SPServiceApplicationUtilities.DefaultPartitionId)) ? ((object)SPSiteSubscriptionIdentifier.Default) : ((object)new SPSiteSubscriptionIdentifier(currentPartitionId)));
			return SPServiceContext.GetContext(CurrentApplicationProxy.ServiceApplicationProxyGroup, val);
		}
	}

	internal static UserProfileManager CurrentUserProfileManager => new UserProfileManager(CurrentApplicationProxy, CurrentPartitionId);

	internal static AudienceManager CurrentAudienceManager => new AudienceManager(CurrentApplicationProxy, CurrentPartitionId);

	internal static SiteContext CurrentSiteContext => new SiteContext(CurrentApplicationProxy);

	internal static bool IsTenantAdmin => (int)SPContext.Current.Site.AdministrationSiteType == 1;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (IsTenantAdmin && CurrentApplicationProxy.IsHosted && !CurrentApplicationProxy.PartitionIDs.Contains(CurrentPartitionId))
		{
			AdminCheck.RedirectToAccessDeniedPage();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (CheckForProfileSynchronizationRunning() || CheckForExternalProfileSynchronization() || CheckForSyncServiceRunning() || CheckForNoILMUsed())
		{
			string text = "__checkprofilesynchronizationstateandnavigate__";
			if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, text))
			{
				SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text, _CheckProfileSynchronizationStateAndNavigateJS());
			}
		}
	}

	private string _CheckProfileSynchronizationStateAndNavigateJS()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = null;
		if (CheckForProfileSynchronizationRunning() && IsProfileSynchronizationRunning())
		{
			text = ProfileSyncRunningErrorMessage;
		}
		else if (CheckForExternalProfileSynchronization() && IsProfileSynchronizationExternal())
		{
			text = ProfileSyncExternalErrorMessage;
		}
		else if (CheckForNoILMUsed() && IsNoILMUsed())
		{
			text = NoILMUsedErrorMessage;
		}
		else if (CheckForSyncServiceRunning() && !IsSynchronizationServiceRunning())
		{
			text = ProfileSyncNotRunningErrorMessage;
		}
		stringBuilder.AppendLine("\r\n                        function DoCheckProfileSynchronizationState()\r\n                        {");
		if (text != null)
		{
			stringBuilder.Append("                            alert(\"");
			stringBuilder.Append(text);
			stringBuilder.AppendLine("\");");
			stringBuilder.Append("                            window.location = \"");
			stringBuilder.Append(ManageUserProfileServiceApplicationPage);
			stringBuilder.Append("\";");
		}
		stringBuilder.Append("\r\n                        }\r\n\r\n                        DoCheckProfileSynchronizationState();\r\n                     ");
		return stringBuilder.ToString();
	}

	protected virtual bool CheckForProfileSynchronizationRunning()
	{
		return false;
	}

	protected virtual bool CheckForExternalProfileSynchronization()
	{
		return false;
	}

	protected virtual bool CheckForSyncServiceRunning()
	{
		return false;
	}

	protected virtual bool CheckForNoILMUsed()
	{
		return false;
	}

	internal static bool IsProfileSynchronizationRunning()
	{
		UserProfileApplicationProxy currentApplicationProxy = CurrentApplicationProxy;
		if ((SPPersistedObject)(object)currentApplicationProxy == (SPPersistedObject)null)
		{
			return false;
		}
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			return new UserProfileConfigManager(currentApplicationProxy, CurrentPartitionId)?.IsSynchronizationRunning() ?? false;
		}
	}

	internal static bool IsProfileSynchronizationExternal()
	{
		return CurrentApplicationProxy.IsUpscaleILMUsed;
	}

	internal static bool IsSynchronizationServiceRunning()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ProfileSynchronizationServiceInstance iLMService = CurrentApplication.GetILMService();
		if ((SPPersistedObject)(object)iLMService != (SPPersistedObject)null && (int)((SPPersistedObject)iLMService).Status == 0)
		{
			return true;
		}
		return false;
	}

	internal static bool IsNoILMUsed()
	{
		return CurrentApplicationProxy.NoILMUsed;
	}

	internal void _FillSubtypeCollections()
	{
		UserProfileApplicationProxy currentApplicationProxy = CurrentApplicationProxy;
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, CurrentPartitionId);
		if (profileSubtypeManager != null)
		{
			m_userSubtypeCollection = profileSubtypeManager.GetSubtypesForProfileType(ProfileType.User);
			m_orgSubtypeCollection = profileSubtypeManager.GetSubtypesForProfileType(ProfileType.Organization);
		}
	}

	internal static void RedirectToManageUserProfileServiceApplicationPage()
	{
		RedirectToManageUserProfileServiceApplicationPage(useSource: false);
	}

	internal static void RedirectToManageUserProfileServiceApplicationPage(bool useSource)
	{
		string strFileName = AppendApplicationIdToUri("ManageUserProfileServiceApplication.aspx?");
		if (useSource)
		{
			SPUtility.Redirect(ResourceFilePath.LayoutsPageUrlWithSubWebAndTenantCheck(strFileName), (SPRedirectFlags)80, HttpContext.Current);
		}
		else
		{
			SPUtility.Redirect(ResourceFilePath.LayoutsPageUrlWithSubWebAndTenantCheck(strFileName), (SPRedirectFlags)64, HttpContext.Current);
		}
	}

	internal static string AppendApplicationIdToUri(string uri)
	{
		if (IsTenantAdmin)
		{
			return uri;
		}
		uri = ((!uri.Contains("?")) ? (uri + "?") : (uri + "&"));
		return uri + SPHttpUtility.UrlKeyValueEncode("ApplicationID", ((SPPersistedObject)CurrentApplication).Id.ToString());
	}
}
