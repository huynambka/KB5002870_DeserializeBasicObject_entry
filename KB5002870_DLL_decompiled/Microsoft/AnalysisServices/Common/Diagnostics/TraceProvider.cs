using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Common.Diagnostics;

internal class TraceProvider
{
	internal enum TraceFlag
	{
		Off = 0,
		Error = 1,
		Warning = 2,
		Info = 4,
		Trace = 8
	}

	private unsafe delegate ulong GetTraceLoggerHandle(UnsafeNativeMethods.WNODE_HEADER* buffer);

	private delegate uint GetTraceEnableFlags(ulong traceHandle);

	private const uint maxTraceMessageSize = 8000u;

	private UnsafeNativeMethods.WMIDPREQUEST m_EtwCallback;

	private ulong m_RegistrationHandle;

	private ulong m_TraceHandle;

	private Guid m_ControlGuid;

	private uint m_Flags;

	private readonly bool m_UseSequenceNumbers;

	private static bool m_UseTraceMessage;

	private readonly GetTraceLoggerHandle m_GetTraceLoggerHandle;

	private readonly GetTraceEnableFlags m_GetTraceEnableFlags;

	private static Guid s_MessageGuid = new Guid("554bd1a6-ec9b-4118-bd4f-dcf66288bb79");

	internal bool Enabled { get; private set; }

