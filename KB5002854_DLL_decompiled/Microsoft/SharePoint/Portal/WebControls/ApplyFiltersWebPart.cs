using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ApplyFiltersWebPart")]
public sealed class ApplyFiltersWebPart : WebPart, IPostBackEventHandler
{
	private string text;

	private ApplyFiltersButtonAlign textAlign;

	private bool showApplyFiltersButton = true;

	private bool allowPersonalizeChoices = true;

	private PostbackLink personalizeChoicesLink;

	private CheckBox personalizeChoicesCheckBox;

	private MessagePanel messagePanel;

	private static string ApplyFiltersPostBackId = "AF";

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string Text
	{
		get
		{
			if (text == null)
			{
				text = StringResourceManager.GetString("Filters_ApplyFilterButton_Text");
			}
			return text;
		}
		set
		{
			text = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public ApplyFiltersButtonAlign Align
	{
		get
		{
			return textAlign;
		}
		set
		{
			textAlign = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowApplyFiltersButton
	{
		get
		{
			return showApplyFiltersButton;
		}
		set
		{
			showApplyFiltersButton = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool AllowPersonalizeChoices
	{
		get
		{
			return allowPersonalizeChoices;
		}
		set
		{
			allowPersonalizeChoices = value;
		}
	}

	private string ApplyFiltersImageId => ((Control)(object)this).ClientID + "_Image";

	public static string SetApplyFiltersActiveScriptName => "SetApplyFiltersActive";

	public static string SetApplyFiltersInactiveScriptName => "SetApplyFiltersInactive";

	public static string ApplyFiltersClientSideScriptName => "ApplyFiltersClientSide";

	private string PostBackFunctionName => ((Control)(object)this).ClientID + "_PostBack";

	private string KeyPressFunctionName => ((Control)(object)this).ClientID + "_KeyPress";

	private string GetApplyFiltersPersonalizeChoicesFunctionName => ((Control)(object)this).ClientID + "_GetPersonalizeChoices";

	private IEnumerable<Control> AllPageControls
	{
		get
		{
			Stack<ControlCollection> controlsStack = new Stack<ControlCollection>();
			for (ControlCollection controls = ((Control)(object)this).Page.Controls; controls != null; controls = ((controlsStack.Count > 0) ? controlsStack.Pop() : null))
			{
				foreach (Control control in controls.OfType<Control>())
				{
					yield return control;
					controlsStack.Push(control.Controls);
				}
			}
		}
	}

	public event EventHandler<EventArgs> OnApplyFilters;

	private void RegisterClientScripts()
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), "ApplyFiltersStateManagementScriptBlock"))
		{
			string text = "\r\nvar applyFilters = new Array();\r\n\r\nfunction " + SetApplyFiltersActiveScriptName + "()\r\n{\r\n    for (var i=0;i<applyFilters.length;i++)\r\n    {\r\n        applyFilters[i].className='ms-applyfiltersactive';\r\n    }\r\n}\r\n\r\nfunction " + SetApplyFiltersInactiveScriptName + "()\r\n{\r\n    for (var i=0;i<applyFilters.length;i++)\r\n    {\r\n        applyFilters[i].className='ms-applyfiltersinactive';\r\n    }\r\n}\r\n\r\nfunction ActiveApplyFiltersMouseOver(imageId)\r\n{\r\n    var obj = document.getElementById(imageId);\r\n    if (!obj)\r\n    {\r\n        return;\r\n    }\r\n\r\n    if (obj.className == 'ms-applyfiltersinactive')\r\n    {\r\n        return;\r\n    }\r\n    obj.className = 'ms-applyfiltershoverover';\r\n}\r\n\r\nfunction ActiveApplyFiltersMouseOut(imageId)\r\n{\r\n    var obj = document.getElementById(imageId);\r\n    if (!obj)\r\n    {\r\n        return;\r\n    }\r\n    if (obj.className == 'ms-applyfiltersinactive')\r\n    {\r\n        return;\r\n    }\r\n    obj.className = 'ms-applyfiltersactive';\r\n}\r\n\r\n\r\nfunction RegisterApplyFilter(imageId)\r\n{\r\n    var image = document.getElementById(imageId);\r\n    if (image != null)\r\n    {\r\n        applyFilters[applyFilters.length]=image;\r\n    }\r\n}\r\n";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ApplyFiltersStateManagementScriptBlock", text);
		}
		string text2 = "if (typeof(" + ApplyFiltersClientSideScriptName + ") == 'function')\r\n{\r\n\tif (" + ApplyFiltersClientSideScriptName + "(" + GetApplyFiltersPersonalizeChoicesFunctionName + "()))\r\n    {" + SetApplyFiltersInactiveScriptName + "();\r\n        return;\r\n    }\r\n}" + ((Control)(object)this).Page.ClientScript.GetPostBackEventReference((Control)(object)this, ApplyFiltersPostBackId) + ";\r\nif (window.event)\r\n{\r\n    window.event.cancelBubble = true;\r\n}\r\nelse if (e != null)\r\n{\r\n    e.stopPropagation();\r\n}";
		string text3 = "\r\nfunction " + GetApplyFiltersPersonalizeChoicesFunctionName + "()\r\n{\r\n    var obj = document.getElementById('" + personalizeChoicesCheckBox.ClientID + "');\r\n    if (!obj)\r\n    {\r\n        return false;\r\n    }\r\n    return obj.checked;\r\n}\r\n\r\nfunction " + PostBackFunctionName + "(e)\r\n{\r\n    " + text2 + "\r\n}\r\n\r\nfunction " + KeyPressFunctionName + "(e)\r\n{    \r\n    if (e.keyCode == 13) \r\n    {\r\n        " + PostBackFunctionName + "(e);\r\n    }\r\n}";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), ((Control)(object)this).ClientID + "_PostBackScripts", text3);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), ((Control)(object)this).ClientID + "_StartUpScript", "RegisterApplyFilter('" + ApplyFiltersImageId + "');");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs args)
	{
		((Control)this).OnLoad(args);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		RegisterClientScripts();
		CssRegistration.Register("Themable/portal.css");
		bool flag = false;
		bool flag2 = ((WebPart)this).WebPartManager != null;
		if (flag2 && ((WebPart)this).WebPartManager.DisplayMode.AllowPageDesign)
		{
			flag = true;
		}
		if (!flag)
		{
			foreach (Control allPageControl in AllPageControls)
			{
				if (allPageControl is IApplyAbleFilter { FilterConfigured: not false } applyAbleFilter && (!flag2 || applyAbleFilter.FilterConnected))
				{
					flag = true;
					break;
				}
			}
		}
		((WebPart)(object)this).Hidden = !flag;
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		List<ToolPart> list = new List<ToolPart>(((WebPart)this).GetToolParts());
		foreach (ToolPart item in list)
		{
			WebPartToolPart val = (WebPartToolPart)(object)((item is WebPartToolPart) ? item : null);
			if (val != null)
			{
				val.Hide((Properties)7);
			}
		}
		list.Insert(0, (ToolPart)(object)new ApplyFiltersToolPart());
		return list.ToArray();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		personalizeChoicesLink = new PostbackLink();
		personalizeChoicesLink.ID = "pclb";
		personalizeChoicesLink.Content = WCUtil.Text(LocStringId.ApplyFilterButton_SaveAsMyDefaults);
		personalizeChoicesLink.Click += personalizeChoicesLink_Click;
		personalizeChoicesLink.EnableViewState = false;
		((Control)(object)this).Controls.Add(personalizeChoicesLink);
		personalizeChoicesCheckBox = new CheckBox();
		personalizeChoicesCheckBox.ID = ((Control)(object)this).ClientID + "_pccb";
		personalizeChoicesCheckBox.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetVersionedString15(LocStringId.ApplyFilterButton_SaveAsMyDefaults));
		personalizeChoicesCheckBox.EnableViewState = false;
		messagePanel = new MessagePanel();
		messagePanel.ID = "mp";
		((Control)(object)this).Controls.Add(messagePanel);
		((Control)this).CreateChildControls();
	}

	private void personalizeChoicesLink_Click(object sender, EventArgs e)
	{
		PersonalizeFilterChoices();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (((Control)this).DesignMode)
		{
			string text = SPContext.Current.Web.Language.ToString(NumberFormatInfo.CurrentInfo);
			string text2 = StringUtility.AppendIfNotLastChar(SPContext.Current.Site.ServerRelativeUrl, '/') + "_layouts/" + text + "/portal.css";
			writer.Write("<link rel=\"stylesheet\" type=\"text/css\" href=\"" + text2 + "\"/>");
		}
		((WebPart)this).Render(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (showApplyFiltersButton)
		{
			RenderApplyFiltersButton(writer);
		}
		RenderPersonalizeChoicesUI(writer);
		messagePanel.RenderControl(writer);
	}

	private void RenderApplyFiltersButton(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (textAlign != ApplyFiltersButtonAlign.Left)
		{
			if (textAlign == ApplyFiltersButtonAlign.Center)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "50%");
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.RenderEndTag();
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Width, "0%");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		if (!string.IsNullOrEmpty(((WebPart)this).Width))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Width, ((WebPart)this).Width);
		}
		else
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "0%");
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Title, Text);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ApplyFiltersImageId);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-applyfiltersinactive");
		writer.AddAttribute(HtmlTextWriterAttribute.Onclick, PostBackFunctionName + "(event);");
		writer.AddAttribute("onkeypress", KeyPressFunctionName + "(event);");
		writer.AddAttribute("onmouseover", "ActiveApplyFiltersMouseOver('" + ApplyFiltersImageId + "');");
		writer.AddAttribute("onmouseout", "ActiveApplyFiltersMouseOut('" + ApplyFiltersImageId + "');");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, "NOWRAP");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.Write(SPHttpUtility.HtmlEncode(Text));
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		if (textAlign != ApplyFiltersButtonAlign.Right)
		{
			if (textAlign == ApplyFiltersButtonAlign.Center)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "50%");
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderPersonalizeChoicesUI(HtmlTextWriter writer)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		bool enabled = false;
		if (((WebPart)this).WebPartManager != null)
		{
			SPWeb web = SPContext.Current.Web;
			SPFile file = web.GetFile(SPAlternateUrl.ContextUri.AbsoluteUri);
			enabled = allowPersonalizeChoices && (int)file.CheckOutType == 2 && ((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)536870912);
		}
		personalizeChoicesCheckBox.Visible = allowPersonalizeChoices && showApplyFiltersButton;
		personalizeChoicesLink.Visible = allowPersonalizeChoices && !showApplyFiltersButton;
		personalizeChoicesCheckBox.Enabled = enabled;
		personalizeChoicesLink.Enabled = enabled;
		personalizeChoicesCheckBox.RenderControl(writer);
		personalizeChoicesLink.RenderControl(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		((Control)(object)this).EnsureChildControls();
		if (string.Compare(eventArgument, ApplyFiltersPostBackId, StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (string.Compare(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, personalizeChoicesCheckBox.ClientID, (SPRequestParameterSource)1), "on", StringComparison.OrdinalIgnoreCase) == 0)
			{
				PersonalizeFilterChoices();
			}
			if (this.OnApplyFilters != null)
			{
				this.OnApplyFilters(this, new EventArgs());
			}
		}
	}

	private void PersonalizeFilterChoices()
	{
		foreach (WebPart webPart in ((WebPart)this).WebPartManager.WebParts)
		{
			if (webPart is IApplyAbleFilter applyAbleFilter)
			{
				applyAbleFilter.SaveCurrentChoicesAsPersonalized();
			}
		}
	}
}
