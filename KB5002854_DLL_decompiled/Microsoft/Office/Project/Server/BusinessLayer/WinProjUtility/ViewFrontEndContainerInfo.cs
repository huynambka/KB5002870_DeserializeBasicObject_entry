using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class ViewFrontEndContainerInfo : FrontEndContainerInfo
{
	private readonly WinProjProperty _propertiesXmlProperty;

	internal static int PropertiesXmlPid => 574619695;

	internal override Property GetProperty(int pid)
	{
		if (PropertiesXmlPid == pid)
		{
			return _propertiesXmlProperty;
		}
		return base.GetProperty(pid);
	}

	internal ViewFrontEndContainerInfo(ContainerID containerID, int pidMask, int guidPid, Guid entityTypeGuid, IPlatformContext context)
		: base(containerID, pidMask, guidPid, entityTypeGuid, context)
	{
		_propertiesXmlProperty = new WinProjProperty(PropertyType.StringEng96, 574619695, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "PFE_PROPERTIES", 65532, VarEnum.VT_BSTR, "MSP_PROJECT_FRONT_END", Classification.Core, isFixedLength: false, mayDefer: true);
	}
}
