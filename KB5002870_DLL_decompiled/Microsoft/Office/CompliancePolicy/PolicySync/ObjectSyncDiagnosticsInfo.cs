using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[Serializable]
public sealed class ObjectSyncDiagnosticsInfo
{
	public Guid ObjectId { get; set; }

	public ConfigurationObjectType ObjectType { get; set; }

	public string ObjectVersion { get; set; }

	public bool Saved { get; set; }

	public ObjectSyncDiagnosticsInfo(Guid objectId, ConfigurationObjectType objectType, PolicyVersion objectVersion)
	{
		ObjectId = objectId;
		ObjectType = objectType;
		ObjectVersion = objectVersion.ToString();
		Saved = false;
	}

	internal ObjectSyncDiagnosticsInfo()
	{
	}
}
