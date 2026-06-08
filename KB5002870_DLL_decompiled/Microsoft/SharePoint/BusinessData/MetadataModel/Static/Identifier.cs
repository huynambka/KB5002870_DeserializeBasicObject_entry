using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class Identifier : MetadataObject, IIdentifier, IMetadataObject, IMetadataStruct
{
	internal const string EntityFieldName = "entity";

	internal const string IdentifierTypeFieldName = "identifierType";

	internal const string OrdinalNumberFieldName = "ordinalNumber";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type identifierType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte ordinalNumber;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Entity entity;

	private uint entityObjectCacheInvalidationStamp;

	public Type IdentifierType => identifierType;

	public byte OrdinalNumber => ordinalNumber;

	internal Identifier(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal static Identifier GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (Identifier)materializerFactory.CreateIdentifierMaterializer().GetById(metadataObjectId);
	}

	public IEntity GetEntity()
	{
		IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
		if (entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
				{
					entity = (Entity)entityMaterializer.GetById(Convert.ToUInt32(entity.Id, CultureInfo.InvariantCulture));
					entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IEntity)(object)entity;
	}

	protected new void Initialize()
	{
		entity = null;
		entityObjectCacheInvalidationStamp = uint.MaxValue;
		identifierType = null;
		ordinalNumber = 0;
	}
}
