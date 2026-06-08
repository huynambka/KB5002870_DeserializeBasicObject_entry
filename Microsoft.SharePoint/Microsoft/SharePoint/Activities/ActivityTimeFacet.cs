using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000215 RID: 533
	[ClientCallableType(ServerTypeId = "248717D0-28EE-4F72-BB1F-945CBC78E44E", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class ActivityTimeFacet
	{
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x001C59FE File Offset: 0x001C3BFE
		// (set) Token: 0x06001CA8 RID: 7336 RVA: 0x001C5A06 File Offset: 0x001C3C06
		[ClientCallable(Name = "recordedTime")]
		[DataMember]
		public string RecordedTime { get; internal set; }

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x001C5A0F File Offset: 0x001C3C0F
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x001C5A17 File Offset: 0x001C3C17
		[DataMember]
		[ClientCallable(Name = "lastRecordedTime")]
		public string LastRecordedTime { get; internal set; }

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x001C5A20 File Offset: 0x001C3C20
		// (set) Token: 0x06001CAC RID: 7340 RVA: 0x001C5A28 File Offset: 0x001C3C28
		[ClientCallable(Name = "observedTime")]
		[DataMember]
		public string ObservedTime { get; internal set; }
	}
}
