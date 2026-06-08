using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Description("Displays error items in an expandable/collapsible list.")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[ToolboxData("<{0}:ErrorSummary runat=server></{0}:ErrorSummary>")]
public class ErrorSummary : UserControl, INamingContainer
{
	public enum Severity
	{
		Error,
		Warning,
		Message
	}

	private class ErrorSummaryItem : IComparable<ErrorSummaryItem>
	{
		private string text = string.Empty;

		private string description = string.Empty;

		private Severity severity;

		public Severity Severity => severity;

		public string Text => text;

		public string Description => description;

		public ErrorSummaryItem(string text)
		{
			this.text = text;
		}

		public ErrorSummaryItem(Severity severity, string text)
		{
			this.text = text;
			this.severity = severity;
		}

		public ErrorSummaryItem(string text, string description)
		{
			this.text = text;
			this.description = description;
		}

		public ErrorSummaryItem(Severity severity, string text, string description)
		{
			this.text = text;
			this.description = description;
			this.severity = severity;
		}

		public int CompareTo(ErrorSummaryItem other)
		{
			if (other == null)
			{
				return 1;
			}
			return Severity.CompareTo(other.Severity);
		}
	}

	private List<ErrorSummaryItem> _items = new List<ErrorSummaryItem>();

	private bool _isSorted = true;

	private string _headerText = "Error Summary";

	private List<ErrorSummaryItem> Items => _items;

	[Browsable(true)]
	[Description("Gets or sets the value indicating whether the items are sorted by Severity.")]
	public bool IsSorted
	{
		get
		{
			return _isSorted;
		}
		set
		{
			_isSorted = value;
		}
	}

	[Browsable(true)]
	[Description("Gets or sets the text displayed in the control's header")]
	public string HeaderText
	{
		get
		{
			return _headerText;
		}
		set
		{
			_headerText = value;
		}
	}

	public void AddException(Exception exception)
	{
		Items.Add(new ErrorSummaryItem(exception.Message, exception.ToString()));
	}

	public void AddItem(Severity severity, string text, string description)
	{
		Items.Add(new ErrorSummaryItem(severity, text, description));
	}

	public void AddItem(Severity severity, string text)
	{
		Items.Add(new ErrorSummaryItem(severity, text));
	}

	public void AddItem(string text, string description)
	{
		Items.Add(new ErrorSummaryItem(text, description));
	}

	public void AddItem(string text)
	{
		Items.Add(new ErrorSummaryItem(text));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.ClientScript.IsClientScriptIncludeRegistered("JS_ErrorSummary"))
		{
			Page.ClientScript.RegisterClientScriptInclude("JS_ErrorSummary", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/ErrorSummary.js");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Items.Count == 0)
		{
			return;
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		Controls.Add(htmlGenericControl);
		htmlGenericControl.Attributes["class"] = "ERROR_FRAME_HEADER ERROR_FRAME_HEADER_" + htmlGenericControl.ClientID;
		HtmlImage htmlImage = new HtmlImage();
		htmlGenericControl.Controls.Add(htmlImage);
		htmlImage.Attributes["onclick"] = ClientID + ".ToggleFrame();";
		htmlImage.Src = Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/PropertyGrid/white-closed.png";
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		htmlGenericControl.Controls.Add(htmlAnchor);
		htmlAnchor.HRef = "#";
		htmlAnchor.Attributes["onclick"] = ClientID + ".ToggleFrame(); return false;";
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
		htmlAnchor.Controls.Add(htmlGenericControl2);
		htmlGenericControl2.InnerText = HeaderText;
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
		htmlGenericControl.Controls.Add(htmlGenericControl3);
		htmlGenericControl3.Attributes["class"] = "ERROR_FRAME ERROR_FRAME_" + htmlGenericControl3.ClientID;
		htmlGenericControl3.Style[HtmlTextWriterStyle.Display] = "none";
		if (IsSorted)
		{
			Items.Sort();
		}
		foreach (ErrorSummaryItem item in Items)
		{
			if (item != null)
			{
				HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("div");
				htmlGenericControl3.Controls.Add(htmlGenericControl4);
				htmlGenericControl4.Attributes["class"] = "ERROR_HEADER ERROR_HEADER_" + htmlGenericControl4.ClientID;
				HtmlImage htmlImage2 = new HtmlImage();
				htmlGenericControl4.Controls.Add(htmlImage2);
				switch (item.Severity)
				{
				case Severity.Error:
					htmlImage2.Src = Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Error.png";
					break;
				case Severity.Warning:
					htmlImage2.Src = Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Warning.png";
					break;
				case Severity.Message:
					htmlImage2.Src = Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Message.png";
					break;
				}
				HtmlAnchor htmlAnchor2 = new HtmlAnchor();
				if (!string.IsNullOrEmpty(item.Description))
				{
					htmlGenericControl4.Controls.Add(htmlAnchor2);
					htmlAnchor2.HRef = "#";
					htmlAnchor2.Attributes["onclick"] = ClientID + ".ToggleDetails(this); return false;";
				}
				HtmlGenericControl htmlGenericControl5 = new HtmlGenericControl("span");
				if (!string.IsNullOrEmpty(item.Description))
				{
					htmlAnchor2.Controls.Add(htmlGenericControl5);
				}
				else
				{
					htmlGenericControl4.Controls.Add(htmlGenericControl5);
				}
				htmlGenericControl5.InnerHtml = item.Text;
				if (!string.IsNullOrEmpty(item.Description))
				{
					HtmlGenericControl htmlGenericControl6 = new HtmlGenericControl("div");
					htmlGenericControl4.Controls.Add(htmlGenericControl6);
					htmlGenericControl6.Attributes["class"] = "ERROR_DETAILS ERROR_DETAILS_" + htmlGenericControl6.ClientID;
					htmlGenericControl6.Style[HtmlTextWriterStyle.Display] = "none";
					htmlGenericControl6.InnerText = item.Description;
				}
			}
		}
		HtmlGenericControl htmlGenericControl7 = new HtmlGenericControl();
		htmlGenericControl7.TagName = "script";
		htmlGenericControl7.InnerHtml = string.Format(CultureInfo.InvariantCulture, "var {0} = new JErrorSummary('{1}','{2}','{3}','{4}');", ClientID, htmlGenericControl3.ClientID, htmlImage.ClientID, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/PropertyGrid/white-closed.png", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/PropertyGrid/white-open.png");
		htmlGenericControl7.Attributes["type"] = "text/javascript";
		Controls.Add(htmlGenericControl7);
		base.Render(writer);
	}
}
