using System.Globalization;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class Button
{
	public static HtmlControl CreateLabeledImageButton(string name, string imageUrl, string cssClassName, string textResourceName, string tooltipTextResourceName)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = string.Format(CultureInfo.InvariantCulture, "{0}Button", new object[1] { name });
			if (cssClassName != null)
			{
				htmlGenericControl.Attributes.Add("class", cssClassName);
			}
			htmlGenericControl.Attributes.Add("name", name);
			htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString(tooltipTextResourceName));
			htmlGenericControl.Attributes.Add("role", "button");
			htmlGenericControl.Attributes.Add("aria-label", name);
			if (imageUrl != null)
			{
				HtmlImage htmlImage = new HtmlImage();
				htmlGenericControl.Controls.Add(htmlImage);
				htmlImage.Src = imageUrl;
				htmlImage.Attributes.Add("unselectable", "on");
				htmlImage.Attributes.Add("alt", "");
			}
			if (textResourceName != null)
			{
				HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
				htmlGenericControl.Controls.Add(htmlGenericControl2);
				htmlGenericControl2.InnerText = StringResourceManager.GetString(textResourceName);
				htmlGenericControl2.Attributes.Add("unselectable", "on");
			}
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}
}
