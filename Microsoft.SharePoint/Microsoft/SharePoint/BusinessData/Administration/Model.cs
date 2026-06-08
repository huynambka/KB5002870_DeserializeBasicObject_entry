using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E4 RID: 13796
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class Model : IndividuallySecurableMetadataObject
	{
		// Token: 0x0602014F RID: 131407 RVA: 0x00B1C5A9 File Offset: 0x00B1A7A9
		internal Model(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
		}

		// Token: 0x1700A495 RID: 42133
		// (get) Token: 0x06020150 RID: 131408 RVA: 0x00B1C5B8 File Offset: 0x00B1A7B8
		public LobSystemCollection AllReferencedLobSystems
		{
			get
			{
				return new LobSystemCollection(this, LobSystemConstants.LobSystemsInModelQuery.AllLobSystemsInModel, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A496 RID: 42134
		// (get) Token: 0x06020151 RID: 131409 RVA: 0x00B1C5C7 File Offset: 0x00B1A7C7
		public LobSystemCollection OwnedReferencedLobSystems
		{
			get
			{
				return new LobSystemCollection(this, LobSystemConstants.LobSystemsInModelQuery.OwnedLobSystemsInModel, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A497 RID: 42135
		// (get) Token: 0x06020152 RID: 131410 RVA: 0x00B1C5D6 File Offset: 0x00B1A7D6
		public EntityCollection AllEntities
		{
			get
			{
				return new EntityCollection(this, EntityConstants.EntitiesInModelQuery.AllEntitiesInModel, false, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A498 RID: 42136
		// (get) Token: 0x06020153 RID: 131411 RVA: 0x00B1C5E6 File Offset: 0x00B1A7E6
		public EntityCollection OwnedEntities
		{
			get
			{
				return new EntityCollection(this, EntityConstants.EntitiesInModelQuery.OwnedEntitiesInModel, false, this.MetadataCatalog);
			}
		}

		// Token: 0x06020154 RID: 131412 RVA: 0x00B1C5F8 File Offset: 0x00B1A7F8
		public static Model GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			ModelStruct modelById = metadataCatalog.ServiceApplicationProxy.GetModelById(id, true, metadataCatalog.PartitionId);
			return Model.CreateFrom(modelById, metadataCatalog);
		}

		// Token: 0x06020155 RID: 131413 RVA: 0x00B1C62E File Offset: 0x00B1A82E
		public void AddEntity(Entity entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			this.MetadataCatalog.ServiceApplicationProxy.AddEntityToModel((ModelStruct)this.CreateStruct(), (EntityStruct)entity.CreateStruct());
		}

		// Token: 0x06020156 RID: 131414 RVA: 0x00B1C664 File Offset: 0x00B1A864
		public void RemoveEntity(Entity entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			this.MetadataCatalog.ServiceApplicationProxy.RemoveEntityFromModel((ModelStruct)this.CreateStruct(), (EntityStruct)entity.CreateStruct());
		}

		// Token: 0x06020157 RID: 131415 RVA: 0x00B1C69C File Offset: 0x00B1A89C
		public static Model Create(string name, bool isCached, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Model" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Model" }), "name");
			}
			ModelStruct modelStruct = new ModelStruct(0U, name, isCached, 0, metadataCatalog.PartitionId);
			ModelStruct modelStruct2 = (ModelStruct)metadataCatalog.ServiceApplicationProxy.Create(modelStruct, metadataCatalog.CreateStruct());
			return Model.CreateFrom(modelStruct2, metadataCatalog);
		}

		// Token: 0x06020158 RID: 131416 RVA: 0x00B1C764 File Offset: 0x00B1A964
		public override void Read()
		{
			ModelStruct modelById = this.MetadataCatalog.ServiceApplicationProxy.GetModelById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(modelById);
		}

		// Token: 0x06020159 RID: 131417 RVA: 0x00B1C79B File Offset: 0x00B1A99B
		public void DeleteNoCascade()
		{
			this.MetadataCatalog.ServiceApplicationProxy.DeleteNoCascade((ModelStruct)this.CreateStruct());
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x0602015A RID: 131418 RVA: 0x00B1C7C8 File Offset: 0x00B1A9C8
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
			MetadataObjectStruct metadataObjectStruct = new ModelStruct();
			metadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), ref metadataObjectStruct, settingId);
			return Model.CreateFrom((ModelStruct)metadataObjectStruct, metadataCatalog);
		}

		// Token: 0x0602015B RID: 131419 RVA: 0x00B1C83C File Offset: 0x00B1AA3C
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
			ModelStruct modelStruct = metadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, metadataCatalog.CreateStruct(), false);
			return Model.CreateFrom(modelStruct, metadataCatalog);
		}

		// Token: 0x0602015C RID: 131420 RVA: 0x00B1C8A2 File Offset: 0x00B1AAA2
		internal static Model CreateFrom(ModelStruct modelStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new Model(modelStruct.Id, modelStruct.Name, modelStruct.IsCached, modelStruct.ObjectVersion, metadataCatalog);
		}

		// Token: 0x0602015D RID: 131421 RVA: 0x00B1C8C2 File Offset: 0x00B1AAC2
		internal override MetadataObjectStruct CreateStruct()
		{
			return new ModelStruct(this);
		}
	}
}
