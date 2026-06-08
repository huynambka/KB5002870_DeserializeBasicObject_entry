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
public class SPModerationInformation
{
	private string commentField;

	private SPModerationStatusType moderationStatusField;

	private bool moderationStatusFieldSpecified;

	[XmlAttribute]
	public string Comment
	{
		get
		{
			return commentField;
		}
		set
		{
			commentField = value;
		}
	}

	[XmlAttribute]
	public SPModerationStatusType ModerationStatus
	{
		get
		{
			return moderationStatusField;
		}
		set
		{
			moderationStatusField = value;
		}
	}

	[XmlIgnore]
	public bool ModerationStatusSpecified
	{
		get
		{
			return moderationStatusFieldSpecified;
		}
		set
		{
			moderationStatusFieldSpecified = value;
		}
	}
}