	internal TraceProvider(Guid mControlGuid, bool mUseSequenceNumbers)
	{
		m_ControlGuid = mControlGuid;
		m_UseSequenceNumbers = mUseSequenceNumbers;
		IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle("advapi32.dll");
		IntPtr procAddress = UnsafeNativeMethods.GetProcAddress(moduleHandle, "GetTraceLoggerHandle");
		m_GetTraceLoggerHandle = (GetTraceLoggerHandle)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(GetTraceLoggerHandle));
		procAddress = UnsafeNativeMethods.GetProcAddress(moduleHandle, "GetTraceEnableFlags");
		m_GetTraceEnableFlags = (GetTraceEnableFlags)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(GetTraceEnableFlags));
		m_UseTraceMessage = false;
		if (moduleHandle != IntPtr.Zero)
		{
			IntPtr procAddress2 = UnsafeNativeMethods.GetProcAddress(moduleHandle, "TraceMessageVa");
			if (procAddress2 != IntPtr.Zero)
			{
				m_UseTraceMessage = true;
			}
		}
		Register();
	}

	~TraceProvider()
	{
		UnsafeNativeMethods.UnregisterTraceGuids(m_RegistrationHandle);
		GC.KeepAlive(m_EtwCallback);
	}

	internal bool IsTraceLevelEnabled(TraceLevel traceLevel)
	{
		if (Enabled)
		{
			return (m_Flags & (uint)ConvertTraceLevelToTraceFlag(traceLevel)) != 0;
		}
		return false;
	}

	internal unsafe void TraceMessage(string traceLevel, string componentName, string message)
	{
		int bufferSize = GetBufferSize(6, 6);
		void* buffer = stackalloc byte[(int)(uint)bufferSize];
		int dataBufferOffset = 0;
		void* field = InitializeTraceBuffer(buffer, s_MessageGuid, 11, 6, ref dataBufferOffset);
		fixed (char* charBuffer = traceLevel)
		{
			fixed (char* charBuffer2 = componentName)
			{
				fixed (char* charBuffer3 = message)
				{
					field = InitializeTraceField(field, traceLevel, buffer, ref dataBufferOffset, charBuffer);
					field = InitializeTraceField(field, componentName, buffer, ref dataBufferOffset, charBuffer2);
					InitializeTraceField(field, message, buffer, ref dataBufferOffset, charBuffer3);
				}
			}
		}
		TraceEvent(buffer);
	}

	private unsafe uint MyCallback(UnsafeNativeMethods.WMIDPREQUESTCODE requestCode, IntPtr context, uint* bufferSize, byte* byteBuffer)
	{
		switch (requestCode)
		{
		case UnsafeNativeMethods.WMIDPREQUESTCODE.WMI_ENABLE_EVENTS:
			m_TraceHandle = m_GetTraceLoggerHandle((UnsafeNativeMethods.WNODE_HEADER*)byteBuffer);
			m_Flags = m_GetTraceEnableFlags(m_TraceHandle);
			Enabled = true;
			break;
		case UnsafeNativeMethods.WMIDPREQUESTCODE.WMI_DISABLE_EVENTS:
			Enabled = false;
			m_TraceHandle = 0uL;
			m_Flags = 0u;
			break;
		default:
			Enabled = false;
			m_TraceHandle = 0uL;
			break;
		}
		return 0u;
	}

	private unsafe uint Register()
	{
		m_EtwCallback = MyCallback;
		UnsafeNativeMethods.TRACE_GUID_REGISTRATION TraceGuidReg = default(UnsafeNativeMethods.TRACE_GUID_REGISTRATION);
		Guid guid = new Guid("{b4955bf0-3af1-4740-b475-99055d3fe9aa}");
		TraceGuidReg.Guid = &guid;
		TraceGuidReg.RegHandle = IntPtr.Zero;
		return UnsafeNativeMethods.RegisterTraceGuids(m_EtwCallback, null, ref m_ControlGuid, 1u, ref TraceGuidReg, null, null, out m_RegistrationHandle);
	}

	private unsafe static int GetBufferSize(int numberOfFields, int totalParameterSize)
	{
		if (m_UseTraceMessage)
		{
			return sizeof(UnsafeNativeMethods.VALIST_HEADER) + (numberOfFields + 1) * sizeof(UnsafeNativeMethods.VALIST_FIELD) + totalParameterSize;
		}
		return sizeof(UnsafeNativeMethods.WNODE_HEADER) + (numberOfFields + 1) * sizeof(UnsafeNativeMethods.MOF_FIELD) + totalParameterSize + 4;
	}

	private unsafe static void* InitializeTraceBuffer(void* buffer, Guid messageGuid, int messageNumber, int numberOfFields, ref int dataBufferOffset)
	{
		byte* ptr3;
		if (m_UseTraceMessage)
		{
			((UnsafeNativeMethods.VALIST_HEADER*)buffer)->MessageGuid = messageGuid;
			((UnsafeNativeMethods.VALIST_HEADER*)buffer)->MessageNumber = (ushort)messageNumber;
			((UnsafeNativeMethods.VALIST_HEADER*)buffer)->NumberOfFields = (ushort)numberOfFields;
			UnsafeNativeMethods.VALIST_FIELD* ptr = (UnsafeNativeMethods.VALIST_FIELD*)((byte*)buffer + sizeof(UnsafeNativeMethods.VALIST_HEADER));
			UnsafeNativeMethods.VALIST_FIELD* ptr2 = ptr + numberOfFields;
			ptr2->DataPointer = null;
			ptr2->DataLength = 0u;
			ptr3 = (byte*)ptr2 + sizeof(UnsafeNativeMethods.VALIST_FIELD);
			dataBufferOffset = (int)(ptr3 - (byte*)buffer);
			return ptr;
		}
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->BufferSize = (uint)(sizeof(UnsafeNativeMethods.WNODE_HEADER) + (numberOfFields + 1) * sizeof(UnsafeNativeMethods.MOF_FIELD));
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->Guid = messageGuid;
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->Flags = 1179648u;
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->ProviderId = 255u;
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->ThreadId = 0u;
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->ProcessId = 0u;
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->TimeStamp = 0L;
		((UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer)->ClientContext = 0u;
		UnsafeNativeMethods.MOF_FIELD* ptr4 = (UnsafeNativeMethods.MOF_FIELD*)((byte*)buffer + sizeof(UnsafeNativeMethods.WNODE_HEADER));
		ptr3 = (byte*)ptr4 + (nint)(numberOfFields + 1) * (nint)sizeof(UnsafeNativeMethods.MOF_FIELD);
		dataBufferOffset = (int)(ptr3 - (byte*)buffer);
		ptr4->ZeroInit = 0uL;
		ptr4->DataLength = 2u;
		ptr4->DataPointer = ptr3;
		*(ushort*)ptr3 = (ushort)messageNumber;
		dataBufferOffset += 2;
		return ptr4 + 1;
	}

	private unsafe static void* InitializeTraceField(void* field, string value, void* buffer, ref int dataBufferOffset, char* charBuffer)
	{
		byte* ptr = (byte*)buffer + dataBufferOffset;
		uint num = ((value != null) ? ((uint)(value.Length * 2)) : 0u);
		*(ushort*)ptr = (ushort)num;
		dataBufferOffset += 2;
		if (m_UseTraceMessage)
		{
			UnsafeNativeMethods.VALIST_FIELD* ptr2 = (UnsafeNativeMethods.VALIST_FIELD*)field;
			ptr2->DataLength = 2u;
			ptr2->DataPointer = ptr;
			ptr2++;
			ptr2->DataLength = num;
			ptr2->DataPointer = charBuffer;
			return ptr2 + 1;
		}
		UnsafeNativeMethods.MOF_FIELD* ptr3 = (UnsafeNativeMethods.MOF_FIELD*)field;
		ptr3->ZeroInit = 0uL;
		ptr3->DataLength = 2u;
		ptr3->DataPointer = ptr;
		ptr3++;
		ptr3->ZeroInit = 0uL;
		ptr3->DataLength = num;
		ptr3->DataPointer = charBuffer;
		return ptr3 + 1;
	}

	private unsafe uint TraceEvent(void* buffer)
	{
		if (m_UseTraceMessage)
		{
			UnsafeNativeMethods.TRACE_MESSAGE_FLAGS tRACE_MESSAGE_FLAGS = UnsafeNativeMethods.TRACE_MESSAGE_FLAGS.TRACE_MESSAGE_GUID | UnsafeNativeMethods.TRACE_MESSAGE_FLAGS.TRACE_MESSAGE_TIMESTAMP | UnsafeNativeMethods.TRACE_MESSAGE_FLAGS.TRACE_MESSAGE_SYSTEMINFO;
			if (m_UseSequenceNumbers)
			{
				tRACE_MESSAGE_FLAGS |= UnsafeNativeMethods.TRACE_MESSAGE_FLAGS.TRACE_MESSAGE_SEQUENCE;
			}
			UnsafeNativeMethods.VALIST_FIELD* ptr = (UnsafeNativeMethods.VALIST_FIELD*)((byte*)buffer + sizeof(UnsafeNativeMethods.VALIST_HEADER));
			int num = (int)((byte*)buffer - (byte*)ptr + (((UnsafeNativeMethods.VALIST_HEADER*)buffer)->NumberOfFields + 1) * sizeof(UnsafeNativeMethods.VALIST_FIELD));
			for (int i = 0; i < ((UnsafeNativeMethods.VALIST_HEADER*)buffer)->NumberOfFields; i++)
			{
				if (ptr->DataLength < 512)
				{
					num += (int)ptr->DataLength;
				}
				ptr++;
			}
			ptr = (UnsafeNativeMethods.VALIST_FIELD*)((byte*)buffer + sizeof(UnsafeNativeMethods.VALIST_HEADER));
			for (int i = 0; i < ((UnsafeNativeMethods.VALIST_HEADER*)buffer)->NumberOfFields; i++)
			{
				if (ptr->DataLength >= 512)
				{
					if (ptr->DataLength + num >= 8000)
					{
						ptr->DataLength = (uint)(8000uL - (ulong)num);
					}
					num += (int)ptr->DataLength;
				}
				ptr++;
			}
			return UnsafeNativeMethods.TraceMessageVa(m_TraceHandle, (uint)tRACE_MESSAGE_FLAGS, &((UnsafeNativeMethods.VALIST_HEADER*)buffer)->MessageGuid, ((UnsafeNativeMethods.VALIST_HEADER*)buffer)->MessageNumber, (byte*)buffer + sizeof(UnsafeNativeMethods.VALIST_HEADER));
		}
		return UnsafeNativeMethods.TraceEvent(m_TraceHandle, (UnsafeNativeMethods.EVENT_TRACE_BUFFER*)buffer);
	}

	private static TraceFlag ConvertTraceLevelToTraceFlag(TraceLevel traceLevel)
	{
		return traceLevel switch
		{
			TraceLevel.Error => TraceFlag.Error, 
			TraceLevel.Warning => TraceFlag.Warning, 
			TraceLevel.Info => TraceFlag.Info, 
			TraceLevel.Verbose => TraceFlag.Trace, 
			_ => TraceFlag.Off, 
		};
	}
}
