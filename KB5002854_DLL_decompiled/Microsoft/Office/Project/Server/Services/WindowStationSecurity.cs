using System.Runtime.InteropServices;
using System.Security.AccessControl;

namespace Microsoft.Office.Project.Server.Services;

internal class WindowStationSecurity : WindowObjectSecurity
{
	public WindowStationSecurity()
		: base(isContainer: true)
	{
	}

	public WindowStationSecurity(SafeHandle handle, AccessControlSections includeSections)
		: base(isContainer: true, handle, includeSections)
	{
	}

	public WindowStationSecurity(WindowObject windowObject, AccessControlSections includeSections)
		: base(isContainer: true, windowObject.Handle, includeSections)
	{
	}

	public WindowStationSecurity(string name, AccessControlSections includeSections)
		: base(isContainer: true, name, includeSections)
	{
	}
}
