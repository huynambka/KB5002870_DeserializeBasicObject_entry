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
public class SPPersonalization
{
	private string webPartIdField;

	private int userIdField;

	private string webPartOrderField;

	private string webPartZoneIdField;

	private string isIncludedField;

	private string frameStateField;

	private string userPropertiesField;

	[XmlAttribute]
	public string WebPartId
	{
		get
		{
			return webPartIdField;
		}
		set
		{
			webPartIdField = value;
		}
	}

	[XmlAttribute]
	public int UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlAttribute]
	public string WebPartOrder
	{
		get
		{
			return webPartOrderField;
		}
		set
		{
			webPartOrderField = value;
		}
	}

	[XmlAttribute]
	public string WebPartZoneId
	{
		get
		{
			return webPartZoneIdField;
		}
		set
		{
			webPartZoneIdField = value;
		}
	}

	[XmlAttribute]
	public string IsIncluded
	{
		get
		{
			return isIncludedField;
		}
		set
		{
			isIncludedField = value;
		}
	}

	[XmlAttribute]
	public string FrameState
	{
		get
		{
			return frameStateField;
		}
		set
		{
			frameStateField = value;
		}
	}

	[XmlAttribute]
	public string UserProperties
	{
		get
		{
			return userPropertiesField;
		}
		set
		{
			userPropertiesField = value;
		}
	}
}
