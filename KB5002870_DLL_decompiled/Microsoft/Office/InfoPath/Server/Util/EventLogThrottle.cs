using System;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class EventLogThrottle
{
	internal enum ThresholdType
	{
		SessionStateSize,
		PostbacksPerSession,
		ActionsPerPostback,
		Size
	}

	internal static bool CompareThresholdAndLog(Solution solution, ThresholdType thresholdType, int value, bool documentWithAttachment)
	{
		bool result = false;
		switch (thresholdType)
		{
		case ThresholdType.SessionStateSize:
		{
			int num = FormsServiceHelper.MaxSizeOfUserFormState;
			if (documentWithAttachment)
			{
				try
				{
					num += EventFileAttachment.ThresholdForFileAttachment(num);
				}
				catch (OverflowException)
				{
					ULS.ShipAssertTag(1831957111u, ULSCat.msoulscat_formservices_runtime, false, "Overflow calculating File attachment session state threshold");
					num = int.MaxValue;
				}
			}
			if (value > num)
			{
				Monitoring.LogEventTag(1831957112u, MonitoringEvent.IpfsDoSSessionStateSize, solution, value.ToString(CultureInfo.InvariantCulture), FormsServiceHelper.MaxSizeOfUserFormState.ToString(CultureInfo.InvariantCulture));
				result = true;
			}
			break;
		}
		case ThresholdType.PostbacksPerSession:
			if (value > FormsServiceHelper.MaxPostbacksPerSession)
			{
				Monitoring.LogEventTag(1831957113u, MonitoringEvent.IpfsDoSPostbacksPerSession, solution, value.ToString(CultureInfo.InvariantCulture), FormsServiceHelper.MaxPostbacksPerSession.ToString(CultureInfo.InvariantCulture));
				result = true;
			}
			break;
		case ThresholdType.ActionsPerPostback:
			if (value > FormsServiceHelper.MaxUserActionsPerPostback)
			{
				Monitoring.LogEventTag(1831957114u, MonitoringEvent.IpfsDoSActionsPerPostback, solution, value.ToString(CultureInfo.InvariantCulture), FormsServiceHelper.MaxUserActionsPerPostback.ToString(CultureInfo.InvariantCulture));
				result = true;
			}
			break;
		}
		return result;
	}
}
