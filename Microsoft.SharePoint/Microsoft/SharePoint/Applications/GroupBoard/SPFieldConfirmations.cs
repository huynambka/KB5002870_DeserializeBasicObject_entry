using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034C5 RID: 13509
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldConfirmations : SPFieldText
	{
		// Token: 0x0601F852 RID: 129106 RVA: 0x00AF4903 File Offset: 0x00AF2B03
		public SPFieldConfirmations(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F853 RID: 129107 RVA: 0x00AF490D File Offset: 0x00AF2B0D
		public SPFieldConfirmations(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F854 RID: 129108 RVA: 0x00AF4918 File Offset: 0x00AF2B18
		internal SPFieldConfirmations(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A225 RID: 41509
		// (get) Token: 0x0601F855 RID: 129109 RVA: 0x00AF4924 File Offset: 0x00AF2B24
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new CLConfirmationsField
				{
					FieldName = base.InternalName
				};
			}
		}
	}
}
