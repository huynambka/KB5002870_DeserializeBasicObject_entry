using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034C9 RID: 13513
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldCallTo : SPFieldUser
	{
		// Token: 0x0601F864 RID: 129124 RVA: 0x00AF4A2C File Offset: 0x00AF2C2C
		public SPFieldCallTo(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F865 RID: 129125 RVA: 0x00AF4A36 File Offset: 0x00AF2C36
		public SPFieldCallTo(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F866 RID: 129126 RVA: 0x00AF4A41 File Offset: 0x00AF2C41
		internal SPFieldCallTo(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A22A RID: 41514
		// (get) Token: 0x0601F867 RID: 129127 RVA: 0x00AF4A4B File Offset: 0x00AF2C4B
		public override bool AllowMultipleValues
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A22B RID: 41515
		// (get) Token: 0x0601F868 RID: 129128 RVA: 0x00AF4A50 File Offset: 0x00AF2C50
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new CTCallToField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x0601F869 RID: 129129 RVA: 0x00AF4A70 File Offset: 0x00AF2C70
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			return base.GetFieldValue(value);
		}

		// Token: 0x1700A22C RID: 41516
		// (get) Token: 0x0601F86A RID: 129130 RVA: 0x00AF4A83 File Offset: 0x00AF2C83
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new SPMobileGroupBoardCallToField();
			}
		}
	}
}
