using System;
using System.Globalization;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal sealed class SPGettingStartedWithAppCatalogFeatureReceiver : SPFeatureReceiver
{
	private const string OldWelcomePagePropertyName = "OldWelcomePage";

	private const string WikiFieldName = "WikiField";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("NoWebException"));
		}
		string text = SPUtility.EnsureWikiPageHomePage(sPWeb, ProvisionAppCatalogHomePage);
		SPFolder rootFolder = sPWeb.RootFolder;
		string welcomePage = rootFolder.WelcomePage;
		SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
		if (properties2["OldWelcomePage"] == null)
		{
			properties2.Add(new SPFeatureProperty(properties2, "OldWelcomePage", welcomePage));
			properties2.Update();
			ULS.SendTraceTag(2470563u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "[GettingStartedWithAppCatalogSite] Successfully backed up old welcome page url {0}", welcomePage);
		}
		string webRelativeUrlFromUrl = sPWeb.GetWebRelativeUrlFromUrl(text);
		rootFolder.WelcomePage = webRelativeUrlFromUrl;
		rootFolder.Update();
		ULS.SendTraceTag(2470592u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "[GettingStartedWithAppCatalogSite] Successfully set welcome page to {0}", text);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("NoWebException"));
		}
		SPFeaturePropertyCollection properties2 = properties.Feature.Properties;
		SPFeatureProperty sPFeatureProperty = properties2["OldWelcomePage"];
		if (sPFeatureProperty != null)
		{
			SPFolder rootFolder = sPWeb.RootFolder;
			rootFolder.WelcomePage = sPFeatureProperty.Value;
			rootFolder.Update();
		}
		else
		{
			ULS.SendTraceTag(2470593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[GettingStartedWithAppCatalogSite] OldWelcomePage feature property not found for web at " + sPWeb.ServerRelativeUrl);
		}
	}

	private void ProvisionAppCatalogHomePage(SPFile homePage)
	{
		if (homePage == null)
		{
			throw new ArgumentNullException("homePage");
		}
		SPListItem listItem = homePage.GetListItem("WikiField");
		if (listItem == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "OnlyInWikiLibraries"));
		}
		SPList parentList = listItem.ParentList;
		if (parentList == null || parentList.BaseTemplate != SPListTemplateType.WebPageLibrary)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "OnlyInWikiLibraries"));
		}
		SPWeb parentWeb = parentList.ParentWeb;
		string value = null;
		string value2 = null;
		using (SPLimitedWebPartManager sPLimitedWebPartManager = homePage.GetLimitedWebPartManager(PersonalizationScope.Shared))
		{
			SPList listByTemplateFeatureId = SPCorporateCuratedGalleryHelper.GetListByTemplateFeatureId(parentWeb, GuidConstants.AppRequestsListFeatureID.ToString());
			if (listByTemplateFeatureId != null)
			{
				value = SPUtility.RenderListViewWebPartForWikiPage(listByTemplateFeatureId, sPLimitedWebPartManager, bHasFeed: false);
			}
			else
			{
				ULS.SendTraceTag(2470594u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot find app requests list on the web {0}. Skip app request list view webpart.", parentWeb.Url);
			}
			value2 = RenderGettingStartedWithAppCatalogSiteWebPart(sPLimitedWebPartManager);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n            <table id=\"layoutsTable\" style=\"width: 100%\">\r\n                <tbody>\r\n                    <tr style=\"vertical-align:top\">\r\n                        <td style=\"width: 100%; padding:0px;\">\r\n                            <div class=\"ms-rte-layoutszone-outer\" style=\"width:100%\">\r\n                                <div class=\"ms-rte-layoutszone-inner\" style=\"min-height:60px;word-wrap:break-word;margin:0px;border:0px;\">");
		if (!string.IsNullOrWhiteSpace(value2))
		{
			stringBuilder.Append(value2);
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			stringBuilder.Append(value);
		}
		stringBuilder.Append("\r\n                                </div>\r\n                            </div>\r\n                        </td>\r\n                    </tr>\r\n                </tbody>\r\n            </table>\r\n            <span id=\"layoutsData\" style=\"display: none\">false,false,1</span>");
		listItem["WikiField"] = stringBuilder.ToString();
		listItem.UpdateOverwriteVersion();
	}

	private string RenderGettingStartedWithAppCatalogSiteWebPart(SPLimitedWebPartManager webPartManager)
	{
		GettingStartedWithAppCatalogSiteWebPart gettingStartedWithAppCatalogSiteWebPart = new GettingStartedWithAppCatalogSiteWebPart();
		gettingStartedWithAppCatalogSiteWebPart.BaseViewID = "1";
		gettingStartedWithAppCatalogSiteWebPart.ChromeType = PartChromeType.Default;
		gettingStartedWithAppCatalogSiteWebPart.Title = "$Resources:core,Marketplace_GettingStartedWithAppCatalogSiteWebPartTitle;";
		gettingStartedWithAppCatalogSiteWebPart.Description = "$Resources:core,Marketplace_GettingStartedWithAppCatalogSiteWebPartDescription;";
		Guid viewId;
		return SPUtility.RenderWebPartForWikiPage(webPartManager, gettingStartedWithAppCatalogSiteWebPart, out viewId);
	}
}
