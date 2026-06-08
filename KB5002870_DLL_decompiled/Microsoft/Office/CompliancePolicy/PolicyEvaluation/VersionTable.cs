using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class VersionTable : IVersionTable
{
	private readonly Dictionary<string, Version> predicateVersions = new Dictionary<string, Version>
	{
		{
			"true",
			new Version("1.00.0000.000")
		},
		{
			"false",
			new Version("1.00.0000.000")
		},
		{
			"not",
			new Version("1.00.0000.000")
		},
		{
			"and",
			new Version("1.00.0000.000")
		},
		{
			"or",
			new Version("1.00.0000.000")
		},
		{
			"queryMatch",
			new Version("1.00.0000.000")
		},
		{
			"equal",
			new Version("1.00.0002.000")
		},
		{
			"exists",
			new Version("1.00.0000.000")
		},
		{
			"greaterThan",
			new Version("1.00.0002.000")
		},
		{
			"greaterThanOrEqual",
			new Version("1.00.0002.000")
		},
		{
			"is",
			new Version("1.00.0002.000")
		},
		{
			"lessThan",
			new Version("1.00.0002.000")
		},
		{
			"lessThanOrEqual",
			new Version("1.00.0002.000")
		},
		{
			"notEqual",
			new Version("1.00.0002.000")
		},
		{
			"notExists",
			new Version("1.00.0000.000")
		},
		{
			"textQueryMatch",
			new Version("1.00.0000.000")
		},
		{
			"auditOperations",
			new Version("1.00.0000.000")
		},
		{
			"NameValuesPairConfiguration",
			new Version("1.00.0001.000")
		},
		{
			"contentMetadataContains",
			new Version("1.00.0002.000")
		},
		{
			"isMemberOf",
			new Version("1.00.0003.000")
		},
		{
			"containsDataClassification",
			new Version("1.00.0013.000")
		},
		{
			"isEmpty",
			new Version("1.00.0006.000")
		},
		{
			"numericMatch",
			new Version("1.00.0006.000")
		},
		{
			"textScan",
			new Version("1.00.0006.000")
		},
		{
			"SPHasPendingInvitation",
			new Version("1.00.0006.000")
		},
		{
			"Sampling",
			new Version("1.00.0010.000")
		},
		{
			"AttachmentMatches",
			new Version("1.00.0010.000")
		},
		{
			"containsClassification",
			new Version("1.00.0005.000")
		}
	};

	private readonly Dictionary<string, Version> actionVersions = new Dictionary<string, Version>
	{
		{
			"Hold",
			new Version("1.00.0000.000")
		},
		{
			"RetentionExpire",
			new Version("1.00.0000.000")
		},
		{
			"RetentionRecycle",
			new Version("1.00.0000.000")
		},
		{
			"BlockAccess",
			new Version("1.00.0002.000")
		},
		{
			"GenerateIncidentReport",
			new Version("1.00.0002.000")
		},
		{
			"NotifyUser",
			new Version("1.00.0003.000")
		},
		{
			"Encrypt",
			new Version("1.00.0004.000")
		},
		{
			"Halt",
			new Version("1.00.0005.000")
		},
		{
			"ApplyTag",
			new Version("1.00.0005.000")
		},
		{
			"SPAccessTimeControl",
			new Version("1.00.0006.000")
		},
		{
			"SPSharingGenerateIncidentReport",
			new Version("1.00.0006.000")
		},
		{
			"SPSharingNotifyUser",
			new Version("1.00.0006.000")
		},
		{
			"SPSetUserNotificationFlags",
			new Version("1.00.0006.000")
		},
		{
			"SupervisoryReview",
			new Version("1.00.0009.000")
		},
		{
			"GenerateAlert",
			new Version("1.00.0005.000")
		},
		{
			"SupervisoryReviewInPurview",
			new Version("1.00.0012.000")
		},
		{
			"ApplyLabel",
			new Version("1.00.0005.000")
		}
	};

	private readonly Dictionary<string, Version> textExtractorVersions = new Dictionary<string, Version>
	{
		{
			"textConstant",
			new Version("1.00.0006.000")
		},
		{
			"numberToText",
			new Version("1.00.0006.000")
		},
		{
			"concat",
			new Version("1.00.0006.000")
		},
		{
			"regexText",
			new Version("1.00.0006.000")
		},
		{
			"DIMassiveOperation",
			new Version("1.00.0007.000")
		},
		{
			"DIAggregationCount",
			new Version("1.00.0007.000")
		},
		{
			"DIDataProperty",
			new Version("1.00.0007.000")
		},
		{
			"ProtectionDataProperty",
			new Version("1.00.0008.000")
		}
	};

	private readonly Dictionary<string, Version> numericExtractorVersions = new Dictionary<string, Version>
	{
		{
			"numericConstant",
			new Version("1.00.0006.000")
		},
		{
			"textToNumber",
			new Version("1.00.0006.000")
		},
		{
			"add",
			new Version("1.00.0006.000")
		},
		{
			"subtract",
			new Version("1.00.0006.000")
		},
		{
			"multiply",
			new Version("1.00.0006.000")
		},
		{
			"divide",
			new Version("1.00.0006.000")
		},
		{
			"modulo",
			new Version("1.00.0006.000")
		},
		{
			"divideAndScale",
			new Version("1.00.0006.000")
		},
		{
			"ProtectionAggregationCount",
			new Version("1.00.0008.000")
		},
		{
			"ProtectionMassiveOperationCount",
			new Version("1.00.0011.000")
		}
	};

	private readonly Dictionary<string, Version> functionalProcessorVersions = new Dictionary<string, Version>();

	private readonly Dictionary<string, Version> textProcessorVersions = new Dictionary<string, Version>
	{
		{
			"regexMatch",
			new Version("1.00.0006.000")
		},
		{
			"like",
			new Version("1.00.0007.000")
		}
	};

	private readonly Dictionary<string, Version> propertyVersions = new Dictionary<string, Version>
	{
		{
			"ExtendedItem.ExMessage.Sender",
			new Version("1.00.0006.000")
		},
		{
			"ExtendedItem.ExMessage.Recipients",
			new Version("1.00.0006.000")
		},
		{
			"ExtendedItem.ExMessage.Header",
			new Version("1.00.0006.000")
		},
		{
			"ExtendedItem.ExMessage.Body",
			new Version("1.00.0010.000")
		},
		{
			"ExtendedItem.ExMessage.Subject",
			new Version("1.00.0010.000")
		},
		{
			"ExtendedItem.ExMessage.Attachment",
			new Version("1.00.0010.000")
		},
		{
			"ExtendedItem.ExMessage.AttachmentName",
			new Version("1.00.0010.000")
		},
		{
			"ExtendedItem.ExMessage.MessageSizeInBytes",
			new Version("1.00.0010.000")
		}
	};

	public bool TryGetPredicateVersion(string name, out Version version)
	{
		return predicateVersions.TryGetValue(name, out version);
	}

	public bool TryGetActionVersion(string name, out Version version)
	{
		return actionVersions.TryGetValue(name, out version);
	}

	public bool TryGetTextExtractorVersion(string name, out Version version)
	{
		return textExtractorVersions.TryGetValue(name, out version);
	}

	public bool TryGetNumericExtractorVersion(string name, out Version version)
	{
		return numericExtractorVersions.TryGetValue(name, out version);
	}

	public bool TryGetFunctionalProcessorVersion(string name, out Version version)
	{
		return functionalProcessorVersions.TryGetValue(name, out version);
	}

	public bool TryGetTextProcessorVersion(string name, out Version version)
	{
		return textProcessorVersions.TryGetValue(name, out version);
	}

	public bool TryGetPropertyVersion(string name, out Version version)
	{
		return propertyVersions.TryGetValue(name, out version);
	}
}
