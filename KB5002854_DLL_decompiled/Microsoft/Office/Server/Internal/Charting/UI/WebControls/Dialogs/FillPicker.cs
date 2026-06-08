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
public class FillPicker : WebControl, IPostBackDataHandler, IPostBackEventHandler
{
	private Color startColor = Color.Empty;

	private Color endColor = Color.Empty;

	private int gradientStyle;

	private int hatchingStyle;

	private string path = "";

	private string inputCssClass = "";

	private string buttonSize = "18px";

	private string onChangeJS = "";

	public Color StartColor
	{
		get
		{
			return startColor;
		}
		set
		{
			startColor = value;
		}
	}

	public Color EndColor
	{
		get
		{
			return endColor;
		}
		set
		{
			endColor = value;
		}
	}

	public int GradientStyle
	{
		get
		{
			return gradientStyle;
		}
		set
		{
			gradientStyle = value;
		}
	}

	public int HatchingStyle
	{
		get
		{
			return hatchingStyle;
		}
		set
		{
			hatchingStyle = value;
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

	public event EventHandler FillChanged;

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
		string url = ResolveUrl(path + "Dialogs/Scripts/FillPicker.js");
		Page.ClientScript.RegisterClientScriptInclude(GetType(), "Dialogs-FillPickerJS", url);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string text = ResolveUrl(path + "Dialogs/ColorPickerDialog.aspx");
		writer.WriteLine("<input id=\"{0}_Name\" style=\"vertical-align:middle;width:{1};background-color:{2};\" class=\"{3}\"\r\n\t\t\t\t\t/><input id=\"{0}_startARGB\" name=\"{0}_startARGB\" type=\"hidden\" value=\"{4}\"\r\n\t\t\t\t\t/><input id=\"{0}_endARGB\" name=\"{0}_endARGB\" type=\"hidden\" value=\"{5}\"\r\n\t\t\t\t\t/><input id=\"{0}_gradient\" name=\"{0}_gradient\" type=\"hidden\" value=\"{6}\"\r\n\t\t\t\t\t/><input id=\"{0}_hatching\" name=\"{0}_hatching\" type=\"hidden\" value=\"{7}\"\r\n\t\t\t\t\t/><input type=\"button\" value=\"v\" style=\"width:{8}; height:{8}; vertical-align:middle;\" onClick=\"ShowColorModalDialog('{0}', '{9}', '{10}');\" />", ClientID, Width, ColorTranslator.ToHtml(startColor), inputCssClass, startColor.ToArgb(), endColor.ToArgb(), gradientStyle, hatchingStyle, buttonSize, text, onChangeJS.Replace("'", "\\'"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		object obj = base.SaveControlState();
		return new object[5]
		{
			obj,
			startColor.ToArgb(),
			endColor.ToArgb(),
			gradientStyle,
			hatchingStyle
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
			startColor = Color.FromArgb((int)array[1]);
			endColor = Color.FromArgb((int)array[2]);
			gradientStyle = (int)array[3];
			hatchingStyle = (int)array[4];
		}
	}

	protected virtual void OnFillChanged(EventArgs e)
	{
		if (this.FillChanged != null)
		{
			this.FillChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		Verify.ArgumentNotNull(postCollection, "postCollection", 0u, ULSCat.msoulscat_mosschart);
		if (Enabled && Visible)
		{
			int num = startColor.ToArgb();
			int num2 = Convert.ToInt32(postCollection[ClientID + "_startARGB"], CultureInfo.InvariantCulture);
			startColor = Color.FromArgb(num2);
			int num3 = endColor.ToArgb();
			int num4 = Convert.ToInt32(postCollection[ClientID + "_endARGB"], CultureInfo.InvariantCulture);
			endColor = Color.FromArgb(num4);
			int num5 = gradientStyle;
			gradientStyle = Convert.ToInt32(postCollection[ClientID + "_gradient"], CultureInfo.InvariantCulture);
			int num6 = hatchingStyle;
			hatchingStyle = Convert.ToInt32(postCollection[ClientID + "_hatching"], CultureInfo.InvariantCulture);
			if (num2 != num || num4 != num3 || gradientStyle != num5 || hatchingStyle != num6)
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
		OnFillChanged(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "fillChanged")
		{
			OnFillChanged(EventArgs.Empty);
		}
	}
}
