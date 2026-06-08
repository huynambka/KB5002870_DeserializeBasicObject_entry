using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02001CBF RID: 7359
	internal class SPAutoHostedAppLicensingListHeaderControl : Control, IFormDelegateControlSource
	{
		// Token: 0x0601239C RID: 74652 RVA: 0x007016C8 File Offset: 0x006FF8C8
		private static bool ShouldShowAutoHostedHeaderControl(SPSite site, XsltListViewWebPart xlvwp)
		{
			using (SPWeb spweb = site.OpenWeb())
			{
				SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(spweb, false);
				if (xlvwp.ListId == corporateCatalogList.ID && site.SiteSubscription != null && SPTenantAdmin.CheckTenantPreviewFeaturesEnabled(site.SiteSubscription))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601239D RID: 74653 RVA: 0x00701730 File Offset: 0x006FF930
		public void OnFormInit(object objOfInterest)
		{
			if (objOfInterest is KeyValuePair<object, object>)
			{
				KeyValuePair<object, object> keyValuePair = (KeyValuePair<object, object>)objOfInterest;
				XsltListViewWebPart xsltListViewWebPart = keyValuePair.Key as XsltListViewWebPart;
				SPSite spsite = keyValuePair.Value as SPSite;
				double num = -1.0;
				using (SPWeb spweb = spsite.OpenWeb())
				{
					try
					{
						SPSiteSubscriptionAutoHostedAppLicence spsiteSubscriptionAutoHostedAppLicence = new SPSiteSubscriptionAutoHostedAppLicence(spweb);
						SPSiteSubscriptionAutoHostedAppLicenseInfo siteSubscriptionAppSeatData = spsiteSubscriptionAutoHostedAppLicence.GetSiteSubscriptionAppSeatData();
						if (siteSubscriptionAppSeatData == null)
						{
							ULS.SendTraceTag(2455455U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.High, "Failed to fetch autohosted app licence info for url {0}, resource bar will not be displayed", new object[] { spweb.Url });
						}
						else
						{
							num = siteSubscriptionAppSeatData.AppHostingLicenseQuota;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2232454U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.High, "SPAutoHostedAppLicensingListHeaderControl:OnFormInit unexpected exception occured {0}", new object[] { ex.ToString() });
						return;
					}
				}
				if (xsltListViewWebPart != null && spsite != null && num >= 0.0 && SPAutoHostedAppLicensingListHeaderControl.ShouldShowAutoHostedHeaderControl(spsite, xsltListViewWebPart))
				{
					string qualifier = xsltListViewWebPart.Qualifier;
					if (!string.IsNullOrEmpty(qualifier))
					{
						Page page = xsltListViewWebPart.Page;
						if (page != null)
						{
							ScriptLink.RegisterOnDemand(page, "autohostedlicensingtemplates.js", false);
							CssRegistration.Register("autohostedapplicenses.css", true);
						}
						SPPageContentManager.RegisterStartupScript(xsltListViewWebPart.Page, typeof(SPAutoHostedAppLicensingListHeaderControl), "AutoHostedAppLicensingListHeaderRegistration_" + qualifier, string.Format(CultureInfo.InvariantCulture, "\r\n                                                        var autoHostedAppLicensingListHeaderInfo = [];\r\n                                                        var autoHostedAppLicensingListHeader{0}_initialParameters = new Object();\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.wpq = \"{0}\";\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.elem=null;\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.loadInProgress=false;\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.siteUrl=\"{1}\";\r\n                                                        autoHostedAppLicensingListHeader{0}_initialParameters.totalSeats=\"{2}\";\r\n                                                        autoHostedAppLicensingListHeaderInfo.push(autoHostedAppLicensingListHeader{0}_initialParameters);\r\n                                                        var /*@dynamic*/autoHostedListHeaderContext = {{\r\n                                                            OnPostRender: function(/*@dynamic*/inCtx)\r\n                                                            {{\r\n                                                                var crtInfo = null;\r\n                                                                for (crtInfo in autoHostedAppLicensingListHeaderInfo)\r\n                                                                {{\r\n                                                                    if (autoHostedAppLicensingListHeaderInfo[crtInfo].wpq == inCtx.wpq)\r\n                                                                    {{\r\n                                                                        EnsureScriptFunc('autohostedlicensingtemplates.js','window.AutohostedLicensingListHeaderControl', function() {{\r\n                                                                            window.AutohostedLicensingListHeaderControl.InsertListHeaderControl(inCtx, autoHostedAppLicensingListHeaderInfo[crtInfo]);\r\n                                                                        }});\r\n                                                                        break;\r\n                                                                    }}\r\n                                                                }}\r\n                                                            }}\r\n                                                        }};\r\n                                                        SPClientTemplates.TemplateManager.RegisterTemplateOverrides(autoHostedListHeaderContext);\r\n                                                        ", new object[] { qualifier, spsite.Url, num }));
						return;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2232455U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "objOfInterest is not of type KeyValuePair<object, object>.");
			}
		}

		// Token: 0x0601239E RID: 74654 RVA: 0x007018F0 File Offset: 0x006FFAF0
		public void OnFormSave(object objOfInterest)
		{
		}

		// Token: 0x0400BD7D RID: 48509
		private const string AutoHostedAppLicensingListHeaderBoostrapScriptName = "BootStrapAutoHostedAppLicensingListHeader";

		// Token: 0x0400BD7E RID: 48510
		private const string AutoHostedAppLicensingListHeaderRegistrationScriptNamePrefix = "AutoHostedAppLicensingListHeaderRegistration_";
	}
}
