using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002352 RID: 9042
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class GoBackButton : FormComponent
	{
		// Token: 0x170069B2 RID: 27058
		// (get) Token: 0x06016280 RID: 90752 RVA: 0x0087B029 File Offset: 0x00879229
		protected override string DefaultTemplateName
		{
			get
			{
				return "CancelCloseButton";
			}
		}

		// Token: 0x170069B3 RID: 27059
		// (get) Token: 0x06016281 RID: 90753 RVA: 0x0087B030 File Offset: 0x00879230
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170069B4 RID: 27060
		// (get) Token: 0x06016282 RID: 90754 RVA: 0x0087B034 File Offset: 0x00879234
		internal Button ButtonControl
		{
			get
			{
				if (this.m_oldGoBackButton == null)
				{
					Button button = (Button)this.TemplateContainer.FindControl("diidIOGoBack");
					if (button == null)
					{
						throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "CancelCloseButton" }));
					}
					this.m_oldGoBackButton = button;
				}
				return this.m_oldGoBackButton;
			}
		}

		// Token: 0x170069B5 RID: 27061
		// (get) Token: 0x06016283 RID: 90755 RVA: 0x0087B08F File Offset: 0x0087928F
		// (set) Token: 0x06016284 RID: 90756 RVA: 0x0087B097 File Offset: 0x00879297
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_command = value;
				this.ViewState["RibbonCommand"] = value;
			}
		}

		// Token: 0x06016285 RID: 90757 RVA: 0x0087B0BC File Offset: 0x008792BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs args)
		{
			base.OnPreRender(args);
			if (this.Visible && !string.IsNullOrEmpty(this.RibbonCommand) && base.RenderContext.CurrentPageComponent != null && base.RenderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
			{
				((SPListFormWebPartPageComponent)base.RenderContext.CurrentPageComponent).AddFormSubmitButton(this);
			}
			if (this.Web.UIVersion > 3 && base.ItemContext != null && base.ItemContext.FormContext.FormMode == SPControlMode.Display && !base.ItemContext.FormContext.IsFocusSet && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
			{
				this.ButtonControl.Focus();
			}
		}

		// Token: 0x06016286 RID: 90758 RVA: 0x0087B174 File Offset: 0x00879374
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			Button button = (Button)this.TemplateContainer.FindControl("diidIOGoBack");
			if (button == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "CancelCloseButton" }));
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				button.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextClose", new object[0]));
				button.AccessKey = SPResource.GetString("ButtonTextCloseAK", new object[0]);
			}
			else
			{
				button.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextCancel", new object[0]));
				button.AccessKey = SPResource.GetString("ButtonTextCancelAK", new object[0]);
			}
			if (base.ShouldDisableFormButton)
			{
				button.Enabled = false;
				return;
			}
			string text = null;
			if (base.List != null && base.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				text = SPUtility.GetRedirectUrl(this.Context.Request, null);
				if (string.IsNullOrEmpty(text))
				{
					text = ((base.ControlMode == SPControlMode.New || this.ListItem == null || this.ListItem.IsNew) ? base.List.RootFolderUrl : SPResourcePath.GetDecodedUrlOrDefault(this.ListItem.File.ServerRelativePath));
				}
				bool flag = SPUtility.DetermineRedirectUrl(text, SPRedirectFlags.UseSource, this.Context, null, out text);
				if (!flag || string.IsNullOrEmpty(text))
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
				return;
			}
			button.OnClientClick = "STSNavigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');return false;";
		}

		// Token: 0x0400E360 RID: 58208
		private Button m_oldGoBackButton;

		// Token: 0x0400E361 RID: 58209
		private string m_command = "Ribbon.ListForm.Edit.Commit.Cancel";
	}
}
