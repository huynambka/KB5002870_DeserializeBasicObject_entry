using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200134B RID: 4939
	[ClientCallableType(Name = "DlpPolicyTip", ServerTypeId = "4fc085d6-53cb-4668-bc9b-ae1e54209812")]
	[SubsetCallableType]
	internal class SPDlpPolicyTip
	{
		// Token: 0x17003B7D RID: 15229
		// (get) Token: 0x0600C58B RID: 50571 RVA: 0x004FAD06 File Offset: 0x004F8F06
		// (set) Token: 0x0600C58C RID: 50572 RVA: 0x004FAD0E File Offset: 0x004F8F0E
		[ClientCallableProperty(SetProperty = false)]
		internal string GeneralText { get; set; }

		// Token: 0x17003B7E RID: 15230
		// (get) Token: 0x0600C58D RID: 50573 RVA: 0x004FAD17 File Offset: 0x004F8F17
		// (set) Token: 0x0600C58E RID: 50574 RVA: 0x004FAD1F File Offset: 0x004F8F1F
		[ClientCallableProperty(SetProperty = false)]
		internal string AppliedActionsText { get; set; }

		// Token: 0x17003B7F RID: 15231
		// (get) Token: 0x0600C58F RID: 50575 RVA: 0x004FAD28 File Offset: 0x004F8F28
		// (set) Token: 0x0600C590 RID: 50576 RVA: 0x004FAD30 File Offset: 0x004F8F30
		[ClientCallableProperty(SetProperty = false)]
		internal Uri ComplianceUrl { get; set; }

		// Token: 0x17003B80 RID: 15232
		// (get) Token: 0x0600C591 RID: 50577 RVA: 0x004FAD39 File Offset: 0x004F8F39
		// (set) Token: 0x0600C592 RID: 50578 RVA: 0x004FAD41 File Offset: 0x004F8F41
		[ClientCallableProperty(SetProperty = false)]
		internal IEnumerable<string> MatchedConditionDescriptions { get; set; }

		// Token: 0x17003B81 RID: 15233
		// (get) Token: 0x0600C593 RID: 50579 RVA: 0x004FAD4A File Offset: 0x004F8F4A
		// (set) Token: 0x0600C594 RID: 50580 RVA: 0x004FAD52 File Offset: 0x004F8F52
		[ClientCallableProperty(SetProperty = false)]
		internal DateTime LastProcessedTime { get; set; }

		// Token: 0x17003B82 RID: 15234
		// (get) Token: 0x0600C595 RID: 50581 RVA: 0x004FAD5B File Offset: 0x004F8F5B
		// (set) Token: 0x0600C596 RID: 50582 RVA: 0x004FAD63 File Offset: 0x004F8F63
		[ClientCallableProperty(SetProperty = false)]
		internal SPRuleOverrideOptions OverrideOptions { get; set; }

		// Token: 0x17003B83 RID: 15235
		// (get) Token: 0x0600C597 RID: 50583 RVA: 0x004FAD6C File Offset: 0x004F8F6C
		// (set) Token: 0x0600C598 RID: 50584 RVA: 0x004FAD74 File Offset: 0x004F8F74
		[ClientCallableProperty(SetProperty = false)]
		internal string TwoLetterISOLanguageName { get; set; }
	}
}
