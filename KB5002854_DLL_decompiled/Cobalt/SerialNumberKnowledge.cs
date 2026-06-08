using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.SerialNumberKnowledge;

namespace Cobalt;

public sealed class SerialNumberKnowledge : ContainedKnowledge
{
	public class Builder : ContainedKnowledgeBuilder
	{
		private Dictionary<ArrayGuid, RangeSet.Builder> _guidToRangeSetBuilders = new Dictionary<ArrayGuid, RangeSet.Builder>();

		public override void Merge(ContainedKnowledge containedKnowledge)
		{
			if (!(containedKnowledge is SerialNumberKnowledge serialNumberKnowledge))
			{
				throw new ArgumentException("containedKnowledge must be of type SerialNumberKnowledge");
			}
			foreach (SerialNumberRange serialNumberRange in serialNumberKnowledge.SerialNumberRanges)
			{
				AddSerialNumberRange(serialNumberRange);
			}
		}

		public override ContainedKnowledge FinishBuild()
		{
			Dictionary<ArrayGuid, RangeSet> dictionary = new Dictionary<ArrayGuid, RangeSet>(_guidToRangeSetBuilders.Count);
			foreach (KeyValuePair<ArrayGuid, RangeSet.Builder> guidToRangeSetBuilder in _guidToRangeSetBuilders)
			{
				RangeSet rangeSet = guidToRangeSetBuilder.Value.FinishBuild();
				if (!rangeSet.IsNil)
				{
					dictionary[guidToRangeSetBuilder.Key] = rangeSet;
				}
			}
			_guidToRangeSetBuilders = null;
			return new SerialNumberKnowledge(dictionary);
		}

		public void AddSerialNumber(SerialNumber serialNumber)
		{
			GetRangeBuilderForGuid(serialNumber.Guid).AddValue(serialNumber.Sequential);
		}

		public void AddSerialNumberRange(SerialNumberRange serialNumberRange)
		{
			GetRangeBuilderForGuid(serialNumberRange.Guid).AddRange(serialNumberRange.RangeSet);
		}

		public void AddDataElementSerialNumbers(IEnumerable<DataElement> dataElements)
		{
			foreach (DataElement dataElement in dataElements)
			{
				AddSerialNumber(dataElement.SerialNumber);
			}
		}

		public void RemoveSerialNumber(SerialNumber serialNumber)
		{
			GetRangeBuilderForGuid(serialNumber.Guid).RemoveValue(serialNumber.Sequential);
		}

		public void RemoveSerialNumberRange(SerialNumberRange serialNumberRange)
		{
			GetRangeBuilderForGuid(serialNumberRange.Guid).RemoveRange(serialNumberRange.RangeSet);
		}

		private RangeSet.Builder GetRangeBuilderForGuid(ArrayGuid guid)
		{
			if (guid == ArrayGuid.Empty)
			{
				throw new ArgumentException("Guid null is not valid for serial numbers");
			}
			if (!_guidToRangeSetBuilders.TryGetValue(guid, out var value))
			{
				value = new RangeSet.Builder();
				_guidToRangeSetBuilders.Add(guid, value);
			}
			return value;
		}
	}

	public static readonly SerialNumberKnowledge Empty = new SerialNumberKnowledge();

	private readonly Dictionary<ArrayGuid, RangeSet> _guidToRangeSets;

	public override bool KnowsNothing => _guidToRangeSets.Count == 0;

	public override FormattedString DiagnosticDumpName => "Serial Number Knowledge";

	public IEnumerable<SerialNumberRange> SerialNumberRanges => _guidToRangeSets.Select((KeyValuePair<ArrayGuid, RangeSet> pair) => new SerialNumberRange(pair.Key, pair.Value));

	public override ContainedKnowledgeBuilder CreateBuilder()
	{
		return new Builder();
	}

	public override bool KnowsTheSameOrMore(ContainedKnowledge containedKnowledgeInput)
	{
		if (containedKnowledgeInput == null)
		{
			return true;
		}
		if (!(containedKnowledgeInput is SerialNumberKnowledge serialNumberKnowledge))
		{
			return false;
		}
		if (serialNumberKnowledge.KnowsNothing)
		{
			return true;
		}
		return serialNumberKnowledge.SerialNumberRanges.All(IsSerialNumberRangeKnown);
	}

