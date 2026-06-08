using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class ParameterizedDataType : DataType, IEquatable<ParameterizedDataType>
{
	private List<string> _parameters = new List<string>();

	public IEnumerable<string> Parameters => _parameters;

	public ParameterizedDataType(string datatypeName, int maxLength)
		: this(datatypeName)
	{
		_parameters.Add(Convert.ToString(maxLength));
	}

	public ParameterizedDataType(string datatypeName, int precision, int scale)
		: this(datatypeName)
	{
		_parameters.Add(Convert.ToString(precision));
		_parameters.Add(Convert.ToString(scale));
	}

	public ParameterizedDataType(string datatypeName)
		: base(datatypeName)
	{
	}

	public ParameterizedDataType(IParameterizedDataType parameterizedDataType)
		: base(parameterizedDataType)
	{
		if (parameterizedDataType.Parameters != null)
		{
			_parameters.AddRange(parameterizedDataType.Parameters.Select((string p) => (!p.Equals("max", StringComparison.OrdinalIgnoreCase)) ? p : "-1"));
		}
	}

	public bool Equals(ParameterizedDataType other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (!Parameters.SequenceEqual(other.Parameters))
		{
			return false;
		}
		return Equals((DataType)other);
	}

	public override bool Equals(object obj)
	{
		ParameterizedDataType other = obj as ParameterizedDataType;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int num = base.GetHashCode();
		foreach (string parameter in Parameters)
		{
			num <<= 1;
			num ^= parameter.GetHashCode();
		}
		return num;
	}
}
