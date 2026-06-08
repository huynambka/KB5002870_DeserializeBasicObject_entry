using System;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public sealed class FullContentConfig
{
	public string ContentBlob { get; set; }

	public FullContentConfig(SyncFileContent contentToSave)
	{
		ArgumentValidator.ThrowIfNull("contentToSave", contentToSave);
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("contentToSave.ContentBlobs", contentToSave.ContentBlobs);
		if (contentToSave.ObjectType != ConfigurationObjectType.AuditAlertConfig)
		{
			throw new ArgumentException("Content to save must be AuditAlertConfig.");
		}
		ContentBlob = contentToSave.ContentBlobs.First();
	}
}
