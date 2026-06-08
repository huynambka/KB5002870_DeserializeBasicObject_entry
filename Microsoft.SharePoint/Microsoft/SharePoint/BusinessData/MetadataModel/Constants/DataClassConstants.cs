using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003663 RID: 13923
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class DataClassConstants
	{
		// Token: 0x0401A5E5 RID: 108005
		internal const string SpGetDataClassById = "proc_ar_GetDataClassById";

		// Token: 0x0401A5E6 RID: 108006
		internal const string SpGetDataClassesForSystemWithCount = "proc_ar_GetDataClassesForSystemWithCount";

		// Token: 0x0401A5E7 RID: 108007
		internal const string ColNameSystemId = "SystemId";

		// Token: 0x0401A5E8 RID: 108008
		internal const string ColNameNamespace = "Namespace";

		// Token: 0x0401A5E9 RID: 108009
		internal const string ColNameMajorVersion = "MajorVersion";

		// Token: 0x0401A5EA RID: 108010
		internal const string ColNameMinorVersion = "MinorVersion";

		// Token: 0x0401A5EB RID: 108011
		internal const string ColNameBuildVersion = "BuildVersion";

		// Token: 0x0401A5EC RID: 108012
		internal const string ColNameRevisionVersion = "RevisionVersion";

		// Token: 0x0401A5ED RID: 108013
		internal const string ColNameActive = "Active";

		// Token: 0x0401A5EE RID: 108014
		internal const string ParamNameSystemId = "@SystemId";

		// Token: 0x0401A5EF RID: 108015
		internal const string ParamNameActiveOnly = "@ActiveOnly";

		// Token: 0x0401A5F0 RID: 108016
		internal const int MaxDataClassCount = 5000;

		// Token: 0x0401A5F1 RID: 108017
		internal const int MaxDataClassesPerLobSystem = 500;
	}
}
