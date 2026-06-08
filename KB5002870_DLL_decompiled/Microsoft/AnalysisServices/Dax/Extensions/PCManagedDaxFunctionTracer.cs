using System.Runtime.CompilerServices;
using Microsoft.AnalysisServices.AdomdServer;

namespace Microsoft.AnalysisServices.Dax.Extensions;

public class PCManagedDaxFunctionTracer : AbstractTracer
{
	protected unsafe PFRootActivityIDs* m_wpRootActivityIDs;

	protected unsafe PCExecutionContext* m_wpEC;

	protected string m_mspFullFuncName;

	protected unsafe PFTraceManager* m_wpTraceManager;

	public unsafe PCManagedDaxFunctionTracer(MDContext* in_rCtx, PFRootActivityIDs* in_rRootActivityIDs, string in_mspFullFunctionName, PFTraceManager* in_rTraceManager)
	{
		//IL_000e: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		m_wpTraceManager = null;
		PFRootActivityIDs* ptr = global::_003CModule_003E.PFTraceActivity_002EGetRootActivityIdsFromTls();
		m_wpEC = global::_003CModule_003E.MDContext_002EGetExecCtx(in_rCtx);
		m_wpRootActivityIDs = in_rRootActivityIDs;
		global::_003CModule_003E.PFGuidBase_002ESetWithoutCheck((PFGuidBase*)in_rRootActivityIDs, (PFGuidBase*)ptr);
		global::_003CModule_003E.PFGuidBase_002ESetWithoutCheck((PFGuidBase*)((ulong)(nint)m_wpRootActivityIDs + 16uL), (PFGuidBase*)((ulong)(nint)ptr + 16uL));
		m_mspFullFuncName = in_mspFullFunctionName;
		m_wpTraceManager = in_rTraceManager;
	}

	public unsafe void UpdateContext(MDContext* in_rCtx)
	{
		m_wpEC = global::_003CModule_003E.MDContext_002EGetExecCtx(in_rCtx);
	}

	public unsafe void Trace(int in_eTraceEvent, ushort* in_szMessage, int in_iMsgLength)
	{
		//IL_0021: Expected I, but got I8
		//IL_0030: Expected I8, but got I
		//IL_0086: Expected I, but got I8
		if (!global::_003CModule_003E.PFTraceManager_002EIsEventIncluded(m_wpTraceManager, (uint)in_eTraceEvent))
		{
			return;
		}
		PFRootActivityIDs* wpRootActivityIDs = m_wpRootActivityIDs;
		global::_003CModule_003E.PFTraceActivity_002ESetRootActivityIdsToTls((PFGuidBase*)wpRootActivityIDs, (PFGuidBase*)((ulong)(nint)wpRootActivityIDs + 16uL));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFTraceEventOptFields pFTraceEventOptFields);
		*(int*)(&pFTraceEventOptFields) = 17408;
		System.Runtime.CompilerServices.Unsafe.As<PFTraceEventOptFields, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pFTraceEventOptFields, 88)) = (nint)in_szMessage;
		System.Runtime.CompilerServices.Unsafe.As<PFTraceEventOptFields, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pFTraceEventOptFields, 96)) = in_iMsgLength;
		ref byte reference = ref *(byte*)m_mspFullFuncName;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (ushort* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, ushort>(ref reference))
		{
			System.Runtime.CompilerServices.Unsafe.As<PFTraceEventOptFields, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pFTraceEventOptFields, 136)) = (nint)ptr;
			System.Runtime.CompilerServices.Unsafe.As<PFTraceEventOptFields, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref pFTraceEventOptFields, 144)) = m_mspFullFuncName.Length;
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFFireTraceEvent((uint)in_eTraceEvent, &pFTraceEventOptFields, m_wpEC, null, m_wpTraceManager);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
		}
	}

	public unsafe override void TraceInformation(string in_Message)
	{
		ref byte reference = ref *(byte*)in_Message;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (ushort* in_szMessage = &System.Runtime.CompilerServices.Unsafe.As<byte, ushort>(ref reference))
		{
			int length = in_Message.Length;
			Trace(123, in_szMessage, length);
		}
	}

	public unsafe override void TraceError(string in_Message)
	{
		ref byte reference = ref *(byte*)in_Message;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (ushort* in_szMessage = &System.Runtime.CompilerServices.Unsafe.As<byte, ushort>(ref reference))
		{
			int length = in_Message.Length;
			Trace(122, in_szMessage, length);
		}
	}

	public unsafe override void TraceVerbose(string in_Message)
	{
		ref byte reference = ref *(byte*)in_Message;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (ushort* in_szMessage = &System.Runtime.CompilerServices.Unsafe.As<byte, ushort>(ref reference))
		{
			int length = in_Message.Length;
			Trace(124, in_szMessage, length);
		}
	}
}
