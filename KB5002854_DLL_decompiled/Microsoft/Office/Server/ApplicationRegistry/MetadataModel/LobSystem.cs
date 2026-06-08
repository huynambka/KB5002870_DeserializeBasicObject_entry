using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LobSystem : MetadataObject
{
	public const string SystemWildcardCharacterPropertyName = "WildcardCharacter";

	public const string SystemWildcardCharacterEscapeFormatPropertyName = "WildcardCharacterEscapeFormat";

	internal const string LobSystemUtilityTypeFieldName = "lobSystemUtilityType";

	internal const string LobSystemEntityTypeFieldName = "lobSystemEntityType";

	internal const string LobSystemEntityConstructorSharedFieldName = "lobSystemEntityConstructorShared";

	internal const string LobSystemEntityConstructorIndividualFieldName = "lobSystemEntityConstructorIndividual";

	internal const string LobSystemConnectionManagerTypeFieldName = "lobSystemConnectionManagerType";

	private static ILobSystemMaterializer lobSystemMaterializer = MaterializerFactory.CreateLobSystemMaterializer();

	private static ILobSystemInstanceMaterializer lobSystemInstanceMaterializer = MaterializerFactory.CreateLobSystemInstanceMaterializer();

	private static IDataClassMaterializer dataClassMaterializer = MaterializerFactory.CreateDataClassMaterializer();

	private static IEntityMaterializer entityMaterializer = MaterializerFactory.CreateEntityMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type lobSystemUtilityType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type lobSystemEntityType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type lobSystemConnectionManagerType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private ConstructorInfo lobSystemEntityConstructorShared;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private ConstructorInfo lobSystemEntityConstructorIndividual;

	private uint[] lobSystemInstanceIds;

	private uint lobSystemInstanceCacheInvalidationStamp;

	private uint[] dataClassIds;

	private uint dataClassCacheInvalidationStamp;

	private uint[] entityIds;

	private uint entityCacheInvalidationStamp;

	public Type ConnectionManagerType => lobSystemConnectionManagerType;

	public Type SystemUtilityType => lobSystemUtilityType;

	public Type SystemEntityType => lobSystemEntityType;

	public ConstructorInfo SystemEntityConstructor => lobSystemEntityConstructorShared;

	public ConstructorInfo SystemEntityConstructorIndividual => lobSystemEntityConstructorIndividual;

	public static LobSystem GetById(uint metadataObjectId)
	{
		PortalLog.EnterFunctionTag(925986922u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetById");
		LobSystem result = (LobSystem)lobSystemMaterializer.GetById(metadataObjectId);
		PortalLog.LeaveFunctionTag(925986923u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetById");
		return result;
	}

	internal LobSystem()
	{
		Initialize();
	}

	public NamedLobSystemInstanceDictionary GetLobSystemInstances()
	{
		PortalLog.EnterFunctionTag(925986924u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetLobSystemInstances");
		if (lobSystemInstanceIds == null || lobSystemInstanceCacheInvalidationStamp != lobSystemInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (lobSystemInstanceIds == null || lobSystemInstanceCacheInvalidationStamp != lobSystemInstanceMaterializer.CacheInvalidationStamp)
				{
					lobSystemInstanceIds = lobSystemInstanceMaterializer.GetLobSystemInstanceIdsForSystem(base.Id);
					lobSystemInstanceCacheInvalidationStamp = lobSystemInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		NamedLobSystemInstanceDictionary namedLobSystemInstanceDictionary = lobSystemInstanceMaterializer.GetNamedLobSystemInstanceDictionary(lobSystemInstanceIds);
		PortalLog.LeaveFunctionTag(925986925u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetLobSystemInstances");
		return namedLobSystemInstanceDictionary;
	}

	public NamedDataClassDictionary GetDataClasses()
	{
		PortalLog.EnterFunctionTag(925986926u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetNamedDataClassDictionary");
		if (dataClassIds == null || dataClassCacheInvalidationStamp != dataClassMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (dataClassIds == null || dataClassCacheInvalidationStamp != dataClassMaterializer.CacheInvalidationStamp)
				{
					dataClassIds = dataClassMaterializer.GetDataClassIdsForSystem(base.Id);
					dataClassCacheInvalidationStamp = dataClassMaterializer.CacheInvalidationStamp;
				}
			}
		}
		NamedDataClassDictionary namedDataClassDictionary = dataClassMaterializer.GetNamedDataClassDictionary(dataClassIds);
		PortalLog.LeaveFunctionTag(925986927u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetNamedDataClassDictionary");
		return namedDataClassDictionary;
	}

	public NamedEntityDictionary GetEntities()
	{
		PortalLog.EnterFunctionTag(925986928u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetNamedEntityDictionary");
		if (entityIds == null || entityCacheInvalidationStamp != entityMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (entityIds == null || entityCacheInvalidationStamp != entityMaterializer.CacheInvalidationStamp)
				{
					entityIds = entityMaterializer.GetEntityIdsForSystem(base.Id);
					entityCacheInvalidationStamp = entityMaterializer.CacheInvalidationStamp;
				}
			}
		}
		NamedEntityDictionary namedEntityDictionary = entityMaterializer.GetNamedEntityDictionary(entityIds);
		PortalLog.LeaveFunctionTag(925986929u, ULSCat.msoulscat_SPS_BusinessData, "LobSystem.GetNamedEntityDictionary");
		return namedEntityDictionary;
	}

	protected new void Initialize()
	{
		lobSystemConnectionManagerType = null;
		lobSystemEntityType = null;
		lobSystemEntityConstructorShared = null;
		lobSystemEntityConstructorIndividual = null;
		lobSystemUtilityType = null;
		lobSystemInstanceIds = null;
		lobSystemInstanceCacheInvalidationStamp = uint.MaxValue;
		dataClassIds = null;
		dataClassCacheInvalidationStamp = uint.MaxValue;
		entityIds = null;
		entityCacheInvalidationStamp = uint.MaxValue;
	}
}
