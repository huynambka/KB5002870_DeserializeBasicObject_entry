using System;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E4F RID: 7759
	[ClientCallableType(Name = "PickerSettings", ServerTypeId = "8D31357D-328A-45CC-A5AB-B15C9C83EB71", IsBeta = true)]
	internal class PickerSettings
	{
		// Token: 0x060132A9 RID: 78505 RVA: 0x0075E11E File Offset: 0x0075C31E
		internal PickerSettings()
		{
			this.PrincipalSource = SPPrincipalSource.All;
		}

		// Token: 0x17005CA2 RID: 23714
		// (get) Token: 0x060132AA RID: 78506 RVA: 0x0075E12E File Offset: 0x0075C32E
		// (set) Token: 0x060132AB RID: 78507 RVA: 0x0075E136 File Offset: 0x0075C336
		[ClientCallableProperty(SetProperty = false)]
		internal SPPrincipalSource PrincipalSource { get; set; }

		// Token: 0x17005CA3 RID: 23715
		// (get) Token: 0x060132AC RID: 78508 RVA: 0x0075E13F File Offset: 0x0075C33F
		// (set) Token: 0x060132AD RID: 78509 RVA: 0x0075E147 File Offset: 0x0075C347
		[ClientCallableProperty(SetProperty = false)]
		internal string PrincipalAccountType { get; set; }

		// Token: 0x17005CA4 RID: 23716
		// (get) Token: 0x060132AE RID: 78510 RVA: 0x0075E150 File Offset: 0x0075C350
		// (set) Token: 0x060132AF RID: 78511 RVA: 0x0075E158 File Offset: 0x0075C358
		[ClientCallableProperty(SetProperty = false)]
		internal bool AllowEmailAddresses { get; set; }

		// Token: 0x17005CA5 RID: 23717
		// (get) Token: 0x060132B0 RID: 78512 RVA: 0x0075E161 File Offset: 0x0075C361
		// (set) Token: 0x060132B1 RID: 78513 RVA: 0x0075E169 File Offset: 0x0075C369
		[ClientCallableProperty(SetProperty = false)]
		internal bool AllowOnlyEmailAddresses { get; set; }

		// Token: 0x17005CA6 RID: 23718
		// (get) Token: 0x060132B2 RID: 78514 RVA: 0x0075E172 File Offset: 0x0075C372
		// (set) Token: 0x060132B3 RID: 78515 RVA: 0x0075E17A File Offset: 0x0075C37A
		[ClientCallableProperty(SetProperty = false)]
		internal int VisibleSuggestions { get; set; }

		// Token: 0x17005CA7 RID: 23719
		// (get) Token: 0x060132B4 RID: 78516 RVA: 0x0075E183 File Offset: 0x0075C383
		// (set) Token: 0x060132B5 RID: 78517 RVA: 0x0075E18B File Offset: 0x0075C38B
		[ClientCallableProperty(SetProperty = false)]
		internal Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings QuerySettings { get; set; }

		// Token: 0x0400C8A7 RID: 51367
		internal string SelectionSet;

		// Token: 0x0400C8A8 RID: 51368
		internal bool AcceptAnyEmailAddresses;
	}
}
