using System;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ManageImageRenditionsPage : BasePublishingPage, ICallbackEventHandler
{
	private const string ImageUrlQueryString = "ImageUrl";

	private const string EditLinkString = "EditImageRendition.aspx?ImageUrl={0}&RenditionID={1}{2}";

	private const string ImageUrlString = "{0}?RenditionID={1}";

	protected Repeater renditionsRepeater;

	protected SPPageStatusSetter pageStatus;

	private bool hasRenditions;

	private string imageUrl;

	private SPFile imageFile;

	private bool canEditImageLoaded;

	private bool canEditImage;

	private SPFile ImageFile
	{
		get
		{
			if (imageFile == null)
			{
				imageFile = ((UnsecuredLayoutsPageBase)this).Web.GetFile(imageUrl);
			}
			return imageFile;
		}
	}

	protected bool SiteHasRenditions => hasRenditions;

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

	protected bool CanEditImage
	{
		get
		{
			if (!canEditImageLoaded)
			{
				canEditImageLoaded = true;
				SPFile val = ImageFile;
				canEditImage = val != null && ((SPSecurableObject)val.Item).DoesUserHavePermissions((SPBasePermissions)4);
			}
			return canEditImage;
		}
	}

	protected string ImageETag => ImageFile.ETag;

	protected string SourceUrl
	{
		get
		{
			string text = default(string);
			SPUtility.DetermineRedirectUrl(((UnsecuredLayoutsPageBase)this).Web.Url, (SPRedirectFlags)16, HttpContext.Current, (string)null, ref text);
			return text ?? ((UnsecuredLayoutsPageBase)this).Web.Url;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		ScriptLink.RegisterOnDemand((Control)(object)this, ((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		imageUrl = ((Page)(object)this).Request.QueryString["ImageUrl"];
		if (string.IsNullOrEmpty(imageUrl) || !Uri.TryCreate(imageUrl, UriKind.Relative, out var _))
		{
			throw new SPException(Resources.GetString("ErrorInvalidImageUrl"));
		}
		if (!((Page)(object)this).IsPostBack)
		{
			SPFile val = ImageFile;
			if (val == null || !val.Exists)
			{
				throw new SPException(Resources.GetString("ErrorInvalidImageUrl"));
			}
			bool flag = val.RequiresCheckout && (val.CheckedOutByUser == null || ((SPMember)val.CheckedOutByUser).ID != ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID);
			string text = null;
			if (flag && val.CheckedOutByUser != null && ((SPMember)val.CheckedOutByUser).ID != ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID)
			{
				text = ((SPPrincipal)val.CheckedOutByUser).LoginName;
			}
			string text2 = string.Format(CultureInfo.CurrentCulture, "var needsCheckout={0}; var currentUserCheckout='{1}';", new object[2]
			{
				flag ? "true" : "false",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text)
			});
			SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(ManageImageRenditionsPage), "CheckoutData", text2);
			((Page)(object)this).Title = string.Format(CultureInfo.CurrentCulture, Resources.GetString("ManageImageRenditionsTitle"), new object[1] { val.Name });
			ImageRenditionCollection renditionsCached = SiteImageRenditions.GetRenditionsCached(SPContext.Current.Site.ID);
			hasRenditions = renditionsCached.Count > 0;
			ImageRendition[] array = renditionsCached.ToArray();
			Array.Sort(array, (ImageRendition r1, ImageRendition r2) => checked((r2.Width <= 0 && r1.Width <= 0) ? (r1.Height - r2.Height) : (r1.Width - r2.Width)));
			renditionsRepeater.DataSource = array;
			renditionsRepeater.DataBind();
		}
	}

	protected string GetEditLink(object id)
	{
		return string.Format(CultureInfo.CurrentCulture, "EditImageRendition.aspx?ImageUrl={0}&RenditionID={1}{2}", new object[3]
		{
			HttpUtility.UrlEncode(imageUrl),
			id,
			"&IsDlg=1" + ((!((UnsecuredLayoutsPageBase)this).IsDialogMode) ? "&DlgClose=1" : string.Empty)
		});
	}

	protected string GetImageUrl(object id)
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}?RenditionID={1}", new object[2]
		{
			SPUtility.GetFullUrl(((UnsecuredLayoutsPageBase)this).Site, imageUrl),
			id
		});
	}

	protected static string GetRenditionInfo(object rendition, string property)
	{
		return ImageRendition.GetPropertyValue(rendition, property);
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
	}

	public string GetCallbackResult()
	{
		try
		{
			SPFile val = ImageFile;
			if (val.RequiresCheckout && val.CheckedOutByUser == null)
			{
				val.CheckOut();
			}
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
		return null;
	}
}
