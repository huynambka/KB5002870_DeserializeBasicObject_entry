using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class NewImageRenditionSettingsPage : BasePublishingPage
{
	private const int NewItemId = -1;

	private ImageRenditionCollection siteRenditionsCached;

	private ImageRendition editingRenditionCached;

	protected InputFormTextBox renditionNameTextbox;

	protected InputFormTextBox renditionWidthTextbox;

	protected InputFormTextBox renditionHeightTextbox;

	protected Button saveButton;

	protected int EditId
	{
		get
		{
			string value = ((Page)(object)this).Request.QueryString["Id"];
			if (!string.IsNullOrEmpty(value))
			{
				return Convert.ToInt32(value, CultureInfo.CurrentCulture);
			}
			return -1;
		}
	}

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

	internal ImageRendition EditingRendition
	{
		get
		{
			if (editingRenditionCached == null && EditId != -1)
			{
				editingRenditionCached = SiteRenditions.GetRenditionById(EditId);
			}
			return editingRenditionCached;
		}
	}

	protected bool IsEdit => EditingRendition != null;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((((Page)(object)this).IsPostBack || ((Page)(object)this).IsCallback) && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!((Page)(object)this).IsPostBack && IsEdit)
		{
			((TextBox)(object)renditionNameTextbox).Text = EditingRendition.Name;
			((TextBox)(object)renditionWidthTextbox).Text = ((EditingRendition.Width >= 0) ? EditingRendition.Width.ToString(CultureInfo.CurrentCulture) : string.Empty);
			((TextBox)(object)renditionHeightTextbox).Text = ((EditingRendition.Height >= 0) ? EditingRendition.Height.ToString(CultureInfo.CurrentCulture) : string.Empty);
		}
	}

	protected void SaveButton_Click(object sender, EventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		ImageRenditionCollection siteRenditions = SiteRenditions;
		ImageRendition imageRendition = (IsEdit ? EditingRendition : new ImageRendition());
		string text = ((TextBox)(object)renditionNameTextbox).Text;
		int size = GetSize(((TextBox)(object)renditionWidthTextbox).Text);
		int size2 = GetSize(((TextBox)(object)renditionHeightTextbox).Text);
		imageRendition.Name = text;
		imageRendition.Width = size;
		imageRendition.Height = size2;
		if (imageRendition.IsValid)
		{
			if (!IsEdit)
			{
				siteRenditions.Add(imageRendition);
			}
			siteRenditions.Update();
			SPUtility.Redirect("ImageRenditionSettings.aspx", (SPRedirectFlags)5, HttpContext.Current);
			return;
		}
		throw new SPException(Resources.GetString("ErrorCreatingImageRendition"));
	}

	private static int GetSize(string value)
	{
		value = value.Replace(" ", string.Empty);
		if (value.EndsWith("px", StringComparison.CurrentCultureIgnoreCase))
		{
			value = value.Substring(0, checked(value.Length - 2));
		}
		if (string.IsNullOrEmpty(value))
		{
			return -1;
		}
		return Convert.ToInt32(value, CultureInfo.CurrentCulture);
	}
}
