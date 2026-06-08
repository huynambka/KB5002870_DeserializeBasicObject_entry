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
public class ColorPicker : WebControl, IPostBackDataHandler, IPostBackEventHandler
{
	private Color color = Color.Black;

	private string path = "";

	private string inputCssClass = "";

	private string buttonSize = "18px";

	private string onChangeJS = "";

	public Color SelectedColor
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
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

	public event EventHandler ColorChanged;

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
		string url = ResolveUrl(path + "Dialogs/Scripts/ColorPicker.js");
		Page.ClientScript.RegisterClientScriptInclude(GetType(), "Dialogs-ColorPickerJS", url);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string text = ResolveUrl(path + "Dialogs/ColorPickerDialog.aspx");
		writer.WriteLine("<input id=\"{0}_Name\" ReadOnly=\"ReadOnly\" style=\"vertical-align:middle;width:{1};background-color:{2};\" class=\"{5}\"\r\n\t\t\t\t\t/><input id=\"{0}_ARGB\" name=\"{0}_ARGB\" type=\"hidden\" value=\"{3}\"\r\n\t\t\t\t\t/><input type=\"button\" value=\"v\" style=\"width:{6}; height:{6}; vertical-align:middle;\" onClick=\"ShowColorModalDialog('{0}', '{4}', '{7}');\" />", ClientID, Width, ColorTranslator.ToHtml(color), color.ToArgb(), text, inputCssClass, buttonSize, onChangeJS.Replace("'", "\\'"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		object obj = base.SaveControlState();
		return new object[2]
		{
			obj,
			color.ToArgb()
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadControlState(object savedState)
	{
		base.LoadControlState(savedState);
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			LoadViewState(array[0]);
			color = Color.FromArgb((int)array[1]);
		}
	}

	protected virtual void OnColorChanged(EventArgs e)
	{
		if (this.ColorChanged != null)
		{
			this.ColorChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		Verify.ArgumentNotNull(postCollection, "postCollection", 0u, ULSCat.msoulscat_mosschart);
		if (Enabled && Visible)
		{
			int num = color.ToArgb();
			int num2 = Convert.ToInt32(postCollection[ClientID + "_ARGB"], CultureInfo.InvariantCulture);
			color = Color.FromArgb(num2);
			if (num2 != num)
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
		OnColorChanged(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "colorChanged")
		{
			OnColorChanged(EventArgs.Empty);
		}
	}
}
