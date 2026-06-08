using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery
{
	// Token: 0x02000D82 RID: 3458
	[ClientCallableType(Name = "PickerEntityInformation", ServerTypeId = "{2285517C-0162-4825-B2DD-87469EAE3085}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class PickerEntityInformation
	{
		// Token: 0x17002CC6 RID: 11462
		// (get) Token: 0x06009506 RID: 38150 RVA: 0x003FE418 File Offset: 0x003FC618
		// (set) Token: 0x06009507 RID: 38151 RVA: 0x003FE420 File Offset: 0x003FC620
		[ClientCallableProperty(SetProperty = false)]
		public PickerEntityInformationRequest Entity { get; internal set; }

		// Token: 0x17002CC7 RID: 11463
		// (get) Token: 0x06009508 RID: 38152 RVA: 0x003FE429 File Offset: 0x003FC629
		// (set) Token: 0x06009509 RID: 38153 RVA: 0x003FE431 File Offset: 0x003FC631
		[ClientCallableProperty(SetProperty = false)]
		public int TotalMemberCount { get; internal set; }
	}
}
