using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.OpcSchema;

public abstract class RelationshipSource : AdvancedObjectNode
{
	public IList<Relationship> Relationships => base.Children.OfType<Relationship>().ToList();

	public IList<InternalRelationship> InternalRelationships => base.Children.OfType<InternalRelationship>().ToList();

	public IList<ExternalRelationship> ExternalRelationships => base.Children.OfType<ExternalRelationship>().ToList();

	protected RelationshipSource()
	{
	}

	protected RelationshipSource(ObjectId objectId)
		: base(objectId)
	{
	}

	public Relationship GetRelationship(string relationshipId)
	{
		if (relationshipId == null)
		{
			throw new ArgumentNullException();
		}
		return base.Children.OfType<Relationship>().SingleOrDefault((Relationship r) => r.Id == relationshipId);
	}

	public IList<Relationship> GetRelationshipsByType(string relationshipType)
	{
		if (relationshipType == null)
		{
			throw new ArgumentNullException();
		}
		if (relationshipType == "")
		{
			throw new ArgumentException();
		}
		return (from r in base.Children.OfType<Relationship>()
			where r.RelationshipType == relationshipType
			select r).ToList();
	}

	public bool RelationshipExists(string relationshipId)
	{
		return GetRelationship(relationshipId) != null;
	}

	public InternalRelationship AddRelationship(string id, string relationshipType, PartRoot targetPart)
	{
		InternalRelationship internalRelationship = new InternalRelationship(ObjectId.New());
		internalRelationship.Id = id;
		internalRelationship.RelationshipType = relationshipType;
		InternalRelationship internalRelationship2 = internalRelationship;
		AddRelationship(internalRelationship2);
		internalRelationship2.TargetPart = targetPart;
		return internalRelationship2;
	}

	public ExternalRelationship AddRelationship(string id, string relationshipType, Uri targetUri)
	{
		ExternalRelationship externalRelationship = new ExternalRelationship();
		externalRelationship.Id = id;
		externalRelationship.RelationshipType = relationshipType;
		externalRelationship.TargetUri = targetUri;
		ExternalRelationship externalRelationship2 = externalRelationship;
		AddRelationship(externalRelationship2);
		return externalRelationship2;
	}

	public void AddRelationship(Relationship relationship)
	{
		if (base.Children.OfType<Relationship>().Any((Relationship rel) => relationship.Id == rel.Id))
		{
			throw new ErrorExceptionTag(23660422u, ErrorValue.FdaSchemaInvalid);
		}
		AddChild(relationship, 0uL);
	}

	public void DeleteRelationship(Relationship relationship)
	{
		if (relationship is InternalRelationship internalRelationship)
		{
			internalRelationship.TargetPart = null;
		}
		DisconnectChild(relationship);
	}
}
