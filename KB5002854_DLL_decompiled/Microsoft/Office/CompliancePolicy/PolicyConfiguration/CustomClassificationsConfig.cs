using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public sealed class CustomClassificationsConfig
{
	public IEnumerable<string> RulePackageBlobs => Content.ContentBlobs;

	public SyncFileContent Content { get; private set; }

	public CustomClassificationsConfig(SyncFileContent contentToSave)
	{
		ArgumentValidator.ThrowIfNull("contentToSave", contentToSave);
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("contentToSave.ContentBlobs", contentToSave.ContentBlobs);
		if (contentToSave.ObjectType != ConfigurationObjectType.CustomClassification)
		{
			throw new ArgumentException("Content to save must be CustomClassification.");
		}
		Content = contentToSave;
	}
}
