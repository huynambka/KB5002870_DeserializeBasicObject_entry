using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035BE RID: 13758
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class AssociationGroup : AccessControlledMetadataObject
	{
		// Token: 0x0601FFBA RID: 131002 RVA: 0x00B154C4 File Offset: 0x00B136C4
		internal AssociationGroup(uint id, string name, bool isCached, int version, uint entityId, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.entityId = entityId;
			if (this.entityId == 0U)
			{
				throw new ArgumentOutOfRangeException("entityId");
			}
			this.associationReferenceCollection = new AssociationReferenceCollection(this, metadataCatalog);
		}

		// Token: 0x1700A430 RID: 42032
		// (get) Token: 0x0601FFBB RID: 131003 RVA: 0x00B154FC File Offset: 0x00B136FC
		public Entity Entity
		{
			get
			{
				return Entity.GetById(this.entityId, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A431 RID: 42033
		// (get) Token: 0x0601FFBC RID: 131004 RVA: 0x00B1550F File Offset: 0x00B1370F
		public AssociationReferenceCollection AssociationReferences
		{
			get
			{
				return this.associationReferenceCollection;
			}
		}

		// Token: 0x0601FFBD RID: 131005 RVA: 0x00B15518 File Offset: 0x00B13718
		public static AssociationGroup GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			AssociationGroupStruct associationGroupById = metadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(id, true, metadataCatalog.PartitionId);
			return AssociationGroup.CreateFrom(associationGroupById, metadataCatalog);
		}

		// Token: 0x0601FFBE RID: 131006 RVA: 0x00B15550 File Offset: 0x00B13750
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
			AssociationReferenceStruct associationReferenceStruct = new AssociationReferenceStruct(0U, base.Id, base.ObjectVersion, 0U, associationEntityName, associationEntityNamespace, associationName, isReverse, this.MetadataCatalog.PartitionId);
			AssociationGroupStruct associationGroupStruct = this.MetadataCatalog.ServiceApplicationProxy.AddAssociationReferenceToAssociationGroup(new AssociationGroupStruct(this), ref associationReferenceStruct);
			this.ReadCommon(associationGroupStruct);
			return new AssociationGroupAssociationReference(associationReferenceStruct, this.MetadataCatalog);
		}

		// Token: 0x0601FFBF RID: 131007 RVA: 0x00B155D8 File Offset: 0x00B137D8
		internal static AssociationGroup Create(string name, bool isCached, Entity entity, AdministrationMetadataCatalog metadataCatalog)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "AssociationGroup" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "AssociationGroup" }), "name");
			}
			AssociationGroupStruct associationGroupStruct = new AssociationGroupStruct(0U, name, isCached, 0, entity.Id, new uint[0], new string[0], new string[0], new string[0], metadataCatalog.PartitionId);
			AssociationGroupStruct associationGroupStruct2 = (AssociationGroupStruct)metadataCatalog.ServiceApplicationProxy.Create(associationGroupStruct, entity.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return AssociationGroup.CreateFrom(associationGroupStruct2, metadataCatalog);
		}

		// Token: 0x0601FFC0 RID: 131008 RVA: 0x00B156C8 File Offset: 0x00B138C8
		public override void Read()
		{
			AssociationGroupStruct associationGroupById = this.MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(associationGroupById);
		}

		// Token: 0x0601FFC1 RID: 131009 RVA: 0x00B15700 File Offset: 0x00B13900
		protected override void ReadCommon(MetadataObjectStruct metadataObjectStruct)
		{
			base.ReadCommon(metadataObjectStruct);
			AssociationGroupStruct associationGroupStruct = metadataObjectStruct as AssociationGroupStruct;
			this.entityId = associationGroupStruct.EntityId;
			this.associationReferenceCollection = new AssociationReferenceCollection(this, this.MetadataCatalog);
		}

		// Token: 0x0601FFC2 RID: 131010 RVA: 0x00B1573C File Offset: 0x00B1393C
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
			MetadataObjectStruct metadataObjectStruct = new AssociationGroupStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct, settingId);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return AssociationGroup.CreateFrom((AssociationGroupStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x0601FFC3 RID: 131011 RVA: 0x00B157CC File Offset: 0x00B139CC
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
			MetadataObjectStruct metadataObjectStruct = new AssociationGroupStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return AssociationGroup.CreateFrom((AssociationGroupStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x0601FFC4 RID: 131012 RVA: 0x00B15857 File Offset: 0x00B13A57
		internal static AssociationGroup CreateFrom(AssociationGroupStruct associationGroupStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new AssociationGroup(associationGroupStruct.Id, associationGroupStruct.Name, associationGroupStruct.IsCached, associationGroupStruct.ObjectVersion, associationGroupStruct.EntityId, metadataCatalog);
		}

		// Token: 0x0601FFC5 RID: 131013 RVA: 0x00B1587D File Offset: 0x00B13A7D
		internal override MetadataObjectStruct CreateStruct()
		{
			return new AssociationGroupStruct(this);
		}

		// Token: 0x0401A3BF RID: 107455
		private uint entityId;

		// Token: 0x0401A3C0 RID: 107456
		private AssociationReferenceCollection associationReferenceCollection;
	}
}
