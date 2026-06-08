using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class LazyUpdatePacket : IEquatable<LazyUpdatePacket>
{
	private readonly SandboxUpdateOptions sandboxUpdateOptions;

	private readonly DataModelingSandbox.OperationType operationType;

	private readonly DataModelingSandbox.OperationCancellability operationCancellability;

	private readonly MajorObject[] contextObject;

	internal MajorObject[] CurrentEntities => contextObject;

	internal SandboxUpdateOptions RequiredSandboxUpdateOptions => sandboxUpdateOptions;

	internal DataModelingSandbox.OperationType OperationType => operationType;

	internal DataModelingSandbox.OperationCancellability Cancellability => operationCancellability;

	private LazyUpdatePacket(MajorObject[] updateObject, SandboxUpdateOptions updateOptions, DataModelingSandbox.OperationType operation, DataModelingSandbox.OperationCancellability cancellability)
	{
		contextObject = updateObject;
		sandboxUpdateOptions = updateOptions;
		operationType = operation;
		operationCancellability = cancellability;
	}

	internal static LazyUpdatePacket CreateInstance(MajorObject[] updateObject, SandboxUpdateOptions updateOptions, DataModelingSandbox.OperationType operation, DataModelingSandbox.OperationCancellability cancellability)
	{
		if (updateObject == null || updateObject.Length < 1)
		{
			throw new InvalidOperationException();
		}
		return new LazyUpdatePacket(updateObject, updateOptions, operation, cancellability);
	}

	public bool Equals(LazyUpdatePacket rValue)
	{
		if (object.ReferenceEquals(rValue, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, rValue))
		{
			return true;
		}
		if (rValue.CurrentEntities.Length != CurrentEntities.Length)
		{
			return false;
		}
		for (int i = 0; i < CurrentEntities.Length; i++)
		{
			if (CurrentEntities[i] != rValue.CurrentEntities[i])
			{
				return false;
			}
		}
		if (RequiredSandboxUpdateOptions == rValue.RequiredSandboxUpdateOptions && OperationType == rValue.OperationType && Cancellability == rValue.Cancellability)
		{
			return true;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		LazyUpdatePacket rValue = obj as LazyUpdatePacket;
		return Equals(rValue);
	}

	public override int GetHashCode()
	{
		int num = ((object)CurrentEntities[0]).GetHashCode();
		for (int i = 1; i < CurrentEntities.Length; i++)
		{
			num ^= ((object)CurrentEntities[i]).GetHashCode();
		}
		return num ^ RequiredSandboxUpdateOptions.GetHashCode() ^ OperationType.GetHashCode() ^ Cancellability.GetHashCode();
	}

	public static bool operator ==(LazyUpdatePacket lhs, LazyUpdatePacket rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(LazyUpdatePacket lhs, LazyUpdatePacket rhs)
	{
		return !lhs.Equals(rhs);
	}
}
