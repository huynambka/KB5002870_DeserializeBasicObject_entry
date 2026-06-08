using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class VariationsSiteSettingsPage : BasePublishingPage
{
	protected Literal pageTitleinTitlePage;

	protected Label pageDescription;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web.Site.RootWeb).CheckPermissions((SPBasePermissions)1073741824);
		base.OnLoad(e);
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(((UnsecuredLayoutsPageBase)this).Web);
		CancelUrl = ((Page)(object)this).Request.QueryString["Source"];
		if (publishingWeb.IsInVariationSourceHierarchy)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SiteAdminUrls.GetUrl(SiteAdminPages.CreateVariation));
			stringBuilder.Append("?mode=web&");
			stringBuilder.Append("VariationsPageBase");
			stringBuilder.Append("=");
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(((UnsecuredLayoutsPageBase)this).Web);
			stringBuilder.Append(objectSerializer.Id);
			stringBuilder.Append("&Source=");
			stringBuilder.Append(((Page)(object)this).Request.QueryString["Source"]);
			SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)0, HttpContext.Current);
		}
		else if (publishingWeb.IsInVariationHierarchy)
		{
			pageTitleinTitlePage.Text = Resources.GetString("VariationsErrorSiteInVariationsTargetHierarchyTitle");
			pageDescription.Text = Resources.GetString("VariationsErrorSiteInVariationsTargetHierarchyDescription");
		}
		else
		{
			CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(((UnsecuredLayoutsPageBase)this).Site, SPContext.Current.Site.Zone, forceRefresh: false);
			if (cachedVariationSettings.SpawnedLabels != null && cachedVariationSettings.SpawnedLabels.Count > 0)
			{
				pageTitleinTitlePage.Text = Resources.GetString("VariationsErrorSiteOutsideVariationsHierarchyTitle");
				VariationLabel sourceLabel = cachedVariationSettings.SourceLabel;
				pageDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("VariationsErrorSiteOutsideVariationsHierarchyDescription"), new object[1] { sourceLabel.TopWebUrl });
			}
			else
			{
				pageTitleinTitlePage.Text = Resources.GetString("VariationsErrorSiteNotInVariationsHierarchyTitle");
				pageDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("VariationsErrorSiteNotInVariationsHierarchyDescription"), new object[1] { CommonUtilities.ConvertToAbsoluteUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/VariationLabels.aspx", ((UnsecuredLayoutsPageBase)this).Site) });
			}
		}
	}

	protected void HandleOkayButton(object sender, EventArgs e)
	{
		RedirectToCancelUrl();
	}
}
