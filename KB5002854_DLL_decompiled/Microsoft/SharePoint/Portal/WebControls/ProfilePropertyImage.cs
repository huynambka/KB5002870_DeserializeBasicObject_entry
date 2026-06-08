using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Value")]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[ToolboxData("<{0}:ProfilePropertyImage runat=server></{0}:ProfilePropertyImage>")]
public class ProfilePropertyImage : PropertyImage, IDesignTimeHtmlProvider
{
	public enum ProfileImageSize
	{
		Small,
		Medium,
		Large,
		NotSet
	}

	private string m_strPropName;

	private ProfileImageSize m_nImageSize = ProfileImageSize.NotSet;

	public string PropertyName
	{
		get
		{
			return m_strPropName;
		}
		set
		{
			m_strPropName = value;
		}
	}

	public ProfileImageSize ImageSize
	{
		get
		{
			return m_nImageSize;
		}
		set
		{
			m_nImageSize = value;
		}
	}

	internal bool RenderEmptyDiv { get; set; }

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return GetDesignTimeHtml();
	}

	protected virtual string GetDesignTimeHtml()
	{
		return "<img src='" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_MEDIUM) + "'/>";
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (base.PictureUrl == null)
		{
			try
			{
				if (base.PageProfile == null)
				{
					Visible = false;
					return;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4235991u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "User Profile loading error: {0}.", ex);
				Visible = false;
				return;
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProfilePictureRenameFix))
			{
				FixProfilePictureNameIfNeeded();
			}
			string text = null;
			if (!string.IsNullOrEmpty(PropertyName))
			{
				UserProfile profileToShow = base.ProfileToShow;
				text = (string)profileToShow.GetProfileValueCollection(PropertyName).Value;
			}
			if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos && !string.IsNullOrEmpty(text))
			{
				text = UserProfileGlobal.GetValidatedPictureUrlWithParameters(text, base.PageProfile.PictureTimestamp, 0);
			}
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					if (ImageSize == ProfileImageSize.Small)
					{
						text = UserProfileGlobal.GetSmallThumbnailUrl(text);
					}
					else if (ImageSize == ProfileImageSize.Medium)
					{
						text = UserProfileGlobal.GetMediumThumbnailUrl(text);
					}
					else if (ImageSize == ProfileImageSize.Large)
					{
						text = UserProfileGlobal.GetLargeThumbnailUrl(text);
					}
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(2433352u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfilePropertyImage: Stored picture URL '{0}' is invalid, ignoring. Exception: {1}.", text, ex2);
					text = string.Empty;
				}
			}
			if (!UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos && !string.IsNullOrEmpty(text))
			{
				string strValue = (base.PageProfile.PictureFileLastModifiedTime.Ticks / 10000000).ToString(CultureInfo.InvariantCulture);
				text = UrlUtility.SafeAppendQueryStringParameter(text, "t", strValue);
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				text = GetCrossDomainPhotoUrlIfNecessary(text);
			}
			if (ImageSize == ProfileImageSize.Small)
			{
				base.DefaultImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL);
			}
			else if (ImageSize == ProfileImageSize.Medium)
			{
				base.DefaultImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_MEDIUM);
			}
			else if (ImageSize == ProfileImageSize.Large)
			{
				base.DefaultImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_LARGE);
			}
			base.PictureUrl = (string.IsNullOrEmpty(text) ? null : new Uri(text));
		}
		base.OnPreRender(e);
	}

	private void FixProfilePictureNameIfNeeded()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (base.PageProfile == null || !base.PageProfile.IsSelf || !string.Equals("PictureURL", PropertyName, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					base.PageProfile.RenameProfilePictureFiles(allowUnsafeUpdates: true);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4325403u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfilePropertyImage:FixProfilePictureName: Failed to rename profile picture of user {0}. Exception {1}.", base.PageProfile.AccountName, ex);
		}
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		if (writer == null || !Visible)
		{
			return;
		}
		bool flag = IsMySitePage(SPAlternateUrl.ContextUri) || PropertyImage.fMaintainUserChrome();
		bool flag2 = !base.PageProfile.IsPlaceHolder && (MySiteUserControlHelpers.IsPersonPage(base.PageProfile, SPAlternateUrl.ContextUri, "Person.aspx") || MySiteUserControlHelpers.IsPersonPage(base.PageProfile, SPAlternateUrl.ContextUri, "PersonImmersive.aspx") || MySiteUserControlHelpers.IsPersonPage(base.PageProfile, SPAlternateUrl.ContextUri, "MyPeople.aspx"));
		if ((flag && !flag2) || RenderEmptyDiv || MySiteUserControlHelpers.IsPersonPage(base.PageProfile, SPAlternateUrl.ContextUri, "MyPeople.aspx"))
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MoveSearchToLeftNav) || IsSitesPage(SPAlternateUrl.ContextUri, SPContext.Current.List))
			{
				writer.WriteLine("<div class=\"ms-profile-image-hidden\"></div>");
			}
		}
		else
		{
			base.RenderControl(writer);
		}
	}

	internal static bool IsSitesPage(Uri uri, SPList list)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		int num = 0;
		if (list != null)
		{
			num = (int)list.BaseTemplate;
		}
		if (num == 550 && uri != null)
		{
			return uri.AbsolutePath.EndsWith("/SOCIAL/SITES.ASPX", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool IsMySitePage(Uri uri)
	{
		bool result = false;
		if (base.PageProfile != null)
		{
			Uri uri2 = (base.PageProfile.IsPlaceHolder ? uri : new Uri(base.PageProfile.UserProfileManager.MySiteHostUrl));
			result = uri != null && uri2 != null && Uri.Compare(uri, uri2, UriComponents.HostAndPort, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return result;
	}

	private string GetCrossDomainPhotoUrlIfNecessary(string url)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(url) && SPContext.Current.Site.WebApplication.CrossDomainPhotosEnabled)
		{
			flag = !UserProfileGlobal.IsUrlOnSameHostAndPort(url);
		}
		else if (string.IsNullOrEmpty(url) && SPContext.Current.Site.WebApplication.UserPhotoImportEnabled)
		{
			flag = true;
		}
		if (flag)
		{
			string accountName = base.PageProfile["AccountName"].Value as string;
			UserPhotoSize size = ((ImageSize != ProfileImageSize.Small) ? ((ImageSize != ProfileImageSize.Large) ? UserPhotoSize.Medium : UserPhotoSize.Large) : UserPhotoSize.Small);
			url = UserProfileGlobal.GetCrossDomainUserPhotoUrl(accountName, size, url);
		}
		return url;
	}
}
