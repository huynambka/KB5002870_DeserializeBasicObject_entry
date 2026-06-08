using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class AdomdParameter : MarshalByRefObject, IDbDataParameter, ICloneable
{
	internal string parameterName;

	internal object parameterValue;

	public sealed override int Size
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

	public sealed override byte Precision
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

	public sealed override byte Scale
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

	public sealed override object Value
	{
		get
		{
			return parameterValue;
		}
		set
		{
			parameterValue = value;
		}
	}

	public sealed override DataRowVersion SourceVersion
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

	public sealed override string SourceColumn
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

	public sealed override string ParameterName
	{
		get
		{
			string text = parameterName;
			return (null == text) ? string.Empty : text;
		}
		set
		{
			if ((object)value != parameterName)
			{
				parameterName = value;
			}
		}
	}

	public sealed override bool IsNullable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return false;
		}
	}

	public sealed override ParameterDirection Direction
	{
		get
		{
			return ParameterDirection.Input;
		}
		set
		{
			if (value != ParameterDirection.Input)
			{
				throw new NotSupportedException();
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1706:ShortAcronymsShouldBeUppercase")]
	public sealed override DbType DbType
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

	public AdomdParameter(string parameterName, object value)
	{
		this.parameterName = parameterName;
		parameterValue = value;
	}

	public AdomdParameter()
	{
		parameterName = null;
		parameterValue = null;
	}

	public sealed override string ToString()
	{
		return parameterName;
	}

	public AdomdParameter Clone()
	{
		return new AdomdParameter(parameterName, parameterValue);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}
}
