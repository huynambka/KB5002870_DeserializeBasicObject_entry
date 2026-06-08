using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

[ClassInterface(ClassInterfaceType.None)]
[Guid("BDEADF21-C265-11d0-BCED-00A0C90AB50F")]
internal class SPListQueueEvents : MarshalByRefObject, IEnqueueEventJob
{
	public void Enqueue(ref ListEventParams p)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (SPListEvent.EventsEnabledThisThread)
		{
			ThreadPool.QueueUserWorkItem(SPListEvent.HandleEvent, p);
		}
	}

	public void ValidateHandler(ref ListEventParams p, out string strFailureMessage)
	{
		SPListEvent.LoadHandler(p.bstrSinkAssembly, p.bstrSinkClass, p.bstrUrlPre, p.bstrListTitle, out strFailureMessage);
	}
}
