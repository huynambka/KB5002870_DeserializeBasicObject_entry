using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GoBackButton : FormComponent
{
	private Button m_oldGoBackButton;

	private string m_command = "Ribbon.ListForm.Edit.Commit.Cancel";

	protected override string DefaultTemplateName => "CancelCloseButton";

	public override bool ComponentRequiresPostback => false;

	internal Button ButtonControl
	{
		get
		{
			if (m_oldGoBackButton == null)
			{
				Button button = (Button)TemplateContainer.FindControl("diidIOGoBack");
				if (button == null)
				{
					throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "CancelCloseButton"));
				}
				m_oldGoBackButton = button;
			}
			return m_oldGoBackButton;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand
	{
		get
		{
			return m_command;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_command = value;
			ViewState["RibbonCommand"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs args)
	{
		base.OnPreRender(args);
		if (Visible && !string.IsNullOrEmpty(RibbonCommand) && base.RenderContext.CurrentPageComponent != null && base.RenderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
		{
			((SPListFormWebPartPageComponent)base.RenderContext.CurrentPageComponent).AddFormSubmitButton(this);
		}
		if (Web.UIVersion > 3 && base.ItemContext != null && base.ItemContext.FormContext.FormMode == SPControlMode.Display && !base.ItemContext.FormContext.IsFocusSet && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
		{
			ButtonControl.Focus();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		Button button = (Button)TemplateContainer.FindControl("diidIOGoBack");
		if (button == null)
		{
			throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "CancelCloseButton"));
		}
		if (base.ControlMode == SPControlMode.Display)
		{
			button.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextClose"));
			button.AccessKey = SPResource.GetString("ButtonTextCloseAK");
		}
		else
		{
			button.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextCancel"));
			button.AccessKey = SPResource.GetString("ButtonTextCancelAK");
		}
		if (base.ShouldDisableFormButton)
		{
			button.Enabled = false;
			return;
		}
		string text = null;
		if (base.List != null && base.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			text = SPUtility.GetRedirectUrl(Context.Request, null);
			if (string.IsNullOrEmpty(text))
			{
				text = ((base.ControlMode == SPControlMode.New || ListItem == null || ListItem.IsNew) ? base.List.RootFolderUrl : SPResourcePath.GetDecodedUrlOrDefault(ListItem.File.ServerRelativePath));
			}
			if (!SPUtility.DetermineRedirectUrl(text, SPRedirectFlags.UseSource, Context, null, out text) || string.IsNullOrEmpty(text))
			{
				text = base.List.RootFolderUrl;
			}
		}
		else
		{
			text = base.RedirectUrl;
		}
		if (SPContext.Current.IsPopUI)
		{
			button.OnClientClick = "setTimeout(function(){window.frameElement.cancelPopUp();}, 0); return false;";
		}
		else
		{
			button.OnClientClick = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');return false;";
		}
	}
}
