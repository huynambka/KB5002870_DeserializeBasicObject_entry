using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AssociationGroup : AccessControlledMetadataObject
{
	private uint entityId;

	private AssociationReferenceCollection associationReferenceCollection;

	public Entity Entity => Entity.GetById(entityId, MetadataCatalog);

	public AssociationReferenceCollection AssociationReferences => associationReferenceCollection;

	internal AssociationGroup(uint id, string name, bool isCached, int version, uint entityId, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		this.entityId = entityId;
		if (this.entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		associationReferenceCollection = new AssociationReferenceCollection(this, metadataCatalog);
	}

	public static AssociationGroup GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		AssociationGroupStruct associationGroupById = metadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(associationGroupById, metadataCatalog);
	}

	internal AssociationReference AddAssociationReference(string associationName, string associationEntityName, string associationEntityNamespace, bool isReverse)
	{
		if (associationEntityName == null)
		{
			throw new ArgumentNullException("associationEntityName");
		}
		if (associationEntityNamespace == null)
		{
			throw new ArgumentNullException("associationEntityNamespace");
		}
		if (associationName == null)
		{
			throw new ArgumentNullException("associationName");
		}
		AssociationReferenceStruct associationReferenceStruct = new AssociationReferenceStruct(0u, base.Id, base.ObjectVersion, 0u, associationEntityName, associationEntityNamespace, associationName, isReverse, MetadataCatalog.PartitionId);
		AssociationGroupStruct metadataObjectStruct = MetadataCatalog.ServiceApplicationProxy.AddAssociationReferenceToAssociationGroup(new AssociationGroupStruct(this), ref associationReferenceStruct);
		ReadCommon(metadataObjectStruct);
		return new AssociationGroupAssociationReference(associationReferenceStruct, MetadataCatalog);
	}

	internal static AssociationGroup Create(string name, bool isCached, Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "AssociationGroup" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "AssociationGroup" }), "name");
		}
		AssociationGroupStruct rawValues = new AssociationGroupStruct(0u, name, isCached, 0, entity.Id, new uint[0], new string[0], new string[0], new string[0], metadataCatalog.PartitionId);
		AssociationGroupStruct associationGroupStruct = (AssociationGroupStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, entity.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(associationGroupStruct, metadataCatalog);
	}

	public override void Read()
	{
		AssociationGroupStruct associationGroupById = MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(associationGroupById);
	}

	protected override void ReadCommon(MetadataObjectStruct metadataObjectStruct)
	{
		base.ReadCommon(metadataObjectStruct);
		AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
		entityId = associationGroupStruct.EntityId;
		associationReferenceCollection = new AssociationReferenceCollection(this, MetadataCatalog);
	}

	public static AssociationGroup MergeXml(string xml, out string[] errors, PackageContents packageContents, Entity entity, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct mergedStruct = new AssociationGroupStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref mergedStruct, settingId);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((AssociationGroupStruct)mergedStruct, entity.MetadataCatalog);
	}

	public static AssociationGroup ReadXml(string xml, out string[] errors, PackageContents packageContents, Entity entity)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		MetadataObjectStruct readStruct = new AssociationGroupStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, entity.CreateStruct(), ref readStruct);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((AssociationGroupStruct)readStruct, entity.MetadataCatalog);
	}

	internal static AssociationGroup CreateFrom(AssociationGroupStruct associationGroupStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		return new AssociationGroup(associationGroupStruct.Id, associationGroupStruct.Name, associationGroupStruct.IsCached, associationGroupStruct.ObjectVersion, associationGroupStruct.EntityId, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new AssociationGroupStruct(this);
	}
}
