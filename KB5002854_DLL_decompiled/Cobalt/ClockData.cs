using System;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.CollabVectorClock;

namespace Cobalt;

public class ClockData : IEquatable<ClockData>, IComparable<ClockData>, ICobaltSerializable
{
	public ArrayGuid ClientId { get; set; }

	public ArrayGuid ClockPrefix { get; set; }

	public uint ClockValue { get; set; }

	public DateTime LastModified { get; set; }

	public ClockData()
		: this(ArrayGuid.Empty, ArrayGuid.Empty, 0u, DateTime.UtcNow)
	{
	}

	public ClockData(ArrayGuid clientId, ArrayGuid clockPrefix, uint clockValue)
		: this(clientId, clockPrefix, clockValue, DateTime.UtcNow)
	{
	}

	public ClockData(ArrayGuid clientId, ArrayGuid clockPrefix, uint clockValue, DateTime? lastModified)
	{
		ClientId = clientId;
		ClockPrefix = clockPrefix;
		ClockValue = clockValue;
		LastModified = ((!lastModified.HasValue) ? DateTime.UtcNow : lastModified.Value);
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		ClockData clockData = obj as ClockData;
		if (object.ReferenceEquals(clockData, null))
		{
			return false;
		}
		return Equals(clockData);
	}

	public override int GetHashCode()
	{
		return Hashing.Hash(ClientId.GetHashCode(), ClockPrefix.GetHashCode(), ClockValue.GetHashCode(), LastModified.GetHashCode());
	}

	public override string ToString()
	{
		return $"ClientId={ClientId}, ClockPrefix={ClockPrefix}, ClockValue={ClockValue}, LastModified={LastModified}";
	}

	public bool Equals(ClockData other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (ClientId == other.ClientId && ClockPrefix == other.ClockPrefix && ClockValue == other.ClockValue)
		{
			return LastModified == other.LastModified;
		}
		return false;
	}

	public static bool operator ==(ClockData compare1, ClockData compare2)
	{
		if (object.ReferenceEquals(compare1, null) || object.ReferenceEquals(compare2, null))
		{
			return object.Equals(compare1, compare2);
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(ClockData compare1, ClockData compare2)
	{
		if (object.ReferenceEquals(compare1, null) || object.ReferenceEquals(compare2, null))
		{
			return !object.Equals(compare1, compare2);
		}
		return !compare1.Equals(compare2);
	}

	public static ClockData Deserialize(SerializationReader reader)
	{
		CollabVectorClockEntryElement collabVectorClockEntryElement = CollabVectorClockEntryElement.Deserialize(reader);
		return new ClockData(collabVectorClockEntryElement.ClientId, collabVectorClockEntryElement.ClockPrefix, collabVectorClockEntryElement.ClockValue, collabVectorClockEntryElement.LastModified);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new CollabVectorClockEntryElement
		{
			ClientId = ClientId,
			ClockPrefix = ClockPrefix,
			ClockValue = ClockValue,
			LastModified = LastModified
		}, idOfRootElement);
	}

	public int CompareTo(ClockData other)
	{
		if (LastModified > other.LastModified)
		{
			return -1;
		}
		if (LastModified < other.LastModified)
		{
			return 1;
		}
		return 0;
	}
}
