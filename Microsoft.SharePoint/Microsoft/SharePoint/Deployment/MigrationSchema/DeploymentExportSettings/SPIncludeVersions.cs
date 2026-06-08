using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings
{
	// Token: 0x0200190D RID: 6413
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
	[Serializable]
	public enum SPIncludeVersions
	{
		// Token: 0x0400A430 RID: 42032
		LastMajor,
		// Token: 0x0400A431 RID: 42033
		CurrentVersion,
		// Token: 0x0400A432 RID: 42034
		LastMajorAndMinor,
		// Token: 0x0400A433 RID: 42035
		All
	}
}
