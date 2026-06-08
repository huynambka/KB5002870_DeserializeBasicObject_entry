using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class IdentifierCollection : IEnumerable<Identifier>, IEnumerable
{
	private Entity entity;

	private IList<Identifier> identifiers = new List<Identifier>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	internal IdentifierCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		this.entity = entity;
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.metadataCatalog = metadataCatalog;
	}

	public IEnumerator<Identifier> GetEnumerator()
	{
		EnsureIdentifiers();
		return identifiers.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Identifier>)this).GetEnumerator();
	}

	public Identifier Create(string name, bool isCached, string typeName)
	{
		return Identifier.Create(name, isCached, entity, typeName, metadataCatalog);
	}

	internal void EnsureIdentifiers()
	{
		identifiers.Clear();
		IdentifierStruct[] identifiersForEntity = metadataCatalog.ServiceApplicationProxy.GetIdentifiersForEntity(entity.Id, entity.MetadataCatalog.PartitionId);
		IdentifierStruct[] array = identifiersForEntity;
		foreach (IdentifierStruct identifierStruct in array)
		{
			identifiers.Add(new Identifier(identifierStruct.Id, identifierStruct.Name, identifierStruct.IsCached, identifierStruct.ObjectVersion, Type.GetType(identifierStruct.TypeName, throwOnError: true), identifierStruct.EntityId, identifierStruct.OrdinalNumber, metadataCatalog));
		}
	}
}
