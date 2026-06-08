using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.PowerPoint.Administration;

[Guid("50C655AC-3D82-4DEE-AFF1-035C987B16E4")]
[SupportedServiceApplication("030C2E59-1125-4043-A033-BC2555554CE4", "1.0.0.0", typeof(PowerPointConversionServiceApplicationProxy))]
internal sealed class PowerPointConversionServiceProxy : SPIisWebServiceProxy
{
	public static PowerPointConversionServiceProxy Local
	{
		get
		{
			PowerPointConversionServiceProxy result = null;
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				result = local.GetObject(string.Empty, ((SPPersistedObject)local).Id, typeof(PowerPointConversionServiceProxy)) as PowerPointConversionServiceProxy;
			}
			return result;
		}
	}

	public PowerPointConversionServiceProxy()
	{
	}

	public PowerPointConversionServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	public PowerPointConversionServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}
}
