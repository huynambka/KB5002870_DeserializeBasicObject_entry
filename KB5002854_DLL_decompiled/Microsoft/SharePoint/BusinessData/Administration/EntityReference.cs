using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EntityReference
{
	private string name;

	private string @namespace;

	private AdministrationMetadataCatalog catalog;

	private uint materializedEntityId;

	public string Name => name;

	public string Namespace => @namespace;

	internal EntityReference(uint rawId, AdministrationMetadataCatalog catalog)
	{
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		this.catalog = catalog;
		materializedEntityId = rawId;
		Entity byId = Entity.GetById(rawId, catalog);
		name = byId.Name;
		@namespace = byId.Namespace;
	}

	public EntityReference(string @namespace, string name, AdministrationMetadataCatalog catalog)
	{
		if (@namespace == null)
		{
			throw new ArgumentNullException("namespace");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		this.name = name;
		this.@namespace = @namespace;
		this.catalog = catalog;
	}

	internal bool IsResolved()
	{
		return materializedEntityId != 0;
	}

	public Entity TryGetEntity()
	{
		return GetEntity(throwIfNotFound: false);
	}

	public Entity GetEntity()
	{
		return GetEntity(throwIfNotFound: true);
	}

	public Entity GetEntity(bool throwIfNotFound)
	{
		if (materializedEntityId == 0)
		{
			IList<Entity> list = new List<Entity>(catalog.GetEntities(@namespace, name, activeOnly: true));
			Entity entity = null;
			if (list.Count == 1)
			{
				entity = list[0];
			}
			materializedEntityId = entity?.Id ?? 0;
		}
		if (materializedEntityId != 0)
		{
			return Entity.GetById(materializedEntityId, catalog);
		}
		if (throwIfNotFound)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_Entity"), new object[2] { name, @namespace }), typeof(Entity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { name }));
		}
		return null;
	}
}
