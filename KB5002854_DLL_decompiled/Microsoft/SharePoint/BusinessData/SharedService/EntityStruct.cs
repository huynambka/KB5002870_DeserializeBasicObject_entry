using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "EntityStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EntityStruct : DataClassStruct
{
	[DataMember]
	private uint estimatedInstanceCount;

	[DataMember]
	private CacheUsage cacheUsage;

	[DataMember]
	private string description;

	public uint EstimatedInstanceCount
	{
		get
		{
			return estimatedInstanceCount;
		}
		set
		{
			estimatedInstanceCount = value;
		}
	}

	public CacheUsage CacheUsage
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return cacheUsage;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			cacheUsage = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => EntityAccessor.Value;

	internal EntityStruct()
	{
	}

	public EntityStruct(Entity entity)
		: base(entity)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		EstimatedInstanceCount = entity.EstimatedInstanceCount;
		CacheUsage = entity.CacheUsage;
		Description = entity.Description;
	}

	public EntityStruct(uint id, string name, bool isCached, int objectVersion, Guid partitionId, string nameSpace, uint estimatedInstanceCount, CacheUsage cacheUsage, string description, Version version, bool active, uint lobSystemId, uint modelId)
		: base(id, name, isCached, objectVersion, partitionId, nameSpace, version, active, lobSystemId, modelId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		EstimatedInstanceCount = estimatedInstanceCount;
		CacheUsage = cacheUsage;
		Description = description;
	}
}
