using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class EnterpriseWikiFeatureHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		CommonUtilities.ConfirmNotNull(receiverProperties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(receiverProperties.Feature.Parent, "receiverProperties.Feature.Parent");
		ULS.SendTraceTag(1664381753u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enterprise Wiki Feature activation event handled.");
		SPWeb val = null;
		object parent = receiverProperties.Feature.Parent;
		val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val != null)
		{
			if (val.Site.Features[DlcFeatureIds.Ratings] == null)
			{
				throw new InvalidOperationException(Resources.GetString("RatingFeatureIsNotActivatedOnSiteCollection"));
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val);
			EnableRating(publishingWeb);
			SetWebAndNavigationProperties(publishingWeb);
			UpdateContentTypesOnPagesList(publishingWeb);
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1664381793u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Installing Enterprise Wiki Feature.");
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1664381794u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Uninstalling Enterprise Wiki Feature.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1664381795u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Deactivating Enterprise Wiki Feature.");
	}

	private static void EnableRating(PublishingWeb web)
	{
		ULS.SendTraceTag(1664381798u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Enable rating on Pages library for web {0}", web.Title);
		SPList pagesList = web.PagesList;
		if (pagesList != null)
		{
			RatingsUtility.EnsureRatingsFieldsForList(pagesList);
		}
	}

	private static void SetWebAndNavigationProperties(PublishingWeb web)
	{
		ULS.SendTraceTag(1664381799u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Set the Navigation settings {0}", web.Title);
		web.Navigation.InheritGlobal = false;
		web.Navigation.GlobalIncludePages = false;
		web.Navigation.GlobalIncludeSubSites = true;
		web.Navigation.InheritCurrent = false;
		web.Navigation.ShowSiblings = false;
		web.Navigation.CurrentIncludePages = false;
		web.Navigation.CurrentIncludeSubSites = false;
		CommonUtilities.SetBooleanProperty(web.Web.AllProperties, "__DisplayShowHideRibbonActionId", newValue: false);
		web.Update();
	}

	private static void UpdateContentTypesOnPagesList(PublishingWeb web)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (web != null && web.PagesList != null)
		{
			ProvisioningHelper.DeleteContentTypeFromList(web.PagesList, ContentTypeId.ArticlePage);
			ProvisioningHelper.DeleteContentTypeFromList(web.PagesList, ContentTypeId.Page);
			ProvisioningHelper.DeleteContentTypeFromList(web.PagesList, ContentTypeId.WelcomePage);
		}
	}
}
