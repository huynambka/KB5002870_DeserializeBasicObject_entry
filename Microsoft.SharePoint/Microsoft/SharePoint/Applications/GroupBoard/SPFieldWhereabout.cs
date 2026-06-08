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
	// Token: 0x020034CA RID: 13514
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldWhereabout : SPFieldChoice
	{
		// Token: 0x0601F86B RID: 129131 RVA: 0x00AF4A8A File Offset: 0x00AF2C8A
		public SPFieldWhereabout(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F86C RID: 129132 RVA: 0x00AF4A94 File Offset: 0x00AF2C94
		public SPFieldWhereabout(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F86D RID: 129133 RVA: 0x00AF4A9F File Offset: 0x00AF2C9F
		internal SPFieldWhereabout(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A22D RID: 41517
		// (get) Token: 0x0601F86E RID: 129134 RVA: 0x00AF4AAC File Offset: 0x00AF2CAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new WhereaboutEditField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x1700A22E RID: 41518
		// (get) Token: 0x0601F86F RID: 129135 RVA: 0x00AF4ACC File Offset: 0x00AF2CCC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new SPMobileGroupBoardWhereaboutField();
			}
		}
	}
}
