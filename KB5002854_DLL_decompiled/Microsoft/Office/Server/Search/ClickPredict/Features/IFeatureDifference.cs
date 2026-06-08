using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public interface IFeatureDifference
{
	int Id { get; }

	string Name { get; }

	int ValueCount { get; }

	IEnumerable<FeatureValue<object>> GetValues();

	void SetValue(FeatureValue<object> value);

	IEnumerable<SerializedFeatureValue> GetSerializedValues();

	void SetSerializedValue(SerializedFeatureValue value);

	IEnumerable<NamedFeatureValue> GetNamedValues();

	void ReadFromBinary(BinaryReader reader);

	void WriteToBinary(BinaryWriter writer);

	void Add(IFeatureDifference difference);
}
