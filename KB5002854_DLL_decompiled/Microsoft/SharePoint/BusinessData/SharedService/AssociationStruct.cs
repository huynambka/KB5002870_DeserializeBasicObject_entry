using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "AssociationStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[KnownType(typeof(MethodInstanceStruct))]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AssociationStruct : MethodInstanceStruct
{
	[DataMember]
	private string[] sourceEntityNames;

	[DataMember]
	private string[] sourceEntityNamespaces;

	[DataMember]
	private string destinationEntityName;

	[DataMember]
	private string destinationEntityNamespace;

	[DataMember]
	private uint associationGroupId;

	public string[] SourceEntityNames
	{
		get
		{
			return sourceEntityNames;
		}
		set
		{
			sourceEntityNames = value;
		}
	}

	public string[] SourceEntityNamespaces
	{
		get
		{
			return sourceEntityNamespaces;
		}
		set
		{
			sourceEntityNamespaces = value;
		}
	}

	public string DestinationEntityName
	{
		get
		{
			return destinationEntityName;
		}
		set
		{
			destinationEntityName = value;
		}
	}

	public string DestinationEntityNamespace
	{
		get
		{
			return destinationEntityNamespace;
		}
		set
		{
			destinationEntityNamespace = value;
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

	internal override MetadataObjectAccessor Accessor => AssociationAccessor.Value;

	internal AssociationStruct()
	{
	}

	public AssociationStruct(Association association)
		: base(association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		EntityReferenceCollection sourceEntityReferences = association.SourceEntityReferences;
		IList<string> list = new List<string>(5);
		IList<string> list2 = new List<string>(5);
		foreach (EntityReference item in sourceEntityReferences)
		{
			list.Add(item.Name);
			list2.Add(item.Namespace);
		}
		SourceEntityNames = new string[list.Count];
		SourceEntityNamespaces = new string[list2.Count];
		list.CopyTo(SourceEntityNames, 0);
		list2.CopyTo(SourceEntityNamespaces, 0);
		EntityReference destinationEntityReference = association.DestinationEntityReference;
		DestinationEntityName = destinationEntityReference.Name;
		DestinationEntityNamespace = destinationEntityReference.Namespace;
	}

	public AssociationStruct(uint id, string name, bool isCached, int version, MethodInstanceType methodInstanceType, bool isDefault, uint methodId, uint returnTypeDescriptorId, string[] sourceEntityNames, string[] sourceEntityNamespaces, string destinationEntityName, string destinationEntityNamespace, uint associationGroupId, Guid partitionId)
		: base(id, name, isCached, version, methodInstanceType, isDefault, methodId, returnTypeDescriptorId, partitionId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SourceEntityNames = sourceEntityNames;
		SourceEntityNamespaces = sourceEntityNamespaces;
		DestinationEntityName = destinationEntityName;
		DestinationEntityNamespace = destinationEntityNamespace;
		AssociationGroupId = associationGroupId;
	}
}
