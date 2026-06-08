using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002201 RID: 8705
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FieldMetadata : FormComponent
	{
		// Token: 0x1700658C RID: 25996
		// (get) Token: 0x060155E5 RID: 87525 RVA: 0x00838DE4 File Offset: 0x00836FE4
		// (set) Token: 0x060155E6 RID: 87526 RVA: 0x00838E5B File Offset: 0x0083705B
		public string FieldName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_fieldName))
				{
					Control control = TemplateBasedControl.GetParentTemplateBasedControl(this);
					while (control != null && !(control is FieldMetadata) && !(control is TemplateContainer))
					{
						control = TemplateBasedControl.GetParentTemplateBasedControl(control);
					}
					if (control is FieldMetadata)
					{
						this.m_fieldName = ((FieldMetadata)control).FieldName;
					}
					else if (control is TemplateContainer)
					{
						this.m_fieldName = ((TemplateContainer)control).FieldName;
					}
				}
				return this.m_fieldName;
			}
			set
			{
				this.m_fieldName = value;
			}
		}

		// Token: 0x1700658D RID: 25997
		// (get) Token: 0x060155E7 RID: 87527 RVA: 0x00838E64 File Offset: 0x00837064
		public virtual SPField Field
		{
			get
			{
				if (this.m_fld != null)
				{
					return this.m_fld;
				}
				string fieldName = this.FieldName;
				if (fieldName == null || base.Fields == null)
				{
					return null;
				}
				this.m_fld = base.Fields.GetFieldByInternalName(fieldName, false);
				if (this.m_fld == null && base.Item != null)
				{
					this.m_fld = base.Item.Fields.GetFieldByInternalName(fieldName, false);
				}
				if (this.m_fld == null)
				{
					this.m_fld = base.Fields.GetFieldByDisplayName(fieldName, false);
				}
				if (this.m_fld == null && base.Item != null)
				{
					this.m_fld = base.Item.Fields.GetFieldByDisplayName(fieldName, false);
				}
				if (this.m_fld == null)
				{
					try
					{
						Guid empty = Guid.Empty;
						if (SPUtility.TryParseGuid(fieldName, out empty))
						{
							this.m_fld = base.Fields.GetFieldById(empty, false);
							if (this.m_fld == null && base.Item != null)
							{
								this.m_fld = base.Item.Fields.GetFieldById(empty, false);
							}
						}
					}
					catch (ArgumentNullException)
					{
					}
					catch (FormatException)
					{
					}
					catch (OverflowException)
					{
					}
				}
				return this.m_fld;
			}
		}

		// Token: 0x1700658E RID: 25998
		// (get) Token: 0x060155E8 RID: 87528 RVA: 0x00838FA0 File Offset: 0x008371A0
		internal bool BaseVisible
		{
			get
			{
				return base.Visible;
			}
		}

		// Token: 0x1700658F RID: 25999
		// (get) Token: 0x060155E9 RID: 87529 RVA: 0x00838FA8 File Offset: 0x008371A8
		// (set) Token: 0x060155EA RID: 87530 RVA: 0x00838FBA File Offset: 0x008371BA
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Field != null && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006590 RID: 26000
		// (get) Token: 0x060155EB RID: 87531 RVA: 0x00838FC4 File Offset: 0x008371C4
		// (set) Token: 0x060155EC RID: 87532 RVA: 0x008390B8 File Offset: 0x008372B8
		public virtual int DisplaySize
		{
			get
			{
				if (this.m_displaySize == 0 && this.Parent != null)
				{
					if (this.Parent is FieldMetadata)
					{
						this.m_displaySize = ((FieldMetadata)this.Parent).DisplaySize;
					}
					else if (this.Parent.Parent is FieldMetadata)
					{
						this.m_displaySize = ((FieldMetadata)this.Parent.Parent).DisplaySize;
					}
					if (this.m_displaySize == 0 && this.Field != null && !string.IsNullOrEmpty(this.Field.DisplaySize))
					{
						try
						{
							this.m_displaySize = Convert.ToInt32(this.Field.DisplaySize, CultureInfo.InvariantCulture);
						}
						catch (FormatException)
						{
							throw new SPException(SPResource.GetString("InvalidDisplaySize", new object[] { this.Field.Title }));
						}
					}
				}
				return this.m_displaySize;
			}
			set
			{
				this.m_displaySize = value;
			}
		}

		// Token: 0x17006591 RID: 26001
		// (get) Token: 0x060155ED RID: 87533 RVA: 0x008390C1 File Offset: 0x008372C1
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400DDD4 RID: 56788
		private string m_fieldName;

		// Token: 0x0400DDD5 RID: 56789
		private SPField m_fld;

		// Token: 0x0400DDD6 RID: 56790
		private int m_displaySize;
	}
}
