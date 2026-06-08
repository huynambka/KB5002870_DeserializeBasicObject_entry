using System;
using System.Collections.Specialized;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls.Dialogs;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class FontPicker : WebControl, IPostBackDataHandler, IPostBackEventHandler
{
	private Font font = new Font(FontFamily.GenericSansSerif, 10f, FontStyle.Underline);

	private string onChangeJS = "";

	private string path = "";

	private string inputCssClass = "";

	private string buttonSize = "18px";

	public Font SelectedFont
	{
		get
		{
			return font;
		}
		set
		{
			font = value;
		}
	}

	public string OnChangeJS
	{
		get
		{
			return onChangeJS;
		}
		set
		{
			onChangeJS = value;
		}
	}

	public string Path
	{
		get
		{
			return path;
		}
		set
		{
			path = value;
		}
	}

	public string InputCssClass
	{
		get
		{
			return inputCssClass;
		}
		set
		{
			inputCssClass = value;
		}
	}

	public string ButtonSize
	{
		get
		{
			return buttonSize;
		}
		set
		{
			buttonSize = value;
		}
	}

	public event EventHandler FontChanged;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page != null)
		{
			Page.RegisterRequiresPostBack(this);
			Page.RegisterRequiresControlState(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string url = ResolveUrl(path + "Dialogs/Scripts/FontPicker.js");
		Page.ClientScript.RegisterClientScriptInclude(GetType(), "Dialogs-FontPickerJS", url);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string text = ResolveUrl(path + "Dialogs/FontPickerDialog.aspx");
		writer.WriteLine("<input id=\"{0}_Text\" style=\"vertical-align:middle;width:{1};\" class=\"{8}\" value=\"{2}, {3}pt\" onchange=\"{4}\" maxlength=\"255\" \r\n\t\t\t\t\t/><input id=\"{0}_Name\" name=\"{0}_Name\" type=\"hidden\" value=\"{2}\"\r\n\t\t\t\t\t/><input id=\"{0}_Size\" name=\"{0}_Size\" type=\"hidden\" value=\"{3}\"\r\n\t\t\t\t\t/><input id=\"{0}_Style\" name=\"{0}_Style\" type=\"hidden\" value=\"{5}\"\r\n\t\t\t\t\t/><input type=\"button\" value=\"v\" style=\"width:{9}; height:{9}; vertical-align:middle;\" onClick=\"ShowFontModalDialog('{0}', '{6}', '{7}');\" />", ClientID, Width, font.FontFamily.Name, font.SizeInPoints, onChangeJS, (int)font.Style, text, onChangeJS.Replace("'", "\\'"), inputCssClass, buttonSize);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		object obj = base.SaveControlState();
		return new object[2] { obj, font };
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadControlState(object savedState)
	{
		base.LoadControlState(savedState);
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			LoadViewState(array[0]);
			font = (Font)array[1];
		}
	}

	protected virtual void OnFontChanged(EventArgs e)
	{
		if (this.FontChanged != null)
		{
			this.FontChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		Verify.ArgumentNotNull(postCollection, "postCollection", 0u, ULSCat.msoulscat_mosschart);
		if (Enabled && Visible)
		{
			try
			{
				Font font = this.font;
				string familyName = postCollection[ClientID + "_Name"];
				float emSize = (float)Convert.ToDouble(postCollection[ClientID + "_Size"], CultureInfo.InvariantCulture);
				FontStyle style = (FontStyle)Convert.ToInt32(postCollection[ClientID + "_Style"], CultureInfo.InvariantCulture);
				this.font = new Font(familyName, emSize, style, GraphicsUnit.Point);
				if (this.font.FontFamily != font.FontFamily || this.font.SizeInPoints != font.SizeInPoints || this.font.Style != font.Style)
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
		OnFontChanged(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "fontChanged")
		{
			OnFontChanged(EventArgs.Empty);
		}
	}
}
