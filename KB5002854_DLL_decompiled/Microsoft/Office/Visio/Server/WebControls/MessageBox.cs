using System.Globalization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls;

internal sealed class MessageBox : Frame
{
	private MessageBoxIcon icon;

	private string title;

	private string message;

	public MessageBoxIcon Icon
	{
		get
		{
			return icon;
		}
		set
		{
			icon = value;
		}
	}

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public string Message
	{
		get
		{
			return message;
		}
		set
		{
			message = value;
		}
	}

	public MessageBox()
	{
		CssClass = "VwaFrame VwaMessageBox";
		base.AllowResize = false;
	}

	protected override void CreateContent()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		Controls.Add(htmlGenericControl);
		htmlGenericControl.Attributes.Add("class", "VwaMessageBoxContent");
		base.TitleControl.InnerText = Title;
		htmlGenericControl.Controls.Add(CreateImageControl());
		htmlGenericControl.Controls.Add(CreateMessageControl());
		Controls.Add(CreateButtonBar());
		Controls.Add(CreateDetailPane());
	}

	private static HtmlControl CreateButton(string name, string textResourceName)
	{
		string iD = string.Format(CultureInfo.InvariantCulture, "{0}Button", new object[1] { name });
		HtmlInputButton htmlInputButton = new HtmlInputButton();
		try
		{
			htmlInputButton.ID = iD;
			htmlInputButton.Attributes.Add("name", name);
			htmlInputButton.Attributes.Add("class", "VwaMessageBoxButton");
			htmlInputButton.Value = StringResourceManager.GetString(textResourceName);
			HtmlInputButton result = htmlInputButton;
			htmlInputButton = null;
			return result;
		}
		finally
		{
			htmlInputButton?.Dispose();
		}
	}

	private static HtmlControl CreateDetailPane()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "Detail";
			htmlGenericControl.Attributes.Add("class", "VwaMessageBoxDetail");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlControl CreateImageControl()
	{
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls.Images.AllImages.png");
		}
		string text = "VwaMessageBoxImage";
		text = Icon switch
		{
			MessageBoxIcon.Info => text + " VwaMessageBoxInfo", 
			MessageBoxIcon.Warning => text + " VwaMessageBoxWarn", 
			_ => text + " VwaMessageBoxError", 
		};
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.Attributes.Add("class", "VwaMessageBoxImage");
			htmlGenericControl.Style.Add("float", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.ID = "Image";
			htmlImage.Src = src;
			htmlImage.Attributes.Add("class", text);
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlControl CreateMessageControl()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "Message";
			htmlGenericControl.Attributes.Add("class", "VwaMessageBoxText");
			htmlGenericControl.Attributes.Add("hideFocus", "true");
			htmlGenericControl.InnerText = Message;
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlControl CreateButtonBar()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.Attributes.Add("class", "VwaMessageBoxButtonBar");
			string value = ((Direction == ContentDirection.RightToLeft) ? "left" : "right");
			string value2 = ((Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
			htmlGenericControl.Controls.Add(htmlGenericControl2);
			htmlGenericControl2.Attributes.Add("class", "VwaMessageBoxButton");
			htmlGenericControl2.Style.Add("float", value2);
			htmlGenericControl2.Controls.Add(CreateButton("Detail", "DetailButtonText"));
			HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
			htmlGenericControl.Controls.Add(htmlGenericControl3);
			htmlGenericControl3.Attributes.Add("class", "VwaMessageBoxButton");
			htmlGenericControl3.Style.Add("float", value);
			htmlGenericControl3.Controls.Add(CreateButton("OK", "Page_OkButton_Text"));
			htmlGenericControl3.Controls.Add(CreateButton("Retry", "RetryButtonText"));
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
