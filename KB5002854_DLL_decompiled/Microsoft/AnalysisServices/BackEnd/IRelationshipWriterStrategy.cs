using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IRelationshipWriterStrategy
{
	Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2);

	IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2);

	IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship);

	void CreateRelationship(Relationship relationship);

	void DeleteRelationship(Relationship relationship);

	bool CanCreateRelationship(Relationship relationship, out string errorMessage);

	bool IsReferentialIntegrityAllowed(bool realTimeMode);
}
