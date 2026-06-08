using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200140C RID: 5132
	[ClientCallableType(Name = "FieldGuid", ServerTypeId = "{768B27AA-A4E0-4cfb-9956-1F7F0E93FB42}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldGuid : SPField
	{
		// Token: 0x0600CDBE RID: 52670 RVA: 0x00522C29 File Offset: 0x00520E29
		public SPFieldGuid(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CDBF RID: 52671 RVA: 0x00522C3E File Offset: 0x00520E3E
		public SPFieldGuid(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CDC0 RID: 52672 RVA: 0x00522C54 File Offset: 0x00520E54
		internal SPFieldGuid(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CDC1 RID: 52673 RVA: 0x00522C69 File Offset: 0x00520E69
		internal SPFieldGuid(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x17003E56 RID: 15958
		// (get) Token: 0x0600CDC2 RID: 52674 RVA: 0x00522C7F File Offset: 0x00520E7F
		public override Type FieldValueType
		{
			get
			{
				return typeof(Guid);
			}
		}

		// Token: 0x17003E57 RID: 15959
		// (get) Token: 0x0600CDC3 RID: 52675 RVA: 0x00522C8B File Offset: 0x00520E8B
		public override object PreviewValueTyped
		{
			get
			{
				if (this.m_previewValueTyped.Equals(Guid.Empty))
				{
					this.m_previewValueTyped = Guid.NewGuid();
				}
				return this.m_previewValueTyped;
			}
		}

		// Token: 0x17003E58 RID: 15960
		// (get) Token: 0x0600CDC4 RID: 52676 RVA: 0x00522CB8 File Offset: 0x00520EB8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new GuidField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E59 RID: 15961
		// (get) Token: 0x0600CDC5 RID: 52677 RVA: 0x00522CD8 File Offset: 0x00520ED8
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileGuidField();
			}
		}

		// Token: 0x17003E5A RID: 15962
		// (get) Token: 0x0600CDC6 RID: 52678 RVA: 0x00522CDF File Offset: 0x00520EDF
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileGuidField();
			}
		}

		// Token: 0x040083CA RID: 33738
		private Guid m_previewValueTyped = Guid.Empty;
	}
}
