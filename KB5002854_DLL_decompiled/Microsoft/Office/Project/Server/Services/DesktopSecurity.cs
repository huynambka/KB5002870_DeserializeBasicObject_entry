using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace Microsoft.Office.Project.Server.Services;

internal class DesktopSecurity : WindowObjectSecurity
{
	public DesktopSecurity()
		: base(isContainer: false)
	{
	}

	public DesktopSecurity(SafeHandle handle, AccessControlSections includeSections)
		: base(isContainer: false, handle, includeSections)
	{
	}

	public DesktopSecurity(WindowObject windowObject, AccessControlSections includeSections)
		: base(isContainer: false, windowObject.Handle, includeSections)
	{
	}

	public DesktopSecurity(string name, AccessControlSections includeSections)
		: base(isContainer: false, name, includeSections)
	{
	}
}
