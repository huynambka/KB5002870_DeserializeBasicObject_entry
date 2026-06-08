using System;
using System.Collections.Specialized;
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
public class FormatPicker : WebControl, IPostBackDataHandler, IPostBackEventHandler
{
	private string format = "";

	private string formatPickerValue = "";

	private string onChangeJS = "";

	private string path = "";

	private string inputCssClass = "";

	private string buttonSize = "18px";

	public string Format
	{
		get
		{
			return format;
		}
		set
		{
			format = value;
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

	public event EventHandler FormatChanged;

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
		string url = ResolveUrl(path + "Dialogs/Scripts/FormatPicker.js");
		Page.ClientScript.RegisterClientScriptInclude(GetType(), "Dialogs-FormatPickerJS", url);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string text = ResolveUrl(path + "Dialogs/FormatPickerDialog.aspx");
		writer.WriteLine("<input id=\"{0}_Format\" name=\"{0}_Format\" style=\"vertical-align:middle;width:{1};\" class=\"{7}\" value=\"{2}\" onchange=\"{5}\" maxlength=\"127\" \r\n\t\t\t\t\t/><input id=\"{0}_Val\" name=\"{0}_Val\" type=\"hidden\" value=\"{3}\"\r\n\t\t\t\t\t/><input type=\"button\" value=\"v\" style=\"width:{8}; height:{8}; vertical-align:middle;\" onClick=\"ShowFormatModalDialog('{0}', '{4}', '{6}');\" />", ClientID, Width, format, formatPickerValue, text, onChangeJS, onChangeJS.Replace("'", "\\'"), inputCssClass, buttonSize);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		object obj = base.SaveControlState();
		return new object[3] { obj, format, formatPickerValue };
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadControlState(object savedState)
	{
		base.LoadControlState(savedState);
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			LoadViewState(array[0]);
			format = (string)array[1];
			formatPickerValue = (string)array[2];
		}
	}

	protected virtual void OnFormatChanged(EventArgs e)
	{
		if (this.FormatChanged != null)
		{
			this.FormatChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		Verify.ArgumentNotNull(postCollection, "postCollection", 0u, ULSCat.msoulscat_mosschart);
		if (Enabled && Visible)
		{
			string text = format;
			format = postCollection[ClientID + "_Format"];
			formatPickerValue = postCollection[ClientID + "_Val"];
			if (format != text)
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
		OnFormatChanged(EventArgs.Empty);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "formatChanged")
		{
			OnFormatChanged(EventArgs.Empty);
		}
	}
}
