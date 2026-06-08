using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034C6 RID: 13510
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPFieldOverbook : SPFieldText
	{
		// Token: 0x0601F856 RID: 129110 RVA: 0x00AF4944 File Offset: 0x00AF2B44
		public SPFieldOverbook(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F857 RID: 129111 RVA: 0x00AF494E File Offset: 0x00AF2B4E
		public SPFieldOverbook(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F858 RID: 129112 RVA: 0x00AF4959 File Offset: 0x00AF2B59
		internal SPFieldOverbook(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A226 RID: 41510
		// (get) Token: 0x0601F859 RID: 129113 RVA: 0x00AF4964 File Offset: 0x00AF2B64
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new OverbookField
				{
					FieldName = base.InternalName
				};
			}
		}
	}
}
