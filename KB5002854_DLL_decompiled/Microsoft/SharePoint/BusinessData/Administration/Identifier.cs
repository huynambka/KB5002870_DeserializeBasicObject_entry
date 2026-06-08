using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Identifier : AccessControlledMetadataObject
{
	private Type type;

	private byte ordinalNumber;

	private uint entityId;

	public Type Type
	{
		get
		{
			return type;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value == typeof(short)) && !(value == typeof(int)) && !(value == typeof(long)) && !(value == typeof(ushort)) && !(value == typeof(uint)) && !(value == typeof(ulong)) && !(value == typeof(string)) && !(value == typeof(DateTime)) && !(value == typeof(TimeSpan)) && !(value == typeof(float)) && !(value == typeof(double)) && !(value == typeof(decimal)) && !(value == typeof(char)) && !(value == typeof(byte)) && !(value == typeof(sbyte)) && !(value == typeof(bool)) && !(value == typeof(Guid)))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_PrimitivesOnly"), new object[1] { value.FullName }), base.Id, base.Name, "IdentifierType", GetType());
			}
			type = value;
		}
	}

	public byte OrdinalNumber => ordinalNumber;

	public Entity Entity => Entity.GetById(entityId, MetadataCatalog);

	internal Identifier(uint id, string name, bool isCached, int version, Type type, uint entityId, byte ordinalNumber, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		Type = type;
		this.entityId = entityId;
		if (this.entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		this.ordinalNumber = ordinalNumber;
	}

	public static Identifier GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		IdentifierStruct identifierById = metadataCatalog.ServiceApplicationProxy.GetIdentifierById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(identifierById, metadataCatalog);
	}

	internal static Identifier Create(string name, bool isCached, Entity entity, string typeName, AdministrationMetadataCatalog metadataCatalog)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Identifier" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Identifier" }), "name");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_BadTypeName"), "typeName");
		}
		if (typeName.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeNameTooLong"), "typeName");
		}
		IdentifierStruct rawValues = new IdentifierStruct(0u, name, isCached, 0, typeName, 0, entity.Id, metadataCatalog.PartitionId);
		IdentifierStruct identifierStruct = (IdentifierStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, entity.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(identifierStruct, metadataCatalog);
	}

	public override void Read()
	{
		IdentifierStruct identifierById = MetadataCatalog.ServiceApplicationProxy.GetIdentifierById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(identifierById);
		type = Type.GetType(identifierById.TypeName, throwOnError: true);
		if (entityId != identifierById.EntityId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Entity", "Identifier" }));
		}
	}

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
		MetadataObjectStruct mergedStruct = new IdentifierStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref mergedStruct, settingId);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((IdentifierStruct)mergedStruct, entity.MetadataCatalog);
	}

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
		MetadataObjectStruct mergedStruct = new IdentifierStruct();
		entity.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, entity.CreateStruct(), ref mergedStruct, null);
		entity.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((IdentifierStruct)mergedStruct, entity.MetadataCatalog);
	}

	internal static Identifier CreateFrom(IdentifierStruct identifierStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		return new Identifier(identifierStruct.Id, identifierStruct.Name, identifierStruct.IsCached, identifierStruct.ObjectVersion, Type.GetType(identifierStruct.TypeName, throwOnError: true), identifierStruct.EntityId, identifierStruct.OrdinalNumber, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new IdentifierStruct(this);
	}
}
