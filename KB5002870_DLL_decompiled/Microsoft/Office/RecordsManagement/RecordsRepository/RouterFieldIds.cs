using System;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal sealed class RouterFieldIds
{
	internal static Guid RoutingRulePriority => new Guid("{d4a6af1d-c6d7-4045-8def-cefa25b9ec31}");

	internal static Guid RoutingRuleEnabled => new Guid("{3C4E7A5B-B7D5-4779-A14A-490803E63923}");

	internal static Guid RoutingRuleName => new Guid("{7BA87DAE-E90B-431b-8A02-8FC26E453880}");

	internal static Guid RoutingRuleDescription => new Guid("{34A72E09-3CA6-4931-B2E3-F81C40BB87BD}");

	internal static Guid RoutingContentType => new Guid("{592102D3-4BCE-4640-A49E-B6F23D480B7D}");

	internal static Guid RoutingContentTypeInternal => new Guid("{BAF14289-0687-448c-B13C-C98DC4183E06}");

	internal static Guid RoutingConditions => new Guid("{FF4470AE-85D6-49ab-A501-E5772848F6C7}");

	internal static Guid RoutingConditionProperties => new Guid("{FF4470AE-85D6-49ab-A501-E5772848F6C8}");

	internal static Guid RoutingAliases => new Guid("{186175F6-E318-4e9a-B5F7-4F7C751585A0}");

	internal static Guid RoutingTargetLibrary => new Guid("{BDA383B2-0BC3-4b10-936E-D7E48974E230}");

	internal static Guid RoutingTargetFolder => new Guid("{7383B80F-B38D-4dde-B9E0-5319F0777069}");

	internal static Guid RoutingTargetWebUrl => new Guid("{4953EEA7-A0CB-4096-A32E-338AAE2D6782}");

	internal static Guid RoutingTargetPath => new Guid("{10A4D7F7-AB3A-426f-B5CC-AB1EB03A94F4}");

	internal static Guid RoutingAutoFolderProp => new Guid("{2A647ABA-7C69-482b-97B2-DC94F2FB39DC}");

	internal static Guid RoutingAutoFolderSettings => new Guid("{E1FA3211-0188-4a95-A737-8775782CBAC0}");

	internal static Guid RoutingCustomRouter => new Guid("{DC7D1E4C-C725-4ffb-995B-4FF324656E91}");

	internal static Guid RoutingRuleExternal => new Guid("{A2455E0A-F63C-46af-857C-DBD4199FF95F}");

	internal static Guid RoutingExistingProperties => new Guid("{126CD502-6801-4ae4-9F56-BFC3488C4743}");
}
