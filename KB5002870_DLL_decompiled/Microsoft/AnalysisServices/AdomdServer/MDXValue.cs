using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Naming", "CA1705:LongAcronymsShouldBePascalCased")]
public sealed class MDXValue : IDisposable
{
	internal InternalObject m_mpMDValue;

	protected sealed void Finalize()
	{
		Dispose(in_fDestruction: true);
	}

	public static explicit operator MDXValue(decimal parameter)
	{
		return FromDecimal(parameter);
	}

	public static explicit operator MDXValue(DateTime parameter)
	{
		return FromDateTime(parameter);
	}

	public static explicit operator MDXValue([MarshalAs(UnmanagedType.U1)] bool parameter)
	{
		return FromBool(parameter);
	}

	public static explicit operator MDXValue(string parameter)
	{
		return FromString(parameter);
	}

	public static explicit operator MDXValue([MarshalAs(UnmanagedType.U2)] char parameter)
	{
		return FromChar(parameter);
	}

	public static explicit operator MDXValue(double parameter)
	{
		return FromDouble(parameter);
	}

	public static explicit operator MDXValue(float parameter)
	{
		return FromSingle(parameter);
	}

	public static explicit operator MDXValue(ulong parameter)
	{
		return FromUInt64(parameter);
	}

	public static explicit operator MDXValue(long parameter)
	{
		return FromInt64(parameter);
	}

	public static explicit operator MDXValue(uint parameter)
	{
		return FromUInt32(parameter);
	}

	public static explicit operator MDXValue(int parameter)
	{
		return FromInt32(parameter);
	}

	public static explicit operator MDXValue(ushort parameter)
	{
		return FromUInt16(parameter);
	}

	public static explicit operator MDXValue(short parameter)
	{
		return FromInt16(parameter);
	}

	public static explicit operator MDXValue(byte parameter)
	{
		return FromByte(parameter);
	}

	public static explicit operator MDXValue(sbyte parameter)
	{
		return FromSByte(parameter);
	}

	public static explicit operator MDXValue(Set parameter)
	{
		return FromSet(parameter);
	}

	public static explicit operator MDXValue(Tuple parameter)
	{
		return FromTuple(parameter);
	}

	public static explicit operator MDXValue(Member parameter)
	{
		return FromMember(parameter);
	}

	public static explicit operator MDXValue(Level parameter)
	{
		return FromLevel(parameter);
	}

	public static explicit operator MDXValue(Hierarchy parameter)
	{
		return FromHierarchy(parameter);
	}

	public static explicit operator decimal(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToDecimal();
	}

