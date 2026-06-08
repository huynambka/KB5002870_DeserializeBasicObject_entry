using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001193 RID: 4499
	[Guid("BDEADF21-C265-11d0-BCED-00A0C90AB50F")]
	[ClassInterface(ClassInterfaceType.None)]
	internal class SPListQueueEvents : MarshalByRefObject, IEnqueueEventJob
	{
		// Token: 0x0600B538 RID: 46392 RVA: 0x0048DB64 File Offset: 0x0048BD64
		public void Enqueue(ref ListEventParams p)
		{
			if (SPListEvent.EventsEnabledThisThread)
			{
				ThreadPool.QueueUserWorkItem(new WaitCallback(SPListEvent.HandleEvent), p);
			}
		}

		// Token: 0x0600B539 RID: 46393 RVA: 0x0048DB8A File Offset: 0x0048BD8A
		public void ValidateHandler(ref ListEventParams p, out string strFailureMessage)
		{
			SPListEvent.LoadHandler(p.bstrSinkAssembly, p.bstrSinkClass, p.bstrUrlPre, p.bstrListTitle, out strFailureMessage);
		}
	}
}
