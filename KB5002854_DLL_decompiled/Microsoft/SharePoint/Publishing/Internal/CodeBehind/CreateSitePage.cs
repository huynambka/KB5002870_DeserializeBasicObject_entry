using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

public class CreateSitePage : LayoutsPageBase
{
	private const string promotedStateName = "promotedState";

	private const string contentTypeIdPropertyName = "ContentTypeId";

	private const string RedirectSourceProperty = "Source";

	private const string rootFolderPath = "RootFolder";

	private static readonly Guid ContentTypeIdKillSwitch = new Guid("BB226F9C-6118-42EF-B415-ABFE7B6F2862");

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2;

	public CreateSitePage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CreateSitePage.OnLoad", TaggingUtilities.ReserveTag(18617105u), TaggingUtilities.ReserveTag(18617106u), TaggingUtilities.ReserveTag(18617107u), (SPLogType)0);
		try
		{
			if (!SitePageUtility.IsSitePagesFeatureEnabled(SPContext.Current.Web))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18617109u), "SitePages feature is not enabled");
				SPUtility.TransferToErrorPage(Resources.GetString("SitePagesFeatureDisabled"));
			}
			SitePage newPage = null;
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(SPContext.Current.Web, delegate
			{
				SitePageCollection sitePageCollection = new SitePageCollection();
				int num = SPRequestParameterUtility.TryGetValue<int>(((Page)this).Request, "promotedState", (SPRequestParameterSource)2);
				PromotedState promotedState = (Enum.IsDefined(typeof(PromotedState), num) ? ((PromotedState)num) : PromotedState.NotPromoted);
				SitePageCreationInfo sitePageCreationInfo = new SitePageCreationInfo
				{
					PromotedState = promotedState
				};
				if (!SPKillSwitch.IsActivated(ContentTypeIdKillSwitch, "04/02/2018", "Disable support for content type id"))
				{
					string text3 = SPRequestParameterUtility.TryGetValue<string>(((Page)this).Request, "ContentTypeId", (SPRequestParameterSource)2);
					if (!string.IsNullOrEmpty(text3))
					{
						ULS.SendTraceTag(36778466u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Create Site Page. ContentTypeId :{0}", text3);
						sitePageCreationInfo.ContentTypeId = text3;
					}
				}
				string text4 = SPRequestParameterUtility.TryGetValue<string>(((Page)this).Request, "RootFolder", (SPRequestParameterSource)2);
				if (!string.IsNullOrWhiteSpace(text4))
				{
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(541671500u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Create Site Page. RootFolder:{0}", text4);
					sitePageCreationInfo.WebRelativeFolderPath = text4;
				}
				newPage = sitePageCollection.Create(sitePageCreationInfo);
			});
			sPReliabilityMonitor.Success();
			string text = $"{newPage.AbsoluteUrl}?Mode=Edit";
			if (!SitePageUtility.IsPageApiExtensionKillSwitchActivated)
			{
				string text2 = SPRequestParameterUtility.TryGetValue<string>(((Page)this).Request, "Source", (SPRequestParameterSource)0);
				if (!string.IsNullOrEmpty(text2))
				{
					text += string.Format(CultureInfo.InvariantCulture, "&source={0}", new object[1] { text2 });
				}
			}
			SPUtility.Redirect(text, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617110u), ex);
			throw;
		}
	}
}
