using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200172C RID: 5932
	internal class SecurityUpdateV4
	{
		// Token: 0x17004BB5 RID: 19381
		// (get) Token: 0x0600F55E RID: 62814 RVA: 0x005FDCDB File Offset: 0x005FBEDB
		public static string ClearParticipantBit
		{
			get
			{
				return "UPDATE [dbo].[Roles] SET PermMask=PermMask&~CONVERT(bigint,0x0000020000000000)";
			}
		}

		// Token: 0x17004BB6 RID: 19382
		// (get) Token: 0x0600F55F RID: 62815 RVA: 0x005FDCE2 File Offset: 0x005FBEE2
		public static string DeleteParticipantRole
		{
			get
			{
				return "\r\n                   DELETE [dbo].[Roles] WHERE Type=6";
			}
		}
	}
}
