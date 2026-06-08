using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001930 RID: 6448
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public enum SPDictionaryEntryValueType
	{
		// Token: 0x0400A582 RID: 42370
		String,
		// Token: 0x0400A583 RID: 42371
		Integer,
		// Token: 0x0400A584 RID: 42372
		Time,
		// Token: 0x0400A585 RID: 42373
		StringVector,
		// Token: 0x0400A586 RID: 42374
		Boolean,
		// Token: 0x0400A587 RID: 42375
		FileSystemTime,
		// Token: 0x0400A588 RID: 42376
		IntVector,
		// Token: 0x0400A589 RID: 42377
		Double,
		// Token: 0x0400A58A RID: 42378
		LongText,
		// Token: 0x0400A58B RID: 42379
		Empty
	}
}
