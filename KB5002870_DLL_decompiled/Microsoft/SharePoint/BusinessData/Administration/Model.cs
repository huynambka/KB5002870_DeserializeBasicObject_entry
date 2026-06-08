using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Model : IndividuallySecurableMetadataObject
{
	public LobSystemCollection AllReferencedLobSystems => new LobSystemCollection(this, LobSystemConstants.LobSystemsInModelQuery.AllLobSystemsInModel, MetadataCatalog);

	public LobSystemCollection OwnedReferencedLobSystems => new LobSystemCollection(this, LobSystemConstants.LobSystemsInModelQuery.OwnedLobSystemsInModel, MetadataCatalog);

	public EntityCollection AllEntities => new EntityCollection(this, EntityConstants.EntitiesInModelQuery.AllEntitiesInModel, activeOnly: false, MetadataCatalog);

	public EntityCollection OwnedEntities => new EntityCollection(this, EntityConstants.EntitiesInModelQuery.OwnedEntitiesInModel, activeOnly: false, MetadataCatalog);

	internal Model(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
	}

	public static Model GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		ModelStruct modelById = metadataCatalog.ServiceApplicationProxy.GetModelById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(modelById, metadataCatalog);
	}

	public void AddEntity(Entity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		MetadataCatalog.ServiceApplicationProxy.AddEntityToModel((ModelStruct)CreateStruct(), (EntityStruct)entity.CreateStruct());
	}

	public void RemoveEntity(Entity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		MetadataCatalog.ServiceApplicationProxy.RemoveEntityFromModel((ModelStruct)CreateStruct(), (EntityStruct)entity.CreateStruct());
	}

	public static Model Create(string name, bool isCached, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Model" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Model" }), "name");
		}
		ModelStruct rawValues = new ModelStruct(0u, name, isCached, 0, metadataCatalog.PartitionId);
		ModelStruct modelStruct = (ModelStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, metadataCatalog.CreateStruct());
		return CreateFrom(modelStruct, metadataCatalog);
	}

	public override void Read()
	{
		ModelStruct modelById = MetadataCatalog.ServiceApplicationProxy.GetModelById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(modelById);
	}

	public void DeleteNoCascade()
	{
		MetadataCatalog.ServiceApplicationProxy.DeleteNoCascade((ModelStruct)CreateStruct());
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public static Model MergeXml(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalog metadataCatalog, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		MetadataObjectStruct mergedStruct = new ModelStruct();
		metadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref mergedStruct, settingId);
		return CreateFrom((ModelStruct)mergedStruct, metadataCatalog);
	}

	public static Model ReadXml(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalog metadataCatalog)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		ModelStruct modelStruct = metadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), updateModel: false);
		return CreateFrom(modelStruct, metadataCatalog);
	}

	internal static Model CreateFrom(ModelStruct modelStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		return new Model(modelStruct.Id, modelStruct.Name, modelStruct.IsCached, modelStruct.ObjectVersion, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new ModelStruct(this);
	}
}
