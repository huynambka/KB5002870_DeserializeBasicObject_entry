using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class IdentifierReference
{
	private string identifierName;

	private EntityReference identifierEntityReference;

	private AdministrationMetadataCatalog catalog;

	private uint materializedIdentifierId;

	public string Name => identifierName;

	public EntityReference EntityReference => identifierEntityReference;

	internal IdentifierReference(uint rawId, AdministrationMetadataCatalog catalog)
	{
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		this.catalog = catalog;
		materializedIdentifierId = rawId;
		Identifier byId = Identifier.GetById(rawId, catalog);
		Entity entity = byId.Entity;
		identifierEntityReference = new EntityReference(entity.Id, catalog);
		identifierName = byId.Name;
	}

	public IdentifierReference(string identifierName, EntityReference identifierEntityReference, AdministrationMetadataCatalog catalog)
	{
		if (identifierName == null)
		{
			throw new ArgumentNullException("identifierName");
		}
		if (identifierEntityReference == null)
		{
			throw new ArgumentNullException("identifierEntityReference");
		}
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		this.identifierName = identifierName;
		this.identifierEntityReference = identifierEntityReference;
		this.catalog = catalog;
	}

	internal bool IsResolved()
	{
		if (materializedIdentifierId != 0)
		{
			return true;
		}
		return false;
	}

	public Identifier TryGetIdentifier()
	{
		return GetIdentifier(throwIfNotFound: false);
	}

	public Identifier GetIdentifier()
	{
		return GetIdentifier(throwIfNotFound: true);
	}

	internal Identifier GetIdentifier(bool throwIfNotFound)
	{
		Entity entity = identifierEntityReference.GetEntity(throwIfNotFound);
		if (entity != null)
		{
			bool flag = false;
			foreach (Identifier identifier in entity.Identifiers)
			{
				if (identifier.Name.Equals(identifierName))
				{
					materializedIdentifierId = identifier.Id;
					flag = true;
					break;
				}
			}
			if (!flag && throwIfNotFound)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnboundReference_Identifier"), new object[3] { identifierName, entity.Name, entity.Namespace }), typeof(Identifier), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { identifierName }));
			}
		}
		if (materializedIdentifierId != 0)
		{
			return Identifier.GetById(materializedIdentifierId, catalog);
		}
		return null;
	}
}
