using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CDA RID: 3290
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class DatabaseProviderConstants
	{
		// Token: 0x17002A4D RID: 10829
		// (get) Token: 0x06008D4D RID: 36173 RVA: 0x003E02CF File Offset: 0x003DE4CF
		public static Guid DatabaseProviderTypePersistedObjectGuid
		{
			get
			{
				return DatabaseProviderConstants.databaseProviderTypePersistedObjectGuid;
			}
		}

		// Token: 0x17002A4E RID: 10830
		// (get) Token: 0x06008D4E RID: 36174 RVA: 0x003E02D6 File Offset: 0x003DE4D6
		public static string DatabaseProviderTypePersistedObjectName
		{
			get
			{
				return "DatabaseProviderTypePersistedObject";
			}
		}

		// Token: 0x04004F17 RID: 20247
		private static Guid databaseProviderTypePersistedObjectGuid = new Guid("281068A2-B51F-4DF1-82CA-53CAD1133713");
	}
}
