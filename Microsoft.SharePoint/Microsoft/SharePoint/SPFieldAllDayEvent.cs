using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001409 RID: 5129
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldAllDayEvent : SPFieldBoolean
	{
		// Token: 0x0600CD7D RID: 52605 RVA: 0x0052141F File Offset: 0x0051F61F
		public SPFieldAllDayEvent(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD7E RID: 52606 RVA: 0x00521429 File Offset: 0x0051F629
		public SPFieldAllDayEvent(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CD7F RID: 52607 RVA: 0x00521434 File Offset: 0x0051F634
		internal SPFieldAllDayEvent(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E44 RID: 15940
		// (get) Token: 0x0600CD80 RID: 52608 RVA: 0x00521440 File Offset: 0x0051F640
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new AllDayEventField
				{
					FieldName = base.InternalName
				};
			}
		}
	}
}
