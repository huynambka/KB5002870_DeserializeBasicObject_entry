using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C6 RID: 198
	internal class QueryBoxInstrumentation : BaseSlapiEvent
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0008606C File Offset: 0x0008426C
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x00086074 File Offset: 0x00084274
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ClientType { get; private set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0008607D File Offset: 0x0008427D
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x00086085 File Offset: 0x00084285
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string EncodedData { get; private set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0008608E File Offset: 0x0008428E
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x00086096 File Offset: 0x00084296
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid QueryId { get; private set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0008609F File Offset: 0x0008429F
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x000860A7 File Offset: 0x000842A7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string JsonData { get; private set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x000860B0 File Offset: 0x000842B0
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x000860B8 File Offset: 0x000842B8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ServerElapsedMillis { get; private set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x000860C1 File Offset: 0x000842C1
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x000860C9 File Offset: 0x000842C9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SessionId { get; private set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x000860D2 File Offset: 0x000842D2
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x000860DA File Offset: 0x000842DA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public double SessionTime { get; private set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x000860E3 File Offset: 0x000842E3
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x000860EB File Offset: 0x000842EB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TypeName { get; private set; }

		// Token: 0x0600069B RID: 1691 RVA: 0x000860F4 File Offset: 0x000842F4
		public QueryBoxInstrumentation(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ClientType", out obj))
			{
				this.ClientType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EncodedData", out obj))
			{
				this.EncodedData = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("QueryId", out obj) && obj is Guid)
			{
				this.QueryId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("JsonData", out obj))
			{
				this.JsonData = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ServerElapsedMillis", out obj) && obj is int)
			{
				this.ServerElapsedMillis = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SessionId", out obj) && obj is Guid)
			{
				this.SessionId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SessionTime", out obj) && obj is double)
			{
				this.SessionTime = (double)obj;
			}
			if (entry.CustomProperties.TryGetValue("TypeName", out obj))
			{
				this.TypeName = obj as string;
			}
		}
	}
}
