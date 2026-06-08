using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "MetadataObjectStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[KnownType(typeof(ActionParameterStruct))]
[KnownType(typeof(ActionStruct))]
[KnownType(typeof(AdministrationMetadataCatalogStruct))]
[KnownType(typeof(AssociationGroupStruct))]
[KnownType(typeof(AssociationStruct))]
[KnownType(typeof(DataClassStruct))]
[KnownType(typeof(FilterDescriptorStruct))]
[KnownType(typeof(IdentifierStruct))]
[KnownType(typeof(LobSystemInstanceStruct))]
[KnownType(typeof(LobSystemStruct))]
[KnownType(typeof(MethodInstanceStruct))]
[KnownType(typeof(MethodStruct))]
[KnownType(typeof(ModelStruct))]
[KnownType(typeof(ParameterStruct))]
[KnownType(typeof(TypeDescriptorStruct))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class MetadataObjectStruct : IParseContextMetadataObject
{
	private bool parentResolved;

	[DataMember]
	private uint id;

	[DataMember]
	private string name;

	[DataMember]
	private bool isCached;

	[DataMember]
	private int objectVersion;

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

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public bool IsCached
	{
		get
		{
			return isCached;
		}
		set
		{
			isCached = value;
		}
	}

	public int ObjectVersion
	{
		get
		{
			return objectVersion;
		}
		set
		{
			objectVersion = value;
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

	internal virtual string DefaultDisplayName => Name;

	internal abstract MetadataObjectAccessor Accessor { get; }

	uint IParseContextMetadataObject.InternalId => Id;

	string IParseContextMetadataObject.Name => Name;

	internal MetadataObjectStruct()
	{
	}

	protected MetadataObjectStruct(MetadataObject metadataObject)
	{
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		Id = metadataObject.Id;
		Name = metadataObject.Name;
		IsCached = metadataObject.IsCached;
		ObjectVersion = metadataObject.ObjectVersion;
		PartitionId = metadataObject.MetadataCatalog.PartitionId;
	}

	protected MetadataObjectStruct(uint id, string name, bool isCached, int version, Guid partitionId)
	{
		Id = id;
		Name = name;
		IsCached = isCached;
		ObjectVersion = version;
		PartitionId = partitionId;
	}

	internal void ResolveParent(DbSessionWrapper dbSessionWrapper)
	{
		if (!parentResolved)
		{
			MetadataObjectConstants.MetadataObjectType verifiedType = MetadataObjectAccessor.GetVerifiedType(id, dbSessionWrapper);
			if (!TypeMatches(verifiedType))
			{
				throw new InvalidOperationException();
			}
			ResolveParentInternal(dbSessionWrapper);
		}
	}

	internal abstract void ResolveParentInternal(DbSessionWrapper dbSessionWrapper);

	internal abstract bool TypeMatches(MetadataObjectConstants.MetadataObjectType type);

	internal void AssertParentCorrect()
	{
		parentResolved = true;
	}
}
