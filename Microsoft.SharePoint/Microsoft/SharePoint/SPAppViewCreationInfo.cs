using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014ED RID: 5357
	[ClientCallableType(ServerTypeId = "52A8011D-98C5-466F-9CDE-2E5EF9CC811B", ValueObject = true, IsBeta = true, Name = "AppViewCreationInfo")]
	internal class SPAppViewCreationInfo
	{
		// Token: 0x170042E7 RID: 17127
		// (get) Token: 0x0600D980 RID: 55680 RVA: 0x00553205 File Offset: 0x00551405
		// (set) Token: 0x0600D981 RID: 55681 RVA: 0x0055320D File Offset: 0x0055140D
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x170042E8 RID: 17128
		// (get) Token: 0x0600D982 RID: 55682 RVA: 0x00553216 File Offset: 0x00551416
		// (set) Token: 0x0600D983 RID: 55683 RVA: 0x0055321E File Offset: 0x0055141E
		[ClientCallable]
		public Guid AppId { get; set; }

		// Token: 0x170042E9 RID: 17129
		// (get) Token: 0x0600D984 RID: 55684 RVA: 0x00553227 File Offset: 0x00551427
		// (set) Token: 0x0600D985 RID: 55685 RVA: 0x0055322F File Offset: 0x0055142F
		[ClientCallable]
		public bool IsPrivate { get; set; }
	}
}
