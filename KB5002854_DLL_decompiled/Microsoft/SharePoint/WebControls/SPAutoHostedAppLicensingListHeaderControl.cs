using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

internal class SPAutoHostedAppLicensingListHeaderControl : Control, IFormDelegateControlSource
{
	private const string AutoHostedAppLicensingListHeaderBoostrapScriptName = "BootStrapAutoHostedAppLicensingListHeader";

	private const string AutoHostedAppLicensingListHeaderRegistrationScriptNamePrefix = "AutoHostedAppLicensingListHeaderRegistration_";

	private static bool ShouldShowAutoHostedHeaderControl(SPSite site, XsltListViewWebPart xlvwp)
	{
		using (SPWeb web = site.OpenWeb())
		{
			SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(web);
			if (xlvwp.ListId == corporateCatalogList.ID && site.SiteSubscription != null && SPTenantAdmin.CheckTenantPreviewFeaturesEnabled(site.SiteSubscription))
			{
				return true;
			}
		}
		return false;
	}

	public void OnFormInit(object objOfInterest)
	{
		if (objOfInterest is KeyValuePair<object, object> keyValuePair)
		{
			XsltListViewWebPart xsltListViewWebPart = keyValuePair.Key as XsltListViewWebPart;
			SPSite sPSite = keyValuePair.Value as SPSite;
			double num = -1.0;
			using (SPWeb sPWeb = sPSite.OpenWeb())
			{
				try
				{
					SPSiteSubscriptionAutoHostedAppLicence sPSiteSubscriptionAutoHostedAppLicence = new SPSiteSubscriptionAutoHostedAppLicence(sPWeb);
					SPSiteSubscriptionAutoHostedAppLicenseInfo siteSubscriptionAppSeatData = sPSiteSubscriptionAutoHostedAppLicence.GetSiteSubscriptionAppSeatData();
					if (siteSubscriptionAppSeatData == null)
					{
						ULS.SendTraceTag(2455455u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.High, "Failed to fetch autohosted app licence info for url {0}, resource bar will not be displayed", sPWeb.Url);
					}
					else
					{
						num = siteSubscriptionAppSeatData.AppHostingLicenseQuota;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2232454u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.High, "SPAutoHostedAppLicensingListHeaderControl:OnFormInit unexpected exception occured {0}", ex.ToString());
					return;
				}
			}
			if (xsltListViewWebPart == null || sPSite == null || !(num >= 0.0) || !ShouldShowAutoHostedHeaderControl(sPSite, xsltListViewWebPart))
			{
				return;
			}
			string qualifier = xsltListViewWebPart.Qualifier;
			if (!string.IsNullOrEmpty(qualifier))
			{
				Page page = xsltListViewWebPart.Page;
				if (page != null)
				{
					ScriptLink.RegisterOnDemand(page, "autohostedlicensingtemplates.js", localizable: false);
					CssRegistration.Register("autohostedapplicenses.css", enableTheming: true);
				}
				SPPageContentManager.RegisterStartupScript(xsltListViewWebPart.Page, typeof(SPAutoHostedAppLicensingListHeaderControl), "AutoHostedAppLicensingListHeaderRegistration_" + qualifier, string.Format(CultureInfo.InvariantCulture, "\r\n                                                        var autoHostedAppLicensingListHeaderInfo = [];\r\n                                                        var autoHostedAppLicensingListHeader{0}_initialParameters = new Object();\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.wpq = \"{0}\";\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.elem=null;\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.loadInProgress=false;\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.siteUrl=\"{1}\";\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.totalSeats=\"{2}\";\r\n                                                        autoHostedAppLicensingListHeaderInfo.push(autoHostedAppLicensingListHeader{0}_initialParameters);\r\n                                                        var /*@dynamic*/autoHostedListHeaderContext = {{\r\n                                                            OnPostRender: function(/*@dynamic*/inCtx)\r\n                                                            {{\r\n                                                                var crtInfo = null;\r\n                                                                for (crtInfo in autoHostedAppLicensingListHeaderInfo)\r\n                                                                {{\r\n                                                                    if (autoHostedAppLicensingListHeaderInfo[crtInfo].wpq == inCtx.wpq)\r\n                                                                    {{\r\n                                                                        EnsureScriptFunc('autohostedlicensingtemplates.js','window.AutohostedLicensingListHeaderControl', function() {{\r\n                                                                            window.AutohostedLicensingListHeaderControl.InsertListHeaderControl(inCtx, autoHostedAppLicensingListHeaderInfo[crtInfo]);\r\n                                                                        }});\r\n                                                                        break;\r\n                                                                    }}\r\n                                                                }}\r\n                                                            }}\r\n                                                        }};\r\n                                                        SPClientTemplates.TemplateManager.RegisterTemplateOverrides(autoHostedListHeaderContext);\r\n                                                        ", new object[3] { qualifier, sPSite.Url, num }));
			}
		}
		else
		{
			ULS.SendTraceTag(2232455u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "objOfInterest is not of type KeyValuePair<object, object>.");
		}
	}

	public void OnFormSave(object objOfInterest)
	{
	}
}
