using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Microsoft.SharePoint.Library;

internal class VersioningBlob : CobaltTransientDataBlob
{
	[Serializable]
	private struct SerializableData
	{
		internal bool ShouldCreateNewVersionFromCrossSave;

		internal DateTime NextNewVersionTime;

		internal bool IsFirstSave;
	}

	private SerializableData _serializableData;

	internal static readonly Guid VersioningPartitionId = SPFileFragmentManager.s_Partition6;

	internal override Guid PartitionId => VersioningPartitionId;

	public bool CreateNewVersionFromCrossSave
	{
		get
		{
			return _serializableData.ShouldCreateNewVersionFromCrossSave;
		}
		set
		{
			_serializableData.ShouldCreateNewVersionFromCrossSave = value;
		}
	}

	public DateTime NextNewVersionTime
	{
		get
		{
			return _serializableData.NextNewVersionTime;
		}
		set
		{
			_serializableData.NextNewVersionTime = value;
		}
	}

	public bool FirstSave
	{
		get
		{
			return _serializableData.IsFirstSave;
		}
		set
		{
			_serializableData.IsFirstSave = value;
		}
	}

	public VersioningBlob()
	{
		_serializableData = new SerializableData
		{
			ShouldCreateNewVersionFromCrossSave = false,
			NextNewVersionTime = default(DateTime),
			IsFirstSave = true
		};
	}

	internal override void SerializeBlob(Stream serializeTo)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(serializeTo, _serializableData);
	}

	internal override void DeserializeBlob(Stream serializeFrom)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		_serializableData = (SerializableData)binaryFormatter.Deserialize(serializeFrom);
	}
}
