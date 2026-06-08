using System;
using Cobalt.Serialization;
using Cobalt.SerializationElements.VersionTokenKnowledge;

namespace Cobalt;

public sealed class VersionTokenKnowledge : ContainedKnowledge
{
	public class Builder : ContainedKnowledgeBuilder
	{
		public VersionToken VersionToken { get; set; }

		public override void Merge(ContainedKnowledge containedKnowledge)
		{
			if (!(containedKnowledge is VersionTokenKnowledge versionTokenKnowledge))
			{
				throw new ArgumentException("containedKnowledge must be of type VersionTokenKnowledge");
			}
			VersionToken = versionTokenKnowledge.VersionToken;
		}

		public override ContainedKnowledge FinishBuild()
		{
			return new VersionTokenKnowledge(VersionToken);
		}
	}

	public override bool KnowsNothing => VersionToken == null;

	public override FormattedString DiagnosticDumpName => "Version Token Knowledge";

	public VersionToken VersionToken { get; private set; }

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
		if (!(containedKnowledgeInput is VersionTokenKnowledge versionTokenKnowledge))
		{
			return false;
		}
		if (containedKnowledgeInput.KnowsNothing)
		{
			return true;
		}
		if (VersionToken != null && VersionToken.Equals(versionTokenKnowledge.VersionToken))
		{
			return true;
		}
		return false;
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
		return Equals((VersionTokenKnowledge)right);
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
		return VersionToken == ((VersionTokenKnowledge)other).VersionToken;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public new static VersionTokenKnowledge Deserialize(SerializationReader reader)
	{
		DerivedArgumentsElement derivedArgumentsElement = DerivedArgumentsElement.Deserialize(reader);
		return new VersionTokenKnowledge((derivedArgumentsElement.VersionTokenData != null) ? VersionToken.Deserialize(derivedArgumentsElement.VersionTokenData) : null);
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
			VersionTokenData = ((VersionToken != null) ? VersionToken.Serialize() : null)
		}, idOfRootElement);
	}

	public override object ToDiagnosticDump()
	{
		return ((object)VersionToken) ?? ((object)"Empty VersionToken Knowledge");
	}

	public override string ToString()
	{
		return string.Format("VersionTokenKnowledge: {0}", (VersionToken != null) ? VersionToken.ToString() : "null");
	}

	public VersionTokenKnowledge()
	{
	}

	public VersionTokenKnowledge(VersionToken versionToken)
	{
		VersionToken = versionToken;
	}
}
