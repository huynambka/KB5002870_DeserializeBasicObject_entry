using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchCenterSettings : SearchAdminPageBase
{
	private const string SearchAllowSyncOptionName = "SearchAllowSyncOption";

	protected InputFormTextBox TextBoxUrl;

	protected Button ButtonCancel;

	protected Button ButtonSave;

	protected RadioButton twsSyncSearchOff;

	protected RadioButton twsSyncSearchOn;

	protected EncodedLiteral allowSyncOptionDescription2;

	private SPSiteSubscriptionPropertyCollection subscriptionProperties;

	private SPSiteSubscriptionSettings spSiteSubscriptionSettings;

	private SPSiteSubscriptionPropertyCollection SubscriptionProperties
	{
		get
		{
			if (subscriptionProperties == null)
			{
				try
				{
					SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
					if (localOrThrow != null)
					{
						SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
						if (siteSubscription != null)
						{
							subscriptionProperties = localOrThrow.GetProperties(siteSubscription);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1922386u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Getting SPSiteSubscriptionPropertyCollection failed: {0}", Logs.ExceptionInfo(ex));
					throw;
				}
			}
			return subscriptionProperties;
		}
	}

	private SPSiteSubscriptionSettings SPSiteSubscriptionSettings
	{
		get
		{
			if (spSiteSubscriptionSettings != null)
			{
				return spSiteSubscriptionSettings;
			}
			if (SPContext.Current.SiteSubscription != null)
			{
				spSiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(SPContext.Current.SiteSubscription);
				return spSiteSubscriptionSettings;
			}
			return null;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (!SearchAdminPageBase.IsTenantAdminSite())
		{
			ULS.SendTraceTag(1922387u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Site is not tenant admin.");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		DataVerification.ThrowIfNull(TextBoxUrl, "TextBoxUrl");
		DataVerification.ThrowIfNull(ButtonCancel, "ButtonCancel");
		DataVerification.ThrowIfNull(ButtonSave, "ButtonSave");
		if (((Page)(object)this).IsPostBack)
		{
			SPUtility.ValidateFormDigest();
		}
		else if (SubscriptionProperties != null)
		{
			foreach (KeyValuePair<string, object> item in (IEnumerable<KeyValuePair<string, object>>)SubscriptionProperties)
			{
				if (string.Compare(item.Key, "SRCH_ENH_FTR_URL", StringComparison.OrdinalIgnoreCase) == 0)
				{
					((TextBox)(object)TextBoxUrl).Text = item.Value as string;
				}
			}
		}
		if (twsSyncSearchOff != null && twsSyncSearchOn != null && SubscriptionProperties != null)
		{
			bool flag = false;
			if (SPSiteSubscriptionSettings != null)
			{
				SPSiteSubscriptionSettings.TryGetProperty("SearchAllowSyncOption", ref flag);
			}
			twsSyncSearchOff.Checked = !flag;
			twsSyncSearchOn.Checked = flag;
		}
		if (allowSyncOptionDescription2 != null)
		{
			((Literal)(object)allowSyncOptionDescription2).Text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.TenantSettingsSearchAllowSyncOptionDescription_2), new object[1] { "https://go.microsoft.com/fwlink/?linkid=852284" });
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void ButtonSave_Click(object sender, EventArgs e)
	{
		string text = ((TextBox)(object)TextBoxUrl).Text;
		if (SubscriptionProperties != null && text != null)
		{
			text = text.Trim().TrimEnd('/');
			if (SubscriptionProperties.ContainsKey("SRCH_ENH_FTR_URL"))
			{
				SubscriptionProperties.SetValue("SRCH_ENH_FTR_URL", text);
			}
			else
			{
				SubscriptionProperties.Add("SRCH_ENH_FTR_URL", text);
			}
			((SPSiteSubscriptionSettingsObject)SubscriptionProperties).Update();
		}
		if (twsSyncSearchOff != null && twsSyncSearchOn != null && SubscriptionProperties != null)
		{
			bool flag = twsSyncSearchOn.Checked;
			if (SubscriptionProperties != null)
			{
				if (SubscriptionProperties.ContainsKey("SearchAllowSyncOption"))
				{
					SubscriptionProperties.SetValue("SearchAllowSyncOption", flag);
				}
				else
				{
					SubscriptionProperties.Add("SearchAllowSyncOption", flag);
				}
				((SPSiteSubscriptionSettingsObject)SubscriptionProperties).Update();
			}
			if (flag)
			{
				SPUserEngagement.WriteLog("SearchAllowSyncOption-Enable", (Dictionary<string, object>)null);
			}
			else
			{
				SPUserEngagement.WriteLog("SearchAllowSyncOption-Disable", (Dictionary<string, object>)null);
			}
		}
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                     var ret ='refreshpanel()';\r\n                     window.frameElement.commonModalDialogClose(1, ret);\r\n                     </script>", addScriptTags: false);
		}
		else
		{
			Redirect();
		}
	}

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                     if(null!=window.frameElement) window.frameElement.cancelPopUp();\r\n                     </script>", addScriptTags: false);
		}
		else
		{
			Redirect();
		}
	}

	private static void Redirect()
	{
		SPUtility.Redirect("searchadmin/TA_searchadministration.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}
}
