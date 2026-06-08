using System;
using System.Web.UI;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class ImagePropDialog : WebHostingDialogBase
{
	protected void Page_Load(object sender, EventArgs e)
	{
	}

	protected string GetTitle()
	{
		return ((Page)(object)this).Request["Mode"] switch
		{
			"Padding" => GetString("ImagePropDialog.PaddingTitle"), 
			"AltText" => GetString("ImagePropDialog.AltTextTitle"), 
			"BorderWidth" => GetString("ImagePropDialog.BorderWidthTitle"), 
			_ => string.Empty, 
		};
	}

	protected string GetSubTitle()
	{
		return ((Page)(object)this).Request["Mode"] switch
		{
			"Padding" => GetString("ImagePropDialog.PaddingSubtitle"), 
			"AltText" => GetString("ImagePropDialog.AltTextSubtitle"), 
			"BorderWidth" => GetString("ImagePropDialog.BorderWidthSubtitle"), 
			_ => string.Empty, 
		};
	}
}
