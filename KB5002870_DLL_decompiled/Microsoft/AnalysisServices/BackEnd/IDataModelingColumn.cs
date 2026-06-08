using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingColumn : IDataModelingObject, ITranslatableObject
{
	string Id { get; }

	new string Name { get; set; }

	new string Description { get; set; }

	bool IsPrivate { get; set; }

	bool IsUnique { get; }

	bool IsAutoDataType { get; }

	OleDbType DataType { get; set; }

	FormatInformation FormatInformation { get; set; }

	string FriendlyName { get; set; }

	bool IsIncluded { get; set; }

	bool IsColumnSupported { get; set; }

	bool IsPrimaryKey { get; }

	bool IsExternal { get; }

	bool IsCalculated { get; }

	bool IsCalculatedTableNormalColumn { get; }

	string Expression { get; set; }

	ProcessingState ProcessingState { get; }

	int MaxLength { get; set; }

	bool IsRowNumber { get; }

	DefaultAggregateFunction DefaultAggregation { get; set; }

	bool RepresentativeColumn { get; set; }

	bool TableDetails { get; }

	int? TableDetailPosition { get; set; }

	bool IsImageUrl { get; set; }

	bool RepresentativeImage { get; set; }

	int CharacterWidth { get; }

	bool TableIdentifier { get; set; }

	bool GroupOnTableIdentifier { get; set; }

	bool IsSortable { get; }

	bool IsDataCategorySet { get; }

	bool IsCustomDataCategory { get; }

	AttributeType DataCategory { get; set; }

	string CustomDataCategory { get; set; }

	string SuggestedDataCategory { get; set; }

	DataCategorySource DataCategorySource { get; set; }
}
