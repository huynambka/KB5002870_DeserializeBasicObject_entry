using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TraceEventSession : IDisposable
{
	private const int maxStackTraceProviders = 256;

	private const int MaxNameSize = 1024;

	private Guid sessionGuid;

	private string sessionName;

	private string fileName;

	private bool create;

	private bool isActive;

	private bool stopped;

	private ulong sessionHandle;

	private TraceEventNativeMethods.EVENT_TRACE_PROPERTIES properties;

	private IntPtr unmanagedPropertiesBuffer;

	private uint extentionSpaceOffset;

	public string SessionName => sessionName;

	public string FileName => fileName;

	public bool IsActive => isActive;

	private void Init(string session)
	{
		sessionHandle = ulong.MaxValue;
		if (session.Length > 1023)
		{
			throw new ArgumentException(SPResource.GetString("SessionNameIsTooLong"));
		}
		sessionName = session;
		properties = default(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES);
		properties.Wnode.Flags = 131072u;
		properties.LoggerNameOffset = (uint)Marshal.SizeOf(typeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES));
		properties.LogFileNameOffset = properties.LoggerNameOffset + 2048;
		extentionSpaceOffset = properties.LogFileNameOffset + 2048;
		properties.Wnode.BufferSize = extentionSpaceOffset + 8 + 32 + 4 + 1024;
		unmanagedPropertiesBuffer = Marshal.AllocHGlobal((int)properties.Wnode.BufferSize);
		TraceEventNativeMethods.ZeroMemory(unmanagedPropertiesBuffer, properties.Wnode.BufferSize);
	}

	private bool EnsureSession()
	{
		bool result = false;
		if (sessionHandle == ulong.MaxValue)
		{
			if (!create)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidTraceSession"));
			}
			properties.Wnode.Guid = sessionGuid;
			result = StartTrace();
		}
		return result;
	}

	private unsafe bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel, ulong matchAnyKeywords, ulong matchAllKeywords, bool isEnabled, int providerDataType, byte[] providerData, int providerDataSize)
	{
		bool result = EnsureSession();
		TraceEventNativeMethods.EVENT_FILTER_DESCRIPTOR* filterData = null;
		fixed (byte* ptr = providerData)
		{
			string regKeyName = string.Concat("Software\\Microsoft\\Windows\\CurrentVersion\\Winevt\\Publishers\\{", providerGuid, "}");
			byte[] array = null;
			if (providerData != null || providerDataType != 0)
			{
				TraceEventNativeMethods.EVENT_FILTER_DESCRIPTOR eVENT_FILTER_DESCRIPTOR = new TraceEventNativeMethods.EVENT_FILTER_DESCRIPTOR
				{
					Ptr = null,
					Size = providerDataSize,
					Type = providerDataType
				};
				filterData = &eVENT_FILTER_DESCRIPTOR;
				if (providerData == null)
				{
					providerData = new byte[0];
				}
				else
				{
					eVENT_FILTER_DESCRIPTOR.Ptr = ptr;
				}
				array = new byte[providerDataSize + 4];
				array[0] = (byte)providerDataType;
				array[1] = (byte)(providerDataType >> 8);
				array[2] = (byte)(providerDataType >> 16);
				array[3] = (byte)(providerDataType >> 24);
				Array.Copy(providerData, 0, array, 4, providerDataSize);
			}
			SetOrDelete(regKeyName, "ControllerData", array);
			int dwErr;
			try
			{
				dwErr = TraceEventNativeMethods.EnableTraceEx(ref providerGuid, null, sessionHandle, Convert.ToInt32(isEnabled), (byte)providerLevel, matchAnyKeywords, matchAllKeywords, 0u, filterData);
			}
			catch (EntryPointNotFoundException)
			{
				dwErr = TraceEventNativeMethods.EnableTrace(Convert.ToUInt32(isEnabled), (int)matchAnyKeywords, (int)providerLevel, ref providerGuid, sessionHandle);
			}
			Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(dwErr));
		}
		isActive = true;
		return result;
	}

	private void SetOrDelete(string regKeyName, string valueName, byte[] data)
	{
		if (data == null)
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(regKeyName, writable: true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteValue(valueName, throwOnMissingValue: false);
					registryKey.Close();
				}
				return;
			}
		}
		using RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey(regKeyName);
		registryKey2.SetValue(valueName, data, RegistryValueKind.Binary);
		registryKey2.Close();
	}

	~TraceEventSession()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (unmanagedPropertiesBuffer != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(unmanagedPropertiesBuffer);
		}
		unmanagedPropertiesBuffer = IntPtr.Zero;
		if (sessionHandle != ulong.MaxValue)
		{
			int num = TraceEventNativeMethods.CloseTrace(sessionHandle);
			if (num != 0)
			{
				ULS.SendTraceTag(1070482u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "Failed to close ETW trace. Error is {0}", num);
			}
		}
		sessionHandle = ulong.MaxValue;
		GC.SuppressFinalize(this);
	}

	private IntPtr ToUnmanagedBuffer(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES eventProperties, string file)
	{
		if (file == null)
		{
			eventProperties.LogFileNameOffset = 0u;
		}
		else
		{
			eventProperties.LogFileNameOffset = eventProperties.LoggerNameOffset + 2048;
		}
		Marshal.StructureToPtr((object)eventProperties, unmanagedPropertiesBuffer, fDeleteOld: false);
		byte[] bytes = Encoding.Unicode.GetBytes(sessionName);
		Marshal.Copy(bytes, 0, (IntPtr)(unmanagedPropertiesBuffer.ToInt64() + eventProperties.LoggerNameOffset), bytes.Length);
		Marshal.WriteInt16(unmanagedPropertiesBuffer, (int)eventProperties.LoggerNameOffset + bytes.Length, 0);
		if (file != null)
		{
			bytes = Encoding.Unicode.GetBytes(file);
			Marshal.Copy(bytes, 0, (IntPtr)(unmanagedPropertiesBuffer.ToInt64() + eventProperties.LogFileNameOffset), bytes.Length);
			Marshal.WriteInt16(unmanagedPropertiesBuffer, (int)eventProperties.LogFileNameOffset + bytes.Length, 0);
		}
		return unmanagedPropertiesBuffer;
	}

	private bool StartTrace()
	{
		bool result = false;
		int num = TraceEventNativeMethods.StartTrace(out sessionHandle, sessionName, ToUnmanagedBuffer(properties, fileName));
		if (num == 183)
		{
			result = true;
			Stop();
			Thread.Sleep(100);
			num = TraceEventNativeMethods.StartTrace(out sessionHandle, sessionName, ToUnmanagedBuffer(properties, fileName));
		}
		if (num == 5 && Environment.OSVersion.Version.Major > 5)
		{
			throw new UnauthorizedAccessException();
		}
		Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num));
		return result;
	}

	public TraceEventSession(string session, string file, Guid sessionId)
	{
		sessionGuid = sessionId;
		Init(session);
		fileName = file;
		properties.FlushTimer = 1u;
		properties.BufferSize = 1024u;
		properties.MinimumBuffers = 16u;
		properties.MaximumBuffers = 32u;
		if (file == null)
		{
			properties.LogFileMode = 256u;
		}
		else
		{
			if (file.Length > 1023)
			{
				throw new ArgumentException(SPResource.GetString("SessionNameIsTooLong"));
			}
			properties.LogFileMode = 1u;
		}
		properties.Wnode.ClientContext = 1u;
		create = true;
	}

	public TraceEventSession(string sessionName)
		: this(sessionName, attachKernelSession: false)
	{
	}

	public TraceEventSession(string sessionName, bool attachKernelSession)
	{
		Init(sessionName);
		int dwErr = TraceEventNativeMethods.ControlTrace(0uL, sessionName, ToUnmanagedBuffer(properties, null), 0u);
		Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(dwErr));
		isActive = true;
		properties = (TraceEventNativeMethods.EVENT_TRACE_PROPERTIES)Marshal.PtrToStructure(unmanagedPropertiesBuffer, typeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES));
		if (properties.LogFileNameOffset != 0)
		{
			fileName = Marshal.PtrToStringUni((IntPtr)(unmanagedPropertiesBuffer.ToInt64() + properties.LogFileNameOffset));
		}
	}

	public bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel)
	{
		return EnableProvider(providerGuid, providerLevel, 0uL, 0uL, isEnabled: true, null);
	}

	public bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel, ulong matchAnyKeywords)
	{
		return EnableProvider(providerGuid, providerLevel, matchAnyKeywords, 0uL, isEnabled: true, null);
	}

	public bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel, ulong matchAnyKeywords, ulong matchAllKeywords, bool isEnabled, IEnumerable<KeyValuePair<string, string>> values)
	{
		byte[] array = null;
		int num = 0;
		int providerDataType = 0;
		if (values != null)
		{
			providerDataType = 0;
			array = new byte[1024];
			foreach (KeyValuePair<string, string> value in values)
			{
				num += Encoding.UTF8.GetBytes(value.Key, 0, value.Key.Length, array, num);
				if (num >= 1023)
				{
					throw new InvalidOperationException("Too much provider data");
				}
				array[num++] = 0;
				num += Encoding.UTF8.GetBytes(value.Value, 0, value.Value.Length, array, num);
				if (num >= 1023)
				{
					throw new InvalidOperationException("Too much provider data");
				}
				array[num++] = 0;
			}
		}
		return EnableProvider(providerGuid, providerLevel, matchAnyKeywords, matchAllKeywords, isEnabled, providerDataType, array, num);
	}

	public void Stop()
	{
		if (!stopped)
		{
			stopped = true;
			int num = TraceEventNativeMethods.ControlTrace(0uL, sessionName, ToUnmanagedBuffer(properties, null), 1u);
			if (num != 4201)
			{
				Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num));
			}
		}
	}

	public unsafe static IEnumerable<string> GetActiveSessionNames()
	{
		int num = sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES) + 2048 + 2048;
		byte* ptr = stackalloc byte[(int)(uint)(64 * num)];
		TraceEventNativeMethods.EVENT_TRACE_PROPERTIES** ptr2 = stackalloc TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*[64];
		for (int i = 0; i < 64; i++)
		{
			TraceEventNativeMethods.EVENT_TRACE_PROPERTIES* ptr3 = (TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*)(ptr + (nint)num * (nint)i);
			ptr3->Wnode.BufferSize = (uint)num;
			ptr3->LoggerNameOffset = (uint)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES);
			ptr3->LogFileNameOffset = (uint)(sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES) + 2048);
			ptr2[i] = ptr3;
		}
		int sessionCount = 0;
		int dwErr = TraceEventNativeMethods.QueryAllTraces((IntPtr)ptr2, 64, ref sessionCount);
		Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(dwErr));
		List<string> list = new List<string>();
		for (int j = 0; j < sessionCount; j++)
		{
			byte* ptr4 = (byte*)ptr2[j];
			string item = new string((char*)(ptr4 + (int)ptr2[j]->LoggerNameOffset));
			list.Add(item);
		}
		return list;
	}
}
