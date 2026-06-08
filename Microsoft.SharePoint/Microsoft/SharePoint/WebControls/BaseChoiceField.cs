using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A6 RID: 8870
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class BaseChoiceField : BaseFieldControl
	{
		// Token: 0x17006797 RID: 26519
		// (get) Token: 0x06015C7E RID: 89214 RVA: 0x008579E8 File Offset: 0x00855BE8
		protected TextBox FillInTextBoxControl
		{
			get
			{
				if (this.m_fillInTextBoxControl == null && this.Field != null)
				{
					this.m_fillInTextBoxControl = new TextBox();
					this.m_fillInTextBoxControl.MaxLength = 255;
					this.m_fillInTextBoxControl.TabIndex = -1;
					this.m_fillInTextBoxControl.ToolTip = SPResource.GetString("FillInOptionTextTooltip", new object[] { base.FieldTitle, this.FillInOptionText });
					if (!string.IsNullOrEmpty(this.Field.IMEMode))
					{
						this.m_fillInTextBoxControl.Style.Add("ime-mode", this.Field.IMEMode);
					}
				}
				return this.m_fillInTextBoxControl;
			}
		}

		// Token: 0x17006798 RID: 26520
		// (get) Token: 0x06015C7F RID: 89215 RVA: 0x00857A9C File Offset: 0x00855C9C
		protected int NumberOfChoices
		{
			get
			{
				if (this.m_numberOfChoices < 0)
				{
					SPFieldMultiChoice spfieldMultiChoice = (SPFieldMultiChoice)this.Field;
					if (spfieldMultiChoice != null)
					{
						this.m_numberOfChoices = spfieldMultiChoice.Choices.Count;
					}
				}
				return this.m_numberOfChoices;
			}
		}

		// Token: 0x17006799 RID: 26521
		// (get) Token: 0x06015C80 RID: 89216 RVA: 0x00857AD8 File Offset: 0x00855CD8
		// (set) Token: 0x06015C81 RID: 89217 RVA: 0x00857B0B File Offset: 0x00855D0B
		protected virtual string FillInOptionText
		{
			get
			{
				if (this.m_fillInOptionText == null || this.m_fillInOptionText.Length == 0)
				{
					this.m_fillInOptionText = SPResource.GetString("ChoiceFieldFillInChoiceText", new object[0]);
				}
				return this.m_fillInOptionText;
			}
			set
			{
				this.m_fillInOptionText = value;
			}
		}

		// Token: 0x06015C82 RID: 89218 RVA: 0x00857B14 File Offset: 0x00855D14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (this.Field.Required && (this.Value == null || this.Value.ToString().Length == 0))
			{
				base.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
				base.IsValid = false;
				return;
			}
			if (base.List != null && base.List.BaseType == SPBaseType.DocumentLibrary && this.Value != null && (long)this.Value.ToString().Length > 255L)
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", new object[] { 255L });
				base.IsValid = false;
			}
		}

		// Token: 0x0400E02F RID: 57391
		private TextBox m_fillInTextBoxControl;

		// Token: 0x0400E030 RID: 57392
		private int m_numberOfChoices = -1;

		// Token: 0x0400E031 RID: 57393
		private string m_fillInOptionText;
	}
}
