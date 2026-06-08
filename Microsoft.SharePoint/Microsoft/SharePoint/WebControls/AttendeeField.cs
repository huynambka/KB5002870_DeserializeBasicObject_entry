using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022AE RID: 8878
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AttendeeField : BaseFieldControl
	{
		// Token: 0x170067B5 RID: 26549
		// (get) Token: 0x06015CD0 RID: 89296 RVA: 0x0085A7E2 File Offset: 0x008589E2
		protected override string DefaultTemplateName
		{
			get
			{
				return "UserField";
			}
		}

		// Token: 0x170067B6 RID: 26550
		// (get) Token: 0x06015CD1 RID: 89297 RVA: 0x0085A7EC File Offset: 0x008589EC
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				string text = "";
				if (this.Page.IsPostBack)
				{
					this.m_peopleEditor.Validate();
				}
				ArrayList resolvedEntities = this.m_peopleEditor.ResolvedEntities;
				if (resolvedEntities.Count > 0)
				{
					PickerEntity pickerEntity = (PickerEntity)resolvedEntities[0];
					string text2 = pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] as string;
					if (string.IsNullOrEmpty(text2))
					{
						throw new SPFieldValidationException(SPResource.GetString("UserMissingEmailAddress", new object[] { pickerEntity.DisplayText }));
					}
					text = pickerEntity.Key;
				}
				return text;
			}
		}

		// Token: 0x06015CD2 RID: 89298 RVA: 0x0085A88B File Offset: 0x00858A8B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
		}

		// Token: 0x06015CD3 RID: 89299 RVA: 0x0085A89C File Offset: 0x00858A9C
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
			if (base.ControlMode == SPControlMode.Edit)
			{
				throw new NotSupportedException();
			}
			this.m_peopleEditor = (PeopleEditor)this.TemplateContainer.FindControl("UserField");
			if (this.m_peopleEditor == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "UserField" }));
			}
			this.m_peopleEditor.TabIndex = this.TabIndex;
			this.m_peopleEditor.CssClass = this.CssClass;
			this.m_peopleEditor.ValidatorEnabled = true;
			SPFieldText spfieldText = (SPFieldText)this.Field;
			this.m_peopleEditor.AllowEmpty = !spfieldText.Required;
			this.m_peopleEditor.MultiSelect = false;
		}

		// Token: 0x0400E058 RID: 57432
		private PeopleEditor m_peopleEditor;
	}
}
