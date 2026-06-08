using System;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Association : MethodInstance
{
	public static readonly byte EntityRoleDestination = 1;

	public static readonly byte EntityRoleSource = 0;

	private static IEntityMaterializer entityMaterializer = MaterializerFactory.CreateEntityMaterializer();

	private static IAssociationMaterializer associationMaterializer = MaterializerFactory.CreateAssociationMaterializer();

	private object syncRoot1 = new object();

	private uint[] sourceEntityIds;

	private uint sourceEntityCacheInvalidationStamp;

	private uint destinationEntityId;

	private uint destinationEntityCacheInvalidationStamp;

	internal Association()
	{
		Initialize();
	}

	public new static Association GetById(uint metadataObjectId)
	{
		return (Association)associationMaterializer.GetById(metadataObjectId);
	}

	public static Association GetByName(string associationName, LobSystem lobSystem)
	{
		if (string.IsNullOrEmpty(associationName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8905), "associationName");
		}
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		uint associationIdByNameAndLobSystem = associationMaterializer.GetAssociationIdByNameAndLobSystem(associationName, lobSystem.Id);
		return (Association)associationMaterializer.GetById(associationIdByNameAndLobSystem);
	}

	public Entity GetDestination()
	{
		if (destinationEntityId == 0 || destinationEntityCacheInvalidationStamp != entityMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (destinationEntityId == 0 || destinationEntityCacheInvalidationStamp != entityMaterializer.CacheInvalidationStamp)
				{
					destinationEntityId = entityMaterializer.GetDestinationEntityIdForAssociation(base.Id);
					destinationEntityCacheInvalidationStamp = entityMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return (Entity)entityMaterializer.GetById(destinationEntityId);
	}

	public NamedEntityDictionary GetSources()
	{
		if (sourceEntityIds == null || sourceEntityCacheInvalidationStamp != entityMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (sourceEntityIds == null || sourceEntityCacheInvalidationStamp != entityMaterializer.CacheInvalidationStamp)
				{
					sourceEntityIds = entityMaterializer.GetSourceEntityIdsForAssociation(base.Id);
					sourceEntityCacheInvalidationStamp = entityMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return entityMaterializer.GetNamedEntityDictionary(sourceEntityIds);
	}

	protected new void Initialize()
	{
		destinationEntityId = 0u;
		destinationEntityCacheInvalidationStamp = uint.MaxValue;
		sourceEntityIds = null;
		sourceEntityCacheInvalidationStamp = uint.MaxValue;
	}
}
