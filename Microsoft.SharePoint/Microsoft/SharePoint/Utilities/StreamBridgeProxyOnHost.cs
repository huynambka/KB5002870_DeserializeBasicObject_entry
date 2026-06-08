using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002038 RID: 8248
	internal class StreamBridgeProxyOnHost : IStreamBridge, IClose
	{
		// Token: 0x17006185 RID: 24965
		// (get) Token: 0x060144DD RID: 83165 RVA: 0x007DBAED File Offset: 0x007D9CED
		internal int Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x060144DE RID: 83166 RVA: 0x007DBAF8 File Offset: 0x007D9CF8
		private void MarshalMessageType(SandboxMessageType messageType)
		{
			this.m_messageType = messageType;
			ULS.SendTraceTag(874005U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox Host is sending {0} request to IStreamBridge living at sandbox", new object[] { messageType });
			this.m_communicator.StartSendMessage();
			this.m_communicator.MarshalSandboxMessageTypeStart(messageType);
			this.m_communicator.MarshalInt32(this.m_id);
		}

		// Token: 0x060144DF RID: 83167 RVA: 0x007DBB60 File Offset: 0x007D9D60
		private void EndOfRequest()
		{
			ULS.SendTraceTag(874006U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox {0} succeeded", new object[] { this.m_messageType });
		}

		// Token: 0x060144E0 RID: 83168 RVA: 0x007DBB9C File Offset: 0x007D9D9C
		internal StreamBridgeProxyOnHost(int id, SandboxCommunicator communicator, SandboxServerBigBridge bigBridge)
		{
			this.m_id = id;
			this.m_communicator = communicator;
			this.m_bigBridge = bigBridge;
		}

		// Token: 0x060144E1 RID: 83169 RVA: 0x007DBBBC File Offset: 0x007D9DBC
		public uint Read(IntPtr pv, uint cb)
		{
			this.MarshalMessageType(SandboxMessageType.StreamBridge_Read);
			this.m_communicator.MarshalUInt32(cb);
			this.m_bigBridge.EventLoopFor(this.m_messageType, this.m_communicator);
			uint num = this.m_communicator.UnmarshalUInt32();
			if (num > cb)
			{
				throw new InvalidOperationException();
			}
			this.m_communicator.UnmarshalIntPtr(pv, num);
			this.EndOfRequest();
			return num;
		}

		// Token: 0x060144E2 RID: 83170 RVA: 0x007DBC20 File Offset: 0x007D9E20
		public ulong Size()
		{
			this.MarshalMessageType(SandboxMessageType.StreamBridge_Size);
			this.m_bigBridge.EventLoopFor(this.m_messageType, this.m_communicator);
			ulong num = this.m_communicator.UnmarshalUInt64();
			this.EndOfRequest();
			return num;
		}

		// Token: 0x060144E3 RID: 83171 RVA: 0x007DBC60 File Offset: 0x007D9E60
		public bool CanSeek()
		{
			this.MarshalMessageType(SandboxMessageType.StreamBridge_CanSeek);
			this.m_bigBridge.EventLoopFor(this.m_messageType, this.m_communicator);
			bool flag = this.m_communicator.UnmarshalBool();
			this.EndOfRequest();
			return flag;
		}

		// Token: 0x060144E4 RID: 83172 RVA: 0x007DBCA0 File Offset: 0x007D9EA0
		public ulong Seek(long cbDistance, tagSeekOrigin soOrigin)
		{
			this.MarshalMessageType(SandboxMessageType.StreamBridge_Seek);
			this.m_communicator.MarshalInt64(cbDistance);
			this.m_communicator.MarshalInt32((int)soOrigin);
			this.m_bigBridge.EventLoopFor(this.m_messageType, this.m_communicator);
			ulong num = this.m_communicator.UnmarshalUInt64();
			this.EndOfRequest();
			return num;
		}

		// Token: 0x060144E5 RID: 83173 RVA: 0x007DBCF8 File Offset: 0x007D9EF8
		public void PrefetchRange(long offset, long cb)
		{
			this.MarshalMessageType(SandboxMessageType.StreamBridge_PrefetchRange);
			this.m_communicator.MarshalInt64(offset);
			this.m_communicator.MarshalInt64(cb);
			this.m_bigBridge.EventLoopFor(this.m_messageType, this.m_communicator);
			this.EndOfRequest();
		}

		// Token: 0x060144E6 RID: 83174 RVA: 0x007DBD38 File Offset: 0x007D9F38
		public void Close()
		{
			this.MarshalMessageType(SandboxMessageType.StreamBridge_Close);
			this.m_bigBridge.EventLoopFor(this.m_messageType, this.m_communicator);
			this.EndOfRequest();
		}

		// Token: 0x0400D4AF RID: 54447
		private int m_id;

		// Token: 0x0400D4B0 RID: 54448
		private SandboxCommunicator m_communicator;

		// Token: 0x0400D4B1 RID: 54449
		private SandboxMessageType m_messageType;

		// Token: 0x0400D4B2 RID: 54450
		private SandboxServerBigBridge m_bigBridge;
	}
}
