using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ImageRenditionSettingsPage : BasePublishingPage, ICallbackEventHandler
{
	protected Repeater renditionsRepeater;

	private ImageRenditionCollection siteRenditionsCached;

	internal ImageRenditionCollection SiteRenditions
	{
		get
		{
			if (siteRenditionsCached == null)
			{
				siteRenditionsCached = SiteImageRenditions.GetRenditions(SPContext.Current.Site.ID);
			}
			return siteRenditionsCached;
		}
	}

	protected static bool IsBlobCacheEnabled
	{
		get
		{
			BlobCache blobCache = BlobCache.CurrentBlobCache();
			if (blobCache != null && blobCache.EnabledPerConfig)
			{
				return blobCache.IsValid;
			}
			return false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((((Page)(object)this).IsPostBack || ((Page)(object)this).IsCallback) && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!((Page)(object)this).IsPostBack && SPContext.Current != null)
		{
			SPList catalog = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)116);
			((SPSecurableObject)catalog).CheckPermissions((SPBasePermissions)30);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			ImageRenditionCollection siteRenditions = SiteRenditions;
			renditionsRepeater.DataSource = siteRenditions;
			renditionsRepeater.DataBind();
			string text = "function serverDeleteItem(id){" + ((Page)(object)this).ClientScript.GetCallbackEventReference((Control)(object)this, "id", "deleteResult", "id") + ";}";
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "deleteItem", text);
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected static string GetFormattedSize(object formatSize)
	{
		int num = Convert.ToInt32(formatSize, CultureInfo.CurrentCulture);
		if (num == -1)
		{
			return string.Empty;
		}
		return num.ToString(CultureInfo.CurrentCulture) + "px";
	}

	protected static string Display(object group)
	{
		if (group == null)
		{
			return "";
		}
		return "none";
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		int id = Convert.ToInt32(eventArgument, CultureInfo.CurrentCulture);
		ImageRenditionCollection siteRenditions = SiteRenditions;
		ImageRendition renditionById = siteRenditions.GetRenditionById(id);
		if (renditionById != null)
		{
			siteRenditions.Remove(renditionById);
			siteRenditions.Update();
		}
	}

	public string GetCallbackResult()
	{
		return null;
	}
}
