using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "AssociationReferenceStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AssociationReferenceStruct
{
	[DataMember]
	private uint id;

	[DataMember]
	private uint associationGroupId;

	[DataMember]
	private int associationGroupObjectVersion;

	[DataMember]
	private bool isReverse;

	[DataMember]
	private uint associationId;

	[DataMember]
	private string _entityName;

	[DataMember]
	private string _entityNamespace;

	[DataMember]
	private string _associationName;

	[DataMember]
	private Guid partitionId;

	public uint Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public uint AssociationGroupId
	{
		get
		{
			return associationGroupId;
		}
		set
		{
			associationGroupId = value;
		}
	}

	public int AssociationGroupObjectVersion
	{
		get
		{
			return associationGroupObjectVersion;
		}
		set
		{
			associationGroupObjectVersion = value;
		}
	}

	public uint AssociationId
	{
		get
		{
			return associationId;
		}
		set
		{
			associationId = value;
		}
	}

	public bool IsReverse
	{
		get
		{
			return isReverse;
		}
		set
		{
			isReverse = value;
		}
	}

	public string _EntityName
	{
		get
		{
			return _entityName;
		}
		set
		{
			_entityName = value;
		}
	}

	public string _EntityNamespace
	{
		get
		{
			return _entityNamespace;
		}
		set
		{
			_entityNamespace = value;
		}
	}

	public string _AssociationName
	{
		get
		{
			return _associationName;
		}
		set
		{
			_associationName = value;
		}
	}

	public Guid PartitionId
	{
		get
		{
			return partitionId;
		}
		set
		{
			partitionId = value;
		}
	}

	public AssociationReferenceStruct(uint id, uint associationGroupId, int associationGroupObjectVersion, uint associationId, string _entityName, string _entityNamespace, string _associationName, bool isReverse, Guid partitionId)
	{
		Id = id;
		AssociationGroupId = associationGroupId;
		AssociationGroupObjectVersion = associationGroupObjectVersion;
		this.isReverse = isReverse;
		AssociationId = associationId;
		_EntityName = _entityName;
		_EntityNamespace = _entityNamespace;
		_AssociationName = _associationName;
		PartitionId = partitionId;
	}

	internal AssociationReferenceStruct(AssociationGroupAssociationReference reference)
	{
		Id = reference.Id;
		AssociationGroupId = reference.AssociationGroupId;
		isReverse = reference.IsReverse;
		AssociationId = 0u;
		_EntityName = reference.EntityReference.Name;
		_EntityNamespace = reference.EntityReference.Namespace;
		_AssociationName = reference.Name;
		PartitionId = reference.Catalog.PartitionId;
		AssociationGroupObjectVersion = reference.AssociationGroupObjectVersion;
	}
}
