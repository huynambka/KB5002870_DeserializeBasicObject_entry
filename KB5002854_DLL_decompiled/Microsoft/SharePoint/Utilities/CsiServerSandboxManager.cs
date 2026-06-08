using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class CsiServerSandboxManager
{
	private static CsiServerSandboxManager ms_singletonObject = new CsiServerSandboxManager();

	private Stack<CsiServerSandbox> m_stack = new Stack<CsiServerSandbox>();

	private int m_sandboxesCreated;

	private int m_sandboxInUse;

	private int m_sandboxInUseMax;

	private DateTime m_lastLog = DateTime.Now;

	internal static CsiServerSandboxManager Instance => ms_singletonObject;

	private CsiServerSandboxManager()
	{
	}

	internal CsiServerSandbox GetCsiServerSandbox()
	{
		Interlocked.Increment(ref m_sandboxInUse);
		CsiServerSandbox csiServerSandbox;
		while (true)
		{
			csiServerSandbox = null;
			lock (m_stack)
			{
				if (m_stack.Count > 0)
				{
					csiServerSandbox = m_stack.Pop();
				}
			}
			if (csiServerSandbox == null)
			{
				m_sandboxesCreated++;
				csiServerSandbox = new CsiServerSandbox();
				ULS.SendTraceTag(874001u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetCsiServerSandbox returns csi server sandbox on pipe {0}", csiServerSandbox.Communicator.PipePath);
				return csiServerSandbox;
			}
			if (csiServerSandbox.IsUsable)
			{
				break;
			}
			using (csiServerSandbox)
			{
			}
		}
		ULS.SendTraceTag(874002u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "GetCsiServerSandbox returns csi server sandbox on pipe {0}", csiServerSandbox.Communicator.PipePath);
		return csiServerSandbox;
	}

	internal void ReleaseCsiServerSandbox(CsiServerSandbox sb)
	{
		if (m_sandboxInUseMax < m_sandboxInUse)
		{
			m_sandboxInUseMax = m_sandboxInUse;
		}
		Interlocked.Decrement(ref m_sandboxInUse);
		ULS.SendTraceTag(874003u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Verbose, "ReleaseCsiServerSandbox is releasing csi server sandbox on pipe {0}", sb.Communicator.PipePath);
		sb.IncreaseUsage();
		bool flag = false;
		lock (m_stack)
		{
			m_stack.Push(sb);
			flag = (DateTime.Now - m_lastLog).TotalMinutes > 60.0;
			if (flag)
			{
				m_lastLog = DateTime.Now;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(874004u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Monitorable, "[CsiSandbox Stats] Stack Size: {0} Total Created: {1} Max At Once: Total {2}", m_stack.Count, m_sandboxesCreated, m_sandboxInUseMax);
			m_sandboxInUseMax = 0;
		}
	}
}
