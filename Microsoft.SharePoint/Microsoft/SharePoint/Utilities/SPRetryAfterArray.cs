using System;
using Microsoft.SharePoint.Administration.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02003557 RID: 13655
	internal static class SPRetryAfterArray
	{
		// Token: 0x0601FC8B RID: 130187 RVA: 0x00B01D54 File Offset: 0x00AFFF54
		static SPRetryAfterArray()
		{
			ULS.SendTraceTag(36811670U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPRetryAfterArray:SPRetryAfterArray Creating Static Array", new object[0]);
			if (SPRetryAfterArray.m_lastSucessfulTimeStampArray == null)
			{
				SPRetryAfterArray.m_lastSucessfulTimeStampArray = new DateTime[11];
				DateTime now = DateTime.Now;
				for (int i = 0; i < SPRetryAfterArray.m_lastSucessfulTimeStampArray.Length; i++)
				{
					SPRetryAfterArray.m_lastSucessfulTimeStampArray[i] = now;
				}
			}
		}

		// Token: 0x0601FC8C RID: 130188 RVA: 0x00B01DB8 File Offset: 0x00AFFFB8
		public static void ResetRetryAfterArray(int newHealthScore)
		{
			ULS.SendTraceTag(36811671U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPRetryAfterArray:ResetRetryAfterArray CurrentHealthScore: {0}; NewHealthScore: {1}", new object[]
			{
				SPRetryAfterArray.m_healthScore,
				newHealthScore
			});
			if (!SPRetryAfterArray.IsValid())
			{
				ULS.SendTraceTag(36811672U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPRetryAfterArray:ResetRetryAfterArray ALERT: ARRAY OR HEALTHSCORE INVALID _lastSucessfulTimeStampArray", new object[0]);
				return;
			}
			if (SPRetryAfterArray.m_healthScore == newHealthScore || newHealthScore == 10)
			{
				ULS.SendTraceTag(36811673U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPRetryAfterArray:ResetRetryAfterArray Cannot Reset Array for NewHealthScore: {0}", new object[] { newHealthScore });
				return;
			}
			DateTime[] array = new DateTime[11];
			ArrayRange arrayRange;
			if (SPRetryAfterArray.m_healthScore < newHealthScore)
			{
				arrayRange = new ArrayRange(SPRetryAfterArray.m_healthScore + 1, newHealthScore);
			}
			else
			{
				arrayRange = new ArrayRange(newHealthScore + 1, SPRetryAfterArray.m_healthScore);
			}
			Array.Copy(SPRetryAfterArray.m_lastSucessfulTimeStampArray, array, 10);
			if (SPRetryAfterArray.m_healthScore < newHealthScore)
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
					array[j] = DateTime.MinValue;
				}
			}
			SPRetryAfterArray.m_lastSucessfulTimeStampArray = array;
			SPRetryAfterArray.m_healthScore = newHealthScore;
			ULS.SendTraceTag(36811674U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPRetryAfterArray:ResetRetryAfterArray currentHealthScore updated: {0}", new object[] { SPRetryAfterArray.m_healthScore });
			DateTime dateTime = array[7];
			if (dateTime != DateTime.MinValue && (int)(DateTime.Now - dateTime).TotalMinutes >= 10)
			{
				ULS.SendTraceTag(36811675U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPRetryAfterArray:ResetRetryAfterArray THRESHOLD SEVEN ALERT", new object[0]);
			}
		}

		// Token: 0x0601FC8D RID: 130189 RVA: 0x00B01F70 File Offset: 0x00B00170
		private static bool IsValid()
		{
			try
			{
				if (SPRetryAfterArray.m_lastSucessfulTimeStampArray != null && SPRetryAfterArray.m_healthScore >= 0 && SPRetryAfterArray.m_healthScore <= 10)
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36811676U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPRetryAfterArray:IsValid {0}", new object[] { ex.Message });
			}
			return false;
		}

		// Token: 0x0601FC8E RID: 130190 RVA: 0x00B01FD4 File Offset: 0x00B001D4
		public static int GetRetryAfterInSeconds(int threshold)
		{
			int num = 30;
			try
			{
				if (threshold < 0 || threshold > 10)
				{
					ULS.SendTraceTag(36811677U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "SPRetryAfterArray:GetRetryAfterInSeconds   Invalid Threshold: {0}", new object[] { threshold });
					return num;
				}
				DateTime now = DateTime.Now;
				DateTime dateTime = SPRetryAfterArray.m_lastSucessfulTimeStampArray[threshold];
				int num2 = (int)(now - dateTime).TotalSeconds;
				num = Math.Min(num, num2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36811678U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPRetryAfterArray:GetRetryAfterInSeconds Cannot Compute RetryAfter: threshold {0}, {1}", new object[] { threshold, ex.Message });
			}
			return num;
		}

		// Token: 0x04019F60 RID: 106336
		private static DateTime[] m_lastSucessfulTimeStampArray;

		// Token: 0x04019F61 RID: 106337
		private static int m_healthScore;
	}
}
