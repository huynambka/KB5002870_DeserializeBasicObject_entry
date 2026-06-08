using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public class FieldDefinition
{
	[Tuple(TuplePosition = 0)]
	public string Name { get; set; }

	[Tuple(TuplePosition = 1)]
	public string TypeName { get; set; }

	[Tuple(TuplePosition = 2)]
	public bool CanBeNull { get; set; }

	internal FieldOccurrence AsOccurrence(PlugInStatus status, int pos)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		Uri uri = null;
		int num = TypeName.LastIndexOf(':');
		if (num >= 0)
		{
			uri = ((num < 2 || TypeName[0] != '{' || TypeName[num - 1] != '}') ? new Uri(TypeName.Substring(0, num)) : new Uri(TypeName.Substring(1, num - 2)));
		}
		ITypeDescriptor type;
		try
		{
			type = TypeRegistry.Singleton.GetType(uri, TypeName.Substring(num + 1));
		}
		catch (TypeNotFoundException)
		{
			status.AddError("Unrecognized type name: " + TypeName);
			status.Status = ValidationStatus.Error;
			return null;
		}
		return new FieldOccurrence(Name, type, pos, CanBeNull);
	}

	public FieldDefinition()
	{
	}

	public FieldDefinition(string name, string typeName, bool canBeNull)
	{
		Name = name;
		TypeName = typeName;
		CanBeNull = canBeNull;
	}

	public FieldDefinition(FieldOccurrence occurrence)
	{
		if (occurrence == null)
		{
			throw new ArgumentNullException("occurrence");
		}
		if (occurrence.Type == null)
		{
			throw new ArgumentException("Null occurrence type not allowed", "occurrence");
		}
		Name = occurrence.Name;
		TypeName = occurrence.Type.TypeName;
		CanBeNull = occurrence.CanBeNull;
	}

	public bool Equals(FieldDefinition other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (object.Equals(other.Name, Name) && object.Equals(other.TypeName, TypeName))
		{
			return other.CanBeNull.Equals(CanBeNull);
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
		if (obj.GetType() != typeof(FieldDefinition))
		{
			return false;
		}
		return Equals((FieldDefinition)obj);
	}

	public override int GetHashCode()
	{
		int num = ((Name != null) ? Name.GetHashCode() : 0);
		num = (num * 397) ^ ((TypeName != null) ? TypeName.GetHashCode() : 0);
		return (num * 397) ^ CanBeNull.GetHashCode();
	}
}
