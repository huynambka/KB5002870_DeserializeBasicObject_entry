using System;
using Microsoft.SharePoint.Administration.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPRetryAfterArray
{
	private static DateTime[] m_lastSucessfulTimeStampArray;

	private static int m_healthScore;

	static SPRetryAfterArray()
	{
		ULS.SendTraceTag(36811670u, (ULSCat)1, (ULSTraceLevel)100, "SPRetryAfterArray:SPRetryAfterArray Creating Static Array", new object[0]);
		if (m_lastSucessfulTimeStampArray == null)
		{
			m_lastSucessfulTimeStampArray = new DateTime[11];
			DateTime now = DateTime.Now;
			for (int i = 0; i < m_lastSucessfulTimeStampArray.Length; i++)
			{
				m_lastSucessfulTimeStampArray[i] = now;
			}
		}
	}

	public static void ResetRetryAfterArray(int newHealthScore)
	{
		ULS.SendTraceTag(36811671u, (ULSCat)1, (ULSTraceLevel)100, "SPRetryAfterArray:ResetRetryAfterArray CurrentHealthScore: {0}; NewHealthScore: {1}", new object[2] { m_healthScore, newHealthScore });
		if (!IsValid())
		{
			ULS.SendTraceTag(36811672u, (ULSCat)1, (ULSTraceLevel)100, "SPRetryAfterArray:ResetRetryAfterArray ALERT: ARRAY OR HEALTHSCORE INVALID _lastSucessfulTimeStampArray", new object[0]);
			return;
		}
		if (m_healthScore == newHealthScore || newHealthScore == 10)
		{
			ULS.SendTraceTag(36811673u, (ULSCat)1, (ULSTraceLevel)100, "SPRetryAfterArray:ResetRetryAfterArray Cannot Reset Array for NewHealthScore: {0}", new object[1] { newHealthScore });
			return;
		}
		DateTime[] array = new DateTime[11];
		ArrayRange arrayRange = null;
		arrayRange = ((m_healthScore >= newHealthScore) ? new ArrayRange(newHealthScore + 1, m_healthScore) : new ArrayRange(m_healthScore + 1, newHealthScore));
		Array.Copy(m_lastSucessfulTimeStampArray, array, 10);
		if (m_healthScore < newHealthScore)
		{
			DateTime now = DateTime.Now;
			for (int i = arrayRange.Start; i <= arrayRange.End; i++)
			{
				array[i] = now;
			}
		}
		else
		{
			for (int j = arrayRange.Start; j <= arrayRange.End; j++)
			{
				ref DateTime reference = ref array[j];
				reference = DateTime.MinValue;
			}
		}
		m_lastSucessfulTimeStampArray = array;
		m_healthScore = newHealthScore;
		ULS.SendTraceTag(36811674u, (ULSCat)1, (ULSTraceLevel)100, "SPRetryAfterArray:ResetRetryAfterArray currentHealthScore updated: {0}", new object[1] { m_healthScore });
		DateTime dateTime = array[7];
		if (dateTime != DateTime.MinValue && (int)(DateTime.Now - dateTime).TotalMinutes >= 10)
		{
			ULS.SendTraceTag(36811675u, (ULSCat)1, (ULSTraceLevel)100, "SPRetryAfterArray:ResetRetryAfterArray THRESHOLD SEVEN ALERT", new object[0]);
		}
	}

	private static bool IsValid()
	{
		try
		{
			if (m_lastSucessfulTimeStampArray != null && m_healthScore >= 0 && m_healthScore <= 10)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36811676u, (ULSCat)1, (ULSTraceLevel)10, "SPRetryAfterArray:IsValid {0}", new object[1] { ex.Message });
		}
		return false;
	}

	public static int GetRetryAfterInSeconds(int threshold)
	{
		int num = 30;
		try
		{
			if (threshold < 0 || threshold > 10)
			{
				ULS.SendTraceTag(36811677u, (ULSCat)1, (ULSTraceLevel)100, "SPRetryAfterArray:GetRetryAfterInSeconds   Invalid Threshold: {0}", new object[1] { threshold });
				return num;
			}
			DateTime now = DateTime.Now;
			DateTime dateTime = m_lastSucessfulTimeStampArray[threshold];
			int val = (int)(now - dateTime).TotalSeconds;
			num = Math.Min(num, val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36811678u, (ULSCat)1, (ULSTraceLevel)10, "SPRetryAfterArray:GetRetryAfterInSeconds Cannot Compute RetryAfter: threshold {0}, {1}", new object[2] { threshold, ex.Message });
		}
		return num;
	}
}
