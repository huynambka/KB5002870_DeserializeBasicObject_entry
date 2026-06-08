using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "DlpPolicyTip", ServerTypeId = "4fc085d6-53cb-4668-bc9b-ae1e54209812")]
[SubsetCallableType]
internal class SPDlpPolicyTip
{
	[ClientCallableProperty(SetProperty = false)]
	internal string GeneralText { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string AppliedActionsText { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal Uri ComplianceUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal IEnumerable<string> MatchedConditionDescriptions { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal DateTime LastProcessedTime { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal SPRuleOverrideOptions OverrideOptions { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string TwoLetterISOLanguageName { get; set; }
}
