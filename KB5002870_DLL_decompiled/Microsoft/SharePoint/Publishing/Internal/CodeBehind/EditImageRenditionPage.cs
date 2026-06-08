using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class EditImageRenditionPage : BasePublishingPage
{
	private const string ImageUrlQueryString = "ImageUrl";

	private const string RenditionIdQueryString = "RenditionId";

	private const int MaxDisplaySize = 500;

	private string imageUrl;

	private ImageRendition imageRendition;

	private SPFile imageFile;

	protected ImageCrop imageCropTool;

	private SPFile ImageFile
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			if (imageFile == null)
			{
				if (string.IsNullOrEmpty(imageUrl) || !Uri.TryCreate(imageUrl, UriKind.Relative, out var _))
				{
					throw new SPException(Resources.GetString("ErrorInvalidImageUrl"));
				}
				imageFile = ((UnsecuredLayoutsPageBase)this).Web.GetFile(imageUrl);
				if (imageFile == null || !imageFile.Exists)
				{
					throw new SPException(Resources.GetString("ErrorInvalidImageUrl"));
				}
			}
			return imageFile;
		}
	}

	private ImageRendition Rendition
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			if (imageRendition == null)
			{
				if (!int.TryParse(((Page)(object)this).Request.QueryString["RenditionId"], NumberStyles.Integer, CultureInfo.CurrentCulture, out var result))
				{
					throw new SPException(Resources.GetString("ErrorInvalidRendition"));
				}
				ImageRenditionCollection renditionsCached = SiteImageRenditions.GetRenditionsCached(SPContext.Current.Site.ID);
				imageRendition = renditionsCached.GetRenditionById(result);
				if (imageRendition == null)
				{
					throw new SPException(Resources.GetString("ErrorInvalidRendition"));
				}
			}
			return imageRendition;
		}
	}

	protected string PreviewTitle => string.Format(CultureInfo.CurrentCulture, Resources.GetString("EditImageRenditionPreview"), new object[1] { Rendition.DisplayFullName });

	protected string RenditionSize => Rendition.DisplaySize;

	protected bool ShowCheckOutWarning => !ImageFile.RequiresCheckout;

	protected override void OnLoad(EventArgs e)
	{
		imageUrl = ((Page)(object)this).Request.QueryString["ImageUrl"];
		if (!((Page)(object)this).IsPostBack)
		{
			SPFile file = ImageFile;
			ImageRendition rendition = Rendition;
			((Page)(object)this).Title = string.Format(CultureInfo.CurrentCulture, Resources.GetString("EditImageRenditionTitle"), new object[1] { rendition.DisplayFullName });
			GetImageSizes(file, out var imageWidth, out var imageHeight);
			ImageCroppingSizes imageCroppingSizes = ImageCroppingSizes.ReadFromFile(rendition, file, imageWidth, imageHeight);
			imageCropTool.Src = imageUrl;
			imageCropTool.DisplayWidth = Math.Min(imageWidth, 500);
			imageCropTool.LockAspectRatio = rendition.Width > 0 && rendition.Height > 0;
			imageCropTool.CropWidth = rendition.Width;
			imageCropTool.CropHeight = rendition.Height;
			imageCropTool.SelectedWidth = imageCroppingSizes.CropWidth;
			imageCropTool.SelectedHeight = imageCroppingSizes.CropHeight;
			imageCropTool.SelectedX = imageCroppingSizes.CropStartX;
			imageCropTool.SelectedY = imageCroppingSizes.CropStartY;
		}
	}

	private static void GetImageSizes(SPFile file, out int imageWidth, out int imageHeight)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			using Stream stream = file.OpenBinaryStream();
			using Image image = Image.FromStream(stream);
			imageWidth = image.Width;
			imageHeight = image.Height;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1382146u, ULSCat.msoulscat_CMS_Publishing, ex, "Unable to open image file {0} to read the source image width and height.", file.Url);
			throw new SPException(Resources.GetString("ErrorCannotOpenImage"), ex);
		}
	}

	private void RedirectToManageRenditionsOrClose()
	{
		if (string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["DlgClose"]))
		{
			SPUtility.Redirect(string.Format(CultureInfo.CurrentCulture, "ManageImageRenditions.aspx?imageUrl={0}", new object[1] { HttpUtility.UrlEncode(imageUrl) }), (SPRedirectFlags)5, HttpContext.Current);
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "closeDialog", "closeDialog();");
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		SPFile val = ImageFile;
		try
		{
			if (val.RequiresCheckout)
			{
				SPUser checkedOutByUser = val.CheckedOutByUser;
				if (checkedOutByUser == null || ((SPMember)checkedOutByUser).ID != ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID)
				{
					val.CheckOut();
				}
			}
			ImageRendition rendition = Rendition;
			ImageCroppingSizes imageCroppingSizes = new ImageCroppingSizes();
			imageCroppingSizes.CropStartX = imageCropTool.SelectedX;
			imageCroppingSizes.CropStartY = imageCropTool.SelectedY;
			imageCroppingSizes.CropWidth = imageCropTool.SelectedWidth;
			imageCroppingSizes.CropHeight = imageCropTool.SelectedHeight;
			GetImageSizes(val, out imageCroppingSizes.SourceImageWidth, out imageCroppingSizes.SourceImageHeight);
			imageCroppingSizes.WriteToFile(rendition, val);
			RedirectToManageRenditionsOrClose();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1382147u, ULSCat.msoulscat_CMS_Publishing, ex, "Error saving the image rendition customzation data for {0}", val.Url);
			throw;
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		RedirectToManageRenditionsOrClose();
	}
}
