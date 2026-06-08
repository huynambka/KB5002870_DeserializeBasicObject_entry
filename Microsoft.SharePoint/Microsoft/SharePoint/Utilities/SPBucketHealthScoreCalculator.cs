using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002053 RID: 8275
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBucketHealthScoreCalculator : SPHealthScoreCalculator
	{
		// Token: 0x170061AF RID: 25007
		// (get) Token: 0x060145BA RID: 83386 RVA: 0x007E015E File Offset: 0x007DE35E
		public bool IsASC
		{
			get
			{
				return this.m_IsASC;
			}
		}

		// Token: 0x060145BB RID: 83387 RVA: 0x007E0166 File Offset: 0x007DE366
		public SPBucketHealthScoreCalculator()
		{
		}

		// Token: 0x060145BC RID: 83388 RVA: 0x007E0175 File Offset: 0x007DE375
		public SPBucketHealthScoreCalculator(double[] buckets, bool isASC)
		{
			if (buckets == null || buckets.Length == 0)
			{
				throw new ArgumentOutOfRangeException("buckets");
			}
			this.m_IsASC = isASC;
			this.SetScoreBuckets(buckets);
		}

		// Token: 0x060145BD RID: 83389 RVA: 0x007E01A8 File Offset: 0x007DE3A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("[");
			double[] scoreBuckets = this.m_ScoreBuckets;
			for (int i = 0; i < scoreBuckets.Length; i++)
			{
				stringBuilder.Append(scoreBuckets[i].ToString("F1", CultureInfo.InvariantCulture));
				stringBuilder.Append(",");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060145BE RID: 83390 RVA: 0x007E022C File Offset: 0x007DE42C
		public double[] GetScoreBuckets()
		{
			double[] array = new double[this.m_ScoreBuckets.Length];
			Array.Copy(this.m_ScoreBuckets, array, this.m_ScoreBuckets.Length);
			return array;
		}

		// Token: 0x060145BF RID: 83391 RVA: 0x007E025C File Offset: 0x007DE45C
		public void SetScoreBuckets(double[] buckets)
		{
			if (buckets == null || buckets.Length == 0)
			{
				throw new ArgumentOutOfRangeException("buckets");
			}
			if (!SPBucketHealthScoreCalculator.validateBuckets(buckets, this.IsASC))
			{
				throw new ArgumentException(SPResource.GetString("HealthScoreBucketsInvalid", new object[0]));
			}
			this.m_ScoreBuckets = buckets;
		}

		// Token: 0x060145C0 RID: 83392 RVA: 0x007E029C File Offset: 0x007DE49C
		public override int CalculateScore(double value)
		{
			if (double.IsNaN(value))
			{
				return 0;
			}
			double num = (this.IsASC ? this.ComputeAsAsc(value) : this.ComputeAsDesc(value));
			return (int)Math.Round(num * 10.0, 0, MidpointRounding.AwayFromZero);
		}

		// Token: 0x060145C1 RID: 83393 RVA: 0x007E02E0 File Offset: 0x007DE4E0
		internal static double[] ComputeDefaultASPNETCRequestsCurrent()
		{
			int num = 4;
			try
			{
				num = Environment.ProcessorCount;
			}
			catch
			{
			}
			double[] array = new double[10];
			array[0] = 6.0 * (double)num;
			array[1] = 8.0 * (double)num;
			array[2] = 10.0 * (double)num;
			array[3] = (double)(12 * num);
			for (int i = 4; i < SPBucketHealthScoreCalculator.DefaultASPNETQueueLength.Length; i++)
			{
				array[i] = array[3] + SPBucketHealthScoreCalculator.DefaultASPNETQueueLength[i];
			}
			array[9] = Math.Max(500.0, array[9]);
			return array;
		}

		// Token: 0x060145C2 RID: 83394 RVA: 0x007E0380 File Offset: 0x007DE580
		private static bool validateBuckets(double[] buckets, bool isASC)
		{
			bool flag = true;
			double num = (isASC ? double.MinValue : double.MaxValue);
			foreach (double num2 in buckets)
			{
				if (isASC)
				{
					if (num2 < num)
					{
						flag = false;
						break;
					}
				}
				else if (num2 > num)
				{
					flag = false;
					break;
				}
				num = num2;
			}
			return flag;
		}

		// Token: 0x060145C3 RID: 83395 RVA: 0x007E03D8 File Offset: 0x007DE5D8
		private double ComputeAsAsc(double value)
		{
			double num = 0.0;
			if (value > this.m_ScoreBuckets[this.m_ScoreBuckets.Length - 1])
			{
				num = 1.0;
			}
			else
			{
				for (int i = 0; i < this.m_ScoreBuckets.Length; i++)
				{
					if (value < this.m_ScoreBuckets[i])
					{
						num = (double)i / (double)this.m_ScoreBuckets.Length;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x060145C4 RID: 83396 RVA: 0x007E0440 File Offset: 0x007DE640
		private double ComputeAsDesc(double value)
		{
			double num = 0.0;
			if (value < this.m_ScoreBuckets[this.m_ScoreBuckets.Length - 1])
			{
				num = 1.0;
			}
			else
			{
				for (int i = 0; i < this.m_ScoreBuckets.Length; i++)
				{
					if (value > this.m_ScoreBuckets[i])
					{
						num = (double)i / (double)this.m_ScoreBuckets.Length;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x0400D514 RID: 54548
		internal static double[] DefaultProcessorScoreBuckets = new double[] { 20.0, 28.0, 36.0, 40.0, 45.0, 55.0, 65.0, 75.0, 85.0, 101.0 };

		// Token: 0x0400D515 RID: 54549
		internal static double[] DefaultMemoryScoreBuckets = new double[] { 1000.0, 500.0, 400.0, 300.0, 200.0, 100.0, 80.0, 60.0, 40.0, 20.0 };

		// Token: 0x0400D516 RID: 54550
		internal static double[] DefaultASPNETQueueLength = new double[] { 1E-06, 1.0, 2.0, 4.0, 8.0, 16.0, 32.0, 64.0, 82.0, 100.0 };

		// Token: 0x0400D517 RID: 54551
		internal static double[] DefaultASPNETWaitTime = new double[] { 10.0, 50.0, 100.0, 200.0, 400.0, 800.0, 1000.0, 2000.0, 4000.0, 15000.0 };

		// Token: 0x0400D518 RID: 54552
		internal static double[] DefaultASPNETRequestsCurrent = SPBucketHealthScoreCalculator.ComputeDefaultASPNETCRequestsCurrent();

		// Token: 0x0400D519 RID: 54553
		[Persisted]
		private bool m_IsASC = true;

		// Token: 0x0400D51A RID: 54554
		[Persisted]
		private double[] m_ScoreBuckets;
	}
}
