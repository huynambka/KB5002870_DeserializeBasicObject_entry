using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AssociationReference
{
	private string associationName;

	private EntityReference entityReference;

	private AdministrationMetadataCatalog catalog;

	private uint materializedAssociationId;

	public virtual string Name => associationName;

	public virtual EntityReference EntityReference => entityReference;

	internal AdministrationMetadataCatalog Catalog => catalog;

	internal AssociationReference(uint rawId, AdministrationMetadataCatalog catalog)
	{
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		this.catalog = catalog;
		materializedAssociationId = rawId;
		Association byId = Association.GetById(rawId, catalog);
		Entity entity = byId.Method.Entity;
		entityReference = new EntityReference(entity.Id, catalog);
		associationName = byId.Name;
	}

	public AssociationReference(string associationName, EntityReference entityReference, AdministrationMetadataCatalog catalog)
	{
		if (associationName == null)
		{
			throw new ArgumentNullException("associationName");
		}
		if (entityReference == null)
		{
			throw new ArgumentNullException("entityReference");
		}
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		this.associationName = associationName;
		this.entityReference = entityReference;
		this.catalog = catalog;
	}

	internal virtual bool IsResolved()
	{
		if (materializedAssociationId != 0)
		{
			return true;
		}
		return false;
	}

	public virtual Association TryGetAssociation()
	{
		return GetAssociation(throwIfNotFound: false);
	}

	public virtual Association GetAssociation()
	{
		return GetAssociation(throwIfNotFound: true);
	}

	private Association GetAssociation(bool throwIfNotFound)
	{
		Entity entity = entityReference.TryGetEntity();
		if (entity != null)
		{
			bool flag = false;
			foreach (MethodInstance methodInstance in entity.MethodInstances)
			{
				if (methodInstance is Association association && association.Name.Equals(associationName))
				{
					materializedAssociationId = association.Id;
					flag = true;
					break;
				}
			}
			if (!flag && throwIfNotFound)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_Association"), new object[3] { associationName, entity.Name, entity.Namespace }), typeof(Association), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { associationName }));
			}
		}
		if (materializedAssociationId != 0)
		{
			return Association.GetById(materializedAssociationId, catalog);
		}
		return null;
	}
}
