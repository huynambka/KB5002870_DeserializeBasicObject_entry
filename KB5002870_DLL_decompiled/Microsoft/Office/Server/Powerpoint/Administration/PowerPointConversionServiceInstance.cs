using System.Runtime.InteropServices;
using Microsoft.Office.Server.PowerPoint.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.PowerPoint.Administration;

[Guid("1876EE94-C293-45F6-BA65-D6982F04F6C2")]
internal sealed class PowerPointConversionServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => ResourceManager.GetString("PowerPointConversionServiceName");

	public PowerPointConversionServiceInstance()
	{
	}

	public PowerPointConversionServiceInstance(SPServer server, PowerPointConversionService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public PowerPointConversionServiceInstance(string name, SPServer server, PowerPointConversionService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole)
		{
			return 2 == (int)serverRole;
		}
		return true;
	}
}
