using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningValue
{
	[SuppressMessage("Microsoft.Design", "CA1051:DoNotDeclareVisibleInstanceFields")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
	protected internal MiningValueType m_valueType;

	[SuppressMessage("Microsoft.Design", "CA1051:DoNotDeclareVisibleInstanceFields")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
	protected internal object m_value;

	[SuppressMessage("Microsoft.Design", "CA1051:DoNotDeclareVisibleInstanceFields")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
	protected internal uint m_index;

	[SuppressMessage("Microsoft.Design", "CA1051:DoNotDeclareVisibleInstanceFields")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
	protected internal object m_discretizedMid;

	[SuppressMessage("Microsoft.Design", "CA1051:DoNotDeclareVisibleInstanceFields")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
	protected internal object m_discretizedMin;

	[SuppressMessage("Microsoft.Design", "CA1051:DoNotDeclareVisibleInstanceFields")]
	[SuppressMessage("Microsoft.Naming", "CA1707:IdentifiersShouldNotContainUnderscores")]
	protected internal object m_discretizedMax;

	public object DiscretizedMax
	{
		get
		{
			MiningValueType valueType = m_valueType;
			if (valueType != MiningValueType.Discretized)
			{
				throw new InvalidDataException(valueType.ToString());
			}
			return m_discretizedMax;
		}
	}

	public object DiscretizedMin
	{
		get
		{
			MiningValueType valueType = m_valueType;
			if (valueType != MiningValueType.Discretized)
			{
				throw new InvalidDataException(valueType.ToString());
			}
			return m_discretizedMin;
		}
	}

	public object DiscretizedMid
	{
		get
		{
			MiningValueType valueType = m_valueType;
			if (valueType != MiningValueType.Discretized)
			{
				throw new InvalidDataException(valueType.ToString());
			}
			return m_discretizedMid;
		}
	}

	public uint Index => m_index;

	public object Value => m_value;

	public MiningValueType ValueType => m_valueType;

	protected internal MiningValue()
	{
		m_valueType = MiningValueType.PreRenderedString;
		m_discretizedMid = null;
		m_discretizedMin = null;
		m_discretizedMax = null;
	}

	public sealed override string ToString()
	{
		if (m_value != null)
		{
			return Convert.ToString(m_value, Context.ClientCultureInfo);
		}
		return string.Empty;
	}

	[SuppressMessage("Microsoft.Security", "CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
	public unsafe double GetAsDouble()
	{
		//IL_0009: Expected I8, but got I
		//IL_00f1: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_00b2: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_0059->IL0059: Incompatible stack types: I8 vs Ref
		//IL_0088->IL0088: Incompatible stack types: I8 vs Ref
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		double result = double.NaN;
		object obj = m_value;
		if (m_valueType == MiningValueType.Discretized)
		{
			object discretizedMid = m_discretizedMid;
			if (discretizedMid != null)
			{
				obj = discretizedMid;
			}
		}
		if (obj != null)
		{
			if (typeof(DateTime).IsInstanceOfType(obj))
			{
				result = (obj is DateTime ? ref (DateTime)obj : ref *(DateTime*)null).ToOADate();
			}
			else if (typeof(double).IsInstanceOfType(obj))
			{
				result = (obj is double ? ref (double)obj : ref *(double*)null);
			}
			else
			{
				try
				{
					result = Convert.ToDouble(obj, CultureInfo.InvariantCulture);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					uint exceptionCode = (uint)Marshal.GetExceptionCode();
					return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
				}).Invoke())
				{
					uint num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							result = double.NaN;
							goto end_IL_00c4;
						}
						catch when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
							return (byte)num2 != 0;
						}).Invoke())
						{
						}
						if (num2 != 0)
						{
							throw;
						}
						end_IL_00c4:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
					}
				}
			}
		}
		return result;
	}
}
