using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.IR;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x02001BFA RID: 7162
	[DataContract]
	internal class SPTrackedItemUpdatesRequest
	{
		// Token: 0x170056E1 RID: 22241
		// (get) Token: 0x06011CB5 RID: 72885 RVA: 0x006E1D96 File Offset: 0x006DFF96
		// (set) Token: 0x06011CB6 RID: 72886 RVA: 0x006E1D9E File Offset: 0x006DFF9E
		[ClientCallableProperty]
		[DataMember]
		internal string UserLogin { get; set; }

		// Token: 0x170056E2 RID: 22242
		// (get) Token: 0x06011CB7 RID: 72887 RVA: 0x006E1DA7 File Offset: 0x006DFFA7
		// (set) Token: 0x06011CB8 RID: 72888 RVA: 0x006E1DAF File Offset: 0x006DFFAF
		[ClientCallableProperty]
		[DataMember]
		internal string UserEmail { get; set; }

		// Token: 0x170056E3 RID: 22243
		// (get) Token: 0x06011CB9 RID: 72889 RVA: 0x006E1DB8 File Offset: 0x006DFFB8
		// (set) Token: 0x06011CBA RID: 72890 RVA: 0x006E1DC0 File Offset: 0x006DFFC0
		[ClientCallableProperty]
		[DataMember]
		internal string TrackedItemsAsJson { get; set; }

		// Token: 0x170056E4 RID: 22244
		// (get) Token: 0x06011CBB RID: 72891 RVA: 0x006E1DC9 File Offset: 0x006DFFC9
		// (set) Token: 0x06011CBC RID: 72892 RVA: 0x006E1DD1 File Offset: 0x006DFFD1
		[DataMember]
		[ClientCallableProperty]
		internal DateTime TimeStamp { get; set; }

		// Token: 0x170056E5 RID: 22245
		// (get) Token: 0x06011CBD RID: 72893 RVA: 0x006E1DDA File Offset: 0x006DFFDA
		internal List<IRReference> TrackedItems
		{
			get
			{
				return JsonConvert.DeserializeObject<List<IRReference>>(this.TrackedItemsAsJson);
			}
		}
	}
}
