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
	// Token: 0x020034CB RID: 13515
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldContactInformation : SPFieldChoice
	{
		// Token: 0x0601F870 RID: 129136 RVA: 0x00AF4AD3 File Offset: 0x00AF2CD3
		public SPFieldContactInformation(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F871 RID: 129137 RVA: 0x00AF4ADD File Offset: 0x00AF2CDD
		public SPFieldContactInformation(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F872 RID: 129138 RVA: 0x00AF4AE8 File Offset: 0x00AF2CE8
		internal SPFieldContactInformation(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A22F RID: 41519
		// (get) Token: 0x0601F873 RID: 129139 RVA: 0x00AF4AF4 File Offset: 0x00AF2CF4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new ContactInfoEditField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x1700A230 RID: 41520
		// (get) Token: 0x0601F874 RID: 129140 RVA: 0x00AF4B14 File Offset: 0x00AF2D14
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new SPMobileGroupBoardContactInfoField();
			}
		}
	}
}
