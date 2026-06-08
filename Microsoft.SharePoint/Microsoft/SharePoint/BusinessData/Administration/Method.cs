using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E1 RID: 13793
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class Method : IndividuallySecurableMetadataObject
	{
		// Token: 0x0602012F RID: 131375 RVA: 0x00B1BB84 File Offset: 0x00B19D84
		internal Method(uint id, string name, bool isCached, int version, uint entityId, bool isStatic, string lobName, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.entityId = entityId;
			this.LobName = lobName;
			if (this.entityId == 0U)
			{
				throw new ArgumentOutOfRangeException("entityId");
			}
			this.IsStatic = isStatic;
			this.filterDescriptorCollection = new FilterDescriptorCollection(this, metadataCatalog);
			this.parameterCollection = new ParameterCollection(this, metadataCatalog);
			this.methodInstanceCollection = new MethodInstanceCollection(this, metadataCatalog);
		}

		// Token: 0x1700A48F RID: 42127
		// (get) Token: 0x06020130 RID: 131376 RVA: 0x00B1BBF3 File Offset: 0x00B19DF3
		public Entity Entity
		{
			get
			{
				return Entity.GetById(this.entityId, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A490 RID: 42128
		// (get) Token: 0x06020131 RID: 131377 RVA: 0x00B1BC06 File Offset: 0x00B19E06
		public FilterDescriptorCollection FilterDescriptors
		{
			get
			{
				return this.filterDescriptorCollection;
			}
		}

		// Token: 0x1700A491 RID: 42129
		// (get) Token: 0x06020132 RID: 131378 RVA: 0x00B1BC0E File Offset: 0x00B19E0E
		public ParameterCollection Parameters
		{
			get
			{
				return this.parameterCollection;
			}
		}

		// Token: 0x1700A492 RID: 42130
		// (get) Token: 0x06020133 RID: 131379 RVA: 0x00B1BC16 File Offset: 0x00B19E16
		public MethodInstanceCollection MethodInstances
		{
			get
			{
				return this.methodInstanceCollection;
			}
		}

		// Token: 0x1700A493 RID: 42131
		// (get) Token: 0x06020134 RID: 131380 RVA: 0x00B1BC1E File Offset: 0x00B19E1E
		// (set) Token: 0x06020135 RID: 131381 RVA: 0x00B1BC26 File Offset: 0x00B19E26
		public bool IsStatic
		{
			get
			{
				return this.isStatic;
			}
			set
			{
				this.isStatic = value;
			}
		}

		// Token: 0x1700A494 RID: 42132
		// (get) Token: 0x06020136 RID: 131382 RVA: 0x00B1BC2F File Offset: 0x00B19E2F
		// (set) Token: 0x06020137 RID: 131383 RVA: 0x00B1BC38 File Offset: 0x00B19E38
		public string LobName
		{
			get
			{
				return this.lobName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "MetadataObject" }), "value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "MetadataObject" }), "value");
				}
				this.lobName = value;
			}
		}

		// Token: 0x06020138 RID: 131384 RVA: 0x00B1BCD8 File Offset: 0x00B19ED8
		public static Method GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			MethodStruct methodById = metadataCatalog.ServiceApplicationProxy.GetMethodById(id, true, metadataCatalog.PartitionId);
			return Method.CreateFrom(methodById, metadataCatalog);
		}

		// Token: 0x06020139 RID: 131385 RVA: 0x00B1BD10 File Offset: 0x00B19F10
		internal static Method Create(string name, bool isCached, bool isStatic, string lobName, Entity entity, AdministrationMetadataCatalog metadataCatalog)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Method" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Method" }), "name");
			}
			if (lobName != null && lobName.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Method" }), "lobName");
			}
			if (string.IsNullOrEmpty(lobName))
			{
				lobName = name;
			}
			MethodStruct methodStruct = new MethodStruct(0U, name, isCached, 0, isStatic, lobName, entity.Id, metadataCatalog.PartitionId);
			MethodStruct methodStruct2 = (MethodStruct)metadataCatalog.ServiceApplicationProxy.Create(methodStruct, entity.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Method.CreateFrom(methodStruct2, metadataCatalog);
		}

		// Token: 0x0602013A RID: 131386 RVA: 0x00B1BE44 File Offset: 0x00B1A044
		public override void Read()
		{
			MethodStruct methodById = this.MetadataCatalog.ServiceApplicationProxy.GetMethodById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(methodById);
			this.lobName = methodById.LobName;
			this.isStatic = methodById.IsStatic;
			if (this.entityId != methodById.EntityId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Entity", "Method" }));
			}
		}

		// Token: 0x0602013B RID: 131387 RVA: 0x00B1BED8 File Offset: 0x00B1A0D8
		public static Method MergeXml(string xml, out string[] errors, PackageContents packageContents, Entity entity, string settingId)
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
			MetadataObjectStruct metadataObjectStruct = new MethodStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct, settingId);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Method.CreateFrom((MethodStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x0602013C RID: 131388 RVA: 0x00B1BF68 File Offset: 0x00B1A168
		public static Method ReadXml(string xml, out string[] errors, PackageContents packageContents, Entity entity)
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
			MetadataObjectStruct metadataObjectStruct = new MethodStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Method.CreateFrom((MethodStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x0602013D RID: 131389 RVA: 0x00B1BFF3 File Offset: 0x00B1A1F3
		internal static Method CreateFrom(MethodStruct methodStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new Method(methodStruct.Id, methodStruct.Name, methodStruct.IsCached, methodStruct.ObjectVersion, methodStruct.EntityId, methodStruct.IsStatic, methodStruct.LobName, metadataCatalog);
		}

		// Token: 0x0602013E RID: 131390 RVA: 0x00B1C025 File Offset: 0x00B1A225
		internal override MetadataObjectStruct CreateStruct()
		{
			return new MethodStruct(this);
		}

		// Token: 0x0401A435 RID: 107573
		private uint entityId;

		// Token: 0x0401A436 RID: 107574
		private bool isStatic;

		// Token: 0x0401A437 RID: 107575
		private string lobName;

		// Token: 0x0401A438 RID: 107576
		private FilterDescriptorCollection filterDescriptorCollection;

		// Token: 0x0401A439 RID: 107577
		private ParameterCollection parameterCollection;

		// Token: 0x0401A43A RID: 107578
		private MethodInstanceCollection methodInstanceCollection;
	}
}
