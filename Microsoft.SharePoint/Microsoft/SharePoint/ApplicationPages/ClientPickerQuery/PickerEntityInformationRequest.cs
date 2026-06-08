using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery
{
	// Token: 0x02000D83 RID: 3459
	[ClientCallableType(Name = "PickerEntityInformationRequest", ServerTypeId = "{892C6B6A-8E53-4E91-8957-67846F7545E8}", ValueObject = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class PickerEntityInformationRequest
	{
		// Token: 0x17002CC8 RID: 11464
		// (get) Token: 0x0600950B RID: 38155 RVA: 0x003FE442 File Offset: 0x003FC642
		// (set) Token: 0x0600950C RID: 38156 RVA: 0x003FE44A File Offset: 0x003FC64A
		[ClientCallableProperty]
		public SPPrincipalType PrincipalType { get; set; }

		// Token: 0x17002CC9 RID: 11465
		// (get) Token: 0x0600950D RID: 38157 RVA: 0x003FE453 File Offset: 0x003FC653
		// (set) Token: 0x0600950E RID: 38158 RVA: 0x003FE45B File Offset: 0x003FC65B
		[ClientCallableProperty]
		public int GroupId { get; set; }

		// Token: 0x17002CCA RID: 11466
		// (get) Token: 0x0600950F RID: 38159 RVA: 0x003FE464 File Offset: 0x003FC664
		// (set) Token: 0x06009510 RID: 38160 RVA: 0x003FE46C File Offset: 0x003FC66C
		[ClientCallableProperty]
		public string EmailAddress { get; set; }

		// Token: 0x17002CCB RID: 11467
		// (get) Token: 0x06009511 RID: 38161 RVA: 0x003FE475 File Offset: 0x003FC675
		// (set) Token: 0x06009512 RID: 38162 RVA: 0x003FE47D File Offset: 0x003FC67D
		[ClientCallableProperty]
		public string Key { get; set; }
	}
}
