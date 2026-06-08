using System;
using System.Globalization;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CAE RID: 7342
	internal sealed class SPGettingStartedWithAppCatalogFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06012303 RID: 74499 RVA: 0x006FE23C File Offset: 0x006FC43C
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("NoWebException", new object[0]));
			}
			string text = SPUtility.EnsureWikiPageHomePage(spweb, new SPUtility.ProvisionWikiPage(this.ProvisionAppCatalogHomePage));
			SPFolder rootFolder = spweb.RootFolder;
			string welcomePage = rootFolder.WelcomePage;
			SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
			if (properties2["OldWelcomePage"] == null)
			{
				properties2.Add(new SPFeatureProperty(properties2, "OldWelcomePage", welcomePage));
				properties2.Update();
				ULS.SendTraceTag(2470563U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "[GettingStartedWithAppCatalogSite] Successfully backed up old welcome page url {0}", new object[] { welcomePage });
			}
			string webRelativeUrlFromUrl = spweb.GetWebRelativeUrlFromUrl(text);
			rootFolder.WelcomePage = webRelativeUrlFromUrl;
			rootFolder.Update();
			ULS.SendTraceTag(2470592U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "[GettingStartedWithAppCatalogSite] Successfully set welcome page to {0}", new object[] { text });
		}

		// Token: 0x06012304 RID: 74500 RVA: 0x006FE32C File Offset: 0x006FC52C
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			if (spweb == null)
			{
				throw new SPException(SPResource.GetString("NoWebException", new object[0]));
			}
			SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
			SPFeatureProperty spfeatureProperty = properties2["OldWelcomePage"];
			if (spfeatureProperty != null)
			{
				SPFolder rootFolder = spweb.RootFolder;
				rootFolder.WelcomePage = spfeatureProperty.Value;
				rootFolder.Update();
				return;
			}
			ULS.SendTraceTag(2470593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[GettingStartedWithAppCatalogSite] OldWelcomePage feature property not found for web at " + spweb.ServerRelativeUrl);
		}

		// Token: 0x06012305 RID: 74501 RVA: 0x006FE3BC File Offset: 0x006FC5BC
		private void ProvisionAppCatalogHomePage(SPFile homePage)
		{
			if (homePage == null)
			{
				throw new ArgumentNullException("homePage");
			}
			SPListItem listItem = homePage.GetListItem(new string[] { "WikiField" });
			if (listItem == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "OnlyInWikiLibraries", new object[0]));
			}
			SPList parentList = listItem.ParentList;
			if (parentList == null || parentList.BaseTemplate != SPListTemplateType.WebPageLibrary)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "OnlyInWikiLibraries", new object[0]));
			}
			SPWeb parentWeb = parentList.ParentWeb;
			string text = null;
			string text2 = null;
			using (SPLimitedWebPartManager limitedWebPartManager = homePage.GetLimitedWebPartManager(PersonalizationScope.Shared))
			{
				SPList listByTemplateFeatureId = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(parentWeb, GuidConstants.AppRequestsListFeatureID.ToString());
				if (listByTemplateFeatureId != null)
				{
					text = SPUtility.RenderListViewWebPartForWikiPage(listByTemplateFeatureId, limitedWebPartManager, false);
				}
				else
				{
					ULS.SendTraceTag(2470594U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find app requests list on the web {0}. Skip app request list view webpart.", new object[] { parentWeb.Url });
				}
				text2 = this.RenderGettingStartedWithAppCatalogSiteWebPart(limitedWebPartManager);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n            <table id=\"layoutsTable\" style=\"width: 100%\">\r\n                <tbody>\r\n                    <tr style=\"vertical-align:top\">\r\n                        <td style=\"width: 100%; padding:0px;\">\r\n                            <div class=\"ms-rte-layoutszone-outer\" style=\"width:100%\">\r\n                                <div class=\"ms-rte-layoutszone-inner\" style=\"min-height:60px;word-wrap:break-word;margin:0px;border:0px;\">");
			if (!string.IsNullOrWhiteSpace(text2))
			{
				stringBuilder.Append(text2);
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				stringBuilder.Append(text);
			}
			stringBuilder.Append("\r\n                                </div>\r\n                            </div>\r\n                        </td>\r\n                    </tr>\r\n                </tbody>\r\n            </table>\r\n            <span id=\"layoutsData\" style=\"display: none\">false,false,1</span>");
			listItem["WikiField"] = stringBuilder.ToString();
			listItem.UpdateOverwriteVersion();
		}

		// Token: 0x06012306 RID: 74502 RVA: 0x006FE530 File Offset: 0x006FC730
		private string RenderGettingStartedWithAppCatalogSiteWebPart(SPLimitedWebPartManager webPartManager)
		{
			Guid guid;
			return SPUtility.RenderWebPartForWikiPage(webPartManager, new GettingStartedWithAppCatalogSiteWebPart
			{
				BaseViewID = "1",
				ChromeType = PartChromeType.Default,
				Title = "$Resources:core,Marketplace_GettingStartedWithAppCatalogSiteWebPartTitle;",
				Description = "$Resources:core,Marketplace_GettingStartedWithAppCatalogSiteWebPartDescription;"
			}, out guid);
		}

		// Token: 0x0400BD22 RID: 48418
		private const string OldWelcomePagePropertyName = "OldWelcomePage";

		// Token: 0x0400BD23 RID: 48419
		private const string WikiFieldName = "WikiField";
	}
}
