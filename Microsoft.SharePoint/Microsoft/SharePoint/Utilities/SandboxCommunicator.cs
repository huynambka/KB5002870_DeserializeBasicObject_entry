using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002033 RID: 8243
	internal class SandboxCommunicator : IDisposable
	{
		// Token: 0x060144AB RID: 83115 RVA: 0x007DADB8 File Offset: 0x007D8FB8
		internal SandboxCommunicator()
		{
			this.wantMessage = true;
			this.pipeName = Guid.NewGuid().ToString();
			this.pipePath = "\\\\.\\pipe\\" + this.pipeName;
			PipeSecurity pipeSecurity = new PipeSecurity();
			WellKnownSidType[] array = new WellKnownSidType[]
			{
				WellKnownSidType.BuiltinUsersSid,
				WellKnownSidType.NetworkServiceSid,
				WellKnownSidType.NTAuthoritySid,
				WellKnownSidType.LocalServiceSid,
				WellKnownSidType.WorldSid
			};
			foreach (WellKnownSidType wellKnownSidType in array)
			{
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(wellKnownSidType, null);
				pipeSecurity.AddAccessRule(new PipeAccessRule(securityIdentifier, PipeAccessRights.FullControl, AccessControlType.Allow));
			}
			this.pipeStream = new NamedPipeServerStream(this.pipeName, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.None, 8192, 8192, pipeSecurity);
			this.pipeWriter = new BinaryWriter(this.pipeStream, Encoding.Unicode);
			this.pipeReader = new BinaryReader(this.pipeStream, Encoding.Unicode);
		}

		// Token: 0x060144AC RID: 83116 RVA: 0x007DAEB4 File Offset: 0x007D90B4
		internal void WaitForConnection(int processId, IntPtr handle)
		{
			this.sandboxProcessHandle = handle;
			this.pipeStream.WaitForConnection();
			uint num = 0U;
			SPKernel32.GetNamedPipeClientProcessId(this.pipeStream.SafePipeHandle, out num);
			if ((ulong)num != (ulong)((long)processId))
			{
				ULS.SendTraceTag(873990U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox process is expected to connect to the pipe. But another process with PID {0} is connected instead.", new object[] { num });
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700617F RID: 24959
		// (get) Token: 0x060144AD RID: 83117 RVA: 0x007DAF1B File Offset: 0x007D911B
		internal string PipePath
		{
			get
			{
				return this.pipePath;
			}
		}

		// Token: 0x060144AE RID: 83118 RVA: 0x007DAF24 File Offset: 0x007D9124
		public void Dispose()
		{
			using (this.pipeReader)
			{
				using (this.pipeWriter)
				{
					using (this.pipeStream)
					{
					}
				}
			}
		}

		// Token: 0x060144AF RID: 83119 RVA: 0x007DAF94 File Offset: 0x007D9194
		internal void StartSendMessage()
		{
			if (!this.wantMessage)
			{
				ULS.SendTraceTag(873991U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox cannot start send message.");
				throw new InvalidOperationException();
			}
			this.wantMessage = false;
		}

		// Token: 0x060144B0 RID: 83120 RVA: 0x007DAFC1 File Offset: 0x007D91C1
		internal void MarshalSandboxMessageTypeStart(SandboxMessageType messageType)
		{
			this.pipeWriter.Write((int)messageType);
		}

		// Token: 0x060144B1 RID: 83121 RVA: 0x007DAFCF File Offset: 0x007D91CF
		internal void MarshalSandboxMessageTypeEnd(SandboxMessageType messageType, bool callFailed, uint callHR)
		{
			if (callFailed)
			{
				this.pipeWriter.Write((int)(messageType | (SandboxMessageType)(-2147483648) | (SandboxMessageType)1073741824));
				this.MarshalUInt32(callHR);
				return;
			}
			this.pipeWriter.Write((int)(messageType | (SandboxMessageType)(-2147483648)));
		}

		// Token: 0x060144B2 RID: 83122 RVA: 0x007DB006 File Offset: 0x007D9206
		internal void MarshalString(string str)
		{
			if (str == null)
			{
				this.MarshalBool(false);
				return;
			}
			this.MarshalBool(true);
			this.pipeWriter.Write(str);
		}

		// Token: 0x060144B3 RID: 83123 RVA: 0x007DB026 File Offset: 0x007D9226
		internal void MarshalBool(bool arg)
		{
			this.pipeWriter.Write(arg);
		}

		// Token: 0x060144B4 RID: 83124 RVA: 0x007DB034 File Offset: 0x007D9234
		internal void MarshalInt32(int arg)
		{
			this.pipeWriter.Write(arg);
		}

		// Token: 0x060144B5 RID: 83125 RVA: 0x007DB042 File Offset: 0x007D9242
		internal void MarshalUInt32(uint arg)
		{
			this.pipeWriter.Write(arg);
		}

		// Token: 0x060144B6 RID: 83126 RVA: 0x007DB050 File Offset: 0x007D9250
		internal void MarshalInt64(long arg)
		{
			this.pipeWriter.Write(arg);
		}

		// Token: 0x060144B7 RID: 83127 RVA: 0x007DB05E File Offset: 0x007D925E
		internal void MarshalUInt64(ulong arg)
		{
			this.pipeWriter.Write(arg);
		}

		// Token: 0x060144B8 RID: 83128 RVA: 0x007DB06C File Offset: 0x007D926C
		internal void MarshalIStreamBridge(IStreamBridge aBridge, List<IStreamBridge> streamList)
		{
			if (aBridge == null)
			{
				this.MarshalBool(false);
				return;
			}
			this.MarshalBool(true);
			StreamBridgeProxyOnHost streamBridgeProxyOnHost = aBridge as StreamBridgeProxyOnHost;
			if (streamBridgeProxyOnHost != null)
			{
				this.MarshalInt32(int.MinValue | streamBridgeProxyOnHost.Id);
				return;
			}
			if (streamList == null)
			{
				throw new ArgumentNullException("streamList");
			}
			streamList.Add(aBridge);
			int num = streamList.Count - 1;
			this.MarshalInt32(num);
		}

		// Token: 0x060144B9 RID: 83129 RVA: 0x007DB0CD File Offset: 0x007D92CD
		internal void MarshalGuid(Guid guid)
		{
			this.pipeWriter.Write(guid.ToByteArray());
		}

		// Token: 0x060144BA RID: 83130 RVA: 0x007DB0E1 File Offset: 0x007D92E1
		internal void MarshalGuidPtr(Guid guid)
		{
			this.MarshalBool(true);
			this.MarshalGuid(guid);
		}

		// Token: 0x060144BB RID: 83131 RVA: 0x007DB0F1 File Offset: 0x007D92F1
		internal void MarshalBytes(byte[] array, int offset, int count)
		{
			this.pipeWriter.Write(array, offset, count);
		}

		// Token: 0x060144BC RID: 83132 RVA: 0x007DB101 File Offset: 0x007D9301
		internal MessageType StartGetMessage()
		{
			if (this.wantMessage)
			{
				ULS.SendTraceTag(873992U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "csi server sandbox cannot start get message.");
				throw new InvalidOperationException();
			}
			this.wantMessage = true;
			return this.UnmarshalSandboxMessageType();
		}

		// Token: 0x060144BD RID: 83133 RVA: 0x007DB134 File Offset: 0x007D9334
		internal MessageType UnmarshalSandboxMessageType()
		{
			int num = this.pipeReader.ReadInt32();
			bool flag = (num & int.MinValue) != int.MinValue;
			num &= int.MaxValue;
			bool flag2 = (num & 1073741824) == 1073741824;
			num &= -1073741825;
			return new MessageType((SandboxMessageType)num, flag, flag2);
		}

		// Token: 0x060144BE RID: 83134 RVA: 0x007DB186 File Offset: 0x007D9386
		internal int UnmarshalInt32()
		{
			return this.pipeReader.ReadInt32();
		}

		// Token: 0x060144BF RID: 83135 RVA: 0x007DB193 File Offset: 0x007D9393
		internal uint UnmarshalUInt32()
		{
			return this.pipeReader.ReadUInt32();
		}

		// Token: 0x060144C0 RID: 83136 RVA: 0x007DB1A0 File Offset: 0x007D93A0
		internal long UnmarshalInt64()
		{
			return this.pipeReader.ReadInt64();
		}

		// Token: 0x060144C1 RID: 83137 RVA: 0x007DB1AD File Offset: 0x007D93AD
		internal ulong UnmarshalUInt64()
		{
			return this.pipeReader.ReadUInt64();
		}

		// Token: 0x060144C2 RID: 83138 RVA: 0x007DB1BA File Offset: 0x007D93BA
		internal bool UnmarshalBool()
		{
			return this.pipeReader.ReadBoolean();
		}

		// Token: 0x060144C3 RID: 83139 RVA: 0x007DB1C8 File Offset: 0x007D93C8
		internal void UnmarshalIntPtr(IntPtr pv, uint cb)
		{
			byte[] array = this.pipeReader.ReadBytes((int)cb);
			Marshal.Copy(array, 0, pv, (int)cb);
		}

		// Token: 0x060144C4 RID: 83140 RVA: 0x007DB1EB File Offset: 0x007D93EB
		internal Guid UnmarshalGuid()
		{
			if (!this.pipeReader.ReadBoolean())
			{
				return Guid.Empty;
			}
			return new Guid(this.pipeReader.ReadBytes(16));
		}

		// Token: 0x060144C5 RID: 83141 RVA: 0x007DB212 File Offset: 0x007D9412
		internal string UnmarshalString()
		{
			if (!this.pipeReader.ReadBoolean())
			{
				return null;
			}
			return this.pipeReader.ReadString();
		}

		// Token: 0x060144C6 RID: 83142 RVA: 0x007DB230 File Offset: 0x007D9430
		internal IStreamBridge UnmarshalIStreamBridgeIfItMustExist(SandboxServerBigBridge bigBridge)
		{
			int num = this.UnmarshalInt32();
			bool flag = (int.MinValue & num) == int.MinValue;
			num &= int.MaxValue;
			IStreamBridge streamBridge;
			if (!flag)
			{
				streamBridge = bigBridge.StreamList[num];
			}
			else
			{
				streamBridge = new StreamBridgeProxyOnHost(num, this, bigBridge);
			}
			return streamBridge;
		}

		// Token: 0x060144C7 RID: 83143 RVA: 0x007DB279 File Offset: 0x007D9479
		internal IStreamBridge UnmarshalIStreamBridge(SandboxServerBigBridge bigBridge)
		{
			if (!this.UnmarshalBool())
			{
				return null;
			}
			return this.UnmarshalIStreamBridgeIfItMustExist(bigBridge);
		}

		// Token: 0x060144C8 RID: 83144 RVA: 0x007DB28C File Offset: 0x007D948C
		public Stream UnmarshalStreamFromSandbox()
		{
			IntPtr intPtr = new IntPtr(this.UnmarshalInt64());
			ulong num = this.UnmarshalUInt64();
			if (num > 2147483647UL)
			{
				throw new ErrorException(ErrorValue.UpgradeFailedFileTooLarge, 0U);
			}
			IntPtr intPtr2;
			SPKernel32.DuplicateHandle(this.sandboxProcessHandle, intPtr, SandboxCommunicator.ourProcessHandle, out intPtr2, 0U, false, 2U);
			Stream stream;
			using (SafeFileHandle safeFileHandle = new SafeFileHandle(intPtr2, true))
			{
				if (safeFileHandle.IsInvalid)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				stream = new StreamOnMemoryMap(safeFileHandle, num);
			}
			return stream;
		}

		// Token: 0x0400D476 RID: 54390
		private const int PIPEBUFFERSIZE = 8192;

		// Token: 0x0400D477 RID: 54391
		private const int PIPEMAXSERVERCOUNT = 1;

		// Token: 0x0400D478 RID: 54392
		private const int STREAMATTHISSIDEFLAG = -2147483648;

		// Token: 0x0400D479 RID: 54393
		private const int MESSAGETYPEEND = -2147483648;

		// Token: 0x0400D47A RID: 54394
		private const int MESSAGECALLFAILED = 1073741824;

		// Token: 0x0400D47B RID: 54395
		private bool wantMessage;

		// Token: 0x0400D47C RID: 54396
		private string pipeName;

		// Token: 0x0400D47D RID: 54397
		private string pipePath;

		// Token: 0x0400D47E RID: 54398
		private NamedPipeServerStream pipeStream;

		// Token: 0x0400D47F RID: 54399
		private BinaryWriter pipeWriter;

		// Token: 0x0400D480 RID: 54400
		private BinaryReader pipeReader;

		// Token: 0x0400D481 RID: 54401
		private IntPtr sandboxProcessHandle;

		// Token: 0x0400D482 RID: 54402
		private static IntPtr ourProcessHandle = (IntPtr)(-1);
	}
}
