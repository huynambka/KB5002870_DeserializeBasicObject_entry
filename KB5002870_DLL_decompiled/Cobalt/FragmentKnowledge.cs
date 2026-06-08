using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.FragmentKnowledge;

namespace Cobalt;

public sealed class FragmentKnowledge : ContainedKnowledge
{
	public class Builder : ContainedKnowledgeBuilder
	{
		private Dictionary<DataElementId, FragmentDescriptor> _fragments = new Dictionary<DataElementId, FragmentDescriptor>();

		public override void Merge(ContainedKnowledge containedKnowledge)
		{
			if (!(containedKnowledge is FragmentKnowledge fragmentKnowledge))
			{
				throw new ArgumentException("containedKnowledge must be of type FragmentKnowledge");
			}
			foreach (Tuple<DataElementId, FragmentDescriptor> fragment in fragmentKnowledge.Fragments)
			{
				AddFragment(fragment.Item1, fragment.Item2);
			}
		}

		public override ContainedKnowledge FinishBuild()
		{
			Dictionary<DataElementId, FragmentDescriptor> fragments = _fragments;
			_fragments = null;
			return new FragmentKnowledge(fragments);
		}

		public void AddFragment(DataElementId dataElementIdFragmentOf, FragmentDescriptor descriptor)
		{
			if (!_fragments.TryGetValue(dataElementIdFragmentOf, out var value))
			{
				_fragments.Add(dataElementIdFragmentOf, descriptor);
				return;
			}
			if (value.DataElementSize != descriptor.DataElementSize)
			{
				throw new ErrorExceptionTag(23660317u, ErrorValue.FragmentSizeMismatch);
			}
			if (!value.FragmentRange.IntersectsOrAdjacent(descriptor.FragmentRange))
			{
				throw new ErrorExceptionTag(23660318u, ErrorValue.DisjointFragmentsNotSupported);
			}
			_fragments[dataElementIdFragmentOf] = new FragmentDescriptor(value.DataElementSize, Range.Union(value.FragmentRange, descriptor.FragmentRange));
		}
	}

	private readonly Dictionary<DataElementId, FragmentDescriptor> _fragments;

	public override bool KnowsNothing => _fragments.Count == 0;

	public override FormattedString DiagnosticDumpName => "Fragment Knowledge";

	public IEnumerable<Tuple<DataElementId, FragmentDescriptor>> Fragments => _fragments.Select((KeyValuePair<DataElementId, FragmentDescriptor> pair) => new Tuple<DataElementId, FragmentDescriptor>(pair.Key, pair.Value));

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
		if (!(containedKnowledgeInput is FragmentKnowledge fragmentKnowledge))
		{
			return false;
		}
		if (containedKnowledgeInput.KnowsNothing)
		{
			return true;
		}
		foreach (Tuple<DataElementId, FragmentDescriptor> fragment in fragmentKnowledge.Fragments)
		{
			if (!TryGetFragmentDescriptor(fragment.Item1, out var descriptor))
			{
				return false;
			}
			if (!descriptor.FragmentRange.Contains(fragment.Item2.FragmentRange))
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
		return Equals((FragmentKnowledge)right);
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
		return _fragments.OrderBy((KeyValuePair<DataElementId, FragmentDescriptor> keyvalue) => keyvalue.Key).SequenceEqual(((FragmentKnowledge)other)._fragments.OrderBy((KeyValuePair<DataElementId, FragmentDescriptor> keyvalue) => keyvalue.Key));
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public new static FragmentKnowledge Deserialize(SerializationReader reader)
	{
		DerivedArgumentsElement derivedArgumentsElement = DerivedArgumentsElement.Deserialize(reader);
		if (derivedArgumentsElement.FragmentDescriptorElements != null)
		{
			return new FragmentKnowledge(derivedArgumentsElement.FragmentDescriptorElements.ToDictionary((FragmentDescriptorElement fragmentDescriptorElement) => fragmentDescriptorElement.DataElementId, (FragmentDescriptorElement fragmentDescriptorElement) => new FragmentDescriptor(fragmentDescriptorElement.DataElementSize, fragmentDescriptorElement.FragmentRange)));
		}
		return new FragmentKnowledge(new Dictionary<DataElementId, FragmentDescriptor>(0));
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
			FragmentDescriptorElements = new List<FragmentDescriptorElement>(_fragments.Select((KeyValuePair<DataElementId, FragmentDescriptor> keyvalue) => new FragmentDescriptorElement
			{
				DataElementId = keyvalue.Key,
				DataElementSize = keyvalue.Value.DataElementSize,
				FragmentRange = keyvalue.Value.FragmentRange
			}))
		}, idOfRootElement);
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("DataElementId", "Fragment Descriptor");
		foreach (KeyValuePair<DataElementId, FragmentDescriptor> fragment in _fragments)
		{
			diagnosticDumpTable.AddRow(fragment.Key, fragment.Value);
		}
		return diagnosticDumpTable;
	}

	public bool TryGetFragmentDescriptor(DataElementId dataElementId, out FragmentDescriptor descriptor)
	{
		return _fragments.TryGetValue(dataElementId, out descriptor);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Fragments: ({0})", new object[1] { string.Join(",", Fragments.Select((Tuple<DataElementId, FragmentDescriptor> x) => string.Format(CultureInfo.InvariantCulture, "({0},{1},{2})", new object[3]
		{
			x.Item1,
			x.Item2.DataElementSize,
			x.Item2.FragmentRange
		}))) });
	}

	public FragmentKnowledge()
	{
		_fragments = new Dictionary<DataElementId, FragmentDescriptor>();
	}

	private FragmentKnowledge(Dictionary<DataElementId, FragmentDescriptor> fragments)
	{
		_fragments = fragments;
	}
}
