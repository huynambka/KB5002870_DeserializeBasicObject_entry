using System.Threading;

namespace Microsoft.Office.Web.Common;

public delegate ITimer TimerFactory(TimerCallback action, int dueTime);
