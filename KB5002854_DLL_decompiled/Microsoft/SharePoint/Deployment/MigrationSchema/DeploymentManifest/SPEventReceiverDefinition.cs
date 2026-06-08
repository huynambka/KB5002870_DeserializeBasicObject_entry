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
public class SPEventReceiverDefinition
{
	private string idField;

	private string nameField;

	private string webIdField;

	private string hostIdField;

	private SPEventHostType hostTypeField;

	private SPEventReceiverSynchronization synchronizationField;

	private bool synchronizationFieldSpecified;

	private SPEventReceiverType typeField;

	private int sequenceNumberField;

	private string urlField;

	private string assemblyField;

	private string classField;

	private string solutionIdField;

	private string dataField;

	private string filterField;

	private int credentialField;

	private bool credentialFieldSpecified;

	private int itemIdField;

	private bool itemIdFieldSpecified;

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string WebId
	{
		get
		{
			return webIdField;
		}
		set
		{
			webIdField = value;
		}
	}

	[XmlAttribute]
	public string HostId
	{
		get
		{
			return hostIdField;
		}
		set
		{
			hostIdField = value;
		}
	}

	[XmlAttribute]
	public SPEventHostType HostType
	{
		get
		{
			return hostTypeField;
		}
		set
		{
			hostTypeField = value;
		}
	}

	[XmlAttribute]
	public SPEventReceiverSynchronization Synchronization
	{
		get
		{
			return synchronizationField;
		}
		set
		{
			synchronizationField = value;
		}
	}

	[XmlIgnore]
	public bool SynchronizationSpecified
	{
		get
		{
			return synchronizationFieldSpecified;
		}
		set
		{
			synchronizationFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public SPEventReceiverType Type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}

	[XmlAttribute]
	public int SequenceNumber
	{
		get
		{
			return sequenceNumberField;
		}
		set
		{
			sequenceNumberField = value;
		}
	}

	[XmlAttribute]
	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

	[XmlAttribute]
	public string Assembly
	{
		get
		{
			return assemblyField;
		}
		set
		{
			assemblyField = value;
		}
	}

	[XmlAttribute]
	public string Class
	{
		get
		{
			return classField;
		}
		set
		{
			classField = value;
		}
	}

	[XmlAttribute]
	public string SolutionId
	{
		get
		{
			return solutionIdField;
		}
		set
		{
			solutionIdField = value;
		}
	}

	[XmlAttribute]
	public string Data
	{
		get
		{
			return dataField;
		}
		set
		{
			dataField = value;
		}
	}

	[XmlAttribute]
	public string Filter
	{
		get
		{
			return filterField;
		}
		set
		{
			filterField = value;
		}
	}

	[XmlAttribute]
	public int Credential
	{
		get
		{
			return credentialField;
		}
		set
		{
			credentialField = value;
		}
	}

	[XmlIgnore]
	public bool CredentialSpecified
	{
		get
		{
			return credentialFieldSpecified;
		}
		set
		{
			credentialFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int ItemId
	{
		get
		{
			return itemIdField;
		}
		set
		{
			itemIdField = value;
		}
	}

	[XmlIgnore]
	public bool ItemIdSpecified
	{
		get
		{
			return itemIdFieldSpecified;
		}
		set
		{
			itemIdFieldSpecified = value;
		}
	}
}
