using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F67 RID: 3943
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class InputFormControl : UserControl
	{
		// Token: 0x170030D4 RID: 12500
		// (get) Token: 0x0600A04D RID: 41037 RVA: 0x00412734 File Offset: 0x00410934
		// (set) Token: 0x0600A04E RID: 41038 RVA: 0x00412761 File Offset: 0x00410961
		public string LabelText
		{
			get
			{
				string text = this.ViewState["LabelText"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LabelText"] = value;
			}
		}

		// Token: 0x170030D5 RID: 12501
		// (get) Token: 0x0600A04F RID: 41039 RVA: 0x00412774 File Offset: 0x00410974
		// (set) Token: 0x0600A050 RID: 41040 RVA: 0x004127A1 File Offset: 0x004109A1
		public string LabelAssociatedControlId
		{
			get
			{
				string text = this.ViewState["LabelAssociatedControlId"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["LabelAssociatedControlId"] = value;
			}
		}

		// Token: 0x170030D6 RID: 12502
		// (get) Token: 0x0600A051 RID: 41041 RVA: 0x004127B4 File Offset: 0x004109B4
		// (set) Token: 0x0600A052 RID: 41042 RVA: 0x004127E1 File Offset: 0x004109E1
		public string ExampleText
		{
			get
			{
				string text = this.ViewState["ExampleText"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ExampleText"] = value;
			}
		}

		// Token: 0x170030D7 RID: 12503
		// (get) Token: 0x0600A053 RID: 41043 RVA: 0x004127F4 File Offset: 0x004109F4
		// (set) Token: 0x0600A054 RID: 41044 RVA: 0x004127FC File Offset: 0x004109FC
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_LabelText
		{
			get
			{
				return this._Template_LabelText;
			}
			set
			{
				this._Template_LabelText = value;
			}
		}

		// Token: 0x170030D8 RID: 12504
		// (get) Token: 0x0600A055 RID: 41045 RVA: 0x00412805 File Offset: 0x00410A05
		// (set) Token: 0x0600A056 RID: 41046 RVA: 0x0041280D File Offset: 0x00410A0D
		[TemplateContainer(typeof(UserControl))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_Control
		{
			get
			{
				return this._Template_Control;
			}
			set
			{
				this._Template_Control = value;
			}
		}

		// Token: 0x170030D9 RID: 12505
		// (get) Token: 0x0600A057 RID: 41047 RVA: 0x00412816 File Offset: 0x00410A16
		// (set) Token: 0x0600A058 RID: 41048 RVA: 0x0041281E File Offset: 0x00410A1E
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate Template_ExampleText
		{
			get
			{
				return this._Template_ExampleText;
			}
			set
			{
				this._Template_ExampleText = value;
			}
		}

		// Token: 0x0600A059 RID: 41049 RVA: 0x00412828 File Offset: 0x00410A28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_LabelText != null)
			{
				this.PlaceHolderLabelText.Controls.Clear();
				this.Template_LabelText.InstantiateIn(this.PlaceHolderLabelText);
			}
			if (this.Template_Control != null)
			{
				this.PlaceHolderControl.Controls.Clear();
				this.Template_Control.InstantiateIn(this.PlaceHolderControl);
			}
			if (this.Template_ExampleText != null)
			{
				this.PlaceHolderExampleText.Controls.Clear();
				this.Template_ExampleText.InstantiateIn(this.PlaceHolderExampleText);
			}
		}

		// Token: 0x0600A05A RID: 41050 RVA: 0x004128B8 File Offset: 0x00410AB8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Template_LabelText == null)
			{
				this.LiteralLabelText.Text = SPHttpUtility.HtmlEncode(this.LabelText);
				if (!string.IsNullOrEmpty(this.LabelAssociatedControlId))
				{
					this.LiteralLabelText.AssociatedControlID = this.LabelAssociatedControlId;
				}
			}
			if (this.Template_ExampleText != null)
			{
				this.PanelExample.Visible = true;
			}
			else if (string.IsNullOrEmpty(this.ExampleText))
			{
				this.PanelExample.Visible = false;
			}
			else
			{
				this.PanelExample.Visible = true;
				this.LiteralExampleText.Text = SPHttpUtility.HtmlEncode(this.ExampleText);
			}
			if (this.ValidatorIds.Count > 0)
			{
				string text = this.ClientID + "_validators";
				for (int i = 0; i < this.ValidatorIds.Count; i++)
				{
					SPPageContentManager.RegisterArrayDeclaration(this.Page, SPHttpUtility.NoEncode(text), "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(this._validatorIds[i]) + "'");
				}
			}
		}

		// Token: 0x170030DA RID: 12506
		// (get) Token: 0x0600A05B RID: 41051 RVA: 0x004129C1 File Offset: 0x00410BC1
		private List<string> ValidatorIds
		{
			get
			{
				if (this._validatorIds == null)
				{
					this.FindValidators();
				}
				return this._validatorIds;
			}
		}

		// Token: 0x0600A05C RID: 41052 RVA: 0x004129D8 File Offset: 0x00410BD8
		private void FindValidators()
		{
			this._validatorIds = new List<string>();
			if (this.HasControls())
			{
				foreach (object obj in this.Controls)
				{
					Control control = (Control)obj;
					this.RecursiveFindValidators(control);
				}
			}
		}

		// Token: 0x0600A05D RID: 41053 RVA: 0x00412A44 File Offset: 0x00410C44
		private void RecursiveFindValidators(Control c)
		{
			if (c is IValidator)
			{
				this._validatorIds.Add(c.ClientID);
			}
			if (c.HasControls())
			{
				foreach (object obj in c.Controls)
				{
					Control control = (Control)obj;
					this.RecursiveFindValidators(control);
				}
			}
		}

		// Token: 0x170030DB RID: 12507
		// (get) Token: 0x0600A05E RID: 41054 RVA: 0x00412AC0 File Offset: 0x00410CC0
		// (set) Token: 0x0600A05F RID: 41055 RVA: 0x00412AE9 File Offset: 0x00410CE9
		public bool SmallIndent
		{
			get
			{
				object obj = this.ViewState["SmallIndent"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["SmallIndent"] = value;
			}
		}

		// Token: 0x170030DC RID: 12508
		// (get) Token: 0x0600A060 RID: 41056 RVA: 0x00412B01 File Offset: 0x00410D01
		protected int IndentSize
		{
			get
			{
				if (this.SmallIndent)
				{
					return 3;
				}
				return 11;
			}
		}

		// Token: 0x170030DD RID: 12509
		// (get) Token: 0x0600A061 RID: 41057 RVA: 0x00412B0F File Offset: 0x00410D0F
		public Control ControlContainer
		{
			get
			{
				return this.PlaceHolderControl;
			}
		}

		// Token: 0x04005C27 RID: 23591
		private const int NORMAL_INDENT_SIZE = 11;

		// Token: 0x04005C28 RID: 23592
		private const int SMALL_INDENT_SIZE = 3;

		// Token: 0x04005C29 RID: 23593
		private ITemplate _Template_LabelText;

		// Token: 0x04005C2A RID: 23594
		private ITemplate _Template_Control;

		// Token: 0x04005C2B RID: 23595
		private ITemplate _Template_ExampleText;

		// Token: 0x04005C2C RID: 23596
		protected PlaceHolder PlaceHolderLabelText;

		// Token: 0x04005C2D RID: 23597
		protected Label LiteralLabelText;

		// Token: 0x04005C2E RID: 23598
		protected PlaceHolder PlaceHolderControl;

		// Token: 0x04005C2F RID: 23599
		protected PlaceHolder PlaceHolderExampleText;

		// Token: 0x04005C30 RID: 23600
		protected Literal LiteralExampleText;

		// Token: 0x04005C31 RID: 23601
		protected PlaceHolder PanelExample;

		// Token: 0x04005C32 RID: 23602
		private List<string> _validatorIds;
	}
}
