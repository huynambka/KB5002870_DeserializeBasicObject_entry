using Microsoft.Internal.Diagnostics;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal class OsiSystemHealthAvailabilityLogger : OsiSystemHealthLoggerBase
{
	public OsiSystemHealthAvailabilityLogger(LogCategory osiLogCategory)
		: base(osiLogCategory, TaggingUtilities.ReserveTag(4468745u), TaggingUtilities.ReserveTag(5855434u), TaggingUtilities.ReserveTag(5855435u), SystemHealthType.Availability)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)

}
