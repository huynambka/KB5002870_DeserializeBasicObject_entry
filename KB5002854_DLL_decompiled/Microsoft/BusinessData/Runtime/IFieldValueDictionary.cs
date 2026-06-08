using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IFieldValueDictionary
{
	IView ViewDefinition { get; }

	object this[string fieldDotNotation] { get; set; }

	object this[IField field] { get; set; }

	string ToXml();

	void FromXml(string xml);

	HashCode CalculateHashCode();

	object CreateInstance(string fieldDotNotation);

	object CreateCollectionInstance(string fieldDotNotation, int size);

	int GetCollectionSize(string fieldDotNotation);
}
