using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class BusinessObject
{
	protected IPlatformContext _context;

	public BusinessObject(IPlatformContext context)
	{
		_context = context;
	}
}