	public override bool KnowsSomeOf(ContainedKnowledge containedKnowledgeInput)
	{
		if (containedKnowledgeInput == null)
		{
			return true;
		}
		if (!(containedKnowledgeInput is SerialNumberKnowledge serialNumberKnowledge))
		{
			return false;
		}
		if (serialNumberKnowledge.KnowsNothing)
		{
			return true;
		}
		return serialNumberKnowledge.SerialNumberRanges.Any(AreAnySerialNumberInRangeKnown);
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((ContainedKnowledge)right);
	}

	public override bool Equals(ContainedKnowledge other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return _guidToRangeSets.OrderBy((KeyValuePair<ArrayGuid, RangeSet> keyvalue) => keyvalue.Key).SequenceEqual(((SerialNumberKnowledge)other)._guidToRangeSets.OrderBy((KeyValuePair<ArrayGuid, RangeSet> keyvalue) => keyvalue.Key));
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public new static SerialNumberKnowledge Deserialize(SerializationReader reader)
	{
		DerivedArgumentsElement derivedArgumentsElement = DerivedArgumentsElement.Deserialize(reader);
		if (derivedArgumentsElement.SerialNumberRangeElements != null)
		{
			return new SerialNumberKnowledge(derivedArgumentsElement.SerialNumberRangeElements.ToDictionary((SerialNumberRangeElement serialNumberRangeElement) => serialNumberRangeElement.GuidComponent, (SerialNumberRangeElement serialNumberRangeElement) => RangeSet.CreateFromRanges(serialNumberRangeElement.RangeElements.Select((SerialNumberIntegerRangeElement rangeElement) => rangeElement.IntegerRange))));
		}
		return new SerialNumberKnowledge(new Dictionary<ArrayGuid, RangeSet>(0));
	}

	public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		if (scope != 2)
		{
			base.Serialize(writer, idOfRootElement, scope);
			return;
		}
		writer.Write(new DerivedArgumentsElement
		{
			SerialNumberRangeElements = new List<SerialNumberRangeElement>(_guidToRangeSets.Select((KeyValuePair<ArrayGuid, RangeSet> keyvalue) => new SerialNumberRangeElement
			{
				GuidComponent = keyvalue.Key,
				RangeElements = new List<SerialNumberIntegerRangeElement>(keyvalue.Value.Ranges.Select((Range range) => new SerialNumberIntegerRangeElement
				{
					IntegerRange = range
				}))
			}))
		}, idOfRootElement);
	}

	public override object ToDiagnosticDump()
	{
		return SerialNumberRanges;
	}

	public bool IsSerialNumberKnown(SerialNumber serialNumber)
	{
		if (_guidToRangeSets.TryGetValue(serialNumber.Guid, out var value))
		{
			return value.Contains(serialNumber.Sequential);
		}
		return false;
	}

	public bool IsSerialNumberRangeKnown(SerialNumberRange serialNumberRange)
	{
		if (_guidToRangeSets.TryGetValue(serialNumberRange.Guid, out var value))
		{
			return value.Contains(serialNumberRange.RangeSet);
		}
		return false;
	}

	public bool AreAnySerialNumberInRangeKnown(SerialNumberRange serialNumberRange)
	{
		if (_guidToRangeSets.TryGetValue(serialNumberRange.Guid, out var value))
		{
			return value.Intersects(serialNumberRange.RangeSet);
		}
		return false;
	}

	public RangeSet SequentialRangeForGuid(ArrayGuid guid)
	{
		if (_guidToRangeSets.TryGetValue(guid, out var value))
		{
			return value;
		}
		return RangeSet.Nil;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Ranges: ({0})", new object[1] { string.Join(",", SerialNumberRanges) });
	}

	public SerialNumberKnowledge()
	{
		_guidToRangeSets = new Dictionary<ArrayGuid, RangeSet>(0);
	}

	private SerialNumberKnowledge(Dictionary<ArrayGuid, RangeSet> guidToRangeSets)
	{
		_guidToRangeSets = guidToRangeSets;
	}
}
