using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ButtonSection : UserControl
{
	private const string c_showProgessOnclick = "SubmitButtonOnClick('{0}');";

	private ITemplate _Template_Buttons;

	protected Control RptControls;

	protected PlaceHolder PlaceHolderButtonCancel;

	protected HtmlInputButton BtnCancel;

	protected HtmlImage ImageProgress;

	protected HtmlGenericControl LargeFileDiv;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Buttons
	{
		get
		{
			return _Template_Buttons;
		}
		set
		{
			_Template_Buttons = value;
		}
	}

	public bool ShowLargeFileText
	{
		get
		{
			object obj = ViewState["ShowLargeFileText"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShowLargeFileText"] = value;
		}
	}

	public bool ShowSectionLine
	{
		get
		{
			object obj = ViewState["ShowSectionLine"];
			if (obj == null)
			{
				return !TopButtons;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShowSectionLine"] = value;
		}
	}

	public bool TopButtons
	{
		get
		{
			object obj = ViewState["TopButtons"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["TopButtons"] = value;
		}
	}

	public bool SmallSectionLine
	{
		get
		{
			object obj = ViewState["SmallSectionLine"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["SmallSectionLine"] = value;
		}
	}

	public bool ShowStandardCancelButton
	{
		get
		{
			object obj = ViewState["ShowStandardCancelButton"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShowStandardCancelButton"] = value;
		}
	}

	public short CancelButtonTabIndex
	{
		get
		{
			object obj = ViewState["CancelButtonTabIndex"];
			if (obj == null)
			{
				return 0;
			}
			return (short)obj;
		}
		set
		{
			ViewState["CancelButtonTabIndex"] = value;
		}
	}

	public int BottomSpacing
	{
		get
		{
			object obj = ViewState["BottomSpacing"];
			if (obj == null)
			{
				return 40;
			}
			return (int)obj;
		}
		set
		{
			ViewState["BottomSpacing"] = value;
		}
	}

	public int TopSpacing
	{
		get
		{
			object obj = ViewState["TopSpacing"];
			if (obj == null)
			{
				return 10;
			}
			return (int)obj;
		}
		set
		{
			ViewState["TopSpacing"] = value;
		}
	}

	protected string SectionLineHeight
	{
		get
		{
			if (SmallSectionLine)
			{
				return "1px";
			}
			return "2px";
		}
	}

	public string ControlToShowProgress
	{
		get
		{
			object obj = ViewState["ControlToShowProgress"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ControlToShowProgress"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Buttons != null)
		{
			RptControls.Controls.Clear();
			Template_Buttons.InstantiateIn(RptControls);
		}
		ScriptLink.RegisterOnDemand(Page, "inplview.js", localizable: false);
		if (!base.IsPostBack && ImageProgress != null)
		{
			ImageProgress.Style.Add(HtmlTextWriterStyle.Display, "none");
			if (!string.IsNullOrWhiteSpace(ControlToShowProgress))
			{
				object obj = RptControls.FindControl(ControlToShowProgress);
				if (obj != null)
				{
					if (obj is Button button)
					{
						string value = button.Attributes["onclick"] + string.Format(CultureInfo.InvariantCulture, "SubmitButtonOnClick('{0}');", new object[1] { button.ClientID });
						button.Attributes.Add("onclick", value);
					}
					else if (obj is HtmlInputButton htmlInputButton)
					{
						string value2 = htmlInputButton.Attributes["onclick"] + string.Format(CultureInfo.InvariantCulture, "SubmitButtonOnClick('{0}');", new object[1] { htmlInputButton.ClientID });
						htmlInputButton.Attributes.Add("onclick", value2);
					}
				}
			}
		}
		if (!base.IsPostBack && LargeFileDiv != null && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.List != null)
		{
			string text = Thread.CurrentThread.CurrentUICulture.Name.ToLowerInvariant();
			LargeFileDiv.InnerHtml = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("L_LargeFileWarning") + "&nbsp;&nbsp;", new object[2]
			{
				"<a style='white-space:nowrap' onclick=\"window.open('http://office.microsoft.com/" + text + "/support/sync-a-library-to-your-computer-HA102832401.aspx', '_blank')\" href='#'>",
				"</a>"
			});
			TakeOfflineCommandHelpers.GetScriptCode(SPContext.Current.Web, SPContext.Current.List, SPContext.Current, out var takeOfflineToClient, out var takeOfflineDisabledScriptBooleanExpression);
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlAnchor.Attributes.Add("style", "white-space:nowrap");
			htmlAnchor.Attributes.Add("onclick", takeOfflineToClient);
			htmlAnchor.HRef = "javascript:";
			htmlAnchor.Title = SPResource.GetString(CultureInfo.CurrentUICulture, "SyncActionButtonTooltip");
			htmlAnchor.InnerHtml = "<span>" + SPResource.GetString(CultureInfo.CurrentUICulture, "L_LargeFileSync") + "</span>";
			LargeFileDiv.Controls.Add(htmlAnchor);
			LargeFileDiv.Attributes.Add("isHidden", takeOfflineDisabledScriptBooleanExpression);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		PlaceHolderButtonCancel.Visible = ShowStandardCancelButton;
		if (PlaceHolderButtonCancel.Visible)
		{
			BtnCancel.Attributes.Add("onclick", SPHttpUtility.NoEncode(ButtonHelpers.GetCancelButtonOnClick(Page, Context)));
			BtnCancel.Attributes.Add("accesskey", SPHttpUtility.HtmlEncode(SPResource.GetString("CancelButtonAccessKey")));
			if (ViewState["CancelButtonTabIndex"] != null)
			{
				BtnCancel.Attributes["TabIndex"] = CancelButtonTabIndex.ToString(CultureInfo.InvariantCulture);
			}
		}
	}
}
