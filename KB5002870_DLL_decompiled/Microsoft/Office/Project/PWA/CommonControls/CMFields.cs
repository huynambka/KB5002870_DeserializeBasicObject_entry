using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CMFields : WebControl
{
	private struct FieldData
	{
		public string fieldKey;

		public string fieldName;

		public double fieldVal;

		public FieldData(string aKey, string aName, double aVal)
		{
			fieldKey = aKey;
			fieldName = aName;
			fieldVal = aVal;
		}
	}

	private List<FieldData> fields = new List<FieldData>();

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	[Description("false for editable constraint, true for read-only metrics")]
	public bool IsReadOnly
	{
		get
		{
			return (bool)ViewState["cmfIsReadOnly"];
		}
		set
		{
			ViewState["cmfIsReadOnly"] = value;
		}
	}

	public string Title
	{
		get
		{
			string text = (string)ViewState["cmfTitle"];
			if (text != null)
			{
				return text;
			}
			return "";
		}
		set
		{
			ViewState["cmfTitle"] = value;
		}
	}

	public string DoClick
	{
		get
		{
			string text = (string)ViewState["doClick"];
			if (text != null)
			{
				return text;
			}
			return "";
		}
		set
		{
			ViewState["doClick"] = value;
		}
	}

	public string LinkText
	{
		get
		{
			string text = (string)ViewState["linkText"];
			if (text != null)
			{
				return text;
			}
			return "";
		}
		set
		{
			ViewState["linkText"] = value;
		}
	}

	public bool IsVisible
	{
		get
		{
			return ViewState["isVisible"] != null && (bool)ViewState["isVisible"];
		}
		set
		{
			ViewState["isVisible"] = value;
		}
	}

	public CMFields()
	{
		Width = new Unit(200.0, UnitType.Pixel);
	}

	public void AddField(string aKey, string aName, double aValue)
	{
		fields.Add(new FieldData(aKey, aName, aValue));
	}

	private string GetStartupScript()
	{
		StringBuilder stringBuilder = new StringBuilder(500);
		stringBuilder.AppendLine("<script type=\"text/javascript\">");
		stringBuilder.AppendLine(string.Format("  InitCMFieldsObject(\"{0}\", {1});", ClientID, IsReadOnly ? "true" : "false"));
		foreach (FieldData field in fields)
		{
			stringBuilder.AppendLine($"  $get(\"{ClientID}\").AddField( \"{field.fieldKey}\", \"{field.fieldName}\", {field.fieldVal});");
		}
		stringBuilder.AppendLine("</script>");
		return stringBuilder.ToString();
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.Register(Page, PJUtility.PWALibraryPath("cmfields.js"), false);
		base.OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("\r\n            <div id=\"{0}\" class='cmfields' style='width:{1}px;'>\r\n               <div class='cmfields-header'>\r\n                  <span class='cmfields-title' style='float:{6};'>{2}</span><span class='cmfields-control' role='button' tabindex=0 style='display:{3};float:{7};' onkeydown='if (event.keyCode==13 || event.keyCode == 32) {4};' onclick='{4};return false;'>{5}</span>\r\n               </div>\r\n               <table class='cmfields-content' cellspacing='0' cellpadding='0' style='width:{1}px;text-align:{6}'></table>\r\n            </div>", ClientID, Width.Value, Title, IsVisible ? "inline" : "none", DoClick, LinkText, PJContext.Current.IsLanguageCultureRightToLeft ? "right" : "left", PJContext.Current.IsLanguageCultureRightToLeft ? "left" : "right");
		Page.ClientScript.RegisterStartupScript(Page.GetType(), ClientID + "_Init", GetStartupScript());
	}
}
