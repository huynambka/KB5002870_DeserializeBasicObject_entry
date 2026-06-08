using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdParameter : MarshalByRefObject, IDbDataParameter, IDataParameter, ICloneable
{
	private AdomdParameterCollection parent;

	private string parameterName;

	private object parameterValue;

	public DbType DbType
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public ParameterDirection Direction
	{
		get
		{
			return ParameterDirection.Input;
		}
		set
		{
			if (ParameterDirection.Input != value)
			{
				throw new NotSupportedException();
			}
		}
	}

	public bool IsNullable
	{
		get
		{
			return false;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public string ParameterName
	{
		get
		{
			if (parameterName == null)
			{
				return string.Empty;
			}
			return parameterName;
		}
		set
		{
			if (parameterName != value)
			{
				parameterName = value;
			}
		}
	}

	internal AdomdParameterCollection Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
		}
	}

	public string SourceColumn
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public DataRowVersion SourceVersion
	{
		get
		{
			return DataRowVersion.Current;
		}
		set
		{
			if (value != DataRowVersion.Current)
			{
				throw new NotSupportedException();
			}
		}
	}

	public object Value
	{
		get
		{
			return parameterValue;
		}
		set
		{
			CheckParameterValueType(value, "value");
			parameterValue = value;
		}
	}

	public byte Precision
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public byte Scale
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public int Size
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public AdomdParameter()
	{
	}

	public AdomdParameter(string parameterName, object value)
	{
		CheckParameterValueType(value, "value");
		this.parameterName = parameterName;
		parameterValue = value;
	}

	public override string ToString()
	{
		return ParameterName;
	}

	public AdomdParameter Clone()
	{
		return new AdomdParameter(parameterName, parameterValue);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	private void CheckParameterValueType(object value, string argumentName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(argumentName);
		}
		Type type = value.GetType();
		if (!XmlaClient.IsTypeSupportedForParameters(type))
		{
			throw new ArgumentException(SR.ArgumentErrorUnsupportedParameterType(type.FullName), argumentName);
		}
	}
}
