using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x0200199B RID: 6555
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class TraceEventSession : IDisposable
	{
		// Token: 0x0601095D RID: 67933 RVA: 0x0065DD68 File Offset: 0x0065BF68
		private void Init(string session)
		{
			this.sessionHandle = ulong.MaxValue;
			if (session.Length > 1023)
			{
				throw new ArgumentException(SPResource.GetString("SessionNameIsTooLong", new object[0]));
			}
			this.sessionName = session;
			this.properties = default(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES);
			this.properties.Wnode.Flags = 131072U;
			this.properties.LoggerNameOffset = (uint)Marshal.SizeOf(typeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES));
			this.properties.LogFileNameOffset = this.properties.LoggerNameOffset + 2048U;
			this.extentionSpaceOffset = this.properties.LogFileNameOffset + 2048U;
			this.properties.Wnode.BufferSize = this.extentionSpaceOffset + 8U + 32U + 4U + 1024U;
			this.unmanagedPropertiesBuffer = Marshal.AllocHGlobal((int)this.properties.Wnode.BufferSize);
			TraceEventNativeMethods.ZeroMemory(this.unmanagedPropertiesBuffer, this.properties.Wnode.BufferSize);
		}

		// Token: 0x0601095E RID: 67934 RVA: 0x0065DE70 File Offset: 0x0065C070
		private bool EnsureSession()
		{
			bool flag = false;
			if (this.sessionHandle == 18446744073709551615UL)
			{
				if (!this.create)
				{
					throw new InvalidOperationException(SPResource.GetString("InvalidTraceSession", new object[0]));
				}
				this.properties.Wnode.Guid = this.sessionGuid;
				flag = this.StartTrace();
			}
			return flag;
		}

		// Token: 0x0601095F RID: 67935 RVA: 0x0065DEC8 File Offset: 0x0065C0C8
		private unsafe bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel, ulong matchAnyKeywords, ulong matchAllKeywords, bool isEnabled, int providerDataType, byte[] providerData, int providerDataSize)
		{
			bool flag = this.EnsureSession();
			TraceEventNativeMethods.EVENT_FILTER_DESCRIPTOR* ptr = null;
			fixed (byte* ptr2 = providerData)
			{
				string text = "Software\\Microsoft\\Windows\\CurrentVersion\\Winevt\\Publishers\\{" + providerGuid + "}";
				byte[] array = null;
				if (providerData != null || providerDataType != 0)
				{
					TraceEventNativeMethods.EVENT_FILTER_DESCRIPTOR event_FILTER_DESCRIPTOR = default(TraceEventNativeMethods.EVENT_FILTER_DESCRIPTOR);
					event_FILTER_DESCRIPTOR.Ptr = null;
					event_FILTER_DESCRIPTOR.Size = providerDataSize;
					event_FILTER_DESCRIPTOR.Type = providerDataType;
					ptr = &event_FILTER_DESCRIPTOR;
					if (providerData == null)
					{
						providerData = new byte[0];
					}
					else
					{
						event_FILTER_DESCRIPTOR.Ptr = ptr2;
					}
					array = new byte[providerDataSize + 4];
					array[0] = (byte)providerDataType;
					array[1] = (byte)(providerDataType >> 8);
					array[2] = (byte)(providerDataType >> 16);
					array[3] = (byte)(providerDataType >> 24);
					Array.Copy(providerData, 0, array, 4, providerDataSize);
				}
				this.SetOrDelete(text, "ControllerData", array);
				int num;
				try
				{
					num = TraceEventNativeMethods.EnableTraceEx(ref providerGuid, null, this.sessionHandle, Convert.ToInt32(isEnabled), (byte)providerLevel, matchAnyKeywords, matchAllKeywords, 0U, ptr);
				}
				catch (EntryPointNotFoundException)
				{
					num = TraceEventNativeMethods.EnableTrace(Convert.ToUInt32(isEnabled), (int)matchAnyKeywords, (int)providerLevel, ref providerGuid, this.sessionHandle);
				}
				Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num));
			}
			this.isActive = true;
			return flag;
		}

		// Token: 0x06010960 RID: 67936 RVA: 0x0065E008 File Offset: 0x0065C208
		private void SetOrDelete(string regKeyName, string valueName, byte[] data)
		{
			if (data == null)
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(regKeyName, true))
				{
					if (registryKey != null)
					{
						registryKey.DeleteValue(valueName, false);
						registryKey.Close();
					}
					return;
				}
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey(regKeyName))
			{
				registryKey2.SetValue(valueName, data, RegistryValueKind.Binary);
				registryKey2.Close();
			}
		}

		// Token: 0x06010961 RID: 67937 RVA: 0x0065E088 File Offset: 0x0065C288
		~TraceEventSession()
		{
			this.Dispose();
		}

		// Token: 0x06010962 RID: 67938 RVA: 0x0065E0B4 File Offset: 0x0065C2B4
		public void Dispose()
		{
			if (this.unmanagedPropertiesBuffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.unmanagedPropertiesBuffer);
			}
			this.unmanagedPropertiesBuffer = IntPtr.Zero;
			if (this.sessionHandle != 18446744073709551615UL)
			{
				int num = TraceEventNativeMethods.CloseTrace(this.sessionHandle);
				if (num != 0)
				{
					ULS.SendTraceTag(1070482U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "Failed to close ETW trace. Error is {0}", new object[] { num });
				}
			}
			this.sessionHandle = ulong.MaxValue;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06010963 RID: 67939 RVA: 0x0065E138 File Offset: 0x0065C338
		private IntPtr ToUnmanagedBuffer(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES eventProperties, string file)
		{
			if (file == null)
			{
				eventProperties.LogFileNameOffset = 0U;
			}
			else
			{
				eventProperties.LogFileNameOffset = eventProperties.LoggerNameOffset + 2048U;
			}
			Marshal.StructureToPtr(eventProperties, this.unmanagedPropertiesBuffer, false);
			byte[] array = Encoding.Unicode.GetBytes(this.sessionName);
			Marshal.Copy(array, 0, (IntPtr)(this.unmanagedPropertiesBuffer.ToInt64() + (long)((ulong)eventProperties.LoggerNameOffset)), array.Length);
			Marshal.WriteInt16(this.unmanagedPropertiesBuffer, (int)(eventProperties.LoggerNameOffset + (uint)array.Length), 0);
			if (file != null)
			{
				array = Encoding.Unicode.GetBytes(file);
				Marshal.Copy(array, 0, (IntPtr)(this.unmanagedPropertiesBuffer.ToInt64() + (long)((ulong)eventProperties.LogFileNameOffset)), array.Length);
				Marshal.WriteInt16(this.unmanagedPropertiesBuffer, (int)(eventProperties.LogFileNameOffset + (uint)array.Length), 0);
			}
			return this.unmanagedPropertiesBuffer;
		}

		// Token: 0x06010964 RID: 67940 RVA: 0x0065E214 File Offset: 0x0065C414
		private bool StartTrace()
		{
			bool flag = false;
			int num = TraceEventNativeMethods.StartTrace(out this.sessionHandle, this.sessionName, this.ToUnmanagedBuffer(this.properties, this.fileName));
			if (num == 183)
			{
				flag = true;
				this.Stop();
				Thread.Sleep(100);
				num = TraceEventNativeMethods.StartTrace(out this.sessionHandle, this.sessionName, this.ToUnmanagedBuffer(this.properties, this.fileName));
			}
			if (num == 5 && Environment.OSVersion.Version.Major > 5)
			{
				throw new UnauthorizedAccessException();
			}
			Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num));
			return flag;
		}

		// Token: 0x17005254 RID: 21076
		// (get) Token: 0x06010965 RID: 67941 RVA: 0x0065E2AA File Offset: 0x0065C4AA
		public string SessionName
		{
			get
			{
				return this.sessionName;
			}
		}

		// Token: 0x17005255 RID: 21077
		// (get) Token: 0x06010966 RID: 67942 RVA: 0x0065E2B2 File Offset: 0x0065C4B2
		public string FileName
		{
			get
			{
				return this.fileName;
			}
		}

		// Token: 0x17005256 RID: 21078
		// (get) Token: 0x06010967 RID: 67943 RVA: 0x0065E2BA File Offset: 0x0065C4BA
		public bool IsActive
		{
			get
			{
				return this.isActive;
			}
		}

		// Token: 0x06010968 RID: 67944 RVA: 0x0065E2C4 File Offset: 0x0065C4C4
		public TraceEventSession(string session, string file, Guid sessionId)
		{
			this.sessionGuid = sessionId;
			this.Init(session);
			this.fileName = file;
			this.properties.FlushTimer = 1U;
			this.properties.BufferSize = 1024U;
			this.properties.MinimumBuffers = 16U;
			this.properties.MaximumBuffers = 32U;
			if (file == null)
			{
				this.properties.LogFileMode = 256U;
			}
			else
			{
				if (file.Length > 1023)
				{
					throw new ArgumentException(SPResource.GetString("SessionNameIsTooLong", new object[0]));
				}
				this.properties.LogFileMode = 1U;
			}
			this.properties.Wnode.ClientContext = 1U;
			this.create = true;
		}

		// Token: 0x06010969 RID: 67945 RVA: 0x0065E37E File Offset: 0x0065C57E
		public TraceEventSession(string sessionName)
			: this(sessionName, false)
		{
		}

		// Token: 0x0601096A RID: 67946 RVA: 0x0065E388 File Offset: 0x0065C588
		public TraceEventSession(string sessionName, bool attachKernelSession)
		{
			this.Init(sessionName);
			int num = TraceEventNativeMethods.ControlTrace(0UL, sessionName, this.ToUnmanagedBuffer(this.properties, null), 0U);
			Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num));
			this.isActive = true;
			this.properties = (TraceEventNativeMethods.EVENT_TRACE_PROPERTIES)Marshal.PtrToStructure(this.unmanagedPropertiesBuffer, typeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES));
			if (this.properties.LogFileNameOffset != 0U)
			{
				this.fileName = Marshal.PtrToStringUni((IntPtr)(this.unmanagedPropertiesBuffer.ToInt64() + (long)((ulong)this.properties.LogFileNameOffset)));
			}
		}

		// Token: 0x0601096B RID: 67947 RVA: 0x0065E420 File Offset: 0x0065C620
		public bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel)
		{
			return this.EnableProvider(providerGuid, providerLevel, 0UL, 0UL, true, null);
		}

		// Token: 0x0601096C RID: 67948 RVA: 0x0065E430 File Offset: 0x0065C630
		public bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel, ulong matchAnyKeywords)
		{
			return this.EnableProvider(providerGuid, providerLevel, matchAnyKeywords, 0UL, true, null);
		}

		// Token: 0x0601096D RID: 67949 RVA: 0x0065E440 File Offset: 0x0065C640
		public bool EnableProvider(Guid providerGuid, TraceEventLevel providerLevel, ulong matchAnyKeywords, ulong matchAllKeywords, bool isEnabled, IEnumerable<KeyValuePair<string, string>> values)
		{
			byte[] array = null;
			int num = 0;
			int num2 = 0;
			if (values != null)
			{
				num2 = 0;
				array = new byte[1024];
				foreach (KeyValuePair<string, string> keyValuePair in values)
				{
					num += Encoding.UTF8.GetBytes(keyValuePair.Key, 0, keyValuePair.Key.Length, array, num);
					if (num >= 1023)
					{
						throw new InvalidOperationException("Too much provider data");
					}
					array[num++] = 0;
					num += Encoding.UTF8.GetBytes(keyValuePair.Value, 0, keyValuePair.Value.Length, array, num);
					if (num >= 1023)
					{
						throw new InvalidOperationException("Too much provider data");
					}
					array[num++] = 0;
				}
			}
			return this.EnableProvider(providerGuid, providerLevel, matchAnyKeywords, matchAllKeywords, isEnabled, num2, array, num);
		}

		// Token: 0x0601096E RID: 67950 RVA: 0x0065E534 File Offset: 0x0065C734
		public void Stop()
		{
			if (this.stopped)
			{
				return;
			}
			this.stopped = true;
			int num = TraceEventNativeMethods.ControlTrace(0UL, this.sessionName, this.ToUnmanagedBuffer(this.properties, null), 1U);
			if (num != 4201)
			{
				Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num));
			}
		}

		// Token: 0x0601096F RID: 67951 RVA: 0x0065E580 File Offset: 0x0065C780
		public unsafe static IEnumerable<string> GetActiveSessionNames()
		{
			int num = sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES) + 2048 + 2048;
			byte* ptr = stackalloc byte[(UIntPtr)(64 * num)];
			TraceEventNativeMethods.EVENT_TRACE_PROPERTIES** ptr2;
			checked
			{
				ptr2 = stackalloc TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*[unchecked((UIntPtr)64) * (UIntPtr)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*)];
			}
			for (int i = 0; i < 64; i++)
			{
				TraceEventNativeMethods.EVENT_TRACE_PROPERTIES* ptr3 = (TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*)(ptr + (IntPtr)num * (IntPtr)i);
				ptr3->Wnode.BufferSize = (uint)num;
				ptr3->LoggerNameOffset = (uint)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES);
				ptr3->LogFileNameOffset = (uint)(sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES) + 2048);
				*(IntPtr*)(ptr2 + (IntPtr)i * (IntPtr)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*) / (IntPtr)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*)) = ptr3;
			}
			int num2 = 0;
			int num3 = TraceEventNativeMethods.QueryAllTraces((IntPtr)((void*)ptr2), 64, ref num2);
			Marshal.ThrowExceptionForHR(TraceEventNativeMethods.GetHRFromWin32(num3));
			List<string> list = new List<string>();
			for (int j = 0; j < num2; j++)
			{
				byte* ptr4 = *(IntPtr*)(ptr2 + (IntPtr)j * (IntPtr)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*) / (IntPtr)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*));
				string text = new string((char*)(ptr4 + ((IntPtr*)(ptr2 + (IntPtr)j * (IntPtr)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*) / (IntPtr)sizeof(TraceEventNativeMethods.EVENT_TRACE_PROPERTIES*)))->LoggerNameOffset));
				list.Add(text);
			}
			return list;
		}

		// Token: 0x0400A944 RID: 43332
		private const int maxStackTraceProviders = 256;

		// Token: 0x0400A945 RID: 43333
		private const int MaxNameSize = 1024;

		// Token: 0x0400A946 RID: 43334
		private Guid sessionGuid;

		// Token: 0x0400A947 RID: 43335
		private string sessionName;

		// Token: 0x0400A948 RID: 43336
		private string fileName;

		// Token: 0x0400A949 RID: 43337
		private bool create;

		// Token: 0x0400A94A RID: 43338
		private bool isActive;

		// Token: 0x0400A94B RID: 43339
		private bool stopped;

		// Token: 0x0400A94C RID: 43340
		private ulong sessionHandle;

		// Token: 0x0400A94D RID: 43341
		private TraceEventNativeMethods.EVENT_TRACE_PROPERTIES properties;

		// Token: 0x0400A94E RID: 43342
		private IntPtr unmanagedPropertiesBuffer;

		// Token: 0x0400A94F RID: 43343
		private uint extentionSpaceOffset;
	}
}
