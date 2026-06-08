using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public abstract class ComplianceItem
{
	public const string ExMessageExtensionName = "ExMessage";

	public virtual string Id { get; protected set; }

	public virtual string Extension { get; protected set; }

	public virtual string DisplayName { get; protected set; }

	public virtual string WorkloadIdentifier { get; protected set; }

	public virtual DateTime WhenCreatedUtc { get; protected set; }

	public virtual DateTime WhenLastModifiedUtc { get; protected set; }

	public virtual DateTime LastModifiedUtcWhenClassificationLastScanned { get; protected set; }

	public virtual string Creator { get; protected set; }

	public virtual string LastModifier { get; protected set; }

	public virtual bool IsDirty { get; protected set; }

	public virtual DateTime ExpiryTime { get; protected set; }

	public virtual IList<Guid> ClassificationScanned { get; set; }

	public virtual IDictionary<Guid, ClassificationResult> ClassificationDiscovered { get; set; }

	public virtual HashSet<string> Labels { get; set; }

	public virtual DateTime ClassificationLastScannedUtc { get; set; }

	public virtual ComplianceItemStatusFlag Status { get; protected set; }

	public virtual AuditState AuditState { get; set; }

	public virtual AccessScope AccessScope { get; set; }

	public virtual IEnumerable<string> SharedBy { get; set; }

	public virtual DateTime SharedTimeUtc { get; set; }

	public virtual IDictionary<string, List<string>> Metadata { get; set; }

	public virtual ComplianceItemProperties ComplianceItemProperties { get; set; }

	public virtual ComplianceItemUserAction? RuleOverrideAction { get; set; }

	public virtual string RuleOverrideActionUser { get; set; }

	public virtual string RuleOverrideJustificationText { get; set; }

	public virtual bool IsDeleted { get; set; }

	public virtual bool ProcessingLimitExceeded { get; set; }

	public virtual bool ContentTypeIsNotSupported { get; set; }

	public virtual ComplianceItemCache ComplianceItemCache { get; set; }

	public virtual Stream OpenBodyReadStream()
	{
		return null;
	}

	public virtual Stream OpenExtractedBodyTextReadStream()
	{
		return null;
	}

	public virtual Stream OpenExtractedAttachmentsTextReadStream()
	{
		return null;
	}

	public void Save()
	{
		if (!IsDirty)
		{
			throw new InvalidOperationException("Cannot call Save if the item is not dirty.");
		}
		InternalSave();
	}

	public virtual void InternalSave()
	{
	}

	public virtual bool ShouldSkipPolicyEvaluation(PolicyScenario scenario)
	{
		return false;
	}
}
