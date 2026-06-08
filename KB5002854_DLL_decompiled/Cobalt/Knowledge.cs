using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.KnowledgeElements;

namespace Cobalt;

public sealed class Knowledge : IEquatable<Knowledge>, ICloneable, ICobaltSerializable, IDiagnosticDumpable
{
	public class Builder
	{
		private Dictionary<Type, ContainedKnowledge> _containedKnowledges = new Dictionary<Type, ContainedKnowledge>();

		public Knowledge FinishBuild()
		{
			Dictionary<Type, ContainedKnowledge> containedKnowledges = _containedKnowledges;
			_containedKnowledges = null;
			return new Knowledge(containedKnowledges);
		}

		public void AddContainedKnowledge(ContainedKnowledge containedKnowledge)
		{
			if (_containedKnowledges.ContainsKey(containedKnowledge.GetType()))
			{
				throw new ArgumentException("Contained knowledge type is already present");
			}
			if (!containedKnowledge.KnowsNothing)
			{
				_containedKnowledges.Add(containedKnowledge.GetType(), containedKnowledge);
			}
		}

		public bool Contains(ContainedKnowledge containedKnowledge)
		{
			return _containedKnowledges.ContainsKey(containedKnowledge.GetType());
		}

		public void MergeKnowledge(Knowledge knowledgeSrc)
		{
			if (knowledgeSrc == null)
			{
				return;
			}
			foreach (ContainedKnowledge item in knowledgeSrc.ContainedKnowledge)
			{
				if (_containedKnowledges.TryGetValue(item.GetType(), out var value))
				{
					ContainedKnowledgeBuilder containedKnowledgeBuilder = item.CreateBuilder();
					containedKnowledgeBuilder.Merge(item);
					containedKnowledgeBuilder.Merge(value);
					_containedKnowledges[item.GetType()] = containedKnowledgeBuilder.FinishBuild();
				}
				else
				{
					_containedKnowledges.Add(item.GetType(), item);
				}
			}
		}
	}

	public static readonly Knowledge Empty = new Knowledge(new Dictionary<Type, ContainedKnowledge>());

	private readonly Dictionary<Type, ContainedKnowledge> _containedKnowledges;

	public bool KnowsNothing => _containedKnowledges.Count == 0;

	public ICollection<ContainedKnowledge> ContainedKnowledge => _containedKnowledges.Values;

	public FormattedString DiagnosticDumpName => "Knowledge";

	public Knowledge(params ContainedKnowledge[] containedKnowledges)
	{
		_containedKnowledges = new Dictionary<Type, ContainedKnowledge>(containedKnowledges.Length);
		foreach (ContainedKnowledge containedKnowledge in containedKnowledges)
		{
			if (!containedKnowledge.KnowsNothing)
			{
				_containedKnowledges.Add(containedKnowledge.GetType(), containedKnowledge);
			}
		}
	}

	public bool KnowsTheSameOrMore(Knowledge knowledge)
	{
		if (knowledge == null || knowledge.KnowsNothing)
		{
			return true;
		}
		foreach (ContainedKnowledge item in knowledge.ContainedKnowledge)
		{
			if (!GetContainedKnowledge(item.GetType()).KnowsTheSameOrMore(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool KnowsSomeOf(Knowledge knowledge)
	{
		if (knowledge == null || knowledge.KnowsNothing)
		{
			return true;
		}
		foreach (ContainedKnowledge item in knowledge.ContainedKnowledge)
		{
			if (GetContainedKnowledge(item.GetType()).KnowsSomeOf(item))
			{
				return true;
			}
		}
		return false;
	}

	public ContainedKnowledge GetContainedKnowledge(Type type)
	{
		if (!type.IsDerivedFrom<ContainedKnowledge>())
		{
			throw new ArgumentException("Type must be derived from ContainedKnowledge");
		}
		if (!_containedKnowledges.TryGetValue(type, out var value))
		{
			return (ContainedKnowledge)Activator.CreateInstance(type);
		}
		return value;
	}

	public T GetContainedKnowledge<T>() where T : ContainedKnowledge
	{
		return (T)GetContainedKnowledge(typeof(T));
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
		return Equals((Knowledge)right);
	}

	public bool Equals(Knowledge other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return _containedKnowledges.OrderBy((KeyValuePair<Type, ContainedKnowledge> keyvalue) => keyvalue.Key.GUID).SequenceEqual(other._containedKnowledges.OrderBy((KeyValuePair<Type, ContainedKnowledge> keyvalue) => keyvalue.Key.GUID));
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static Knowledge Deserialize(SerializationReader reader)
	{
		KnowledgeElement knowledgeElement = KnowledgeElement.Deserialize(reader);
		if (knowledgeElement.ContainedKnowledges == null)
		{
			return new Knowledge();
		}
		return new Knowledge(knowledgeElement.ContainedKnowledges.ToArray());
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new KnowledgeElement
		{
			ContainedKnowledges = new List<ContainedKnowledge>(_containedKnowledges.Select((KeyValuePair<Type, ContainedKnowledge> keyvalue) => keyvalue.Value))
		}, idOfRootElement);
	}

	public object ToDiagnosticDump()
	{
		if (ContainedKnowledge.Any())
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			{
				foreach (ContainedKnowledge item in ContainedKnowledge)
				{
					diagnosticDumpTable.AddRow(item.GetType().Name, item);
				}
				return diagnosticDumpTable;
			}
		}
		return "Empty";
	}

	public object Clone()
	{
		return this;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Knowledge: ({0})", new object[1] { string.Join(",", ContainedKnowledge) });
	}

	public static Knowledge Merge(Knowledge knowledge1, Knowledge knowledge2)
	{
		Builder builder = new Builder();
		builder.MergeKnowledge(knowledge1);
		builder.MergeKnowledge(knowledge2);
		return builder.FinishBuild();
	}

	public static Knowledge ReplaceContainedKnowledge(Knowledge knowledge, ContainedKnowledge containedKnowledgeReplacement)
	{
		Builder builder = new Builder();
		if (knowledge != null)
		{
			foreach (ContainedKnowledge item in knowledge.ContainedKnowledge)
			{
				if (item.GetType() != containedKnowledgeReplacement.GetType())
				{
					builder.AddContainedKnowledge(item);
				}
			}
		}
		builder.AddContainedKnowledge(containedKnowledgeReplacement);
		return builder.FinishBuild();
	}

	private Knowledge(Dictionary<Type, ContainedKnowledge> containedKnowledges)
	{
		_containedKnowledges = containedKnowledges;
	}
}
