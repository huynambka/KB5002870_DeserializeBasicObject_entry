using System;
using Cobalt.Serialization;
using Cobalt.SerializationElements.ContainedKnowledge;

namespace Cobalt;

public abstract class ContainedKnowledge : IEquatable<ContainedKnowledge>, ICobaltSerializable, IDiagnosticDumpable
{
	public abstract bool KnowsNothing { get; }

	public abstract FormattedString DiagnosticDumpName { get; }

	public abstract ContainedKnowledgeBuilder CreateBuilder();

	public abstract bool KnowsTheSameOrMore(ContainedKnowledge containedKnowledgeInput);

	public abstract bool KnowsSomeOf(ContainedKnowledge containedKnowledgeInput);

	public abstract bool Equals(ContainedKnowledge other);

	public static ContainedKnowledge Deserialize(SerializationReader reader)
	{
		RootElement rootElement = RootElement.Deserialize(reader);
		return rootElement.Derived;
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new RootElement
		{
			Derived = this
		}, idOfRootElement);
	}

	public abstract object ToDiagnosticDump();
}
