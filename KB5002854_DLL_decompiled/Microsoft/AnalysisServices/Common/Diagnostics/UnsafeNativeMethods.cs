using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.AnalysisServices.Common.Diagnostics;

internal static class UnsafeNativeMethods
{
	internal struct VALIST_FIELD
	{
		internal unsafe void* DataPointer;

		internal uint DataLength;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	internal struct VALIST_HEADER
	{
		[FieldOffset(0)]
		internal Guid MessageGuid;

		[FieldOffset(16)]
		internal ushort MessageNumber;

		[FieldOffset(18)]
		internal ushort NumberOfFields;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	internal struct MOF_FIELD
	{
		[FieldOffset(0)]
		internal ulong ZeroInit;

		[FieldOffset(0)]
		internal unsafe void* DataPointer;

		[FieldOffset(8)]
		internal uint DataLength;

		[FieldOffset(12)]
		internal uint DataType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	internal struct WNODE_HEADER
	{
		[FieldOffset(0)]
		internal uint BufferSize;

		[FieldOffset(4)]
		internal uint ProviderId;

		[FieldOffset(8)]
		internal IntPtr HistoricalContext;

		[FieldOffset(16)]
		internal long TimeStamp;

		[FieldOffset(24)]
		internal Guid Guid;

		[FieldOffset(40)]
		internal uint ClientContext;

		[FieldOffset(44)]
		internal uint Flags;
	}

	internal struct TRACE_GUID_REGISTRATION
	{
		internal unsafe Guid* Guid;

		internal IntPtr RegHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 336)]
	internal struct EVENT_TRACE_BUFFER
	{
		[FieldOffset(0)]
		internal uint BufferSize;

		[FieldOffset(4)]
		internal uint ProviderId;

		[FieldOffset(8)]
		internal uint ThreadId;

		[FieldOffset(12)]
		internal uint ProcessId;

		[FieldOffset(16)]
		internal long TimeStamp;

		[FieldOffset(24)]
		internal Guid Guid;

		[FieldOffset(40)]
		internal uint ClientContext;

		[FieldOffset(44)]
		internal uint Flags;

		[FieldOffset(48)]
		internal MOF_FIELD UserData;
	}

	internal enum WNODE_FLAGS : uint
	{
		WNODE_FLAG_TRACED_GUID = 0x20000u,
		WNODE_FLAG_USE_GUID_PTR = 0x80000u,
		WNODE_FLAG_USE_MOF_PTR = 0x100000u
	}

	[Flags]
	internal enum TRACE_MESSAGE_FLAGS : uint
	{
		TRACE_MESSAGE_SEQUENCE = 1u,
		TRACE_MESSAGE_GUID = 2u,
		TRACE_MESSAGE_COMPONENTID = 4u,
		TRACE_MESSAGE_TIMESTAMP = 8u,
		TRACE_MESSAGE_PERFORMANCE_TIMESTAMP = 0x10u,
		TRACE_MESSAGE_SYSTEMINFO = 0x20u
	}

	internal enum WMIDPREQUESTCODE : uint
	{
		WMI_ENABLE_EVENTS = 4u,
		WMI_DISABLE_EVENTS
	}

	internal unsafe delegate uint WMIDPREQUEST(WMIDPREQUESTCODE RequestCode, IntPtr RequestContext, uint* BufferSize, byte* Buffer);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterTraceGuidsW")]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern uint RegisterTraceGuids([In] WMIDPREQUEST RequestAddress, [In] void* RequestContext, [In] ref Guid ControlGuid, [In] uint GuidCount, ref TRACE_GUID_REGISTRATION TraceGuidReg, [In] string MofImagePath, [In] string MofResourceName, out ulong RegistrationHandle);

	[DllImport("advapi32.dll", ExactSpelling = true)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int UnregisterTraceGuids(ulong RegistrationHandle);

	[DllImport("advapi32.dll", ExactSpelling = true)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern uint TraceEvent(ulong TraceHandle, EVENT_TRACE_BUFFER* EventTrace);

	[DllImport("advapi32.dll", ExactSpelling = true)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern uint TraceMessageVa(ulong TraceHandle, uint MessageFlags, Guid* MessageGuid, ushort MessageNumber, void* MessageArgList);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandleW")]
	[SuppressUnmanagedCodeSecurity]
	internal static extern IntPtr GetModuleHandle([In] string lpModuleName);

	[DllImport("kernel32.dll", BestFitMapping = true, CharSet = CharSet.Ansi)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern IntPtr GetProcAddress([In] IntPtr hModule, [In][MarshalAs(UnmanagedType.LPStr)] string lpProcName);
}
