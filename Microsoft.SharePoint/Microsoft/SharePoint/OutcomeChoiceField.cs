using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200140F RID: 5135
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class OutcomeChoiceField : SPFieldChoice
	{
		// Token: 0x0600CDF8 RID: 52728 RVA: 0x00523DC9 File Offset: 0x00521FC9
		public OutcomeChoiceField(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CDF9 RID: 52729 RVA: 0x00523DD3 File Offset: 0x00521FD3
		public OutcomeChoiceField(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CDFA RID: 52730 RVA: 0x00523DDE File Offset: 0x00521FDE
		internal OutcomeChoiceField(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E6A RID: 15978
		// (get) Token: 0x0600CDFB RID: 52731 RVA: 0x00523DE8 File Offset: 0x00521FE8
		public override string JSLink
		{
			get
			{
				return "choicebuttonfieldtemplate.js";
			}
		}

		// Token: 0x0600CDFC RID: 52732 RVA: 0x00523DF0 File Offset: 0x00521FF0
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			return new Dictionary<string, object>
			{
				{
					"CompletedValue",
					SPUtility.GetLocalizedString("$Resources:core,Tasks_Completed;", "core", (uint)base.Fields.Web.UICulture.LCID)
				},
				{
					"FieldValue",
					base.GetFieldValueForClientRender(item, mode)
				}
			};
		}
	}
}
