using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D2 RID: 13778
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class Identifier : AccessControlledMetadataObject
	{
		// Token: 0x06020090 RID: 131216 RVA: 0x00B18DC8 File Offset: 0x00B16FC8
		internal Identifier(uint id, string name, bool isCached, int version, Type type, uint entityId, byte ordinalNumber, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.Type = type;
			this.entityId = entityId;
			if (this.entityId == 0U)
			{
				throw new ArgumentOutOfRangeException("entityId");
			}
			this.ordinalNumber = ordinalNumber;
		}

		// Token: 0x1700A46A RID: 42090
		// (get) Token: 0x06020091 RID: 131217 RVA: 0x00B18E02 File Offset: 0x00B17002
		// (set) Token: 0x06020092 RID: 131218 RVA: 0x00B18E0C File Offset: 0x00B1700C
		public Type Type
		{
			get
			{
				return this.type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!(value == typeof(short)) && !(value == typeof(int)) && !(value == typeof(long)) && !(value == typeof(ushort)) && !(value == typeof(uint)) && !(value == typeof(ulong)) && !(value == typeof(string)) && !(value == typeof(DateTime)) && !(value == typeof(TimeSpan)) && !(value == typeof(float)) && !(value == typeof(double)) && !(value == typeof(decimal)) && !(value == typeof(char)) && !(value == typeof(byte)) && !(value == typeof(sbyte)) && !(value == typeof(bool)) && !(value == typeof(Guid)))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_PrimitivesOnly"), new object[] { value.FullName }), base.Id, base.Name, "IdentifierType", base.GetType());
				}
				this.type = value;
			}
		}

		// Token: 0x1700A46B RID: 42091
		// (get) Token: 0x06020093 RID: 131219 RVA: 0x00B18FD4 File Offset: 0x00B171D4
		public byte OrdinalNumber
		{
			get
			{
				return this.ordinalNumber;
			}
		}

		// Token: 0x1700A46C RID: 42092
		// (get) Token: 0x06020094 RID: 131220 RVA: 0x00B18FDC File Offset: 0x00B171DC
		public Entity Entity
		{
			get
			{
				return Entity.GetById(this.entityId, this.MetadataCatalog);
			}
		}

		// Token: 0x06020095 RID: 131221 RVA: 0x00B18FF0 File Offset: 0x00B171F0
		public static Identifier GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			IdentifierStruct identifierById = metadataCatalog.ServiceApplicationProxy.GetIdentifierById(id, true, metadataCatalog.PartitionId);
			return Identifier.CreateFrom(identifierById, metadataCatalog);
		}

		// Token: 0x06020096 RID: 131222 RVA: 0x00B19028 File Offset: 0x00B17228
		internal static Identifier Create(string name, bool isCached, Entity entity, string typeName, AdministrationMetadataCatalog metadataCatalog)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Identifier" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Identifier" }), "name");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_BadTypeName"), "typeName");
			}
			if (typeName.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeNameTooLong"), "typeName");
			}
			IdentifierStruct identifierStruct = new IdentifierStruct(0U, name, isCached, 0, typeName, 0, entity.Id, metadataCatalog.PartitionId);
			IdentifierStruct identifierStruct2 = (IdentifierStruct)metadataCatalog.ServiceApplicationProxy.Create(identifierStruct, entity.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Identifier.CreateFrom(identifierStruct2, metadataCatalog);
		}

		// Token: 0x06020097 RID: 131223 RVA: 0x00B19150 File Offset: 0x00B17350
		public override void Read()
		{
			IdentifierStruct identifierById = this.MetadataCatalog.ServiceApplicationProxy.GetIdentifierById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(identifierById);
			this.type = Type.GetType(identifierById.TypeName, true);
			if (this.entityId != identifierById.EntityId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Entity", "Identifier" }));
			}
		}

		// Token: 0x06020098 RID: 131224 RVA: 0x00B191E0 File Offset: 0x00B173E0
		public static Identifier MergeXml(string xml, out string[] errors, PackageContents packageContents, Entity entity, string settingId)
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
			MetadataObjectStruct metadataObjectStruct = new IdentifierStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct, settingId);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Identifier.CreateFrom((IdentifierStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x06020099 RID: 131225 RVA: 0x00B19270 File Offset: 0x00B17470
		public static Identifier ReadXml(string xml, out string[] errors, PackageContents packageContents, Entity entity)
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
			MetadataObjectStruct metadataObjectStruct = new IdentifierStruct();
			entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref metadataObjectStruct, null);
			entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Identifier.CreateFrom((IdentifierStruct)metadataObjectStruct, entity.MetadataCatalog);
		}

		// Token: 0x0602009A RID: 131226 RVA: 0x00B192FC File Offset: 0x00B174FC
		internal static Identifier CreateFrom(IdentifierStruct identifierStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new Identifier(identifierStruct.Id, identifierStruct.Name, identifierStruct.IsCached, identifierStruct.ObjectVersion, Type.GetType(identifierStruct.TypeName, true), identifierStruct.EntityId, identifierStruct.OrdinalNumber, metadataCatalog);
		}

		// Token: 0x0602009B RID: 131227 RVA: 0x00B19334 File Offset: 0x00B17534
		internal override MetadataObjectStruct CreateStruct()
		{
			return new IdentifierStruct(this);
		}

		// Token: 0x0401A40C RID: 107532
		private Type type;

		// Token: 0x0401A40D RID: 107533
		private byte ordinalNumber;

		// Token: 0x0401A40E RID: 107534
		private uint entityId;
	}
}
