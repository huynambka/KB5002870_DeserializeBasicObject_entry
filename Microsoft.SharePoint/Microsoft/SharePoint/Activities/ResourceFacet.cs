using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000217 RID: 535
	[ClientCallableType(ServerTypeId = "BEDB24AF-DBDE-4F2E-B9CA-97150485711D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class ResourceFacet
	{
		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001CAF RID: 7343 RVA: 0x001C5A41 File Offset: 0x001C3C41
		// (set) Token: 0x06001CB0 RID: 7344 RVA: 0x001C5A49 File Offset: 0x001C3C49
		[ClientCallable(Name = "serverRelativePath")]
		[DataMember]
		public SPResourcePath ServerRelativePath { get; internal set; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x001C5A52 File Offset: 0x001C3C52
		// (set) Token: 0x06001CB2 RID: 7346 RVA: 0x001C5A5A File Offset: 0x001C3C5A
		[ClientCallable(Name = "listId")]
		[DataMember]
		public string ListId { get; internal set; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001CB3 RID: 7347 RVA: 0x001C5A63 File Offset: 0x001C3C63
		// (set) Token: 0x06001CB4 RID: 7348 RVA: 0x001C5A6B File Offset: 0x001C3C6B
		[ClientCallable(Name = "itemId")]
		[DataMember]
		public string ItemId { get; internal set; }

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x001C5A74 File Offset: 0x001C3C74
		// (set) Token: 0x06001CB6 RID: 7350 RVA: 0x001C5A7C File Offset: 0x001C3C7C
		[ClientCallable(Name = "itemUniqueId")]
		[DataMember]
		public string ItemUniqueId { get; internal set; }

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001CB7 RID: 7351 RVA: 0x001C5A85 File Offset: 0x001C3C85
		// (set) Token: 0x06001CB8 RID: 7352 RVA: 0x001C5A8D File Offset: 0x001C3C8D
		[ClientCallable(Name = "fileSystemObjectType")]
		[DataMember]
		public SPFileSystemObjectType FileSystemObjectType { get; internal set; }

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x001C5A96 File Offset: 0x001C3C96
		// (set) Token: 0x06001CBA RID: 7354 RVA: 0x001C5A9E File Offset: 0x001C3C9E
		[ClientCallable(Name = "fileType")]
		[DataMember]
		public string FileType { get; internal set; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06001CBB RID: 7355 RVA: 0x001C5AA7 File Offset: 0x001C3CA7
		// (set) Token: 0x06001CBC RID: 7356 RVA: 0x001C5AAF File Offset: 0x001C3CAF
		[ClientCallable(Name = "title")]
		[DataMember]
		public string Title { get; internal set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001CBD RID: 7357 RVA: 0x001C5AB8 File Offset: 0x001C3CB8
		// (set) Token: 0x06001CBE RID: 7358 RVA: 0x001C5AC0 File Offset: 0x001C3CC0
		[ClientCallable(Name = "contentTypeId")]
		[DataMember]
		public string ContentTypeId { get; internal set; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001CBF RID: 7359 RVA: 0x001C5AC9 File Offset: 0x001C3CC9
		// (set) Token: 0x06001CC0 RID: 7360 RVA: 0x001C5AD1 File Offset: 0x001C3CD1
		[ClientCallable(Name = "webId")]
		[DataMember]
		public string WebId { get; internal set; }

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001CC1 RID: 7361 RVA: 0x001C5ADA File Offset: 0x001C3CDA
		// (set) Token: 0x06001CC2 RID: 7362 RVA: 0x001C5AE2 File Offset: 0x001C3CE2
		[ClientCallable(Name = "siteId")]
		[DataMember]
		public string SiteId { get; internal set; }

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x001C5AEB File Offset: 0x001C3CEB
		// (set) Token: 0x06001CC4 RID: 7364 RVA: 0x001C5AF3 File Offset: 0x001C3CF3
		[DataMember]
		[ClientCallable(Name = "orgId")]
		public string OrgId { get; internal set; }
	}
}
