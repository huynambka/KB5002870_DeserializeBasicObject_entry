using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class FormatPicker : WebControl, IPostBackDataHandler, IPostBackEventHandler
{
	private string panelWidth = "";

	private string labelCssClass = "";

	private string inputCssClass = "";

	private string format = "";

	private string formatValue = "";

	private string onChangeJS = "";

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

	public string PanelWidth
	{
		get
		{
			return panelWidth;
		}
		set
		{
			panelWidth = value;
		}
	}

	public string LabelCssClass
	{
		get
		{
			return labelCssClass;
		}
		set
		{
			labelCssClass = value;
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
		Page.ClientScript.RegisterClientScriptInclude("formatPicker", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/FormatPicker.js");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		writer.WriteLine("<style type=\"text/css\">.{0}_formatPickup_Input{{width:100px;}}</style>", ClientID);
		writer.WriteLine("<table cellpadding=0 cellspacing=2 border=0 >\r\n\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t<td><input id='{0}_txtFormat' class='{4}' style='width:{1};' maxlength=127>&nbsp;<img id='{0}_imgButton' src='' width='20' height='20' align='absmiddle' onclick='{0}_FormatPicker.imgButton_Click()'></td>\r\n\t\t\t\t\t</tr>\r\n\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t<td>\r\n\t\t\t\t\t\t\t<div id='{0}_pnlDetails' style='display:none;border:solid 1px #cccccc;'>\r\n\t\t\t\t\t\t\t\t<table cellpadding=3 cellspacing=0 border=0 width=100%>\r\n\t\t\t\t\t\t\t\t<tr>\r\n\t\t\t\t\t\t\t\t\t<td class='{3}'>Format Type</td>\r\n\t\t\t\t\t\t\t\t\t<td><select id='{0}_ddlFormat' name='{0}_ddlFormat' class='{0}_formatPickup_Input {4}' onchange='{0}_FormatPicker.ddlFormat_Change();' /></td>\r\n\t\t\t\t\t\t\t\t</tr>\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t<tr id='{0}_trPrecision'>\r\n\t\t\t\t\t\t\t\t\t<td class='{3}'>Precision Specifier</td>\r\n\t\t\t\t\t\t\t\t\t<td><input id='{0}_txtPrecision' name='{0}_txtPrecision' onchange='{0}_FormatPicker.txtPrecision_Change();' class='{0}_formatPickup_Input {4}' maxlength=2/></select></td>\r\n\t\t\t\t\t\t\t\t</tr>\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t<tr id='{0}_trFormatString'>\r\n\t\t\t\t\t\t\t\t\t<td class='{3}'>Format String</td>\r\n\t\t\t\t\t\t\t\t\t<td><input id='{0}_txtFormatString' name='{0}_txtFormatString' onchange='{0}_FormatPicker.txtFormatString_Change();' class='{0}_formatPickup_Input {4}'/></td>\r\n\t\t\t\t\t\t\t\t</tr>\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t<tr id='{0}_trSample'>\r\n\t\t\t\t\t\t\t\t\t<td class='{3}'>Sample</td>\r\n\t\t\t\t\t\t\t\t\t<td><input id='{0}_txtSample' class='{0}_formatPickup_Input {4}' style='background-color:#efefef;'/></td>\r\n\t\t\t\t\t\t\t\t</tr>\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t\t<tr><td colspan=2  class='{3}' style='background-color:#ffffe1'>\r\n\t\t\t\t\t\t\t\t\t<div id='{0}_pnlDescription' style='width:{2};'></div>\r\n\t\t\t\t\t\t\t\t</td></tr>\r\n\t\t\t\t\t\t\t\t</table>\r\n\t\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t</div>\r\n\t\t\t\t\t\t</td> \r\n\t\t\t\t\t</tr>\r\n\t\t\t\t</table>", ClientID, Width.ToString(), PanelWidth.ToString(), labelCssClass, inputCssClass);
		writer.WriteLine("\r\n\t\t\t\t<script type='text/javascript'>\r\n\t\t\t\t\tvar {0}_FormatPicker = new JFormatPicker('{0}', false, \"{1}\"); \r\n\t\t\t\t\t{0}_FormatPicker.Initialize('{2}', '{3}');\r\n\t\t\t\t</script>", ClientID, onChangeJS, format, formatValue);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		object obj = base.SaveControlState();
		return new object[3] { obj, format, formatValue };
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
			formatValue = (string)array[2];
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
			format = postCollection[ClientID + "_txtFormatString"];
			formatValue = postCollection[ClientID + "_ddlFormat"];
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
