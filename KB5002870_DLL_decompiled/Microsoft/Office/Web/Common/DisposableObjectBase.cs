using System.Diagnostics;

namespace Microsoft.Office.Web.Common;

public class DisposableObjectBase
{
	[Conditional("NEVER")]
	protected void SetDisposed()
	{
	}
}
