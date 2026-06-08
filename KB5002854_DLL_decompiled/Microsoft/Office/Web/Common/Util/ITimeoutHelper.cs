using System;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Util;

public interface ITimeoutHelper
{
	Task<RunWithTimeoutResult<TResult>> RunWithTimeOut<TResult>(Task<TResult> task, TimeSpan timeout);
}
