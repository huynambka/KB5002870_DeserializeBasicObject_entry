using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034C7 RID: 13511
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPFieldFreeBusy : SPFieldText
	{
		// Token: 0x0601F85A RID: 129114 RVA: 0x00AF4984 File Offset: 0x00AF2B84
		public SPFieldFreeBusy(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F85B RID: 129115 RVA: 0x00AF498E File Offset: 0x00AF2B8E
		public SPFieldFreeBusy(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F85C RID: 129116 RVA: 0x00AF4999 File Offset: 0x00AF2B99
		internal SPFieldFreeBusy(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A227 RID: 41511
		// (get) Token: 0x0601F85D RID: 129117 RVA: 0x00AF49A4 File Offset: 0x00AF2BA4
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new FreeBusyField
				{
					FieldName = base.InternalName
				};
			}
		}
	}
}
