using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal class ButtonWithEditor : Button
{
	private const string _Qualifier = "ButtonWithEditor";

	private string _EditorHiddenFieldName;

	private string _Title;

	private string _Description;

	private string _EditorValue;

	private string _EditorValueIdSuffix;

	private string _EditButtonSourceViewEventHandler = "javascript:MsoContentToolpartBasicEdit('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(MakeLayoutsServerRelative("zoombldr.aspx"), true)) + "',{0})";

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
		}
	}

	public string EditorValue
	{
		get
		{
			return _EditorValue;
		}
		set
		{
			_EditorValue = value;
		}
	}

	public string EditorValueIdSuffix
	{
		get
		{
			return _EditorValueIdSuffix;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentOutOfRangeException("EditorValueIdSuffix");
			}
			_EditorValueIdSuffix = value;
			_EditorHiddenFieldName = "ButtonWithEditor" + value;
		}
	}

	private void EnsureHiddenFieldName()
	{
		if (string.IsNullOrEmpty(EditorValueIdSuffix) || string.IsNullOrEmpty(_EditorHiddenFieldName))
		{
			throw new InvalidOperationException();
		}
	}

	private string CreateEditButton(string buttonText, string editButtonEventHandler, string buttonID, string field)
	{
		string text = "";
		if (!Enabled)
		{
			text = "disabled";
		}
		return "<input id=\"" + buttonID + "\" type=\"button\" class=\"UserButton\" style=\"width:" + SPHttpUtility.EcmaScriptStringLiteralEncode(Width.ToString()) + "px;\" value=\"" + SPHttpUtility.HtmlEncode(buttonText) + "\" onclick=\"" + SPHttpUtility.NoEncode(string.Format(editButtonEventHandler, field)) + "\"" + text + " />";
	}

	private static string MakeLayoutsServerRelative(string relativePath)
	{
		try
		{
			SPWeb web = SPContext.Current.Web;
			string text = web.ServerRelativeUrl;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			return text + "_layouts/" + relativePath;
		}
		catch
		{
			return null;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (Page.IsPostBack)
		{
			EnsureHiddenFieldName();
			if (Page.Request.Form[_EditorHiddenFieldName] != null)
			{
				EditorValue = Page.Request.Form[_EditorHiddenFieldName];
			}
		}
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.Register(Page, "ctp.js", SPUtility.ContextCompatibilityLevel < 15);
	}

	protected override void Render(HtmlTextWriter output)
	{
		EnsureHiddenFieldName();
		string text = (string.IsNullOrEmpty(EditorValue) ? string.Empty : EditorValue);
		Page.ClientScript.RegisterHiddenField(_EditorHiddenFieldName, SPHttpUtility.NoEncode(text));
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(Title));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Description));
		output.WriteLine("<br/>");
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		string text2 = CreateEditButton(base.Text, _EditButtonSourceViewEventHandler, ClientID, _EditorHiddenFieldName);
		output.WriteLine(SPHttpUtility.NoEncode(text2));
		output.WriteLine("<br/>");
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
