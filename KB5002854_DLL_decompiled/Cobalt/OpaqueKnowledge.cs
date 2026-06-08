using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.OpaqueKnowledge;

namespace Cobalt;

public sealed class OpaqueKnowledge : ContainedKnowledge
{
	public class Builder : ContainedKnowledgeBuilder
	{
		private Dictionary<ExtendedGuid, Atom> _opaqueDataDictionary = new Dictionary<ExtendedGuid, Atom>();

		public override void Merge(ContainedKnowledge containedKnowledge)
		{
			if (!(containedKnowledge is OpaqueKnowledge opaqueKnowledge))
			{
				throw new ArgumentException("containedKnowledge must be of type OpaqueKnowledge");
			}
			foreach (KeyValuePair<ExtendedGuid, Atom> item in opaqueKnowledge.Dictionary)
			{
				if (!_opaqueDataDictionary.TryGetValue(item.Key, out var _))
				{
					_opaqueDataDictionary.Add(item.Key, item.Value);
				}
			}
		}

		public override ContainedKnowledge FinishBuild()
		{
			Dictionary<ExtendedGuid, Atom> opaqueDataDictionary = _opaqueDataDictionary;
			_opaqueDataDictionary = null;
			return new OpaqueKnowledge(opaqueDataDictionary);
		}

		public void SetData(ExtendedGuid key, Atom data)
		{
			_opaqueDataDictionary[key] = data;
		}
	}

	private readonly Dictionary<ExtendedGuid, Atom> _opaqueDataDictionary = new Dictionary<ExtendedGuid, Atom>();

	public override bool KnowsNothing => _opaqueDataDictionary.Count == 0;

	public override FormattedString DiagnosticDumpName => "Opaque Knowledge";

	public IDictionary<ExtendedGuid, Atom> Dictionary => _opaqueDataDictionary;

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
		if (!(containedKnowledgeInput is OpaqueKnowledge opaqueKnowledge))
		{
			return false;
		}
		if (containedKnowledgeInput.KnowsNothing)
		{
			return true;
		}
		foreach (KeyValuePair<ExtendedGuid, Atom> item in opaqueKnowledge.Dictionary)
		{
			if (!_opaqueDataDictionary.ContainsKey(item.Key))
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
		return Equals((OpaqueKnowledge)right);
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
		return _opaqueDataDictionary.OrderBy((KeyValuePair<ExtendedGuid, Atom> keyvalue) => keyvalue.Key).SequenceEqual(((OpaqueKnowledge)other)._opaqueDataDictionary.OrderBy((KeyValuePair<ExtendedGuid, Atom> keyvalue) => keyvalue.Key));
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public new static OpaqueKnowledge Deserialize(SerializationReader reader)
	{
		DerivedArgumentsElement derivedArgumentsElement = DerivedArgumentsElement.Deserialize(reader);
		if (derivedArgumentsElement.OpaqueKnowledgeDataElements != null)
		{
			return new OpaqueKnowledge(derivedArgumentsElement.OpaqueKnowledgeDataElements.ToDictionary((OpaqueKnowledgeDataElement opaqueKnowledgeDataElement) => opaqueKnowledgeDataElement.Id, (OpaqueKnowledgeDataElement opaqueKnowledgeDataElement) => opaqueKnowledgeDataElement.Data));
		}
		return new OpaqueKnowledge(new Dictionary<ExtendedGuid, Atom>(0));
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
			OpaqueKnowledgeDataElements = new List<OpaqueKnowledgeDataElement>(_opaqueDataDictionary.Select((KeyValuePair<ExtendedGuid, Atom> keyvalue) => new OpaqueKnowledgeDataElement
			{
				Id = keyvalue.Key,
				Data = keyvalue.Value
			}))
		}, idOfRootElement);
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Opaque Key", "Data");
		foreach (KeyValuePair<ExtendedGuid, Atom> item in _opaqueDataDictionary)
		{
			diagnosticDumpTable.AddRow(item.Key, item.Value);
		}
		return _opaqueDataDictionary;
	}

	public Atom GetData(ExtendedGuid key)
	{
		if (!_opaqueDataDictionary.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "OpaqueData: ({0})", new object[1] { string.Join(",", Dictionary.Select((KeyValuePair<ExtendedGuid, Atom> x) => string.Format(CultureInfo.InvariantCulture, "(Key={0},Value={1})", new object[2] { x.Key, x.Value }))) });
	}

	public OpaqueKnowledge()
	{
		_opaqueDataDictionary = new Dictionary<ExtendedGuid, Atom>(0);
	}

	private OpaqueKnowledge(Dictionary<ExtendedGuid, Atom> opaqueDataDictionary)
	{
		_opaqueDataDictionary = opaqueDataDictionary;
	}
}
