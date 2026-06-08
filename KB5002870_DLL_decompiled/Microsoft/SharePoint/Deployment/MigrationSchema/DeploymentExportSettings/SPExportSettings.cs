using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentExportSettings;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlRoot("ExportSettings", Namespace = "urn:deployment-exportsettings-schema", IsNullable = false)]
[XmlType(Namespace = "urn:deployment-exportsettings-schema")]
public class SPExportSettings
{
	private SPExportObject[] exportObjectsField;

	private string siteUrlField;

	private string fileLocationField;

	private string baseFileNameField;

	private SPIncludeSecurity includeSecurityField;

	private bool includeSecurityFieldSpecified;

	private SPIncludeVersions includeVersionsField;

	private bool includeVersionsFieldSpecified;

	private SPExportMethodType exportMethodField;

	private bool exportMethodFieldSpecified;

	private string exportChangeTokenField;

	private bool exportPublicSchemaField;

	private bool exportFrontEndFileStreamsField;

	private bool excludeDependenciesField;

	private bool excludeDependenciesFieldSpecified;

	private string toolNameField;

	private SPUploadMethod uploadMethodField;

	private bool uploadMethodFieldSpecified;

	private SPSourceType sourceTypeField;

	private bool sourceTypeFieldSpecified;

	private string detailedSourceField;

	private XmlAttribute[] anyAttrField;

	[XmlArrayItem("DeploymentObject", typeof(SPExportObject), IsNullable = false)]
	public SPExportObject[] ExportObjects
	{
		get
		{
			return exportObjectsField;
		}
		set
		{
			exportObjectsField = value;
		}
	}

	[XmlAttribute]
	public string SiteUrl
	{
		get
		{
			return siteUrlField;
		}
		set
		{
			siteUrlField = value;
		}
	}

	[XmlAttribute]
	public string FileLocation
	{
		get
		{
			return fileLocationField;
		}
		set
		{
			fileLocationField = value;
		}
	}

	[XmlAttribute]
	public string BaseFileName
	{
		get
		{
			return baseFileNameField;
		}
		set
		{
			baseFileNameField = value;
		}
	}

	[XmlAttribute]
	public SPIncludeSecurity IncludeSecurity
	{
		get
		{
			return includeSecurityField;
		}
		set
		{
			includeSecurityField = value;
		}
	}

	[XmlIgnore]
	public bool IncludeSecuritySpecified
	{
		get
		{
			return includeSecurityFieldSpecified;
		}
		set
		{
			includeSecurityFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPIncludeVersions IncludeVersions
	{
		get
		{
			return includeVersionsField;
		}
		set
		{
			includeVersionsField = value;
		}
	}

	[XmlIgnore]
	public bool IncludeVersionsSpecified
	{
		get
		{
			return includeVersionsFieldSpecified;
		}
		set
		{
			includeVersionsFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPExportMethodType ExportMethod
	{
		get
		{
			return exportMethodField;
		}
		set
		{
			exportMethodField = value;
		}
	}

	[XmlIgnore]
	public bool ExportMethodSpecified
	{
		get
		{
			return exportMethodFieldSpecified;
		}
		set
		{
			exportMethodFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ExportChangeToken
	{
		get
		{
			return exportChangeTokenField;
		}
		set
		{
			exportChangeTokenField = value;
		}
	}

	[DefaultValue(true)]
	[XmlAttribute]
	public bool ExportPublicSchema
	{
		get
		{
			return exportPublicSchemaField;
		}
		set
		{
			exportPublicSchemaField = value;
		}
	}

	[DefaultValue(true)]
	[XmlAttribute]
	public bool ExportFrontEndFileStreams
	{
		get
		{
			return exportFrontEndFileStreamsField;
		}
		set
		{
			exportFrontEndFileStreamsField = value;
		}
	}

	[XmlAttribute]
	public bool ExcludeDependencies
	{
		get
		{
			return excludeDependenciesField;
		}
		set
		{
			excludeDependenciesField = value;
		}
	}

	[XmlIgnore]
	public bool ExcludeDependenciesSpecified
	{
		get
		{
			return excludeDependenciesFieldSpecified;
		}
		set
		{
			excludeDependenciesFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string ToolName
	{
		get
		{
			return toolNameField;
		}
		set
		{
			toolNameField = value;
		}
	}

	[XmlAttribute]
	public SPUploadMethod UploadMethod
	{
		get
		{
			return uploadMethodField;
		}
		set
		{
			uploadMethodField = value;
		}
	}

	[XmlIgnore]
	public bool UploadMethodSpecified
	{
		get
		{
			return uploadMethodFieldSpecified;
		}
		set
		{
			uploadMethodFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPSourceType SourceType
	{
		get
		{
			return sourceTypeField;
		}
		set
		{
			sourceTypeField = value;
		}
	}

	[XmlIgnore]
	public bool SourceTypeSpecified
	{
		get
		{
			return sourceTypeFieldSpecified;
		}
		set
		{
			sourceTypeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string DetailedSource
	{
		get
		{
			return detailedSourceField;
		}
		set
		{
			detailedSourceField = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}

	public SPExportSettings()
	{
		exportPublicSchemaField = true;
		exportFrontEndFileStreamsField = true;
	}
}
