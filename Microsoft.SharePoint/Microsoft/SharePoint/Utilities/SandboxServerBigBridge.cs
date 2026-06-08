using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002039 RID: 8249
	internal class SandboxServerBigBridge : IDisposable
	{
		// Token: 0x17006186 RID: 24966
		// (get) Token: 0x060144E7 RID: 83175 RVA: 0x007DBD60 File Offset: 0x007D9F60
		internal List<IStreamBridge> StreamList
		{
			get
			{
				return this.m_streamList;
			}
		}

		// Token: 0x060144E8 RID: 83176 RVA: 0x007DBD68 File Offset: 0x007D9F68
		internal SandboxServerBigBridge(SPFile spFile)
		{
			this.m_serverStorageBridge = new SPServerStorageBridge(spFile);
			this.m_streamList = new List<IStreamBridge>();
			this.m_ReadBufferSize = new byte[65536];
		}

		// Token: 0x060144E9 RID: 83177 RVA: 0x007DBD98 File Offset: 0x007D9F98
		private void CallServerStorageBridge_GetFileAndMetaDataReadStreams(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = communicator.UnmarshalString();
			IStreamBridge streamBridge = null;
			IStreamBridge streamBridge2 = null;
			string text2 = null;
			string text3 = null;
			bool flag = false;
			bool flag2 = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.GetFileAndMetaDataReadStreams(text, out streamBridge, out streamBridge2, out text2, out text3, out flag);
				flag2 = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag2, num);
			communicator.MarshalIStreamBridge(streamBridge, this.m_streamList);
			communicator.MarshalIStreamBridge(streamBridge2, this.m_streamList);
			communicator.MarshalString(text2);
			communicator.MarshalString(text3);
			communicator.MarshalBool(flag);
		}

		// Token: 0x060144EA RID: 83178 RVA: 0x007DBE40 File Offset: 0x007DA040
		private void CallServerStorageBridge_PutStreams(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridge(this);
			IStreamBridge streamBridge2 = communicator.UnmarshalIStreamBridge(this);
			string text = communicator.UnmarshalString();
			bool flag = communicator.UnmarshalBool();
			ulong num = communicator.UnmarshalUInt64();
			string text2 = communicator.UnmarshalString();
			string text3 = communicator.UnmarshalString();
			string text4 = communicator.UnmarshalString();
			int num2 = communicator.UnmarshalInt32();
			string text5 = communicator.UnmarshalString();
			int num3 = communicator.UnmarshalInt32();
			bool flag2 = communicator.UnmarshalBool();
			bool flag3 = communicator.UnmarshalBool();
			bool flag4 = communicator.UnmarshalBool();
			string text6 = null;
			bool flag5 = false;
			string text7 = null;
			uint num4 = 2147500037U;
			bool flag6 = true;
			uint num5 = 2147500037U;
			try
			{
				this.m_serverStorageBridge.PutStreams(streamBridge, streamBridge2, text, flag, num, text2, text3, text4, num2, text5, num3, flag2, flag3, flag4, out text6, out flag5, out text7, out num4);
				flag6 = false;
				num5 = 0U;
			}
			catch (Exception ex)
			{
				num5 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag6, num5);
			communicator.MarshalString(text6);
			communicator.MarshalBool(flag5);
			communicator.MarshalString(text7);
			communicator.MarshalUInt32(num4);
		}

		// Token: 0x060144EB RID: 83179 RVA: 0x007DBF58 File Offset: 0x007DA158
		private void CallServerStorageBridge_PutMetaDataStream(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridge(this);
			string text = communicator.UnmarshalString();
			string text2 = communicator.UnmarshalString();
			bool flag = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.PutMetaDataStream(streamBridge, text, text2);
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
		}

		// Token: 0x060144EC RID: 83180 RVA: 0x007DBFC8 File Offset: 0x007DA1C8
		private void CallServerStorageBridge_GetExpectedAccess(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			uint num = 2147500037U;
			uint num2 = 2147500037U;
			bool flag = true;
			uint num3 = 2147500037U;
			try
			{
				this.m_serverStorageBridge.GetExpectedAccess(out num, out num2);
				flag = false;
				num3 = 0U;
			}
			catch (Exception ex)
			{
				num3 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num3);
			communicator.MarshalUInt32(num);
			communicator.MarshalUInt32(num2);
		}

		// Token: 0x060144ED RID: 83181 RVA: 0x007DC038 File Offset: 0x007DA238
		private void CallServerStorageBridge_ReleaseSystemExclusiveLock(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = communicator.UnmarshalString();
			bool flag = false;
			bool flag2 = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.ReleaseSystemExclusiveLock(text, out flag);
				flag2 = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag2, num);
			communicator.MarshalBool(flag);
		}

		// Token: 0x060144EE RID: 83182 RVA: 0x007DC09C File Offset: 0x007DA29C
		private void CallServerStorageBridge_GetEtag(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = null;
			bool flag = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.GetEtag(out text);
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
			communicator.MarshalString(text);
		}

		// Token: 0x060144EF RID: 83183 RVA: 0x007DC0F8 File Offset: 0x007DA2F8
		private void CallServerStorageBridge_GetContentTagAndDirtyState(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = null;
			bool flag = false;
			bool flag2 = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.GetContentTagAndDirtyState(out text, out flag);
				flag2 = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag2, num);
			communicator.MarshalString(text);
			communicator.MarshalBool(flag);
		}

		// Token: 0x060144F0 RID: 83184 RVA: 0x007DC160 File Offset: 0x007DA360
		private void CallServerStorageBridge_GetNextContentTag(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = communicator.UnmarshalString();
			string text2 = null;
			bool flag = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.GetNextContentTag(text, out text2);
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
			communicator.MarshalString(text2);
		}

		// Token: 0x060144F1 RID: 83185 RVA: 0x007DC1C4 File Offset: 0x007DA3C4
		private void CallServerStorageBridge_CompareContentTags(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = communicator.UnmarshalString();
			string text2 = communicator.UnmarshalString();
			bool flag = communicator.UnmarshalBool();
			int num = 0;
			bool flag2 = true;
			uint num2 = 2147500037U;
			try
			{
				this.m_serverStorageBridge.CompareContentTags(text, text2, flag, out num);
				flag2 = false;
				num2 = 0U;
			}
			catch (Exception ex)
			{
				num2 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag2, num2);
			communicator.MarshalInt32(num);
		}

		// Token: 0x060144F2 RID: 83186 RVA: 0x007DC240 File Offset: 0x007DA440
		private void CallServerStorageBridge_CompareEtags(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = communicator.UnmarshalString();
			bool flag = false;
			bool flag2 = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.CompareEtags(text, out flag);
				flag2 = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag2, num);
			communicator.MarshalBool(flag);
		}

		// Token: 0x060144F3 RID: 83187 RVA: 0x007DC2A4 File Offset: 0x007DA4A4
		private void CallServerStorageBridge_GetMaximumFileSize(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			uint num = 0U;
			bool flag = true;
			uint num2 = 2147500037U;
			try
			{
				this.m_serverStorageBridge.GetMaximumFileSize(out num);
				flag = false;
				num2 = 0U;
			}
			catch (Exception ex)
			{
				num2 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num2);
			communicator.MarshalUInt32(num);
		}

		// Token: 0x060144F4 RID: 83188 RVA: 0x007DC300 File Offset: 0x007DA500
		private void CallServerStorageBridge_GetFileID(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			Guid empty = Guid.Empty;
			bool flag = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.GetFileID(out empty);
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
			communicator.MarshalGuid(empty);
		}

		// Token: 0x060144F5 RID: 83189 RVA: 0x007DC360 File Offset: 0x007DA560
		private void CallServerStorageBridge_MarkFileDirty(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			bool flag = true;
			uint num = 2147500037U;
			try
			{
				this.m_serverStorageBridge.MarkFileDirty();
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
		}

		// Token: 0x060144F6 RID: 83190 RVA: 0x007DC3B0 File Offset: 0x007DA5B0
		private void CallServerStorageBridge_ExecuteHotStorageRequest(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridge(this);
			object[] array;
			if (!communicator.UnmarshalBool())
			{
				array = null;
			}
			else
			{
				int num = communicator.UnmarshalInt32();
				array = new object[num];
				if (num > 0)
				{
					ULS.SendTraceTag(36315586U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteHotStorageRequest has {0} safearray input parameters.", new object[] { num });
				}
				for (int i = 0; i < num; i++)
				{
					array[i] = communicator.UnmarshalIStreamBridge(this);
				}
			}
			IStreamBridge streamBridge2 = null;
			object[] array2 = null;
			bool flag = true;
			uint num2 = 2147500037U;
			try
			{
				this.m_serverStorageBridge.ExecuteHotStorageRequest(streamBridge, array, out streamBridge2, out array2);
				flag = false;
				num2 = 0U;
			}
			catch (Exception ex)
			{
				num2 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num2);
			communicator.MarshalIStreamBridge(streamBridge2, this.m_streamList);
			if (array2 == null)
			{
				communicator.MarshalBool(false);
				return;
			}
			communicator.MarshalBool(true);
			communicator.MarshalInt32(array2.Length);
			if (array2.Length > 0)
			{
				ULS.SendTraceTag(36315587U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteHotStorageRequest has {0} safearray output parameters.", new object[] { array2.Length });
			}
			for (int j = 0; j < array2.Length; j++)
			{
				communicator.MarshalIStreamBridge((IStreamBridge)array2[j], this.m_streamList);
			}
		}

		// Token: 0x060144F7 RID: 83191 RVA: 0x007DC510 File Offset: 0x007DA710
		private void CallServerStorageBridge_ExecuteColdStorageRequest(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridge(this);
			object[] array;
			if (!communicator.UnmarshalBool())
			{
				array = null;
			}
			else
			{
				int num = communicator.UnmarshalInt32();
				array = new object[num];
				if (num > 0)
				{
					ULS.SendTraceTag(36315588U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteColdStorageRequest has {0} safearray input parameters.", new object[] { num });
				}
				for (int i = 0; i < num; i++)
				{
					array[i] = communicator.UnmarshalIStreamBridge(this);
				}
			}
			string text = communicator.UnmarshalString();
			IStreamBridge streamBridge2 = null;
			object[] array2 = null;
			bool flag = true;
			uint num2 = 2147500037U;
			try
			{
				this.m_serverStorageBridge.ExecuteColdStorageRequest(streamBridge, array, text, out streamBridge2, out array2);
				flag = false;
				num2 = 0U;
			}
			catch (Exception ex)
			{
				num2 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num2);
			communicator.MarshalIStreamBridge(streamBridge2, this.m_streamList);
			if (array2 == null)
			{
				communicator.MarshalBool(false);
				return;
			}
			communicator.MarshalBool(true);
			communicator.MarshalInt32(array2.Length);
			if (array2.Length > 0)
			{
				ULS.SendTraceTag(36315589U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox ServerStorageBridge_ExecuteColdStorageRequest  has {0} safearray output parameters.", new object[] { array2.Length });
			}
			for (int j = 0; j < array2.Length; j++)
			{
				communicator.MarshalIStreamBridge((IStreamBridge)array2[j], this.m_streamList);
			}
		}

		// Token: 0x060144F8 RID: 83192 RVA: 0x007DC67C File Offset: 0x007DA87C
		private unsafe void CallStreamBridge_Read(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
			uint num = 0U;
			uint num2 = communicator.UnmarshalUInt32();
			ULS.SendTraceTag(874007U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox requested to read {0} bytes from a IStreamBridge.", new object[] { num2 });
			if ((ulong)num2 > (ulong)((long)this.m_ReadBufferSize.Length))
			{
				throw new InvalidOperationException();
			}
			bool flag = true;
			uint num3 = 2147500037U;
			try
			{
				try
				{
					fixed (byte* ptr = this.m_ReadBufferSize)
					{
						IntPtr intPtr = new IntPtr((void*)ptr);
						num = streamBridge.Read(intPtr, num2);
					}
				}
				finally
				{
					byte* ptr = null;
				}
				flag = false;
				num3 = 0U;
			}
			catch (Exception ex)
			{
				num3 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num3);
			communicator.MarshalUInt32(num);
			communicator.MarshalBytes(this.m_ReadBufferSize, 0, (int)num);
		}

		// Token: 0x060144F9 RID: 83193 RVA: 0x007DC778 File Offset: 0x007DA978
		private void CallStreamBridge_Size(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
			bool flag = true;
			uint num = 2147500037U;
			ulong num2 = 0UL;
			try
			{
				num2 = streamBridge.Size();
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
			communicator.MarshalUInt64(num2);
		}

		// Token: 0x060144FA RID: 83194 RVA: 0x007DC7D8 File Offset: 0x007DA9D8
		private void CallStreamBridge_CanSeek(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
			bool flag = true;
			uint num = 2147500037U;
			bool flag2 = false;
			try
			{
				flag2 = streamBridge.CanSeek();
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
			communicator.MarshalBool(flag2);
		}

		// Token: 0x060144FB RID: 83195 RVA: 0x007DC838 File Offset: 0x007DAA38
		private void CallStreamBridge_Seek(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
			long num = communicator.UnmarshalInt64();
			tagSeekOrigin tagSeekOrigin = (tagSeekOrigin)communicator.UnmarshalInt32();
			ulong num2 = 0UL;
			bool flag = true;
			uint num3 = 2147500037U;
			try
			{
				num2 = streamBridge.Seek(num, tagSeekOrigin);
				flag = false;
				num3 = 0U;
			}
			catch (Exception ex)
			{
				num3 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num3);
			communicator.MarshalUInt64(num2);
		}

		// Token: 0x060144FC RID: 83196 RVA: 0x007DC8B0 File Offset: 0x007DAAB0
		private void CallStreamBridge_PrefetchRange(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
			long num = communicator.UnmarshalInt64();
			long num2 = communicator.UnmarshalInt64();
			bool flag = true;
			uint num3 = 2147500037U;
			try
			{
				streamBridge.PrefetchRange(num, num2);
				flag = false;
				num3 = 0U;
			}
			catch (Exception ex)
			{
				num3 = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num3);
		}

		// Token: 0x060144FD RID: 83197 RVA: 0x007DC918 File Offset: 0x007DAB18
		private void CallStreamBridge_Close(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			IStreamBridge streamBridge = communicator.UnmarshalIStreamBridgeIfItMustExist(this);
			bool flag = true;
			uint num = 2147500037U;
			try
			{
				StreamBridgeProxyOnHost streamBridgeProxyOnHost = streamBridge as StreamBridgeProxyOnHost;
				if (streamBridgeProxyOnHost != null)
				{
					streamBridgeProxyOnHost.Close();
				}
				CleanupHelper.CloseOrDispose(streamBridgeProxyOnHost, false);
				flag = false;
				num = 0U;
			}
			catch (Exception ex)
			{
				num = SPServerStorageBridge.hrResultFromException(ex);
			}
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, flag, num);
		}

		// Token: 0x060144FE RID: 83198 RVA: 0x007DC980 File Offset: 0x007DAB80
		private void CallSandboxLogVerbose(SandboxMessageType messageType, SandboxCommunicator communicator)
		{
			string text = communicator.UnmarshalString();
			ULS.SendTraceTag(874008U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "csi server sandbox SandboxLogVerbose: {0}", new object[] { text });
			communicator.StartSendMessage();
			communicator.MarshalSandboxMessageTypeEnd(messageType, false, 0U);
		}

		// Token: 0x060144FF RID: 83199 RVA: 0x007DC9C8 File Offset: 0x007DABC8
		internal bool EventLoopFor(SandboxMessageType sandboxMessageType, SandboxCommunicator communicator)
		{
			MessageType messageType;
			for (;;)
			{
				messageType = communicator.StartGetMessage();
				ULS.SendTraceTag(874009U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox Host executing message type {0}_{1}", new object[]
				{
					messageType.type,
					messageType.isStart ? "Start" : "End"
				});
				if (messageType.type == sandboxMessageType && !messageType.isStart)
				{
					break;
				}
				if (!messageType.isStart)
				{
					goto Block_3;
				}
				switch (messageType.type)
				{
				case SandboxMessageType.ServerStorageBridge_GetFileAndMetaDataReadStreams:
					this.CallServerStorageBridge_GetFileAndMetaDataReadStreams(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_PutStreams:
					this.CallServerStorageBridge_PutStreams(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_PutMetaDataStream:
					this.CallServerStorageBridge_PutMetaDataStream(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_GetExpectedAccess:
					this.CallServerStorageBridge_GetExpectedAccess(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_ReleaseSystemExclusiveLock:
					this.CallServerStorageBridge_ReleaseSystemExclusiveLock(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_GetEtag:
					this.CallServerStorageBridge_GetEtag(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_GetContentTagAndDirtyState:
					this.CallServerStorageBridge_GetContentTagAndDirtyState(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_GetNextContentTag:
					this.CallServerStorageBridge_GetNextContentTag(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_CompareContentTags:
					this.CallServerStorageBridge_CompareContentTags(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_CompareEtags:
					this.CallServerStorageBridge_CompareEtags(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_GetMaximumFileSize:
					this.CallServerStorageBridge_GetMaximumFileSize(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_GetFileID:
					this.CallServerStorageBridge_GetFileID(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_MarkFileDirty:
					this.CallServerStorageBridge_MarkFileDirty(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_ExecuteHotStorageRequest:
					this.CallServerStorageBridge_ExecuteHotStorageRequest(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.ServerStorageBridge_ExecuteColdStorageRequest:
					this.CallServerStorageBridge_ExecuteColdStorageRequest(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.StreamBridge_Read:
					this.CallStreamBridge_Read(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.StreamBridge_Size:
					this.CallStreamBridge_Size(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.StreamBridge_CanSeek:
					this.CallStreamBridge_CanSeek(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.StreamBridge_Seek:
					this.CallStreamBridge_Seek(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.StreamBridge_PrefetchRange:
					this.CallStreamBridge_PrefetchRange(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.StreamBridge_Close:
					this.CallStreamBridge_Close(messageType.type, communicator);
					goto IL_025D;
				case SandboxMessageType.SandboxLogVerbose:
					this.CallSandboxLogVerbose(messageType.type, communicator);
					goto IL_025D;
				}
				goto Block_4;
				IL_025D:
				ULS.SendTraceTag(874010U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.VerboseEx, "csi server sandbox Host finished executing message type {0}", new object[] { messageType.type });
			}
			return !messageType.isCallFailed;
			Block_3:
			throw new InvalidOperationException();
			Block_4:
			throw new InvalidOperationException();
		}

		// Token: 0x06014500 RID: 83200 RVA: 0x007DCC68 File Offset: 0x007DAE68
		public void Dispose()
		{
			foreach (IStreamBridge streamBridge in this.m_streamList)
			{
				CleanupHelper.CloseOrDispose(streamBridge, true);
			}
		}

		// Token: 0x0400D4B3 RID: 54451
		private IServerStorageBridge m_serverStorageBridge;

		// Token: 0x0400D4B4 RID: 54452
		private List<IStreamBridge> m_streamList;

		// Token: 0x0400D4B5 RID: 54453
		private byte[] m_ReadBufferSize;
	}
}
