using System;
using System.Collections.Generic;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinarySerialization.DataElementCollectionSerialization;

namespace Cobalt.BinarySerialization;

public static class DataElementCollectionSerialization
{
	public const uint StreamObjectType = 21u;

	public static void Serialize(IEnumerable<DataElement> dataElements, StreamObjectWriter streamObjectWriter, Predicate<DataElement> dataElementFilter = null)
	{
		DataElementCollectionSO dataElementCollectionSO = new DataElementCollectionSO();
		dataElementCollectionSO.ContainsDataElementFragments = false;
		dataElementCollectionSO.ReservedMustBeZero = 0uL;
		streamObjectWriter.Write(dataElementCollectionSO);
		if (dataElements != null)
		{
			foreach (DataElement dataElement in dataElements)
			{
				if (dataElementFilter != null && !dataElementFilter(dataElement))
				{
					continue;
				}
				if (dataElement is DataElementFragment fragment)
				{
					bool flag = false;
					if (dataElement is ObjectDataBlobFragment objectDataBlobFragment)
					{
						flag = objectDataBlobFragment.State is ObjectDataBlobStateExcludedData;
					}
					if (flag)
					{
						continue;
					}
					List<BinaryDataElementFragment> list = DataElementSerialization.ConvertDataElementFragmentToBinary(fragment);
					foreach (BinaryDataElementFragment item in list)
					{
						DataElementSerialization.Serialize(item, streamObjectWriter);
					}
				}
				else
				{
					DataElementSerialization.Serialize(dataElement, streamObjectWriter);
				}
			}
		}
		streamObjectWriter.WriteEnd(dataElementCollectionSO);
	}

	public static DataElementCollection Deserialize(StreamObjectParser parser)
	{
		DataElementCollection dataElementCollection = new DataElementCollection();
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 21u);
		streamObjectParser.SeekNext<DataElementCollectionSO>(21u);
		while (streamObjectParser.MoveNext())
		{
			uint typeIdOfCurrent = streamObjectParser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 1)
			{
				dataElementCollection.AddDataElement(DataElementSerialization.Deserialize(streamObjectParser));
			}
		}
		return dataElementCollection;
	}

	public static IEnumerable<DataElement> DeserializeIncremental(StreamObjectParser parser)
	{
		StreamObjectParser parseChild = new StreamObjectParser(parser, 21u);
		parseChild.SeekNext<DataElementCollectionSO>(21u);
		while (parseChild.MoveNext())
		{
			uint typeIdOfCurrent = parseChild.TypeIdOfCurrent;
			if (typeIdOfCurrent == 1)
			{
				yield return DataElementSerialization.Deserialize(parseChild);
			}
		}
	}
}
