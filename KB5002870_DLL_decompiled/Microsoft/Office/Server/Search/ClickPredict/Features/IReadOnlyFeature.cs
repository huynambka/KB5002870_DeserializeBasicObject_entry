using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public interface IReadOnlyFeature
{
	int Id { get; }

	string Name { get; }

	int ValueCount { get; }

	IEnumerable<FeatureValue<object>> GetValues();

	IEnumerable<SerializedFeatureValue> GetSerializedValues();

	IEnumerable<NamedFeatureValue> GetNamedValues();

	void ReadFromBinary(BinaryReader reader);

	void WriteToBinary(BinaryWriter writer);

	IEnumerable<SerializedFeatureValue> StreamSerializedValues(BinaryReader reader);

	IEnumerable<NamedFeatureValue> StreamNamedValues(BinaryReader reader);

	IEnumerable<FeatureValue<object>> StreamValues(BinaryReader reader);
}
