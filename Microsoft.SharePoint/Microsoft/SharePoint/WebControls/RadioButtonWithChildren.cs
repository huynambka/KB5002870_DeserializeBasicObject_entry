using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002432 RID: 9266
	[DefaultProperty("Text")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RadioButtonWithChildren : RadioButton
	{
		// Token: 0x17006D4A RID: 27978
		// (get) Token: 0x06016C55 RID: 93269 RVA: 0x008B1881 File Offset: 0x008AFA81
		public string JavaScriptSelectorControls
		{
			get
			{
				return "radiobuttonwithchildren.js";
			}
		}

		// Token: 0x17006D4B RID: 27979
		// (get) Token: 0x06016C56 RID: 93270 RVA: 0x008B1888 File Offset: 0x008AFA88
		internal string BlankImage
		{
			get
			{
				return "/_layouts/images/blank.gif";
			}
		}

		// Token: 0x17006D4C RID: 27980
		// (get) Token: 0x06016C57 RID: 93271 RVA: 0x008B1890 File Offset: 0x008AFA90
		// (set) Token: 0x06016C58 RID: 93272 RVA: 0x008B18BB File Offset: 0x008AFABB
		public RadioButtonChildOption Options
		{
			get
			{
				object obj = this.ViewState["Options"];
				if (obj == null)
				{
					return RadioButtonChildOption.None;
				}
				return (RadioButtonChildOption)obj;
			}
			set
			{
				this.ViewState["Options"] = value;
			}
		}

		// Token: 0x17006D4D RID: 27981
		// (get) Token: 0x06016C59 RID: 93273 RVA: 0x008B18D3 File Offset: 0x008AFAD3
		// (set) Token: 0x06016C5A RID: 93274 RVA: 0x008B18DB File Offset: 0x008AFADB
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_ChildControl
		{
			get
			{
				return this.templateChildControl;
			}
			set
			{
				this.templateChildControl = value;
			}
		}

		// Token: 0x17006D4E RID: 27982
		// (get) Token: 0x06016C5B RID: 93275 RVA: 0x008B18E4 File Offset: 0x008AFAE4
		[Bindable(false)]
		protected Panel TemplateChildControlContainer
		{
			get
			{
				this.EnsureChildControls();
				return this.templateChildControlContainer;
			}
		}

		// Token: 0x06016C5C RID: 93276 RVA: 0x008B18F2 File Offset: 0x008AFAF2
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.RegisterClientScript();
		}

		// Token: 0x06016C5D RID: 93277 RVA: 0x008B1904 File Offset: 0x008AFB04
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			ITemplate template_ChildControl = this.Template_ChildControl;
			if (template_ChildControl != null)
			{
				this.templateChildControlContainer = new Panel();
				template_ChildControl.InstantiateIn(this.templateChildControlContainer);
				this.Controls.Add(this.templateChildControlContainer);
			}
		}

		// Token: 0x06016C5E RID: 93278 RVA: 0x008B194C File Offset: 0x008AFB4C
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("<div>");
			base.Render(writer);
			if (this.templateChildControlContainer != null)
			{
				writer.Write("<div style=\"margin-left:20px\">");
				if (!this.Checked && (this.Options == RadioButtonChildOption.HideChildWhenNotSelected || this.Options == RadioButtonChildOption.HideAndDisableChildWhenNotSelected))
				{
					this.TemplateChildControlContainer.Attributes.Add("style", "display:none");
				}
				this.TemplateChildControlContainer.RenderControl(writer);
				writer.Write("</div>");
			}
			writer.Write("</div>");
		}

		// Token: 0x06016C5F RID: 93279 RVA: 0x008B19D4 File Offset: 0x008AFBD4
		private void RegisterClientScript()
		{
			Type typeFromHandle = typeof(RadioButtonWithChildren);
			ScriptLink.Register(this.Page, this.JavaScriptSelectorControls, SPUtility.ContextCompatibilityLevel < 15);
			string text = "RadioButtonWithChildrenGroupState_" + this.Parent.ClientID + "_" + this.GroupName;
			string text2 = string.Format(CultureInfo.InvariantCulture, "var {0} = new RadioGroupPanels(new Array());", new object[] { text });
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeFromHandle, text, text2);
			string text3 = string.Format(CultureInfo.InvariantCulture, "{0}.AddButtonInfo(new RadioButtonWithChildren('{1}','{2}', {3}));", new object[]
			{
				text,
				this.ClientID,
				(this.templateChildControlContainer == null) ? "null" : this.templateChildControlContainer.ClientID,
				RadioButtonWithChildren.ConvertOptionToJavascript(this.Options)
			});
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeFromHandle, this.ClientID, text3);
			if (this.Enabled)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "{0}.OnInit();", new object[] { text });
				SPPageContentManager.RegisterStartupScript(this.Page, typeFromHandle, text + "_init", text4);
			}
			if (string.IsNullOrEmpty(base.Attributes["onclick"]))
			{
				base.Attributes.Add("onclick", text + ".OnClicked()");
				return;
			}
			string text5 = base.Attributes["onclick"];
			base.Attributes.Add("onclick", text + ".OnClicked();" + text5);
		}

		// Token: 0x06016C60 RID: 93280 RVA: 0x008B1B60 File Offset: 0x008AFD60
		private static string ConvertOptionToJavascript(RadioButtonChildOption option)
		{
			return RadioButtonWithChildren.javascriptOptions[(int)option];
		}

		// Token: 0x0400E8B5 RID: 59573
		private static string[] javascriptOptions = new string[] { "RadioButtonWithChildrenInfo_Options_none", "RadioButtonWithChildrenInfo_Options_disable_when_not_selected", "RadioButtonWithChildrenInfo_Options_hide_when_not_selected", "RadioButtonWithChildrenInfo_Options_disable_when_not_selected | RadioButtonWithChildrenInfo_Options_hide_when_not_selected" };

		// Token: 0x0400E8B6 RID: 59574
		private ITemplate templateChildControl;

		// Token: 0x0400E8B7 RID: 59575
		private Panel templateChildControlContainer;
	}
}
