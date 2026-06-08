using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IRelationshipWriter : IWriter<ICollection<Relationship>, Relationship>
{
	IRelationshipWriterStrategy Strategy { get; set; }

	Relationship GetDefaultRelationship(DataModelingColumn column1, DataModelingColumn column2);

	IEnumerable<Relationship> GetPossibleRelationships(DataModelingColumn column1, DataModelingColumn column2);

	IEnumerable<Relationship> GetEditRelationshipOptions(Relationship relationship);

	bool CanCreateRelationship(Relationship relationship, out string errorMessage);

	bool CanEditRelationship(Relationship relationship, out string errorMessage);

	void CreateRelationship(Relationship relationship);

	void EditRelationship(Relationship relationship);

	void DeleteRelationship(Relationship relationship);
}
