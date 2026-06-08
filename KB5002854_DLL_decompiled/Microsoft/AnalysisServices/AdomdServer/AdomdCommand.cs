using System;
using System.Collections;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class AdomdCommand : IDisposable, IDbCommand, ICloneable
{
	internal string commandText;

	internal int timeout;

	private protected InternalObject m_executionContext;

	private protected AdomdParameterCollection m_parameters;

	public AdomdParameterCollection Parameters => m_parameters;

	public sealed override CommandType CommandType
	{
		get
		{
			return CommandType.Text;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public unsafe sealed override int CommandTimeout
	{
		get
		{
			return timeout;
		}
		set
		{
			timeout = value;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCExecutionContext_003E pFComPtr_003CPCExecutionContext_003E);
			global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bctor_007D(&pFComPtr_003CPCExecutionContext_003E);
			try
			{
				if (m_executionContext == null)
				{
					throw new ApplicationException();
				}
				m_executionContext.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_0026((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
				if (global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_0021((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)))
				{
					throw new ApplicationException();
				}
				global::_003CModule_003E.PCExecutionContext_002ESetTimeoutSec((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)), (uint)timeout);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCExecutionContext_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D), &pFComPtr_003CPCExecutionContext_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D(&pFComPtr_003CPCExecutionContext_003E);
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCExecutionContext_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D), &pFComPtr_003CPCExecutionContext_003E);
				throw;
			}
		}
	}

	public sealed override string CommandText
	{
		get
		{
			return commandText;
		}
		set
		{
			commandText = value;
		}
	}

	internal AdomdCommand(AdomdCommand A_0)
	{
		Initialize();
		commandText = A_0.commandText;
		CommandTimeout = A_0.timeout;
		if (A_0.Parameters.Count <= 0)
		{
			return;
		}
		AdomdParameterCollection adomdParameterCollection = Parameters as AdomdParameterCollection;
		IEnumerator enumerator = ((IEnumerable)A_0.Parameters).GetEnumerator();
		if (enumerator == null)
		{
			throw new ArgumentException();
		}
		if (enumerator.MoveNext())
		{
			do
			{
				AdomdParameter adomdParameter = enumerator.Current as AdomdParameter;
				adomdParameterCollection.Add(adomdParameter.Clone());
			}
			while (enumerator.MoveNext());
		}
	}

	public AdomdCommand(string A_0)
	{
		timeout = 0;
		commandText = A_0;
		Initialize();
	}

	public AdomdCommand()
	{
		commandText = null;
		timeout = 0;
		Initialize();
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		InternalObject executionContext = m_executionContext;
		if (null != executionContext)
		{
			executionContext.Dispose(fDestruction);
			if (fDestruction)
			{
				m_executionContext = null;
			}
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public AdomdCommand Clone()
	{
		return new AdomdCommand(this);
	}

	public unsafe sealed void Cancel()
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCExecutionContext_003E pFComPtr_003CPCExecutionContext_003E);
		global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bctor_007D(&pFComPtr_003CPCExecutionContext_003E);
		try
		{
			if (m_executionContext == null)
			{
				throw new ApplicationException();
			}
			m_executionContext.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_0026((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
			if (global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_0021((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)))
			{
				throw new ApplicationException();
			}
			global::_003CModule_003E.PCExecutionContext_002ESetCancelled((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)), -1055129598);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCExecutionContext_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D), &pFComPtr_003CPCExecutionContext_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D(&pFComPtr_003CPCExecutionContext_003E);
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCExecutionContext_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D), &pFComPtr_003CPCExecutionContext_003E);
			throw;
		}
	}

	public AdomdParameter CreateParameter()
	{
		return new AdomdParameter();
	}

	public sealed int ExecuteNonQuery()
	{
		ExecuteReader();
		return 0;
	}

	public AdomdDataReader ExecuteReader(CommandBehavior A_0)
	{
		if ((A_0 & (CommandBehavior.SingleResult | CommandBehavior.SchemaOnly | CommandBehavior.KeyInfo | CommandBehavior.SingleRow | CommandBehavior.CloseConnection)) == 0)
		{
			return null;
		}
		throw new ArgumentOutOfRangeException(A_0.ToString());
	}

	public unsafe AdomdDataReader ExecuteReader()
	{
		//Discarded unreachable code: IL_0238
		//IL_0011: Expected I, but got I8
		//IL_002a: Expected I, but got I8
		//IL_0082: Expected I, but got I8
		//IL_0082: Expected I, but got I8
		//IL_0082: Expected I, but got I8
		//IL_00cc: Expected I, but got I8
		//IL_00fd: Expected I, but got I8
		//IL_00fd: Expected I, but got I8
		//IL_013e: Expected I, but got I8
		//IL_01a3: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.MDContextAccessible mDContextAccessible);
		global::_003CModule_003E.MDContextPolicy_002EMDContextAccessible_002E_007Bctor_007D(&mDContextAccessible);
		MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&mDContextAccessible) + 16));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		AdomdDataReader result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCExecutionContext_003E pFComPtr_003CPCExecutionContext_003E);
			global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bctor_007D(&pFComPtr_003CPCExecutionContext_003E);
			try
			{
				if (m_executionContext == null)
				{
					throw new ApplicationException();
				}
				m_executionContext.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_0026((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
				if (global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_0021((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)))
				{
					throw new ApplicationException();
				}
				global::_003CModule_003E.PCExecutionContext_002EClearCancelled((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFStackObject_003CMDCommandParamSet_003E pFStackObject_003CMDCommandParamSet_003E);
				global::_003CModule_003E.PFStackObject_003CMDCommandParamSet_003E_002E_007Bctor_007D(&pFStackObject_003CMDCommandParamSet_003E, null, null, null);
				try
				{
					int num = global::_003CModule_003E.MDCommandParamSet_002EInit((MDCommandParamSet*)(&pFStackObject_003CMDCommandParamSet_003E), global::_003CModule_003E.PCExecutionContext_002EGetObjectContext((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E))), Parameters as AdomdParameterCollection);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
					try
					{
						int num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc((PFContext*)global::_003CModule_003E.g_Global), null);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						ref byte reference = ref *(byte*)commandText;
						if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
						{
							reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
						}
						fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
						{
							try
							{
								int num3 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr3, null, null);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
							}
							catch
							{
								//try-fault
								ptr3 = null;
								throw;
							}
						}
						int num4 = ((global::_003CModule_003E.MDContext_002EIsInCall(ptr) || (*(int*)(*(long*)(&mDContextAccessible) + 36) != -40172 && 2 == global::_003CModule_003E._003FGetEvent_0040MDManagedCallContext_0040_0040_0024_0024FQEBA_003FAW4PX_ServerEvent_0040_0040XZ((MDManagedCallContext*)(*(ulong*)(&mDContextAccessible))))) ? 1 : 0);
						bool flag = (byte)num4 != 0;
						bool flag2 = !(*(int*)(*(long*)(&mDContextAccessible) + 36) != -40172);
						global::_003CModule_003E.PCExecutionContext_002EStartCommandTime((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDRowsetWrapper_003E pFComPtr_003CMDRowsetWrapper_003E);
						global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bctor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
						try
						{
							int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PFString*, MDICommandParamSet*, byte, byte, MDRowsetWrapper**, int>)(*(ulong*)(*(long*)ptr2 + 360)))((nint)ptr2, global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002EPEAVPCExecutionContext_0040_0040((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)), &pFString, (MDICommandParamSet*)(&pFStackObject_003CMDCommandParamSet_003E), flag ? ((byte)1) : ((byte)0), flag2 ? ((byte)1) : ((byte)0), global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_0026((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)));
							if (num5 < 0)
							{
								throw new AdomdException(num5, revertToErrorCount);
							}
							result = new AdomdDataReader(global::_003CModule_003E.PFComPtrWithParent_003CMDRowsetWrapper_003E_002E_002EPEAVMDRowsetWrapper_0040_0040((PFComPtrWithParent_003CMDRowsetWrapper_003E*)(&pFComPtr_003CMDRowsetWrapper_003E)), 1);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDRowsetWrapper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D), &pFComPtr_003CMDRowsetWrapper_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDRowsetWrapper_003E_002E_007Bdtor_007D(&pFComPtr_003CMDRowsetWrapper_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
						throw;
					}
					global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFStackObject_003CMDCommandParamSet_003E*, void>)(&global::_003CModule_003E.PFStackObject_003CMDCommandParamSet_003E_002E_007Bdtor_007D), &pFStackObject_003CMDCommandParamSet_003E);
					throw;
				}
				global::_003CModule_003E.PFStackObject_003CMDCommandParamSet_003E_002E_007Bdtor_007D(&pFStackObject_003CMDCommandParamSet_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCExecutionContext_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D), &pFComPtr_003CPCExecutionContext_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D(&pFComPtr_003CPCExecutionContext_003E);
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

	public sealed object ExecuteScalar()
	{
		AdomdDataReader adomdDataReader = ExecuteReader() as AdomdDataReader;
		if (adomdDataReader.FieldCount > 0 && adomdDataReader.Read())
		{
			return adomdDataReader.GetValue(0);
		}
		return null;
	}

	public sealed void Prepare()
	{
		throw new NotSupportedException();
	}

	private protected unsafe void Initialize()
	{
		//IL_0037: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		m_parameters = new AdomdParameterCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCExecutionContext_003E pFComPtr_003CPCExecutionContext_003E);
		try
		{
			PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
			MDXUtils* ptr3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bctor_007D(&pFComPtr_003CPCExecutionContext_003E);
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PCExecutionContext**, int>)(*(ulong*)(*(long*)ptr3 + 368)))((nint)ptr3, ptr2, global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_0026((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				int num2 = global::_003CModule_003E.PFContext_002ESetUILocale(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E))), global::_003CModule_003E.PCExecutionContext_002EGetUILocale(ptr2));
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				int num3 = global::_003CModule_003E.PFContext_002ESetCollation(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E))), global::_003CModule_003E.PCExecutionContext_002EGetCollation(ptr2));
				if (num3 < 0)
				{
					throw new AdomdException(num3, revertToErrorCount);
				}
				global::_003CModule_003E.PCExecutionContext_002ESetInternalRequest((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)), true);
				global::_003CModule_003E.PCExecutionContext_002ESetShouldTrace((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)), true);
				timeout = (int)global::_003CModule_003E.PCExecutionContext_002EGetTimeoutSec((PCExecutionContext*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002D_003E((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
				m_executionContext = new InternalObject();
				m_executionContext.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CPCExecutionContext_003E_002E_002EPEAVPCExecutionContext_0040_0040((PFComPtrWithParent_003CPCExecutionContext_003E*)(&pFComPtr_003CPCExecutionContext_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCExecutionContext_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D), &pFComPtr_003CPCExecutionContext_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D(&pFComPtr_003CPCExecutionContext_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCExecutionContext_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCExecutionContext_003E_002E_007Bdtor_007D), &pFComPtr_003CPCExecutionContext_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	IDbDataParameter IDbCommand.CreateParameter()
	{
		return CreateParameter();
	}

	IDataReader IDbCommand.ExecuteReader(CommandBehavior b)
	{
		return ExecuteReader(b);
	}

	IDataReader IDbCommand.ExecuteReader()
	{
		return ExecuteReader();
	}

	[SpecialName]
	IDataParameterCollection IDbCommand.get_Parameters()
	{
		return Parameters;
	}

	[SpecialName]
	IDbConnection IDbCommand.get_Connection()
	{
		return null;
	}

	[SpecialName]
	void IDbCommand.set_Connection(IDbConnection A_0)
	{
		throw new NotSupportedException();
	}

	[SpecialName]
	IDbTransaction IDbCommand.get_Transaction()
	{
		throw new NotSupportedException();
	}

	[SpecialName]
	void IDbCommand.set_Transaction(IDbTransaction A_0)
	{
		throw new NotSupportedException();
	}

	[SpecialName]
	UpdateRowSource IDbCommand.get_UpdatedRowSource()
	{
		throw new NotSupportedException();
	}

	[SpecialName]
	void IDbCommand.set_UpdatedRowSource(UpdateRowSource A_0)
	{
		throw new NotSupportedException();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
