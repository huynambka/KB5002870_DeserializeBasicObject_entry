using System.Runtime.InteropServices;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Visio.Server.Administration;

[Guid("C3BC3DBE-3672-40b8-95F8-6B91CF4F12E1")]
internal class VisioGraphicsServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => StringResourceManager.GetString("VisioGraphicsServiceWebApplicationName");

	public VisioGraphicsServiceInstance()
	{
	}

	internal VisioGraphicsServiceInstance(string name, SPServer server, VisioGraphicsService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	internal VisioGraphicsServiceInstance(SPServer server, VisioGraphicsService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 1 != (int)serverRole)
		{
			return 2 == (int)serverRole;
		}
		return true;
	}
}
