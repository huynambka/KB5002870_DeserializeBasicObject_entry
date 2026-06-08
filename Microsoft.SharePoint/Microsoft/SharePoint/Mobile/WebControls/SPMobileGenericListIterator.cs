using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002570 RID: 9584
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGenericListIterator : SPMobileComponent
	{
		// Token: 0x060177B6 RID: 96182 RVA: 0x008F2564 File Offset: 0x008F0764
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Apps = new SortedList<string, object>(StringComparer.CurrentCultureIgnoreCase);
			int num = 0;
			foreach (object obj in this.MobileContext.CachedListCollection)
			{
				SPList splist = (SPList)obj;
				if (!string.IsNullOrEmpty(splist.MobileDefaultViewUrl) && !this.IsListExcluded(splist) && (splist.BaseType == SPBaseType.GenericList || splist.BaseType == SPBaseType.Issue || splist.BaseType == SPBaseType.DocumentLibrary))
				{
					this.Apps.Add(splist.Title + splist.ID + num++.ToString(CultureInfo.InvariantCulture), splist);
				}
			}
			IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(this.Web);
			ULS.SendTraceTag(2479377U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "mobile viewlists.aspx: SPAppCatalog.GetAppInstances() returned {0} apps.", new object[] { appInstances.Count });
			foreach (SPAppInstance spappInstance in appInstances)
			{
				SPTenantAppUtils.LogAppInstanceInfo(spappInstance, ULSTraceLevel.Verbose);
				if (spappInstance.Status == SPAppInstanceStatus.Installed || spappInstance.Status == SPAppInstanceStatus.SecretRolling)
				{
					string text = ((spappInstance.Title == null) ? "" : spappInstance.Title);
					this.Apps.Add(text + spappInstance.Id + num++.ToString(CultureInfo.InvariantCulture), spappInstance);
				}
			}
			ULS.SendTraceTag(2479378U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "movile viewlsts.aspx:  Processing site app features in site: {0}.", new object[] { this.Web.ID });
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)this.Web.Features))
			{
				try
				{
					if (spfeature.Definition != null && spfeature.Definition.ShowInStoreFront)
					{
						CultureInfo cultureInfo = (spfeature.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
						string titleWithDefault = spfeature.Definition.GetTitleWithDefault(cultureInfo);
						this.Apps.Add(titleWithDefault + spfeature.Definition.Id + num++.ToString(CultureInfo.InvariantCulture), spfeature);
					}
				}
				catch (NullReferenceException)
				{
					ULS.SendTraceTag(2479379U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "mobile viewlsts.aspx:  There was an error trying to access the information for one of the app features in site with id:{0}.", new object[] { this.Web.ID });
				}
			}
		}

		// Token: 0x060177B7 RID: 96183 RVA: 0x008F286C File Offset: 0x008F0A6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.CreateLabelsForApps(this.Apps);
		}

		// Token: 0x060177B8 RID: 96184 RVA: 0x008F2888 File Offset: 0x008F0A88
		private void CreateLabelsForApps(SortedList<string, object> apps)
		{
			string text = HttpContext.GetGlobalResourceObject("wss", "allapps_appsTitle", CultureInfo.CurrentUICulture) as string;
			SPMobileLabel spmobileLabel = new SPMobileLabel();
			spmobileLabel.Text = text;
			SPMobilePanel spmobilePanel = new SPMobilePanel();
			spmobilePanel.CssClass = "mb-lists-group-panel";
			spmobilePanel.Controls.Add(spmobileLabel);
			this.Controls.Add(spmobilePanel);
			foreach (KeyValuePair<string, object> keyValuePair in apps)
			{
				string text2 = null;
				string text3 = null;
				object value = keyValuePair.Value;
				if (value is SPList)
				{
					SPList splist = (SPList)value;
					text2 = splist.Title;
					text3 = splist.MobileDefaultViewUrl;
				}
				else if (value is SPAppInstance)
				{
					SPAppInstance spappInstance = (SPAppInstance)value;
					text3 = SPTenantAppUtils.GetAppLaunchHref(spappInstance, this.Web);
					text2 = spappInstance.Title;
				}
				else if (value is SPFeature)
				{
					SPFeature spfeature = (SPFeature)value;
					if (spfeature.Definition == null)
					{
						ULS.SendTraceTag(2479380U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "mobile viewlsts.aspx:  App feature without definition in web: {1}", new object[] { this.Web.ID });
						continue;
					}
					try
					{
						SPAppDisplayData appDisplayData = spfeature.Definition.GetAppDisplayData(this.Web.Locale);
						text3 = SPContext.Current.Web.GetServerRelativeUrlFromUrl(appDisplayData.LaunchUrl.ToString(), false, false);
						CultureInfo cultureInfo = (spfeature.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
						text2 = spfeature.Definition.GetTitleWithDefault(cultureInfo);
					}
					catch (Exception ex)
					{
						if (SPUtility.FIsFatalException(ex))
						{
							throw;
						}
						ULS.SendTraceTag(2479381U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "mobile viewlsts.aspx in web: {0}.  Something went wrong with app feature.  Skipping for rendering of this feature.  Message: {1}  Stacktrace: {2}.", new object[]
						{
							this.Web.ID.ToString(),
							ex.Message,
							ex.StackTrace
						});
						continue;
					}
				}
				SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
				spmobileTemplateContainer.AlternateText = text2;
				spmobileTemplateContainer.AlternateUrl = text3;
				this.Template.InstantiateIn(spmobileTemplateContainer);
				this.Controls.Add(spmobileTemplateContainer);
				if (SPMobileUtility.SupportsTouchUserInterface(this.Context))
				{
					this.Controls.Add(new SPMobileLabel());
				}
			}
		}

		// Token: 0x170070AB RID: 28843
		// (get) Token: 0x060177B9 RID: 96185 RVA: 0x008F2B34 File Offset: 0x008F0D34
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileListIterator";
			}
		}

		// Token: 0x060177BA RID: 96186 RVA: 0x008F2B3C File Offset: 0x008F0D3C
		private bool IsListExcluded(SPList list)
		{
			return list == null || list.Hidden || (list.Flags & 16UL) > 0UL;
		}

		// Token: 0x0400F1F8 RID: 61944
		private SortedList<string, object> Apps;
	}
}
