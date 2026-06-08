using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003660 RID: 13920
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class ActionParameterConstants
	{
		// Token: 0x0401A5A3 RID: 107939
		public const string IdOrdinalPropertyName = "IdOrdinal";

		// Token: 0x0401A5A4 RID: 107940
		internal const string SpGetActionParameterById = "proc_ar_GetActionParameterById";

		// Token: 0x0401A5A5 RID: 107941
		internal const string SpUpdateActionParameterById = "proc_ar_UpdateActionParameterById";

		// Token: 0x0401A5A6 RID: 107942
		internal const string SpCreateActionParameter = "proc_ar_CreateActionParameter";

		// Token: 0x0401A5A7 RID: 107943
		internal const string SpDeleteActionParameterById = "proc_ar_DeleteActionParameterById";

		// Token: 0x0401A5A8 RID: 107944
		internal const string SpGetActionParametersForActionId = "proc_ar_GetActionParametersForActionWithCount";

		// Token: 0x0401A5A9 RID: 107945
		internal const string ColNameIndex = "Index";

		// Token: 0x0401A5AA RID: 107946
		internal const string ColNameActionId = "ActionId";

		// Token: 0x0401A5AB RID: 107947
		internal const string ParamNameActionId = "@ActionId";

		// Token: 0x0401A5AC RID: 107948
		internal const string ParamNameIndex = "@Index";

		// Token: 0x0401A5AD RID: 107949
		internal const int MaxActionParametersPerAction = 20;

		// Token: 0x0401A5AE RID: 107950
		internal const int MaxActionParameterCount = 20000;
	}
}
