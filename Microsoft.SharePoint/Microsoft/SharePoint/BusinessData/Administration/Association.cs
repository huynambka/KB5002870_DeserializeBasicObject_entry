using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035BC RID: 13756
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class Association : MethodInstance, IAssociationReference
	{
		// Token: 0x0601FFA7 RID: 130983 RVA: 0x00B14DF4 File Offset: 0x00B12FF4
		internal Association(uint id, string name, bool isCached, int version, uint methodId, uint returnTypeDescriptorId, MethodInstanceType methodInstanceType, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, methodId, methodInstanceType, returnTypeDescriptorId, false, metadataCatalog)
		{
			this.sourceEntityReferenceCollection = new EntityReferenceCollection(this, metadataCatalog);
		}

		// Token: 0x1700A42A RID: 42026
		// (get) Token: 0x0601FFA8 RID: 130984 RVA: 0x00B14E23 File Offset: 0x00B13023
		// (set) Token: 0x0601FFA9 RID: 130985 RVA: 0x00B14E2B File Offset: 0x00B1302B
		public override TypeDescriptor ReturnTypeDescriptor
		{
			get
			{
				return base.ReturnTypeDescriptor;
			}
			set
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_FixedReturnTypeDescriptor"));
			}
		}

		// Token: 0x1700A42B RID: 42027
		// (get) Token: 0x0601FFAA RID: 130986 RVA: 0x00B14E41 File Offset: 0x00B13041
		public EntityReferenceCollection SourceEntityReferences
		{
			get
			{
				return this.sourceEntityReferenceCollection;
			}
		}

		// Token: 0x1700A42C RID: 42028
		// (get) Token: 0x0601FFAB RID: 130987 RVA: 0x00B14E4C File Offset: 0x00B1304C
		public EntityReference DestinationEntityReference
		{
			get
			{
				if (this.destinationEntityReference == null)
				{
					AssociationMemberStruct[] associationMembersInRole = this.MetadataCatalog.ServiceApplicationProxy.GetAssociationMembersInRole(base.Id, 1, this.MetadataCatalog.PartitionId);
					AssociationMemberStruct associationMemberStruct = associationMembersInRole[0];
					if (associationMemberStruct.EntityId != 0U)
					{
						this.destinationEntityReference = new EntityReference(associationMemberStruct.EntityId, this.MetadataCatalog);
					}
					else
					{
						this.destinationEntityReference = new EntityReference(associationMemberStruct._EntityNamespace, associationMemberStruct._EntityName, this.MetadataCatalog);
					}
				}
				return this.destinationEntityReference;
			}
		}

		// Token: 0x1700A42D RID: 42029
		// (get) Token: 0x0601FFAC RID: 130988 RVA: 0x00B14ECC File Offset: 0x00B130CC
		public AssociationGroup AssociationGroup
		{
			get
			{
				AssociationStruct associationById = this.MetadataCatalog.ServiceApplicationProxy.GetAssociationById(base.Id, false, this.MetadataCatalog.PartitionId);
				if (associationById == null || associationById.AssociationGroupId == 0U)
				{
					return null;
				}
				AssociationGroupStruct associationGroupById = this.MetadataCatalog.ServiceApplicationProxy.GetAssociationGroupById(associationById.AssociationGroupId, false, this.MetadataCatalog.PartitionId);
				if (associationGroupById != null)
				{
					return AssociationGroup.CreateFrom(associationGroupById, this.MetadataCatalog);
				}
				return null;
			}
		}

		// Token: 0x0601FFAD RID: 130989 RVA: 0x00B14F40 File Offset: 0x00B13140
		public new static Association GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			AssociationStruct associationById = metadataCatalog.ServiceApplicationProxy.GetAssociationById(id, true, metadataCatalog.PartitionId);
			return Association.CreateFrom(associationById, metadataCatalog);
		}

		// Token: 0x0601FFAE RID: 130990 RVA: 0x00B14F78 File Offset: 0x00B13178
		internal static Association Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, Method method, MethodInstanceType associationType, EntityReference destinationEntityReference, EntityReference[] sourceEntityReferences, AdministrationMetadataCatalog metadataCatalog)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Association" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Association" }), "name");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (destinationEntityReference == null)
			{
				throw new ArgumentNullException("destinationEntityReference");
			}
			if (sourceEntityReferences == null)
			{
				throw new ArgumentNullException("sourceEntityReferences");
			}
			if (sourceEntityReferences.Length == 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_NSourceEntities"), "sourceEntityReferences");
			}
			IList<string> list = new List<string>(5);
			IList<string> list2 = new List<string>(5);
			foreach (EntityReference entityReference in sourceEntityReferences)
			{
				list.Add(entityReference.Name);
				list2.Add(entityReference.Namespace);
			}
			string[] array = new string[list.Count];
			string[] array2 = new string[list2.Count];
			list.CopyTo(array, 0);
			list2.CopyTo(array2, 0);
			AssociationStruct associationStruct = new AssociationStruct(0U, name, isCached, 0, associationType, false, method.Id, (returnTypeDescriptor != null) ? returnTypeDescriptor.Id : 0U, array, array2, destinationEntityReference.Name, destinationEntityReference.Namespace, 0U, metadataCatalog.PartitionId);
			AssociationStruct associationStruct2 = (AssociationStruct)metadataCatalog.ServiceApplicationProxy.Create(associationStruct, method.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Association.CreateFrom(associationStruct2, metadataCatalog);
		}

		// Token: 0x0601FFAF RID: 130991 RVA: 0x00B1512C File Offset: 0x00B1332C
		public override void Read()
		{
			AssociationStruct associationById = this.MetadataCatalog.ServiceApplicationProxy.GetAssociationById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(associationById);
			if ((this.ReturnTypeDescriptor != null && this.ReturnTypeDescriptor.Id != associationById.ReturnTypeDescriptorId) || (this.ReturnTypeDescriptor == null && associationById.ReturnTypeDescriptorId != 0U))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "ReturnTypeDescriptor", "Association" }));
			}
			if (base.MethodId != associationById.MethodId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Method", "Association" }));
			}
		}

		// Token: 0x0601FFB0 RID: 130992 RVA: 0x00B1520C File Offset: 0x00B1340C
		public new static Association MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new AssociationStruct();
			method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct, settingId);
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Association.CreateFrom((AssociationStruct)metadataObjectStruct, method.MetadataCatalog);
		}

		// Token: 0x0601FFB1 RID: 130993 RVA: 0x00B1529C File Offset: 0x00B1349C
		public new static Association ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new AssociationStruct();
			method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct);
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Association.CreateFrom((AssociationStruct)metadataObjectStruct, method.MetadataCatalog);
		}

		// Token: 0x0601FFB2 RID: 130994 RVA: 0x00B15327 File Offset: 0x00B13527
		internal static Association CreateFrom(AssociationStruct associationStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new Association(associationStruct.Id, associationStruct.Name, associationStruct.IsCached, associationStruct.ObjectVersion, associationStruct.MethodId, associationStruct.ReturnTypeDescriptorId, associationStruct.MethodInstanceType, metadataCatalog);
		}

		// Token: 0x0601FFB3 RID: 130995 RVA: 0x00B15359 File Offset: 0x00B13559
		internal override MetadataObjectStruct CreateStruct()
		{
			return new AssociationStruct(this);
		}

		// Token: 0x1700A42E RID: 42030
		// (get) Token: 0x0601FFB4 RID: 130996 RVA: 0x00B15361 File Offset: 0x00B13561
		IEntityReference IAssociationReference.Entity
		{
			get
			{
				return base.Method.Entity;
			}
		}

		// Token: 0x1700A42F RID: 42031
		// (get) Token: 0x0601FFB5 RID: 130997 RVA: 0x00B1536E File Offset: 0x00B1356E
		internal IEntityReference Entity
		{
			get
			{
				return base.Method.Entity;
			}
		}

		// Token: 0x0401A3B8 RID: 107448
		private EntityReferenceCollection sourceEntityReferenceCollection;

		// Token: 0x0401A3B9 RID: 107449
		private EntityReference destinationEntityReference;
	}
}