	public static explicit operator DateTime(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToDateTime();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static explicit operator bool(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToBool();
	}

	public static explicit operator string(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToString();
	}

	[return: MarshalAs(UnmanagedType.U2)]
	public static explicit operator char(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToChar();
	}

	public static explicit operator double(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToDouble();
	}

	public static explicit operator float(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToSingle();
	}

	public static explicit operator ulong(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToUInt64();
	}

	public static explicit operator long(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToInt64();
	}

	public static explicit operator uint(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToUInt32();
	}

	public static explicit operator int(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToInt32();
	}

	public static explicit operator ushort(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToUInt16();
	}

	public static explicit operator short(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToInt16();
	}

	public static explicit operator byte(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToByte();
	}

	public static explicit operator sbyte(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToSByte();
	}

	public static explicit operator Set(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToSet();
	}

	public static explicit operator Tuple(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToTuple();
	}

	public static explicit operator Member(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToMember();
	}

	public static explicit operator Level(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToLevel();
	}

	public static explicit operator Hierarchy(MDXValue mpMDXValue)
	{
		return mpMDXValue.ToHierarchy();
	}

	public static implicit operator MDXValue(decimal parameter)
	{
		return FromDecimal(parameter);
	}

	public static implicit operator MDXValue(DateTime parameter)
	{
		return FromDateTime(parameter);
	}

	public static implicit operator MDXValue([MarshalAs(UnmanagedType.U1)] bool parameter)
	{
		return FromBool(parameter);
	}

	public static implicit operator MDXValue(string parameter)
	{
		return FromString(parameter);
	}

	public static implicit operator MDXValue([MarshalAs(UnmanagedType.U2)] char parameter)
	{
		return FromChar(parameter);
	}

	public static implicit operator MDXValue(double parameter)
	{
		return FromDouble(parameter);
	}

	public static implicit operator MDXValue(float parameter)
	{
		return FromSingle(parameter);
	}

	public static implicit operator MDXValue(ulong parameter)
	{
		return FromUInt64(parameter);
	}

	public static implicit operator MDXValue(long parameter)
	{
		return FromInt64(parameter);
	}

	public static implicit operator MDXValue(uint parameter)
	{
		return FromUInt32(parameter);
	}

	public static implicit operator MDXValue(int parameter)
	{
		return FromInt32(parameter);
	}

	public static implicit operator MDXValue(ushort parameter)
	{
		return FromUInt16(parameter);
	}

	public static implicit operator MDXValue(short parameter)
	{
		return FromInt16(parameter);
	}

	public static implicit operator MDXValue(byte parameter)
	{
		return FromByte(parameter);
	}

	public static implicit operator MDXValue(sbyte parameter)
	{
		return FromSByte(parameter);
	}

	public static implicit operator MDXValue(Set parameter)
	{
		return FromSet(parameter);
	}

	public static implicit operator MDXValue(Tuple parameter)
	{
		return FromTuple(parameter);
	}

	public static implicit operator MDXValue(Member parameter)
	{
		return FromMember(parameter);
	}

	public static implicit operator MDXValue(Level parameter)
	{
		return FromLevel(parameter);
	}

	public static implicit operator MDXValue(Hierarchy parameter)
	{
		return FromHierarchy(parameter);
	}

	public Hierarchy ToHierarchy()
	{
		return ToRuntime(typeof(Hierarchy)) as Hierarchy;
	}

	public Level ToLevel()
	{
		return ToRuntime(typeof(Level)) as Level;
	}

	public Member ToMember()
	{
		return ToRuntime(typeof(Member)) as Member;
	}

	public Tuple ToTuple()
	{
		return ToRuntime(typeof(Tuple)) as Tuple;
	}

	public Set ToSet()
	{
		return ToRuntime(typeof(Set)) as Set;
	}

	public sbyte ToSByte()
	{
		object obj = ToRuntime(typeof(sbyte));
		return (sbyte)((obj is sbyte) ? obj : null);
	}

	public byte ToByte()
	{
		object obj = ToRuntime(typeof(byte));
		return (byte)((obj is byte) ? obj : null);
	}

	public short ToInt16()
	{
		object obj = ToRuntime(typeof(short));
		return (short)((obj is short) ? obj : null);
	}

	public ushort ToUInt16()
	{
		object obj = ToRuntime(typeof(ushort));
		return (ushort)((obj is ushort) ? obj : null);
	}

	public int ToInt32()
	{
		object obj = ToRuntime(typeof(int));
		return (int)((obj is int) ? obj : null);
	}

	public uint ToUInt32()
	{
		object obj = ToRuntime(typeof(uint));
		return (uint)((obj is uint) ? obj : null);
	}

	public long ToInt64()
	{
		object obj = ToRuntime(typeof(long));
		return (long)((obj is long) ? obj : null);
	}

	public ulong ToUInt64()
	{
		object obj = ToRuntime(typeof(ulong));
		return (ulong)((obj is ulong) ? obj : null);
	}

	public float ToSingle()
	{
		object obj = ToRuntime(typeof(float));
		return (float)((obj is float) ? obj : null);
	}

	public double ToDouble()
	{
		object obj = ToRuntime(typeof(double));
		return (double)((obj is double) ? obj : null);
	}

	[return: MarshalAs(UnmanagedType.U2)]
	public char ToChar()
	{
		object obj = ToRuntime(typeof(char));
		return (char)((obj is char) ? obj : null);
	}

	public sealed override string ToString()
	{
		return ToRuntime(typeof(string)) as string;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ToBool()
	{
		object obj = ToRuntime(typeof(bool));
		return (bool)((obj is bool) ? obj : null);
	}

	public DateTime ToDateTime()
	{
		object obj = ToRuntime(typeof(DateTime));
		return (DateTime)((obj is DateTime) ? obj : null);
	}

	public decimal ToDecimal()
	{
		object obj = ToRuntime(typeof(decimal));
		return (decimal)((obj is decimal) ? obj : null);
	}

	public static MDXValue FromHierarchy(Hierarchy parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromLevel(Level parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromMember(Member parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromTuple(Tuple parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromSet(Set parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromSByte(sbyte parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromByte(byte parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromInt16(short parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromUInt16(ushort parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromInt32(int parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromUInt32(uint parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromInt64(long parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromUInt64(ulong parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromSingle(float parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromDouble(double parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromChar([MarshalAs(UnmanagedType.U2)] char parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromString(string parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromBool([MarshalAs(UnmanagedType.U1)] bool parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromDateTime(DateTime parameter)
	{
		return FromRuntime(parameter);
	}

	public static MDXValue FromDecimal(decimal parameter)
	{
		return FromRuntime(parameter);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool in_fDestruction)
	{
		if (!in_fDestruction)
		{
			InternalObject mpMDValue = m_mpMDValue;
			if (null != mpMDValue)
			{
				mpMDValue.Dispose(fDestruction: false);
				m_mpMDValue = null;
			}
		}
	}

	public sealed void Dispose()
	{
		Dispose(in_fDestruction: false);
	}

	internal unsafe MDXValue(MDValue* in_pValue)
	{
		m_mpMDValue = new InternalObject((global::IUnknown*)in_pValue);
	}

	internal unsafe object ToRuntime(Type in_pType)
	{
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		object result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
			try
			{
				m_mpMDValue.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
				result = PXMGDOMUtils.ConvertValueToRuntime(ptr, in_pType, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002EPEAVMDValue_0040_0040((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		return result;
	}

	internal unsafe static MDXValue FromRuntime(object parameter)
	{
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		MDXValue result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
			try
			{
				PXMGDOMUtils.ConvertRuntimeToValue(ptr, parameter, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
				result = new MDXValue(global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002EPEAVMDValue_0040_0040((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		return result;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
