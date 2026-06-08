using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class EntityCollection : IEnumerable<Entity>, IEnumerable
{
	private LobSystem lobSystem;

	private bool activeOnly;

	private string @namespace;

	private string name;

	private Version version;

	private string queryToUse;

	private Model model;

	private EntityConstants.EntitiesInModelQuery entitiesInModelQuery;

	private AdministrationMetadataCatalog metadataCatalog;

	private IList<Entity> entities;

	internal EntityCollection(LobSystem lobSystem, bool activeOnly, AdministrationMetadataCatalog metadataCatalog)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.lobSystem = lobSystem;
		this.metadataCatalog = metadataCatalog;
		this.activeOnly = activeOnly;
		queryToUse = "proc_ar_GetEntitiesForSystemWithCount";
	}

	internal EntityCollection(Model model, EntityConstants.EntitiesInModelQuery q, bool activeOnly, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (model == null)
		{
			throw new ArgumentNullException("model");
		}
		this.metadataCatalog = metadataCatalog;
		this.model = model;
		entitiesInModelQuery = q;
		this.activeOnly = activeOnly;
		queryToUse = "proc_ar_GetEntitiesReferencedByModelId";
	}

	internal EntityCollection(string @namespace, string name, Version version, AdministrationMetadataCatalog metadataCatalog)
	{
		if (@namespace == null)
		{
			throw new ArgumentNullException("wildcardedNamespace");
		}
		if (name == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (name != null && name.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		if (@namespace != null && @namespace.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		if (version == null)
		{
			queryToUse = "proc_ar_GetEntityWithNameAndNamespace";
		}
		else
		{
			queryToUse = "proc_ar_GetEntityWithNameAndNamespaceAndVersion";
		}
		this.version = version;
		this.@namespace = @namespace;
		this.name = name;
		this.metadataCatalog = metadataCatalog;
	}

	internal EntityCollection(string wildcardedNamespace, string wildcardedName, bool activeOnly, AdministrationMetadataCatalog metadataCatalog)
	{
		if (wildcardedNamespace == null)
		{
			throw new ArgumentNullException("wildcardedNamespace");
		}
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (wildcardedName != null && wildcardedName.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		if (wildcardedNamespace != null && wildcardedNamespace.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
		}
		@namespace = wildcardedNamespace;
		name = wildcardedName;
		this.metadataCatalog = metadataCatalog;
		this.activeOnly = activeOnly;
		queryToUse = "proc_ar_GetEntitiesLikeNameAndNamespace";
	}

	public IEnumerator<Entity> GetEnumerator()
	{
		EnsureEntities();
		return entities.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Entity>)this).GetEnumerator();
	}

	private void EnsureEntities()
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		entities = new List<Entity>(5);
		EntityStruct[] array = null;
		if (queryToUse.Equals("proc_ar_GetEntitiesForSystemWithCount"))
		{
			array = metadataCatalog.ServiceApplicationProxy.GetEntitiesForSystem(lobSystem.Id, activeOnly, metadataCatalog.PartitionId);
		}
		else if (queryToUse.Equals("proc_ar_GetEntitiesReferencedByModelId"))
		{
			array = metadataCatalog.ServiceApplicationProxy.GetEntitiesReferencedByModelId(model.Id, entitiesInModelQuery, activeOnly, metadataCatalog.PartitionId);
		}
		else if (queryToUse.Equals("proc_ar_GetEntitiesLikeNameAndNamespace"))
		{
			array = metadataCatalog.ServiceApplicationProxy.GetEntitiesLikeNameAndNamespace(@namespace, name, CultureInfo.CurrentUICulture.LCID, activeOnly, metadataCatalog.PartitionId);
		}
		else if (queryToUse.Equals("proc_ar_GetEntityWithNameAndNamespace"))
		{
			array = new EntityStruct[1] { metadataCatalog.ServiceApplicationProxy.GetEntityWithNameAndNamespace(@namespace, name, metadataCatalog.PartitionId) };
		}
		else if (queryToUse.Equals("proc_ar_GetEntityWithNameAndNamespaceAndVersion"))
		{
			array = new EntityStruct[1] { metadataCatalog.ServiceApplicationProxy.GetEntityWithNameAndNamespaceAndVersion(@namespace, name, version, metadataCatalog.PartitionId) };
		}
		EntityStruct[] array2 = array;
		foreach (EntityStruct entityStruct in array2)
		{
			entities.Add(new Entity(entityStruct.Id, entityStruct.Name, entityStruct.Namespace, entityStruct.IsCached, entityStruct.Version.ToString(), entityStruct.Active, entityStruct.ObjectVersion, string.Empty, entityStruct.EstimatedInstanceCount, entityStruct.CacheUsage, entityStruct.LobSystemId, metadataCatalog));
		}
	}
}
