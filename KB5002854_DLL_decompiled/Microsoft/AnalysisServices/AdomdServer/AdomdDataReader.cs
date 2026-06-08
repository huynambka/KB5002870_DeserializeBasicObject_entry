using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix")]
public sealed class AdomdDataReader : MarshalByRefObject, IDataReader, IDisposable, IDataRecord, IEnumerable
{
	public class Enumerator : IEnumerator
	{
		internal DbEnumerator enumerator;

		public virtual IDataRecord Current => enumerator.Current as IDataRecord;

		internal Enumerator(AdomdDataReader dataReader)
		{
			enumerator = new DbEnumerator(dataReader as IDataReader, closeReader: true);
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public virtual bool MoveNext()
		{
			return enumerator.MoveNext();
		}

		public virtual void Reset()
		{
			enumerator.Reset();
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return Current;
		}
	}

	internal InternalObject m_pRowset;

	private AdomdReaderSchemaInfo mp_schemaInfo;

	private int m_nLevel;

	private bool m_fClosed;

	private int m_nLineCount;

	public sealed override int RecordsAffected => 0;

	public sealed override bool IsClosed
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fClosed;
		}
	}

	public sealed override int Depth => m_nLevel;

	public sealed override object this[string A_0]
	{
		get
		{
			int ordinal = GetOrdinal(A_0);
			return GetValue(ordinal);
		}
	}

	public sealed override object this[int A_0] => GetValue(A_0);

	public unsafe sealed override int FieldCount
	{
		get
		{
			//Discarded unreachable code: IL_0083
			//IL_0058: Expected I, but got I8
			CheckClosed();
			long num = 0L;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDRowsetWrapper_003E pFComPtr_003CMDRowsetWrapper_003E);
			global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bctor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
			int result;
			try
			{
				m_pRowset.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_0026((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)));
				if (global::_003CModule_003E.MDRowsetWrapper_002EGetRowset((MDRowsetWrapper*)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E))) != null)
				{
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					PCRowset* ptr = global::_003CModule_003E.MDRowsetWrapper_002EGetRowset((MDRowsetWrapper*)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)ptr + 424)))((nint)ptr, &num);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
				}
				result = (int)num;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
			return result;
		}
	}

	protected sealed void Finalize()
	{
		try
		{
			Dispose(fDestruction: true);
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Finalize();
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		InternalObject pRowset = m_pRowset;
		if (null != pRowset)
		{
			pRowset.Dispose(fDestruction);
			m_pRowset = null;
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe sealed bool GetBoolean(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(bool), CultureInfo.InvariantCulture);
		return obj is bool ? ref (bool)obj : ref *(bool*)null;
	}

	public unsafe sealed byte GetByte(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(byte), CultureInfo.InvariantCulture);
		return obj is byte ? ref (byte)obj : ref *(byte*)null;
	}

	public sealed long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		throw new NotSupportedException();
	}

	[return: MarshalAs(UnmanagedType.U2)]
	public unsafe sealed char GetChar(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(char), CultureInfo.InvariantCulture);
		return obj is char ? ref (char)obj : ref *(char*)null;
	}

	public sealed long GetChars(int i, long fieldOffset, char[] buffer, int bufferoffset, int length)
	{
		throw new NotSupportedException();
	}

	public sealed IDataReader GetData(int i)
	{
		return InternalGetValue(i) as IDataReader;
	}

	public sealed string GetDataTypeName(int i)
	{
		CheckClosed();
		return GetFieldType(i)?.ToString();
	}

	public unsafe sealed DateTime GetDateTime(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(DateTime), CultureInfo.InvariantCulture);
		return obj is DateTime ? ref (DateTime)obj : ref *(DateTime*)null;
	}

	public unsafe sealed decimal GetDecimal(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(decimal), CultureInfo.InvariantCulture);
		return obj is decimal ? ref (decimal)obj : ref *(decimal*)null;
	}

	public unsafe sealed double GetDouble(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(double), CultureInfo.InvariantCulture);
		return obj is double ? ref (double)obj : ref *(double*)null;
	}

	public unsafe sealed Type GetFieldType(int i)
	{
		CheckClosed();
		CheckColumnOrdinal(i);
		CheckSchemaInfo();
		if (i > mp_schemaInfo.mp_schemaTable.Rows.Count)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_08FKPOPNNI_0040nOrdinal_003F_0024AA_0040)));
		}
		return mp_schemaInfo.mp_schemaTable.Rows[i][5] as Type;
	}

	public unsafe sealed float GetFloat(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(float), CultureInfo.InvariantCulture);
		return obj is float ? ref (float)obj : ref *(float*)null;
	}

	public unsafe sealed Guid GetGuid(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(Guid), CultureInfo.InvariantCulture);
		return obj is Guid ? ref (Guid)obj : ref *(Guid*)null;
	}

	public unsafe sealed short GetInt16(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(short), CultureInfo.InvariantCulture);
		return obj is short ? ref (short)obj : ref *(short*)null;
	}

	public unsafe sealed int GetInt32(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(int), CultureInfo.InvariantCulture);
		return obj is int ? ref (int)obj : ref *(int*)null;
	}

	public unsafe sealed long GetInt64(int i)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(i), typeof(long), CultureInfo.InvariantCulture);
		return obj is long ? ref (long)obj : ref *(long*)null;
	}

	public unsafe sealed string GetName(int i)
	{
		CheckClosed();
		CheckColumnOrdinal(i);
		CheckSchemaInfo();
		if (i > mp_schemaInfo.mp_schemaTable.Rows.Count)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_08FKPOPNNI_0040nOrdinal_003F_0024AA_0040)));
		}
		return mp_schemaInfo.mp_schemaTable.Rows[i][0] as string;
	}

	public unsafe sealed int GetOrdinal(string A_0)
	{
		//IL_007d->IL007d: Incompatible stack types: I8 vs Ref
		CheckClosed();
		CheckSchemaInfo();
		int count = mp_schemaInfo.mp_schemaTable.Rows.Count;
		int num = 0;
		if (0 < count)
		{
			do
			{
				DataRow dataRow = mp_schemaInfo.mp_schemaTable.Rows[num];
				string strA = dataRow[0] as string;
				if (0 != string.Compare(strA, A_0, StringComparison.Ordinal))
				{
					num++;
					continue;
				}
				object obj = dataRow[1];
				return obj is int ? ref (int)obj : ref *(int*)null;
			}
			while (num < count);
		}
		throw new IndexOutOfRangeException(A_0);
	}

	public sealed string GetString(int i)
	{
		return InternalGetValue(i).ToString();
	}

	public unsafe TimeSpan GetTimeSpan(int index)
	{
		//IL_002e->IL002e: Incompatible stack types: I8 vs Ref
		object obj = Convert.ChangeType(InternalGetValue(index), typeof(TimeSpan), CultureInfo.InvariantCulture);
		return obj is TimeSpan ? ref (TimeSpan)obj : ref *(TimeSpan*)null;
	}

	public sealed object GetValue(int i)
	{
		return InternalGetValue(i);
	}

	public sealed int GetValues(object[] A_0)
	{
		int length = A_0.Length;
		int num = ((length >= FieldCount) ? FieldCount : length);
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				A_0[num2] = GetValue(num2);
				num2++;
			}
			while (num2 < num);
		}
		return num;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe sealed bool IsDBNull(int i)
	{
		//Discarded unreachable code: IL_017a
		//IL_004d: Expected I, but got I8
		//IL_006e: Expected I, but got I8
		//IL_00a9: Expected I, but got I8
		//IL_0109: Expected I, but got I8
		CheckClosed();
		CheckColumnOrdinal(i);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDRowsetWrapper_003E pFComPtr_003CMDRowsetWrapper_003E);
		global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bctor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
		bool result;
		try
		{
			m_pRowset.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_0026((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E);
			global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E);
			try
			{
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_003D(&pFComPtr_003CPCRowset_003E, global::_003CModule_003E.MDRowsetWrapper_002EGetRowset((MDRowsetWrapper*)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E))));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				PFDBColumnInfo* ptr = null;
				_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
				long num = i;
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFDBColumnInfo**, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, num, &ptr);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				if (*(int*)((ulong)(nint)ptr + 8uL) == 136)
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out void* ptr4);
					int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, void**, int>)(*(ulong*)(*(long*)ptr3 + 544)))((nint)ptr3, num, &ptr4);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount);
					}
					int num4 = (((nint)ptr4 == -1L || ptr4 == null) ? 1 : 0);
					result = (byte)num4 != 0;
				}
				else
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						global::_003CModule_003E.PFVariantBase_002EInit((PFVariantBase*)(&pFVariant));
						_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 536)))((nint)ptr5, num, &pFVariant);
						if (num5 < 0)
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						int num6 = ((global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)) || global::_003CModule_003E.PFVariantBase_002EIsEmpty((PFVariantBase*)(&pFVariant))) ? 1 : 0);
						result = (byte)num6 != 0;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
		return result;
	}

	public AdomdDataReader GetDataReader(int index)
	{
		return InternalGetValue(index) as AdomdDataReader;
	}

	public sealed void Close()
	{
		InternalObject pRowset = m_pRowset;
		if (null != pRowset)
		{
			pRowset.Dispose(fDestruction: false);
			m_pRowset = null;
		}
		m_fClosed = true;
	}

	public sealed DataTable GetSchemaTable()
	{
		CheckClosed();
		return mp_schemaInfo.mp_schemaTable;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public sealed bool NextResult()
	{
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe sealed bool Read()
	{
		//Discarded unreachable code: IL_00fe
		//IL_009a: Expected I, but got I8
		CheckClosed();
		if (m_nLineCount % 100 == 0)
		{
			Context.CheckCancelled();
		}
		m_nLineCount++;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDRowsetWrapper_003E pFComPtr_003CMDRowsetWrapper_003E);
		byte result;
		if (m_pRowset != null)
		{
			global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bctor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E);
			try
			{
				m_pRowset.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_0026((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)));
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E);
				try
				{
					if (global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002EPEAVMDRowsetWrapper_0040_0040((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)) != null)
					{
						global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_003D(&pFComPtr_003CPCRowset_003E, global::_003CModule_003E.MDRowsetWrapper_002EGetRowset((MDRowsetWrapper*)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E))));
						if (global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002EPEAVPCRowset_0040_0040((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E)) != null)
						{
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 448)))((nint)intPtr);
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							result = ((num == 0) ? ((byte)1) : ((byte)0));
							goto IL_00bd;
						}
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
					throw;
				}
				goto end_IL_0037;
				IL_00bd:
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
				goto IL_00d4;
				end_IL_0037:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
				throw;
			}
			try
			{
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
		}
		return false;
		IL_00d4:
		global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
		return result != 0;
	}

	public sealed IEnumerator GetEnumerator()
	{
		CheckClosed();
		return new Enumerator(this);
	}

	internal unsafe AdomdDataReader(MDRowsetWrapper* in_pRowset, int in_nLevel)
	{
		//IL_0045: Expected I, but got I8
		m_nLevel = in_nLevel;
		m_fClosed = false;
		(m_pRowset = new InternalObject()).SetObjectPtr((global::IUnknown*)in_pRowset);
		if (global::_003CModule_003E.MDRowsetWrapper_002EGetRowset(in_pRowset) != null)
		{
			PCRowset* intPtr = global::_003CModule_003E.MDRowsetWrapper_002EGetRowset(in_pRowset);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
		}
		mp_schemaInfo = null;
		m_nLineCount = 0;
		if (m_nLevel == 1)
		{
			BuildSchemaInfo();
		}
	}

	internal unsafe object InternalGetValue(int A_0)
	{
		//Discarded unreachable code: IL_02b1
		//IL_004d: Expected I, but got I8
		//IL_006e: Expected I, but got I8
		//IL_00ac: Expected I, but got I8
		//IL_023a: Expected I, but got I8
		//IL_00e7: Expected I, but got I8
		//IL_0114: Expected I, but got I8
		//IL_014e: Expected I, but got I8
		CheckClosed();
		CheckColumnOrdinal(A_0);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDRowsetWrapper_003E pFComPtr_003CMDRowsetWrapper_003E);
		global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bctor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
		object result;
		try
		{
			m_pRowset.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_0026((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E);
			global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E);
			try
			{
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_003D(&pFComPtr_003CPCRowset_003E, global::_003CModule_003E.MDRowsetWrapper_002EGetRowset((MDRowsetWrapper*)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E))));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				PFDBColumnInfo* ptr = null;
				_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
				long num = A_0;
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFDBColumnInfo**, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, num, &ptr);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				if (*(int*)((ulong)(nint)ptr + 8uL) == 136)
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out void* ptr4);
					int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, void**, int>)(*(ulong*)(*(long*)ptr3 + 544)))((nint)ptr3, num, &ptr4);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E2);
					global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E2);
					try
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
						int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PCRowset**, int>)(*(ulong*)(*(long*)ptr5 + 576)))((nint)ptr5, num, global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_0026((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E2)));
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E2));
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, int>)(*(ulong*)(*(long*)ptr6 + 552)))((nint)ptr6, ptr4);
						if (num5 < 0)
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDRowsetWrapper_003E pFComPtr_003CMDRowsetWrapper_003E2);
						global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bctor_007D(&pFComPtr_003CMDRowsetWrapper_003E2);
						try
						{
							_PFNoAddRefReleaseOnPFComPtr_003CMDRowsetWrapper_003E* ptr7 = global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E));
							int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDRowsetWrapper**, int>)(*(ulong*)(*(long*)ptr7 + 424)))((nint)ptr7, global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_0026((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E2)));
							if (num6 < 0)
							{
								throw new AdomdException(num6, revertToErrorCount);
							}
							int num7 = global::_003CModule_003E.MDRowsetWrapper_002ESetRowset((MDRowsetWrapper*)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E2)), global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002EPEAVPCRowset_0040_0040((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E2)));
							if (num7 < 0)
							{
								throw new AdomdException(num7, revertToErrorCount);
							}
							AdomdDataReader adomdDataReader = new AdomdDataReader(global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002EPEAVMDRowsetWrapper_0040_0040((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E2)), m_nLevel + 1);
							AdomdReaderSchemaInfo adomdReaderSchemaInfo = mp_schemaInfo.m_arChildren[A_0];
							if (adomdReaderSchemaInfo != null)
							{
								adomdDataReader.SetSchemaInfo(adomdReaderSchemaInfo);
							}
							else
							{
								mp_schemaInfo.m_arChildren[A_0] = adomdDataReader.GetSchemaInfo();
							}
							result = adomdDataReader;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E2);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E2);
				}
				else
				{
					MDContext* ptr8 = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr8);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
						global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
						try
						{
							global::_003CModule_003E.PFVariantBase_002EInit((PFVariantBase*)(&pFVariant));
							_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr9 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
							int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr9 + 536)))((nint)ptr9, num, &pFVariant);
							if (num8 < 0)
							{
								throw new AdomdException(num8, revertToErrorCount);
							}
							result = PXMGDOMUtils.ConvertVariantToRuntime(ptr8, &pFVariant);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
							throw;
						}
						global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
						throw;
					}
					global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
		return result;
	}

	internal AdomdReaderSchemaInfo GetSchemaInfo()
	{
		if (mp_schemaInfo == null)
		{
			BuildSchemaInfo();
		}
		return mp_schemaInfo;
	}

	internal void SetSchemaInfo(AdomdReaderSchemaInfo A_0)
	{
		mp_schemaInfo = A_0;
	}

	private unsafe static DataTable CreateSchemaTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040HHJCFDBG_0040_003F_0024AAC_003F_0024AAo_003F_0024AAl_003F_0024AAu_003F_0024AAm_003F_0024AAn_003F_0024AAN_003F_0024AAa_003F_0024AAm_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(string));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BM_0040KINMHHJD_0040_003F_0024AAC_003F_0024AAo_003F_0024AAl_003F_0024AAu_003F_0024AAm_003F_0024AAn_003F_0024AAO_003F_0024AAr_003F_0024AAd_003F_0024AAi_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F_0024AA_0040)), typeof(int));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040GIPEHANI_0040_003F_0024AAC_003F_0024AAo_003F_0024AAl_003F_0024AAu_003F_0024AAm_003F_0024AAn_003F_0024AAS_003F_0024AAi_003F_0024AAz_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(int));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CC_0040GFAIPPMP_0040_003F_0024AAN_003F_0024AAu_003F_0024AAm_003F_0024AAe_003F_0024AAr_003F_0024AAi_003F_0024AAc_003F_0024AAP_003F_0024AAr_003F_0024AAe_003F_0024AAc_003F_0024AAi_003F_0024AAs_003F_0024AAi_003F_0024AAo_003F_0024AAn_003F_0024AA_003F_0024AA_0040)), typeof(short));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BK_0040MDGJJPHF_0040_003F_0024AAN_003F_0024AAu_003F_0024AAm_003F_0024AAe_003F_0024AAr_003F_0024AAi_003F_0024AAc_003F_0024AAS_003F_0024AAc_003F_0024AAa_003F_0024AAl_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(short));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BC_0040PKOGDBIC_0040_003F_0024AAD_003F_0024AAa_003F_0024AAt_003F_0024AAa_003F_0024AAT_003F_0024AAy_003F_0024AAp_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(Type));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BK_0040KDOGOMCJ_0040_003F_0024AAP_003F_0024AAr_003F_0024AAo_003F_0024AAv_003F_0024AAi_003F_0024AAd_003F_0024AAe_003F_0024AAr_003F_0024AAT_003F_0024AAy_003F_0024AAp_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(int));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1O_0040ILDNCJCE_0040_003F_0024AAI_003F_0024AAs_003F_0024AAL_003F_0024AAo_003F_0024AAn_003F_0024AAg_003F_0024AA_003F_0024AA_0040)), typeof(bool));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040HNKFDKBD_0040_003F_0024AAA_003F_0024AAl_003F_0024AAl_003F_0024AAo_003F_0024AAw_003F_0024AAD_003F_0024AAB_003F_0024AAN_003F_0024AAu_003F_0024AAl_003F_0024AAl_003F_0024AA_003F_0024AA_0040)), typeof(bool));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040HICNNJDL_0040_003F_0024AAI_003F_0024AAs_003F_0024AAR_003F_0024AAe_003F_0024AAa_003F_0024AAd_003F_0024AAO_003F_0024AAn_003F_0024AAl_003F_0024AAy_003F_0024AA_003F_0024AA_0040)), typeof(bool));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BK_0040EEPACGBC_0040_003F_0024AAI_003F_0024AAs_003F_0024AAR_003F_0024AAo_003F_0024AAw_003F_0024AAV_003F_0024AAe_003F_0024AAr_003F_0024AAs_003F_0024AAi_003F_0024AAo_003F_0024AAn_003F_0024AA_003F_0024AA_0040)), typeof(bool));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BC_0040FEBAGAMF_0040_003F_0024AAI_003F_0024AAs_003F_0024AAU_003F_0024AAn_003F_0024AAi_003F_0024AAq_003F_0024AAu_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(bool));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040NKNECJAF_0040_003F_0024AAI_003F_0024AAs_003F_0024AAK_003F_0024AAe_003F_0024AAy_003F_0024AAC_003F_0024AAo_003F_0024AAl_003F_0024AAu_003F_0024AAm_003F_0024AAn_003F_0024AA_003F_0024AA_0040)), typeof(bool));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CA_0040KOFCEHAI_0040_003F_0024AAI_003F_0024AAs_003F_0024AAA_003F_0024AAu_003F_0024AAt_003F_0024AAo_003F_0024AAI_003F_0024AAn_003F_0024AAc_003F_0024AAr_003F_0024AAe_003F_0024AAm_003F_0024AAe_003F_0024AAn_003F_0024AAt_003F_0024AA_003F_0024AA_0040)), typeof(bool));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BO_0040CDDDGKAB_0040_003F_0024AAB_003F_0024AAa_003F_0024AAs_003F_0024AAe_003F_0024AAS_003F_0024AAc_003F_0024AAh_003F_0024AAe_003F_0024AAm_003F_0024AAa_003F_0024AAN_003F_0024AAa_003F_0024AAm_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(string));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CA_0040DECGIAHH_0040_003F_0024AAB_003F_0024AAa_003F_0024AAs_003F_0024AAe_003F_0024AAC_003F_0024AAa_003F_0024AAt_003F_0024AAa_003F_0024AAl_003F_0024AAo_003F_0024AAg_003F_0024AAN_003F_0024AAa_003F_0024AAm_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(string));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BM_0040FEHMGPNH_0040_003F_0024AAB_003F_0024AAa_003F_0024AAs_003F_0024AAe_003F_0024AAT_003F_0024AAa_003F_0024AAb_003F_0024AAl_003F_0024AAe_003F_0024AAN_003F_0024AAa_003F_0024AAm_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(string));
		dataTable.Columns.Add(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BO_0040MGOJGLEC_0040_003F_0024AAB_003F_0024AAa_003F_0024AAs_003F_0024AAe_003F_0024AAC_003F_0024AAo_003F_0024AAl_003F_0024AAu_003F_0024AAm_003F_0024AAn_003F_0024AAN_003F_0024AAa_003F_0024AAm_003F_0024AAe_003F_0024AA_003F_0024AA_0040)), typeof(string));
		return dataTable;
	}

	private unsafe void BuildSchemaInfo()
	{
		//IL_008b: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00d3: Expected I, but got I8
		//IL_00f5: Expected I, but got I8
		int fieldCount = FieldCount;
		mp_schemaInfo = new AdomdReaderSchemaInfo(fieldCount);
		mp_schemaInfo.mp_schemaTable = CreateSchemaTable();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDRowsetWrapper_003E pFComPtr_003CMDRowsetWrapper_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E);
		if (fieldCount > 0)
		{
			global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bctor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
			try
			{
				m_pRowset.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_0026((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)));
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E);
				try
				{
					global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_003D(&pFComPtr_003CPCRowset_003E, global::_003CModule_003E.MDRowsetWrapper_002EGetRowset((MDRowsetWrapper*)global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002D_003E((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E))));
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					long num = 0L;
					_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)ptr + 424)))((nint)ptr, &num);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					object[] array = new object[18];
					long num3 = 0L;
					if (0 < num)
					{
						do
						{
							PFDBColumnInfo* ptr2 = null;
							_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
							int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFDBColumnInfo**, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, num3, &ptr2);
							if (num4 >= 0)
							{
								int num5 = 0;
								do
								{
									array[num5] = null;
									num5++;
								}
								while (num5 < 18);
								array[0] = new string((char*)(*(ulong*)ptr2));
								array[1] = *(long*)((ulong)(nint)ptr2 + 16uL);
								array[2] = *(long*)((ulong)(nint)ptr2 + 24uL);
								array[3] = 0;
								array[4] = 0;
								int num6 = *(int*)((ulong)(nint)ptr2 + 8uL);
								Type type = ((136 != num6) ? global::_003CModule_003E._003FMapToRuntimeType_0040PCManagedDSV_0040_0040_0024_0024FSMPE_0024AAVType_0040System_0040_0040W4PF_DBTYPE_0040_0040_0040Z(num6) : typeof(IDataReader));
								array[5] = type;
								int num7 = *(int*)((ulong)(nint)ptr2 + 8uL);
								array[6] = num7;
								bool flag = (byte)((uint)(byte)(*(byte*)((ulong)(nint)ptr2 + 32uL) & 4) >> 2) != 0;
								array[7] = flag;
								bool flag2 = (byte)((uint)(byte)(*(byte*)((ulong)(nint)ptr2 + 32uL) & 8) >> 3) != 0;
								array[8] = flag2;
								array[9] = true;
								array[10] = false;
								array[11] = false;
								array[12] = false;
								array[13] = false;
								mp_schemaInfo.mp_schemaTable.Rows.Add(array);
								num3++;
								continue;
							}
							throw new AdomdException(num4, revertToErrorCount);
						}
						while (num3 < num);
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
		}
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
			throw;
		}
	}

	private unsafe void CheckColumnOrdinal(int A_0)
	{
		if (A_0 < 0 || A_0 >= FieldCount)
		{
			throw new ArgumentOutOfRangeException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_08DOJPJABB_0040iOrdinal_003F_0024AA_0040)));
		}
	}

	private void CheckSchemaInfo()
	{
		AdomdReaderSchemaInfo adomdReaderSchemaInfo = mp_schemaInfo;
		if (adomdReaderSchemaInfo == null || adomdReaderSchemaInfo.mp_schemaTable == null)
		{
			throw new InvalidOperationException();
		}
	}

	private void CheckClosed()
	{
		if (m_fClosed || m_pRowset == null)
		{
			throw new InvalidOperationException();
		}
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
