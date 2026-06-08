using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.WaterlineKnowledge;

namespace Cobalt;

public sealed class WaterlineKnowledge : ContainedKnowledge
{
	public class Builder : ContainedKnowledgeBuilder
	{
		private Dictionary<ExtendedGuid, ulong> _waterlines = new Dictionary<ExtendedGuid, ulong>();

		public override void Merge(ContainedKnowledge containedKnowledge)
		{
			if (!(containedKnowledge is WaterlineKnowledge waterlineKnowledge))
			{
				throw new ArgumentException("containedKnowledge must be of type WaterlineKnowledge");
			}
			foreach (KeyValuePair<ExtendedGuid, ulong> waterline in waterlineKnowledge.Waterlines)
			{
				if (_waterlines.TryGetValue(waterline.Key, out var value))
				{
					if (value < waterline.Value)
					{
						_waterlines[waterline.Key] = waterline.Value;
					}
				}
				else
				{
					_waterlines.Add(waterline.Key, waterline.Value);
				}
			}
		}

		public override ContainedKnowledge FinishBuild()
		{
			Dictionary<ExtendedGuid, ulong> waterlines = _waterlines;
			_waterlines = null;
			return new WaterlineKnowledge(waterlines);
		}

		public void SetWaterline(ExtendedGuid eguid, ulong waterline)
		{
			_waterlines[eguid] = waterline;
		}
	}

	private readonly Dictionary<ExtendedGuid, ulong> _waterlines = new Dictionary<ExtendedGuid, ulong>();

	public override bool KnowsNothing => _waterlines.Count == 0;

	public override FormattedString DiagnosticDumpName => "Waterlines";

	public IDictionary<ExtendedGuid, ulong> Waterlines => _waterlines;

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
		if (!(containedKnowledgeInput is WaterlineKnowledge waterlineKnowledge))
		{
			return false;
		}
		if (containedKnowledgeInput.KnowsNothing)
		{
			return true;
		}
		foreach (KeyValuePair<ExtendedGuid, ulong> waterline in waterlineKnowledge.Waterlines)
		{
			ulong value = 0uL;
			if (!_waterlines.TryGetValue(waterline.Key, out value) || value < waterline.Value)
			{
				return false;
			}
		}
		return true;
	}

	public override bool KnowsSomeOf(ContainedKnowledge containedKnowledgeInput)
	{
		throw new NotImplementedException();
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
		return Equals((WaterlineKnowledge)right);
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
		return _waterlines.OrderBy((KeyValuePair<ExtendedGuid, ulong> keyvalue) => keyvalue.Key).SequenceEqual(((WaterlineKnowledge)other)._waterlines.OrderBy((KeyValuePair<ExtendedGuid, ulong> keyvalue) => keyvalue.Key));
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public new static WaterlineKnowledge Deserialize(SerializationReader reader)
	{
		DerivedArgumentsElement derivedArgumentsElement = DerivedArgumentsElement.Deserialize(reader);
		if (derivedArgumentsElement.WaterlineElements != null)
		{
			return new WaterlineKnowledge(derivedArgumentsElement.WaterlineElements.ToDictionary((WaterlineElement waterlineElement) => waterlineElement.WaterlineId, (WaterlineElement waterlineElement) => waterlineElement.Waterline));
		}
		return new WaterlineKnowledge(new Dictionary<ExtendedGuid, ulong>(0));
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
			WaterlineElements = new List<WaterlineElement>(_waterlines.Select((KeyValuePair<ExtendedGuid, ulong> keyvalue) => new WaterlineElement
			{
				WaterlineId = keyvalue.Key,
				Waterline = keyvalue.Value
			}))
		}, idOfRootElement);
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Waterline Id", "Waterline");
		foreach (KeyValuePair<ExtendedGuid, ulong> waterline in Waterlines)
		{
			diagnosticDumpTable.AddRow(WaterlineIdToStirng(waterline.Key), waterline.Value);
		}
		return diagnosticDumpTable;
	}

	public ulong GetWaterline(ExtendedGuid eguid)
	{
		_waterlines.TryGetValue(eguid, out var value);
		return value;
	}

	public void Diff(WaterlineKnowledge other, out IList<ExtendedGuid> waterlinesNotInOther, out IList<ExtendedGuid> waterlinesWithDifferentValues)
	{
		waterlinesNotInOther = new List<ExtendedGuid>();
		waterlinesWithDifferentValues = new List<ExtendedGuid>();
		foreach (KeyValuePair<ExtendedGuid, ulong> waterline in Waterlines)
		{
			if (other.Waterlines.TryGetValue(waterline.Key, out var value))
			{
				if (value != waterline.Value)
				{
					waterlinesWithDifferentValues.Add(waterline.Key);
				}
			}
			else
			{
				waterlinesNotInOther.Add(waterline.Key);
			}
		}
		waterlinesNotInOther.AddRange(from kv in other.Waterlines
			where !Waterlines.ContainsKey(kv.Key)
			select kv.Key);
	}

	public string WaterlineIdToStirng(ExtendedGuid waterlineId)
	{
		if (waterlineId == StaticGuids.TelemetryKnowledgeExtendedGuid)
		{
			return "Telemetry Waterline";
		}
		if (waterlineId == StaticGuids.EditorsTableWaterlineExtendedGuid)
		{
			return "Editors Table Waterline";
		}
		if (Waterlines.Keys.Count((ExtendedGuid x) => x.Guid == waterlineId.Guid && (x.Integer == 1 || x.Integer == 2)) == 2)
		{
			if (waterlineId.Integer == 1)
			{
				return "DataElement Waterline";
			}
			if (waterlineId.Integer == 2)
			{
				return "Index Waterline";
			}
		}
		return waterlineId.ToString();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Waterlines: ({0})", new object[1] { string.Join(",", Waterlines.Select((KeyValuePair<ExtendedGuid, ulong> x) => string.Format(CultureInfo.InvariantCulture, "({0},{1})", new object[2]
		{
			WaterlineIdToStirng(x.Key),
			x.Value
		}))) });
	}

	public WaterlineKnowledge()
	{
		_waterlines = new Dictionary<ExtendedGuid, ulong>(0);
	}

	private WaterlineKnowledge(Dictionary<ExtendedGuid, ulong> waterlines)
	{
		_waterlines = waterlines;
	}
}
