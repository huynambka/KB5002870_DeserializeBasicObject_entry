using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Task : BusinessObject
{
	public Task(IPlatformContext context)
		: base(context)
	{
	}
}
