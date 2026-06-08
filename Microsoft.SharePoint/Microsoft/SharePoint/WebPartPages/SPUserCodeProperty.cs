using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F3B RID: 12091
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCodeProperty
	{
		// Token: 0x0601D543 RID: 120131 RVA: 0x00A0D08B File Offset: 0x00A0B28B
		public SPUserCodeProperty()
		{
		}

		// Token: 0x0601D544 RID: 120132 RVA: 0x00A0D093 File Offset: 0x00A0B293
		internal SPUserCodeProperty(string name, string value, bool validated, PersonalizableAttribute personalizableAttribute, bool managedLinkFixup, bool managedLinkConvertServerLinksToRelative, bool? requiresDesignerPermission)
		{
			this.m_name = name;
			this.m_value = value;
			this.m_validated = validated;
			this.m_personalizableAttribute = personalizableAttribute;
			this.m_managedLinkFixup = managedLinkFixup;
			this.m_managedLinkConvertServerLinksToRelative = managedLinkConvertServerLinksToRelative;
			this.m_requiresDeisngerPermission = requiresDesignerPermission;
		}

		// Token: 0x17009763 RID: 38755
		// (get) Token: 0x0601D545 RID: 120133 RVA: 0x00A0D0D0 File Offset: 0x00A0B2D0
		// (set) Token: 0x0601D546 RID: 120134 RVA: 0x00A0D0D8 File Offset: 0x00A0B2D8
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.ClearValidationFlag();
				this.m_name = value;
			}
		}

		// Token: 0x17009764 RID: 38756
		// (get) Token: 0x0601D547 RID: 120135 RVA: 0x00A0D0E7 File Offset: 0x00A0B2E7
		// (set) Token: 0x0601D548 RID: 120136 RVA: 0x00A0D0EF File Offset: 0x00A0B2EF
		public string Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x0601D549 RID: 120137 RVA: 0x00A0D0F8 File Offset: 0x00A0B2F8
		internal void SetPropertyMetaData(SPUserCodeProperty metaDataProperty)
		{
			this.m_validated = metaDataProperty.m_validated;
			this.m_personalizableAttribute = metaDataProperty.m_personalizableAttribute;
			this.m_managedLinkFixup = metaDataProperty.m_managedLinkFixup;
			this.m_managedLinkConvertServerLinksToRelative = metaDataProperty.m_managedLinkConvertServerLinksToRelative;
			this.m_requiresDeisngerPermission = metaDataProperty.m_requiresDeisngerPermission;
		}

		// Token: 0x0601D54A RID: 120138 RVA: 0x00A0D136 File Offset: 0x00A0B336
		internal void ClearValidationFlag()
		{
			this.m_validated = false;
		}

		// Token: 0x17009765 RID: 38757
		// (get) Token: 0x0601D54B RID: 120139 RVA: 0x00A0D13F File Offset: 0x00A0B33F
		internal bool Validated
		{
			get
			{
				return this.m_validated;
			}
		}

		// Token: 0x17009766 RID: 38758
		// (get) Token: 0x0601D54C RID: 120140 RVA: 0x00A0D147 File Offset: 0x00A0B347
		internal bool IsSensitive
		{
			get
			{
				return this.m_personalizableAttribute.IsSensitive;
			}
		}

		// Token: 0x17009767 RID: 38759
		// (get) Token: 0x0601D54D RID: 120141 RVA: 0x00A0D154 File Offset: 0x00A0B354
		internal PersonalizableAttribute PersonalizableAttribute
		{
			get
			{
				return this.m_personalizableAttribute;
			}
		}

		// Token: 0x17009768 RID: 38760
		// (get) Token: 0x0601D54E RID: 120142 RVA: 0x00A0D15C File Offset: 0x00A0B35C
		internal bool ManagedLinkFixup
		{
			get
			{
				return this.m_managedLinkFixup;
			}
		}

		// Token: 0x17009769 RID: 38761
		// (get) Token: 0x0601D54F RID: 120143 RVA: 0x00A0D164 File Offset: 0x00A0B364
		internal bool ManagedLinkConvertServerLinksToRelative
		{
			get
			{
				return this.m_managedLinkConvertServerLinksToRelative;
			}
		}

		// Token: 0x1700976A RID: 38762
		// (get) Token: 0x0601D550 RID: 120144 RVA: 0x00A0D16C File Offset: 0x00A0B36C
		internal bool? RequiresDesignerPermissionAttribute
		{
			get
			{
				return this.m_requiresDeisngerPermission;
			}
		}

		// Token: 0x0401892C RID: 100652
		private string m_name;

		// Token: 0x0401892D RID: 100653
		private string m_value;

		// Token: 0x0401892E RID: 100654
		private bool m_validated;

		// Token: 0x0401892F RID: 100655
		private PersonalizableAttribute m_personalizableAttribute;

		// Token: 0x04018930 RID: 100656
		private bool m_managedLinkFixup;

		// Token: 0x04018931 RID: 100657
		private bool m_managedLinkConvertServerLinksToRelative;

		// Token: 0x04018932 RID: 100658
		private bool? m_requiresDeisngerPermission;
	}
}
