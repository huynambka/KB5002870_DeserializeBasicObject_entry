using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Streaming;

internal static class NativeMethods
{
	private const uint EVENT_ACTIVITY_CTRL_GET_ID = 1u;

	private const uint EVENT_ACTIVITY_CTRL_SET_ID = 2u;

	private const uint MSMD_EXTENDED_ACIVITY_ID_TYPE_USER = 0u;

	private const uint MSMD_EXTENDED_ACIVITY_ID_TYPE_CURRENT = 1u;

	[DllImport("advapi32.dll")]
	private static extern uint EventActivityIdControl(uint controlCode, ref Guid activityId);

	[DllImport("msolap_xl_ext.dll")]
	private static extern uint MsmdGetExtendedActivityIdFromTls(uint activityIdType, ref Guid activityId);

	internal static Guid GetETWActivityID()
	{
		Guid activityId = Guid.Empty;
		EventActivityIdControl(1u, ref activityId);
		return activityId;
	}

	internal static void SetETWActivityID(Guid activityID)
	{
		EventActivityIdControl(2u, ref activityID);
	}

	internal static Guid GetClientActivityID()
	{
		Guid activityId = Guid.Empty;
		MsmdGetExtendedActivityIdFromTls(0u, ref activityId);
		return activityId;
	}

	internal static Guid GetCurrentActivityID()
	{
		Guid activityId = Guid.Empty;
		MsmdGetExtendedActivityIdFromTls(1u, ref activityId);
		return activityId;
	}
}
