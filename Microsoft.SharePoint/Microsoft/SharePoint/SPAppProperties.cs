using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001281 RID: 4737
	[ClientCallableType(ServerTypeId = "45493869-65A1-4B1E-A159-C7B32EB57794", IsBeta = true, Name = "AppProperties", ValueObject = true)]
	[SubsetCallableType]
	internal class SPAppProperties
	{
		// Token: 0x17003813 RID: 14355
		// (get) Token: 0x0600BBD4 RID: 48084 RVA: 0x004C3206 File Offset: 0x004C1406
		// (set) Token: 0x0600BBD5 RID: 48085 RVA: 0x004C320E File Offset: 0x004C140E
		[ClientCallableProperty(SetProperty = false)]
		internal bool RemoveEnabled { get; set; }

		// Token: 0x17003814 RID: 14356
		// (get) Token: 0x0600BBD6 RID: 48086 RVA: 0x004C3217 File Offset: 0x004C1417
		// (set) Token: 0x0600BBD7 RID: 48087 RVA: 0x004C321F File Offset: 0x004C141F
		[ClientCallableProperty(SetProperty = false)]
		internal bool ManagePermissionsEnabled { get; set; }

		// Token: 0x17003815 RID: 14357
		// (get) Token: 0x0600BBD8 RID: 48088 RVA: 0x004C3228 File Offset: 0x004C1428
		// (set) Token: 0x0600BBD9 RID: 48089 RVA: 0x004C3230 File Offset: 0x004C1430
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsDisabled { get; set; }

		// Token: 0x17003816 RID: 14358
		// (get) Token: 0x0600BBDA RID: 48090 RVA: 0x004C3239 File Offset: 0x004C1439
		// (set) Token: 0x0600BBDB RID: 48091 RVA: 0x004C3241 File Offset: 0x004C1441
		[ClientCallableProperty(SetProperty = false)]
		internal bool AppSettingsEnabled { get; set; }

		// Token: 0x17003817 RID: 14359
		// (get) Token: 0x0600BBDC RID: 48092 RVA: 0x004C324A File Offset: 0x004C144A
		// (set) Token: 0x0600BBDD RID: 48093 RVA: 0x004C3252 File Offset: 0x004C1452
		[ClientCallableProperty(SetProperty = false)]
		internal string SupportUrl { get; set; }

		// Token: 0x17003818 RID: 14360
		// (get) Token: 0x0600BBDE RID: 48094 RVA: 0x004C325B File Offset: 0x004C145B
		// (set) Token: 0x0600BBDF RID: 48095 RVA: 0x004C3263 File Offset: 0x004C1463
		[ClientCallableProperty(SetProperty = false)]
		internal string Publisher { get; set; }

		// Token: 0x17003819 RID: 14361
		// (get) Token: 0x0600BBE0 RID: 48096 RVA: 0x004C326C File Offset: 0x004C146C
		// (set) Token: 0x0600BBE1 RID: 48097 RVA: 0x004C3274 File Offset: 0x004C1474
		[ClientCallableProperty(SetProperty = false)]
		internal string Description { get; set; }

		// Token: 0x1700381A RID: 14362
		// (get) Token: 0x0600BBE2 RID: 48098 RVA: 0x004C327D File Offset: 0x004C147D
		// (set) Token: 0x0600BBE3 RID: 48099 RVA: 0x004C3285 File Offset: 0x004C1485
		[ClientCallableProperty(SetProperty = false)]
		internal string EulaUrl { get; set; }

		// Token: 0x1700381B RID: 14363
		// (get) Token: 0x0600BBE4 RID: 48100 RVA: 0x004C328E File Offset: 0x004C148E
		// (set) Token: 0x0600BBE5 RID: 48101 RVA: 0x004C3296 File Offset: 0x004C1496
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsAnonymous { get; set; }

		// Token: 0x1700381C RID: 14364
		// (get) Token: 0x0600BBE6 RID: 48102 RVA: 0x004C329F File Offset: 0x004C149F
		// (set) Token: 0x0600BBE7 RID: 48103 RVA: 0x004C32A7 File Offset: 0x004C14A7
		[ClientCallableProperty(SetProperty = false)]
		internal bool ViewInMarketPlaceEnabled { get; set; }

		// Token: 0x1700381D RID: 14365
		// (get) Token: 0x0600BBE8 RID: 48104 RVA: 0x004C32B0 File Offset: 0x004C14B0
		// (set) Token: 0x0600BBE9 RID: 48105 RVA: 0x004C32B8 File Offset: 0x004C14B8
		[ClientCallableProperty(SetProperty = false)]
		internal bool MonitoringEnabled { get; set; }

		// Token: 0x1700381E RID: 14366
		// (get) Token: 0x0600BBEA RID: 48106 RVA: 0x004C32C1 File Offset: 0x004C14C1
		// (set) Token: 0x0600BBEB RID: 48107 RVA: 0x004C32C9 File Offset: 0x004C14C9
		[ClientCallableProperty(SetProperty = false)]
		internal bool ManageSeatsEnabled { get; set; }

		// Token: 0x1700381F RID: 14367
		// (get) Token: 0x0600BBEC RID: 48108 RVA: 0x004C32D2 File Offset: 0x004C14D2
		// (set) Token: 0x0600BBED RID: 48109 RVA: 0x004C32DA File Offset: 0x004C14DA
		[ClientCallableProperty(SetProperty = false)]
		internal bool ManagedDeploymentEnabled { get; set; }

		// Token: 0x17003820 RID: 14368
		// (get) Token: 0x0600BBEE RID: 48110 RVA: 0x004C32E3 File Offset: 0x004C14E3
		// (set) Token: 0x0600BBEF RID: 48111 RVA: 0x004C32EB File Offset: 0x004C14EB
		[ClientCallableProperty(SetProperty = false)]
		internal bool SideLoadEnabled { get; set; }
	}
}
