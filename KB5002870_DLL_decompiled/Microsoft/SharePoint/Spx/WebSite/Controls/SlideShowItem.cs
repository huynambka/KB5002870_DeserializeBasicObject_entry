using System.ComponentModel;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("ImageURL")]
public class SlideShowItem
{
	private string imageURL;

	private string caption;

	[Description("This is the URL of the image to be displayed.  It can either be a URL relative to the page this control appears in, or it can be an absolute URL reference.")]
	public string ImageURL
	{
		get
		{
			if (imageURL != null)
			{
				return imageURL;
			}
			return string.Empty;
		}
		set
		{
			imageURL = value;
		}
	}

	[DefaultValue("")]
	[Description("This is an optional attribute that contains text that will be displayed under the image as it is shown.")]
	public string Caption
	{
		get
		{
			if (caption != null)
			{
				return caption;
			}
			return string.Empty;
		}
		set
		{
			caption = value;
		}
	}

	public SlideShowItem(string imageURL, string caption)
	{
		this.imageURL = imageURL;
		this.caption = caption;
	}

	public SlideShowItem(string imageURL)
		: this(imageURL, null)
	{
	}

	public SlideShowItem()
		: this(null, null)
	{
	}

	public override string ToString()
	{
		return ImageURL;
	}
}
