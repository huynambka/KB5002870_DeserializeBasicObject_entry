using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E48 RID: 7752
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "AEB0DDA7-3371-4E99-8063-9AFF83BB44E6", IsBeta = true)]
	internal class SharingResult
	{
		// Token: 0x17005C54 RID: 23636
		// (get) Token: 0x06013202 RID: 78338 RVA: 0x0075DAB5 File Offset: 0x0075BCB5
		// (set) Token: 0x06013203 RID: 78339 RVA: 0x0075DABD File Offset: 0x0075BCBD
		[ClientCallableProperty(SetProperty = false)]
		internal string PermissionsPageRelativeUrl { get; set; }

		// Token: 0x17005C55 RID: 23637
		// (get) Token: 0x06013204 RID: 78340 RVA: 0x0075DAC6 File Offset: 0x0075BCC6
		// (set) Token: 0x06013205 RID: 78341 RVA: 0x0075DACE File Offset: 0x0075BCCE
		[ClientCallableProperty(SetProperty = false)]
		internal SPSharingUserCollection UsersWithAccessRequests { get; set; }

		// Token: 0x17005C56 RID: 23638
		// (get) Token: 0x06013206 RID: 78342 RVA: 0x0075DAD7 File Offset: 0x0075BCD7
		// (set) Token: 0x06013207 RID: 78343 RVA: 0x0075DADF File Offset: 0x0075BCDF
		[ClientCallableProperty(SetProperty = false)]
		internal SharingOperationStatusCode StatusCode { get; set; }

		// Token: 0x17005C57 RID: 23639
		// (get) Token: 0x06013208 RID: 78344 RVA: 0x0075DAE8 File Offset: 0x0075BCE8
		// (set) Token: 0x06013209 RID: 78345 RVA: 0x0075DAF0 File Offset: 0x0075BCF0
		[ClientCallableProperty(SetProperty = false)]
		internal string ErrorMessage { get; set; }

		// Token: 0x17005C58 RID: 23640
		// (get) Token: 0x0601320A RID: 78346 RVA: 0x0075DAF9 File Offset: 0x0075BCF9
		// (set) Token: 0x0601320B RID: 78347 RVA: 0x0075DB01 File Offset: 0x0075BD01
		[ClientCallableProperty(SetProperty = false)]
		internal List<UserSharingResult> UniquelyPermissionedUsers { get; set; }

		// Token: 0x17005C59 RID: 23641
		// (get) Token: 0x0601320C RID: 78348 RVA: 0x0075DB0A File Offset: 0x0075BD0A
		// (set) Token: 0x0601320D RID: 78349 RVA: 0x0075DB12 File Offset: 0x0075BD12
		[ClientCallableProperty(SetProperty = false)]
		internal SPGroupCollection GroupsSharedWith { get; set; }

		// Token: 0x17005C5A RID: 23642
		// (get) Token: 0x0601320E RID: 78350 RVA: 0x0075DB1B File Offset: 0x0075BD1B
		// (set) Token: 0x0601320F RID: 78351 RVA: 0x0075DB23 File Offset: 0x0075BD23
		[ClientCallableProperty(SetProperty = false)]
		internal SPGroup GroupUsersAddedTo { get; set; }

		// Token: 0x17005C5B RID: 23643
		// (get) Token: 0x06013210 RID: 78352 RVA: 0x0075DB2C File Offset: 0x0075BD2C
		// (set) Token: 0x06013211 RID: 78353 RVA: 0x0075DB34 File Offset: 0x0075BD34
		[ClientCallableProperty(SetProperty = false)]
		internal List<UserSharingResult> UsersAddedToGroup { get; set; }

		// Token: 0x17005C5C RID: 23644
		// (get) Token: 0x06013212 RID: 78354 RVA: 0x0075DB3D File Offset: 0x0075BD3D
		// (set) Token: 0x06013213 RID: 78355 RVA: 0x0075DB45 File Offset: 0x0075BD45
		[ClientCallableProperty(SetProperty = false)]
		internal List<SPInvitationCreationResult> InvitedUsers { get; set; }

		// Token: 0x17005C5D RID: 23645
		// (get) Token: 0x06013214 RID: 78356 RVA: 0x0075DB4E File Offset: 0x0075BD4E
		// (set) Token: 0x06013215 RID: 78357 RVA: 0x0075DB56 File Offset: 0x0075BD56
		[ClientCallableProperty(SetProperty = false)]
		internal string Name { get; set; }

		// Token: 0x17005C5E RID: 23646
		// (get) Token: 0x06013216 RID: 78358 RVA: 0x0075DB5F File Offset: 0x0075BD5F
		// (set) Token: 0x06013217 RID: 78359 RVA: 0x0075DB67 File Offset: 0x0075BD67
		[ClientCallableProperty(SetProperty = false)]
		internal string Url { get; set; }

		// Token: 0x17005C5F RID: 23647
		// (get) Token: 0x06013218 RID: 78360 RVA: 0x0075DB70 File Offset: 0x0075BD70
		// (set) Token: 0x06013219 RID: 78361 RVA: 0x0075DB78 File Offset: 0x0075BD78
		[ClientCallableProperty(SetProperty = false)]
		internal string IconUrl { get; set; }

		// Token: 0x17005C60 RID: 23648
		// (get) Token: 0x0601321A RID: 78362 RVA: 0x0075DB81 File Offset: 0x0075BD81
		// (set) Token: 0x0601321B RID: 78363 RVA: 0x0075DB89 File Offset: 0x0075BD89
		internal ShareMode ShareMode { get; set; }

		// Token: 0x17005C61 RID: 23649
		// (get) Token: 0x0601321C RID: 78364 RVA: 0x0075DB92 File Offset: 0x0075BD92
		// (set) Token: 0x0601321D RID: 78365 RVA: 0x0075DB9A File Offset: 0x0075BD9A
		internal int NumberOfUsers { get; set; }

		// Token: 0x17005C62 RID: 23650
		// (get) Token: 0x0601321E RID: 78366 RVA: 0x0075DBA3 File Offset: 0x0075BDA3
		// (set) Token: 0x0601321F RID: 78367 RVA: 0x0075DBAB File Offset: 0x0075BDAB
		internal int NumberOfGroups { get; set; }

		// Token: 0x17005C63 RID: 23651
		// (get) Token: 0x06013220 RID: 78368 RVA: 0x0075DBB4 File Offset: 0x0075BDB4
		// (set) Token: 0x06013221 RID: 78369 RVA: 0x0075DBBC File Offset: 0x0075BDBC
		internal int NumberOfExternalUsers { get; set; }

		// Token: 0x06013222 RID: 78370 RVA: 0x0075DBC5 File Offset: 0x0075BDC5
		internal SharingResult()
		{
			this.StatusCode = SharingOperationStatusCode.CompletedSuccessfully;
		}

		// Token: 0x06013223 RID: 78371 RVA: 0x0075DBD4 File Offset: 0x0075BDD4
		internal SharingResult(string errorMessage, SharingOperationStatusCode statusCode)
		{
			this.ErrorMessage = errorMessage;
			this.StatusCode = statusCode;
		}
	}
}
