using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "DataClassStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[KnownType(typeof(EntityStruct))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DataClassStruct : MetadataObjectStruct
{
	[DataMember]
	private string @namespace;

	[DataMember]
	private Version version;

	[DataMember]
	private bool active;

	[DataMember]
	private uint lobSystemId;

	[DataMember]
	private uint modelId;

	public string Namespace
	{
		get
		{
			return @namespace;
		}
		set
		{
			@namespace = value;
		}
	}

	public Version Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	public uint LobSystemId
	{
		get
		{
			return lobSystemId;
		}
		set
		{
			lobSystemId = value;
		}
	}

	public uint ModelId
	{
		get
		{
			return modelId;
		}
		set
		{
			modelId = value;
		}
	}

	public bool Active
	{
		get
		{
			return active;
		}
		set
		{
			active = value;
		}
	}

	internal override string DefaultDisplayName => string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { Namespace, base.Name });

	internal override MetadataObjectAccessor Accessor => DataClassAccessor.Value;

	internal DataClassStruct()
	{
	}

	public DataClassStruct(Entity dataClass)
		: base(dataClass)
	{
		if (dataClass == null)
		{
			throw new ArgumentNullException("dataClass");
		}
		Version = dataClass.Version;
		Namespace = dataClass.Namespace;
		LobSystemId = dataClass.LobSystemId;
		Active = dataClass.Active;
	}

	public DataClassStruct(uint id, string name, bool isCached, int objectVersion, Guid partitionId, string nameSpace, Version version, bool active, uint lobSystemId, uint modelId)
		: base(id, name, isCached, objectVersion, partitionId)
	{
		Namespace = nameSpace;
		Version = version;
		LobSystemId = lobSystemId;
		ModelId = modelId;
		Active = active;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.DataClass;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		DataClassStruct dataClassStruct = (DataClassStruct)DataClassAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		lobSystemId = dataClassStruct.lobSystemId;
		modelId = dataClassStruct.modelId;
	}
}
