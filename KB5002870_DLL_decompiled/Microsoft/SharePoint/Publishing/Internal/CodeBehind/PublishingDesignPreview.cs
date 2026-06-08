using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PublishingDesignPreview : UserControl, IFormDelegateControlSource
{
	public void OnFormInit(object objOfInterest)
	{
	}

	public void OnFormSave(object objOfInterest)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		DesignPreviewSaveData designPreviewData = (DesignPreviewSaveData)((objOfInterest is DesignPreviewSaveData) ? objOfInterest : null);
		if (designPreviewData == null || designPreviewData.Web.Site.Features[FeatureIds.PublishingResources] == null)
		{
			return;
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			SPSite val = new SPSite(designPreviewData.Web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(designPreviewData.Web.ID);
				try
				{
					PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val2);
					if (designPreviewData.ShouldSetMasterUrl)
					{
						publishingWeb.MasterUrl.SetValue(designPreviewData.LayoutUrl);
					}
					publishingWeb.CustomMasterUrl.SetValue(designPreviewData.LayoutUrl);
					string value = publishingWeb.ThemedCssFolderUrl.Value;
					publishingWeb.ThemedCssFolderUrl.SetValue(designPreviewData.ThemedCssFolderUrl);
					SPTheme.OnPostApplyTheme(publishingWeb.Web, designPreviewData.ThemedCssFolderUrl, value);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		designPreviewData.PropertiesAppliedToWeb = true;
	}
}
