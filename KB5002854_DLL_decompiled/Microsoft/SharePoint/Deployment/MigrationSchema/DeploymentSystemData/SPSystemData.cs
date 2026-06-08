using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlRoot("SystemData", Namespace = "urn:deployment-systemdata-schema", IsNullable = false)]
[XmlType(Namespace = "urn:deployment-systemdata-schema")]
public class SPSystemData
{
	private SPSchemaVersion schemaVersionField;

	private SPManifestFile[] manifestFilesField;

	private SPSystemObject[] systemObjectsField;

	private SPList[] rootWebOnlyListsField;

	public SPSchemaVersion SchemaVersion
	{
		get
		{
			return schemaVersionField;
		}
		set
		{
			schemaVersionField = value;
		}
	}

	[XmlArrayItem("ManifestFile", IsNullable = false)]
	public SPManifestFile[] ManifestFiles
	{
		get
		{
			return manifestFilesField;
		}
		set
		{
			manifestFilesField = value;
		}
	}

	[XmlArrayItem("SystemObject", IsNullable = false)]
	public SPSystemObject[] SystemObjects
	{
		get
		{
			return systemObjectsField;
		}
		set
		{
			systemObjectsField = value;
		}
	}

	[XmlArrayItem("List", IsNullable = false)]
	public SPList[] RootWebOnlyLists
	{
		get
		{
			return rootWebOnlyListsField;
		}
		set
		{
			rootWebOnlyListsField = value;
		}
	}
}
