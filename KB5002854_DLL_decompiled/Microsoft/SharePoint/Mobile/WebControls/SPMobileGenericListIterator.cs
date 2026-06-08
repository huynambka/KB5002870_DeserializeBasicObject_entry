using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGenericListIterator : SPMobileComponent
{
	private SortedList<string, object> Apps;

	public override string DefaultTemplateName => "Adv_MobileListIterator";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Apps = new SortedList<string, object>(StringComparer.CurrentCultureIgnoreCase);
		int num = 0;
		foreach (SPList item in MobileContext.CachedListCollection)
		{
			if (!string.IsNullOrEmpty(item.MobileDefaultViewUrl) && !IsListExcluded(item) && (item.BaseType == SPBaseType.GenericList || item.BaseType == SPBaseType.Issue || item.BaseType == SPBaseType.DocumentLibrary))
			{
				Apps.Add(string.Concat(item.Title, item.ID, num++.ToString(CultureInfo.InvariantCulture)), item);
			}
		}
		IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(Web);
		ULS.SendTraceTag(2479377u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "mobile viewlists.aspx: SPAppCatalog.GetAppInstances() returned {0} apps.", appInstances.Count);
		foreach (SPAppInstance item2 in appInstances)
		{
			SPTenantAppUtils.LogAppInstanceInfo(item2, ULSTraceLevel.Verbose);
			if (item2.Status == SPAppInstanceStatus.Installed || item2.Status == SPAppInstanceStatus.SecretRolling)
			{
				string text = ((item2.Title == null) ? "" : item2.Title);
				Apps.Add(string.Concat(text, item2.Id, num++.ToString(CultureInfo.InvariantCulture)), item2);
			}
		}
		ULS.SendTraceTag(2479378u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "movile viewlsts.aspx:  Processing site app features in site: {0}.", Web.ID);
		foreach (SPFeature item3 in (IEnumerable<SPFeature>)Web.Features)
		{
			try
			{
				if (item3.Definition != null && item3.Definition.ShowInStoreFront)
				{
					string text2 = "";
					CultureInfo ci = (item3.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
					text2 = item3.Definition.GetTitleWithDefault(ci);
					Apps.Add(string.Concat(text2, item3.Definition.Id, num++.ToString(CultureInfo.InvariantCulture)), item3);
				}
			}
			catch (NullReferenceException)
			{
				ULS.SendTraceTag(2479379u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "mobile viewlsts.aspx:  There was an error trying to access the information for one of the app features in site with id:{0}.", Web.ID);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		CreateLabelsForApps(Apps);
	}

	private void CreateLabelsForApps(SortedList<string, object> apps)
	{
		string text = HttpContext.GetGlobalResourceObject("wss", "allapps_appsTitle", CultureInfo.CurrentUICulture) as string;
		SPMobileLabel sPMobileLabel = new SPMobileLabel();
		sPMobileLabel.Text = text;
		SPMobilePanel sPMobilePanel = new SPMobilePanel();
		sPMobilePanel.CssClass = "mb-lists-group-panel";
		sPMobilePanel.Controls.Add(sPMobileLabel);
		Controls.Add(sPMobilePanel);
		foreach (KeyValuePair<string, object> app in apps)
		{
			string alternateText = null;
			string alternateUrl = null;
			object value = app.Value;
			if (value is SPList)
			{
				SPList sPList = (SPList)value;
				alternateText = sPList.Title;
				alternateUrl = sPList.MobileDefaultViewUrl;
			}
			else if (value is SPAppInstance)
			{
				SPAppInstance sPAppInstance = (SPAppInstance)value;
				alternateUrl = SPTenantAppUtils.GetAppLaunchHref(sPAppInstance, Web);
				alternateText = sPAppInstance.Title;
			}
			else if (value is SPFeature)
			{
				SPFeature sPFeature = (SPFeature)value;
				if (sPFeature.Definition == null)
				{
					ULS.SendTraceTag(2479380u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "mobile viewlsts.aspx:  App feature without definition in web: {1}", Web.ID);
					continue;
				}
				try
				{
					SPAppDisplayData appDisplayData = sPFeature.Definition.GetAppDisplayData(Web.Locale);
					alternateUrl = SPContext.Current.Web.GetServerRelativeUrlFromUrl(appDisplayData.LaunchUrl.ToString(), includeQueryString: false, canonicalizeUrl: false);
					CultureInfo ci = (sPFeature.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
					alternateText = sPFeature.Definition.GetTitleWithDefault(ci);
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(2479381u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "mobile viewlsts.aspx in web: {0}.  Something went wrong with app feature.  Skipping for rendering of this feature.  Message: {1}  Stacktrace: {2}.", Web.ID.ToString(), ex.Message, ex.StackTrace);
					continue;
				}
			}
			SPMobileTemplateContainer sPMobileTemplateContainer = new SPMobileTemplateContainer();
			sPMobileTemplateContainer.AlternateText = alternateText;
			sPMobileTemplateContainer.AlternateUrl = alternateUrl;
			Template.InstantiateIn(sPMobileTemplateContainer);
			Controls.Add(sPMobileTemplateContainer);
			if (SPMobileUtility.SupportsTouchUserInterface(Context))
			{
				Controls.Add(new SPMobileLabel());
			}
		}
	}

	private bool IsListExcluded(SPList list)
	{
		if (list == null || list.Hidden)
		{
			return true;
		}
		if ((list.Flags & 0x10) != 0)
		{
			return true;
		}
		return false;
	}
}
