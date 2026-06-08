using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B6C RID: 2924
	internal static class SPServiceCallUsageFields
	{
		// Token: 0x06007C9C RID: 31900 RVA: 0x00392BA4 File Offset: 0x00390DA4
		internal static IList<SPColumnDefinition> BuildColumnDefinitionList()
		{
			return new List<SPColumnDefinition>
			{
				SPServiceCallUsageFields.ID.GetColumnDefinition(),
				SPServiceCallUsageFields.ParentID.GetColumnDefinition(),
				SPServiceCallUsageFields.Action.GetColumnDefinition(),
				SPServiceCallUsageFields.ClientDuration.GetColumnDefinition(),
				SPServiceCallUsageFields.ServerDuration.GetColumnDefinition(),
				SPServiceCallUsageFields.ServerName.GetColumnDefinition()
			};
		}

		// Token: 0x04004625 RID: 17957
		internal static readonly SPServiceCallUsageField ID = new SPServiceCallUsageField(0, "ID", SqlDbType.NVarChar);

		// Token: 0x04004626 RID: 17958
		internal static readonly SPServiceCallUsageField ParentID = new SPServiceCallUsageField(1, "ParentID", SqlDbType.NVarChar);

		// Token: 0x04004627 RID: 17959
		internal static readonly SPServiceCallUsageField Action = new SPServiceCallUsageField(2, "Action", SqlDbType.NVarChar);

		// Token: 0x04004628 RID: 17960
		internal static readonly SPServiceCallUsageField ClientDuration = new SPServiceCallUsageField(3, "ClientDuration", SqlDbType.Int);

		// Token: 0x04004629 RID: 17961
		internal static readonly SPServiceCallUsageField ServerDuration = new SPServiceCallUsageField(4, "ServerDuration", SqlDbType.Int);

		// Token: 0x0400462A RID: 17962
		internal static readonly SPServiceCallUsageField ServerName = new SPServiceCallUsageField(5, "ServerName", SqlDbType.NVarChar);
	}
}
