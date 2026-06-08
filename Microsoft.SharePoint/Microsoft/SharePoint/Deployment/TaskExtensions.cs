using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017C3 RID: 6083
	internal static class TaskExtensions
	{
		// Token: 0x0600FCC6 RID: 64710 RVA: 0x00638070 File Offset: 0x00636270
		public static T GetResultAndUnwrapException<T>(this Task<T> task)
		{
			T result;
			try
			{
				result = task.Result;
			}
			catch (AggregateException ex)
			{
				if (ex.InnerException != null)
				{
					ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
				}
				throw;
			}
			return result;
		}
	}
}
