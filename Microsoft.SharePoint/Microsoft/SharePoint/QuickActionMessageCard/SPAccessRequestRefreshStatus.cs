using System;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.QuickActionMessageCard
{
	// Token: 0x020011E4 RID: 4580
	[ClientCallableType(ServerTypeId = "{19014F53-8B85-45AE-B7C9-8ECA4CDDD274}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ValueObject = true)]
	internal class SPAccessRequestRefreshStatus
	{
		// Token: 0x17003712 RID: 14098
		// (get) Token: 0x0600B6CA RID: 46794 RVA: 0x004958FC File Offset: 0x00493AFC
		// (set) Token: 0x0600B6CB RID: 46795 RVA: 0x00495904 File Offset: 0x00493B04
		[JsonProperty(PropertyName = "uniqueId")]
		[ClientCallableProperty(Name = "uniqueId")]
		public string UniqueId { get; set; }

		// Token: 0x17003713 RID: 14099
		// (get) Token: 0x0600B6CC RID: 46796 RVA: 0x0049590D File Offset: 0x00493B0D
		// (set) Token: 0x0600B6CD RID: 46797 RVA: 0x00495915 File Offset: 0x00493B15
		[ClientCallableProperty(Name = "status")]
		[JsonProperty(PropertyName = "status")]
		public int Status { get; set; }

		// Token: 0x17003714 RID: 14100
		// (get) Token: 0x0600B6CE RID: 46798 RVA: 0x0049591E File Offset: 0x00493B1E
		// (set) Token: 0x0600B6CF RID: 46799 RVA: 0x00495926 File Offset: 0x00493B26
		[ClientCallableProperty(Name = "signature")]
		[JsonProperty(PropertyName = "signature")]
		public string Signature { get; set; }

		// Token: 0x17003715 RID: 14101
		// (get) Token: 0x0600B6D0 RID: 46800 RVA: 0x0049592F File Offset: 0x00493B2F
		// (set) Token: 0x0600B6D1 RID: 46801 RVA: 0x00495937 File Offset: 0x00493B37
		[JsonProperty(PropertyName = "hasprofilepicture")]
		[ClientCallableProperty(Name = "hasprofilepicture")]
		public bool HasProfilePicture { get; set; }

		// Token: 0x0600B6D2 RID: 46802 RVA: 0x00495940 File Offset: 0x00493B40
		internal void SetRefreshStatus(string uniqueId, int status, string signature, bool hasProfilePicture)
		{
			this.UniqueId = uniqueId;
			this.Status = status;
			this.Signature = signature;
			this.HasProfilePicture = hasProfilePicture;
		}
	}
}
