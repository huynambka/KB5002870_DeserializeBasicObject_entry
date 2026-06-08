using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public class SyncFileContent
{
	public string FIleId { get; set; }

	public ConfigurationObjectType ObjectType { get; set; }

	public IEnumerable<string> ContentBlobs { get; set; }

	public DateTime Timestamp { get; private set; }

	public SyncFileContent(ConfigurationObjectType syncType, string fileId, DateTime timestamp, IEnumerable<string> contentBlobs)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("fileId", fileId);
		ArgumentValidator.ThrowIfNull("contentBlobs", contentBlobs);
		if (syncType != ConfigurationObjectType.CustomClassification && syncType != ConfigurationObjectType.TenantPolicyConfig && syncType != ConfigurationObjectType.AuditAlertConfig)
		{
			throw new ArgumentException("Only CustomClassification, TenantPolicyConfig and AuditAlertConfig sync types are supported.");
		}
		ObjectType = syncType;
		FIleId = fileId;
		Timestamp = timestamp;
		ContentBlobs = contentBlobs;
	}
}
