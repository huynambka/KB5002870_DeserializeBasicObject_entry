using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002035 RID: 8245
	internal class CsiServerSandboxManager
	{
		// Token: 0x060144D7 RID: 83159 RVA: 0x007DB86C File Offset: 0x007D9A6C
		private CsiServerSandboxManager()
		{
		}

		// Token: 0x17006184 RID: 24964
		// (get) Token: 0x060144D8 RID: 83160 RVA: 0x007DB88A File Offset: 0x007D9A8A
		internal static CsiServerSandboxManager Instance
		{
			get
			{
				return CsiServerSandboxManager.ms_singletonObject;
			}
		}

		// Token: 0x060144D9 RID: 83161 RVA: 0x007DB894 File Offset: 0x007D9A94
		internal CsiServerSandbox GetCsiServerSandbox()
		{
			Interlocked.Increment(ref this.m_sandboxInUse);
			CsiServerSandbox csiServerSandbox;
			for (;;)
			{
				csiServerSandbox = null;
				lock (this.m_stack)
				{
					if (this.m_stack.Count > 0)
					{
						csiServerSandbox = this.m_stack.Pop();
					}
				}
				if (csiServerSandbox == null)
				{
					break;
				}
				if (csiServerSandbox.IsUsable)
				{
					goto Block_3;
				}
				using (csiServerSandbox)
				{
				}
			}
			this.m_sandboxesCreated++;
			csiServerSandbox = new CsiServerSandbox();
			ULS.SendTraceTag(874001U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetCsiServerSandbox returns csi server sandbox on pipe {0}", new object[] { csiServerSandbox.Communicator.PipePath });
			return csiServerSandbox;
			Block_3:
			ULS.SendTraceTag(874002U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetCsiServerSandbox returns csi server sandbox on pipe {0}", new object[] { csiServerSandbox.Communicator.PipePath });
			return csiServerSandbox;
		}

		// Token: 0x060144DA RID: 83162 RVA: 0x007DB994 File Offset: 0x007D9B94
		internal void ReleaseCsiServerSandbox(CsiServerSandbox sb)
		{
			if (this.m_sandboxInUseMax < this.m_sandboxInUse)
			{
				this.m_sandboxInUseMax = this.m_sandboxInUse;
			}
			Interlocked.Decrement(ref this.m_sandboxInUse);
			ULS.SendTraceTag(874003U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "ReleaseCsiServerSandbox is releasing csi server sandbox on pipe {0}", new object[] { sb.Communicator.PipePath });
			sb.IncreaseUsage();
			bool flag = false;
			lock (this.m_stack)
			{
				this.m_stack.Push(sb);
				flag = (DateTime.Now - this.m_lastLog).TotalMinutes > 60.0;
				if (flag)
				{
					this.m_lastLog = DateTime.Now;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(874004U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "[CsiSandbox Stats] Stack Size: {0} Total Created: {1} Max At Once: Total {2}", new object[]
				{
					this.m_stack.Count,
					this.m_sandboxesCreated,
					this.m_sandboxInUseMax
				});
				this.m_sandboxInUseMax = 0;
			}
		}

		// Token: 0x0400D48D RID: 54413
		private static CsiServerSandboxManager ms_singletonObject = new CsiServerSandboxManager();

		// Token: 0x0400D48E RID: 54414
		private Stack<CsiServerSandbox> m_stack = new Stack<CsiServerSandbox>();

		// Token: 0x0400D48F RID: 54415
		private int m_sandboxesCreated;

		// Token: 0x0400D490 RID: 54416
		private int m_sandboxInUse;

		// Token: 0x0400D491 RID: 54417
		private int m_sandboxInUseMax;

		// Token: 0x0400D492 RID: 54418
		private DateTime m_lastLog = DateTime.Now;
	}
}
