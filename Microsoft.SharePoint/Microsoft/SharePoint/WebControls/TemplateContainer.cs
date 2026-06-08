using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023AC RID: 9132
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TemplateContainer : TemplateBasedControl
	{
		// Token: 0x17006B1C RID: 27420
		// (get) Token: 0x06016656 RID: 91734 RVA: 0x00893F44 File Offset: 0x00892144
		// (set) Token: 0x06016657 RID: 91735 RVA: 0x00893F93 File Offset: 0x00892193
		internal string FieldName
		{
			get
			{
				if (this.m_fieldName == null)
				{
					Control control = TemplateBasedControl.GetParentTemplateBasedControl(this);
					while (control != null && !(control is FieldMetadata))
					{
						control = TemplateBasedControl.GetParentTemplateBasedControl(control);
					}
					if (control is FieldMetadata)
					{
						this.m_fieldName = ((FieldMetadata)control).FieldName;
					}
				}
				return this.m_fieldName;
			}
			set
			{
				this.m_fieldName = value;
			}
		}

		// Token: 0x17006B1D RID: 27421
		// (get) Token: 0x06016658 RID: 91736 RVA: 0x00893F9C File Offset: 0x0089219C
		// (set) Token: 0x06016659 RID: 91737 RVA: 0x00893FED File Offset: 0x008921ED
		internal SPControlMode ControlMode
		{
			get
			{
				if (this.m_renderMode == SPControlMode.Invalid)
				{
					Control parentFormComponentControl = FormControlHelper.GetParentFormComponentControl(this);
					if (parentFormComponentControl != null)
					{
						if (parentFormComponentControl is FormComponent)
						{
							this.m_renderMode = ((FormComponent)parentFormComponentControl).ControlMode;
						}
						else
						{
							this.m_renderMode = ((TemplateContainer)parentFormComponentControl).ControlMode;
						}
					}
				}
				return this.m_renderMode;
			}
			set
			{
				this.m_renderMode = value;
			}
		}

		// Token: 0x17006B1E RID: 27422
		// (get) Token: 0x0601665A RID: 91738 RVA: 0x00893FF8 File Offset: 0x008921F8
		// (set) Token: 0x0601665B RID: 91739 RVA: 0x00894049 File Offset: 0x00892249
		internal SPContext ItemContext
		{
			get
			{
				if (this.m_renderContext == null)
				{
					Control parentFormComponentControl = FormControlHelper.GetParentFormComponentControl(this);
					if (parentFormComponentControl != null)
					{
						if (parentFormComponentControl is FormComponent)
						{
							this.m_renderContext = ((FormComponent)parentFormComponentControl).ItemContext;
						}
						else
						{
							this.m_renderContext = ((TemplateContainer)parentFormComponentControl).ItemContext;
						}
					}
				}
				return this.m_renderContext;
			}
			set
			{
				this.m_renderContext = value;
			}
		}

		// Token: 0x0400E554 RID: 58708
		private string m_fieldName;

		// Token: 0x0400E555 RID: 58709
		private SPControlMode m_renderMode;

		// Token: 0x0400E556 RID: 58710
		private SPContext m_renderContext;
	}
}
