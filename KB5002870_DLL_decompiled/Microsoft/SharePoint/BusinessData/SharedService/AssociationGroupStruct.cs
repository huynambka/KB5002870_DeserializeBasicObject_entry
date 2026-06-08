using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "AssociationGroupStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AssociationGroupStruct : MetadataObjectStruct
{
	[DataMember]
	private uint[] associationIds;

	[DataMember]
	private string[] associationNames;

	[DataMember]
	private string[] associationEntityNames;

	[DataMember]
	private string[] associationEntityNamespaces;

	[DataMember]
	private uint entityId;

	public uint EntityId
	{
		get
		{
			return entityId;
		}
		set
		{
			entityId = value;
		}
	}

	public uint[] AssociationIds
	{
		get
		{
			return associationIds;
		}
		set
		{
			associationIds = value;
		}
	}

	public string[] AssociationNames
	{
		get
		{
			return associationNames;
		}
		set
		{
			associationNames = value;
		}
	}

	public string[] AssociationEntityNames
	{
		get
		{
			return associationEntityNames;
		}
		set
		{
			associationEntityNames = value;
		}
	}

	public string[] AssociationEntityNamespaces
	{
		get
		{
			return associationEntityNamespaces;
		}
		set
		{
			associationEntityNamespaces = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => AssociationGroupAccessor.Value;

	internal AssociationGroupStruct()
	{
	}

	public AssociationGroupStruct(AssociationGroup associationGroup)
		: base(associationGroup)
	{
		if (associationGroup == null)
		{
			throw new ArgumentNullException("associationGroup");
		}
		EntityId = associationGroup.Entity.Id;
		AssociationReferenceCollection associationReferences = associationGroup.AssociationReferences;
		IList<uint> list = new List<uint>(5);
		IList<string> list2 = new List<string>(5);
		IList<string> list3 = new List<string>(5);
		IList<string> list4 = new List<string>(5);
		foreach (AssociationGroupAssociationReference item in associationReferences)
		{
			list2.Add(item.Name);
			EntityReference entityReference = item.EntityReference;
			list3.Add(entityReference.Name);
			list4.Add(entityReference.Namespace);
			if (string.IsNullOrEmpty(item.Name) && string.IsNullOrEmpty(entityReference.Name) && string.IsNullOrEmpty(entityReference.Namespace))
			{
				list.Add(item.GetAssociation().Id);
			}
			else
			{
				list.Add(0u);
			}
		}
		AssociationIds = new uint[list.Count];
		AssociationNames = new string[list2.Count];
		AssociationEntityNames = new string[list3.Count];
		AssociationEntityNamespaces = new string[list4.Count];
		list.CopyTo(AssociationIds, 0);
		list2.CopyTo(AssociationNames, 0);
		list3.CopyTo(AssociationEntityNames, 0);
		list4.CopyTo(AssociationEntityNamespaces, 0);
	}

	public AssociationGroupStruct(uint id, string name, bool isCached, int version, uint entityId, uint[] associationIds, string[] associationNames, string[] associationEntityNames, string[] associationEntityNamespaces, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		EntityId = entityId;
		AssociationIds = associationIds;
		AssociationNames = associationNames;
		AssociationEntityNames = associationEntityNames;
		AssociationEntityNamespaces = associationEntityNamespaces;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.AssociationGroup;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		AssociationGroupStruct associationGroupStruct = (AssociationGroupStruct)AssociationGroupAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		entityId = associationGroupStruct.entityId;
	}
}
