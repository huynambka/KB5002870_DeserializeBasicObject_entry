using Microsoft.Internal.Diagnostics;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal class OsiSystemHealthActivityLogger : OsiSystemHealthLoggerBase
{
	public OsiSystemHealthActivityLogger(LogCategory osiLogCategory)
		: base(osiLogCategory, TaggingUtilities.ReserveTag(4468746u), TaggingUtilities.ReserveTag(5855436u), TaggingUtilities.ReserveTag(5855437u), SystemHealthType.Activity)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)

}
