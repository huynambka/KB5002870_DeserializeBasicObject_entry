using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class ListDeletedContentTypes
{
	private DeletedContentType[] deletedContentTypeField;

	[XmlElement("DeletedContentType")]
	public DeletedContentType[] DeletedContentType
	{
		get
		{
			return deletedContentTypeField;
		}
		set
		{
			deletedContentTypeField = value;
		}
	}
}
