using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

[Serializable]
public sealed class Edge
{
	private IRecordSetTypeDescriptor recordSetType;

	private readonly OperatorBase source;

	private readonly OperatorBase target;

	public OperatorBase Source => source;

	public OperatorBase Target => target;

	public IRecordSetTypeDescriptor RecordSetType
	{
		get
		{
			Source.GetStatus();
			return recordSetType;
		}
		internal set
		{
			recordSetType = value;
		}
	}

	public EvaluationMode Mode { get; set; }

	public Edge(OperatorBase source, OperatorBase target)
	{
		this.source = source;
		this.target = target;
	}

	public bool IsTyped()
	{
		return RecordSetType != null;
	}

	public bool SourceTargetEquals(OperatorBase source, OperatorBase target)
	{
		if (object.Equals(source, this.source))
		{
			return object.Equals(target, this.target);
		}
		return false;
	}

	public bool Equals(Edge obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (object.Equals(obj.source, source))
		{
			return object.Equals(obj.target, target);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != typeof(Edge))
		{
			return false;
		}
		return Equals((Edge)obj);
	}

	public override int GetHashCode()
	{
		return (source.GetHashCode() * 397) ^ target.GetHashCode();
	}

	public override string ToString()
	{
		return $"<{source.Label},{target.Label}>";
	}
}
