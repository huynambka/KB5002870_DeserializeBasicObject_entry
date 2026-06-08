using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022AA RID: 8874
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class BooleanField : BaseFieldControl
	{
		// Token: 0x1700679F RID: 26527
		// (get) Token: 0x06015C9D RID: 89245 RVA: 0x00858DFC File Offset: 0x00856FFC
		// (set) Token: 0x06015C9E RID: 89246 RVA: 0x00858E54 File Offset: 0x00857054
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode == SPControlMode.Display)
				{
					SPFieldBoolean spfieldBoolean = (SPFieldBoolean)this.Field;
					return spfieldBoolean.DefaultValue == "1";
				}
				if (this.m_checkboxControl.Checked)
				{
					return true;
				}
				return false;
			}
			set
			{
				if (value != null)
				{
					this.EnsureChildControls();
					if (value is bool)
					{
						this.m_checkboxControl.Checked = (bool)value;
						return;
					}
					this.m_checkboxControl.Checked = (bool)this.Field.GetFieldValue(value as string);
				}
			}
		}

		// Token: 0x170067A0 RID: 26528
		// (get) Token: 0x06015C9F RID: 89247 RVA: 0x00858EA5 File Offset: 0x008570A5
		protected override string DefaultTemplateName
		{
			get
			{
				return "BooleanField";
			}
		}

		// Token: 0x06015CA0 RID: 89248 RVA: 0x00858EAC File Offset: 0x008570AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.m_checkboxControl != null)
			{
				this.m_checkboxControl.Focus();
			}
		}

		// Token: 0x06015CA1 RID: 89249 RVA: 0x00858ED0 File Offset: 0x008570D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if (this.Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.m_checkboxControl = (CheckBox)this.TemplateContainer.FindControl("BooleanField");
			if (this.m_checkboxControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "BooleanField" }));
			}
			this.m_checkboxControl.TabIndex = this.TabIndex;
		}

		// Token: 0x06015CA2 RID: 89250 RVA: 0x00858F5C File Offset: 0x0085715C
		internal void SetFirstFieldForNextPage()
		{
			this.EnsureChildControls();
			SPFieldBoolean spfieldBoolean = (SPFieldBoolean)this.Field;
			if (spfieldBoolean == null)
			{
				return;
			}
			if (this.m_checkboxControl.Checked)
			{
				if (spfieldBoolean.JumpToYesField != null)
				{
					base.ItemContext.FormContext.NextFieldName = spfieldBoolean.JumpToYesField;
					return;
				}
			}
			else if (spfieldBoolean.JumpToNoField != null)
			{
				base.ItemContext.FormContext.NextFieldName = spfieldBoolean.JumpToNoField;
			}
		}

		// Token: 0x0400E03E RID: 57406
		private CheckBox m_checkboxControl;
	}
}
