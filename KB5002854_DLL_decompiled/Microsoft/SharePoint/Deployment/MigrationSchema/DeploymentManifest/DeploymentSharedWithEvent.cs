using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class DeploymentSharedWithEvent
{
	private SharedWithEntryPointType sharedWithEntryPointType;

	private int sharedByPrincipalIdField;

	private int sharingInitiatorPrincipalIdField;

	private DateTime sharedTimeField;

	private DeploymentSharedWithMember[] sharedWithMembersField;

	[XmlElement]
	public DeploymentSharedWithMember[] SharedWithMembers
	{
		get
		{
			return sharedWithMembersField;
		}
		set
		{
			sharedWithMembersField = value;
		}
	}

	[XmlAttribute]
	internal SharedWithEntryPointType SharedWithEntryPointType
	{
		get
		{
			return sharedWithEntryPointType;
		}
		set
		{
			sharedWithEntryPointType = value;
		}
	}

	[XmlAttribute]
	public int SharedByPrincipalId
	{
		get
		{
			return sharedByPrincipalIdField;
		}
		set
		{
			sharedByPrincipalIdField = value;
		}
	}

	[XmlAttribute]
	public int SharingInitiatorPrincipalId
	{
		get
		{
			return sharingInitiatorPrincipalIdField;
		}
		set
		{
			sharingInitiatorPrincipalIdField = value;
		}
	}

	[XmlAttribute]
	public DateTime SharedTime
	{
		get
		{
			return sharedTimeField;
		}
		set
		{
			sharedTimeField = value;
		}
	}
}
