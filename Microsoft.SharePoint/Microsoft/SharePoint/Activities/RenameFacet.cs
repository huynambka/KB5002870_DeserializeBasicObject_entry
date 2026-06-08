using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000209 RID: 521
	[ClientCallableType(ServerTypeId = "A0051017-FF99-4BCB-9C8E-E1F9ACE0DA2B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class RenameFacet
	{
		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001C65 RID: 7269 RVA: 0x001C57D3 File Offset: 0x001C39D3
		// (set) Token: 0x06001C66 RID: 7270 RVA: 0x001C57DB File Offset: 0x001C39DB
		[ClientCallable(Name = "oldName")]
		public string OldName { get; internal set; }
	}
}
