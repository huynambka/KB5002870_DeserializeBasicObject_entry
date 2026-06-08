using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034C4 RID: 13508
	[SubsetCallableType]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldSendTo : SPFieldUser
	{
		// Token: 0x0601F84C RID: 129100 RVA: 0x00AF48AE File Offset: 0x00AF2AAE
		public SPFieldSendTo(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F84D RID: 129101 RVA: 0x00AF48B8 File Offset: 0x00AF2AB8
		public SPFieldSendTo(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F84E RID: 129102 RVA: 0x00AF48C3 File Offset: 0x00AF2AC3
		internal SPFieldSendTo(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A223 RID: 41507
		// (get) Token: 0x0601F84F RID: 129103 RVA: 0x00AF48CD File Offset: 0x00AF2ACD
		public override bool AllowMultipleValues
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A224 RID: 41508
		// (get) Token: 0x0601F850 RID: 129104 RVA: 0x00AF48D0 File Offset: 0x00AF2AD0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new CLSendToField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x0601F851 RID: 129105 RVA: 0x00AF48F0 File Offset: 0x00AF2AF0
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			return base.GetFieldValue(value);
		}
	}
}
