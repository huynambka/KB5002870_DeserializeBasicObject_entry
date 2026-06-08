using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBucketHealthScoreCalculator : SPHealthScoreCalculator
{
	internal static double[] DefaultProcessorScoreBuckets = new double[10] { 20.0, 28.0, 36.0, 40.0, 45.0, 55.0, 65.0, 75.0, 85.0, 101.0 };

	internal static double[] DefaultMemoryScoreBuckets = new double[10] { 1000.0, 500.0, 400.0, 300.0, 200.0, 100.0, 80.0, 60.0, 40.0, 20.0 };

	internal static double[] DefaultASPNETQueueLength = new double[10] { 1E-06, 1.0, 2.0, 4.0, 8.0, 16.0, 32.0, 64.0, 82.0, 100.0 };

	internal static double[] DefaultASPNETWaitTime = new double[10] { 10.0, 50.0, 100.0, 200.0, 400.0, 800.0, 1000.0, 2000.0, 4000.0, 15000.0 };

	internal static double[] DefaultASPNETRequestsCurrent = ComputeDefaultASPNETCRequestsCurrent();

	[Persisted]
	private bool m_IsASC = true;

	[Persisted]
	private double[] m_ScoreBuckets;

	public bool IsASC => m_IsASC;

	public SPBucketHealthScoreCalculator()
	{
	}

	public SPBucketHealthScoreCalculator(double[] buckets, bool isASC)
	{
		if (buckets == null || buckets.Length == 0)
		{
			throw new ArgumentOutOfRangeException("buckets");
		}
		m_IsASC = isASC;
		SetScoreBuckets(buckets);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append("[");
		double[] scoreBuckets = m_ScoreBuckets;
		for (int i = 0; i < scoreBuckets.Length; i++)
		{
			stringBuilder.Append(scoreBuckets[i].ToString("F1", CultureInfo.InvariantCulture));
			stringBuilder.Append(",");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	public double[] GetScoreBuckets()
	{
		double[] array = new double[m_ScoreBuckets.Length];
		Array.Copy(m_ScoreBuckets, array, m_ScoreBuckets.Length);
		return array;
	}

	public void SetScoreBuckets(double[] buckets)
	{
		if (buckets == null || buckets.Length == 0)
		{
			throw new ArgumentOutOfRangeException("buckets");
		}
		if (!validateBuckets(buckets, IsASC))
		{
			throw new ArgumentException(SPResource.GetString("HealthScoreBucketsInvalid"));
		}
		m_ScoreBuckets = buckets;
	}

	public override int CalculateScore(double value)
	{
		if (double.IsNaN(value))
		{
			return 0;
		}
		double num = (IsASC ? ComputeAsAsc(value) : ComputeAsDesc(value));
		return (int)Math.Round(num * 10.0, 0, MidpointRounding.AwayFromZero);
	}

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
		double[] array = new double[10]
		{
			6.0 * (double)num,
			8.0 * (double)num,
			10.0 * (double)num,
			12 * num,
			0.0,
			0.0,
			0.0,
			0.0,
			0.0,
			0.0
		};
		for (int i = 4; i < DefaultASPNETQueueLength.Length; i++)
		{
			array[i] = array[3] + DefaultASPNETQueueLength[i];
		}
		array[9] = Math.Max(500.0, array[9]);
		return array;
	}

	private static bool validateBuckets(double[] buckets, bool isASC)
	{
		bool result = true;
		double num = (isASC ? double.MinValue : double.MaxValue);
		foreach (double num2 in buckets)
		{
			if (isASC)
			{
				if (num2 < num)
				{
					result = false;
					break;
				}
			}
			else if (num2 > num)
			{
				result = false;
				break;
			}
			num = num2;
		}
		return result;
	}

	private double ComputeAsAsc(double value)
	{
		double result = 0.0;
		if (value > m_ScoreBuckets[m_ScoreBuckets.Length - 1])
		{
			result = 1.0;
		}
		else
		{
			for (int i = 0; i < m_ScoreBuckets.Length; i++)
			{
				if (value < m_ScoreBuckets[i])
				{
					result = (double)i / (double)m_ScoreBuckets.Length;
					break;
				}
			}
		}
		return result;
	}

	private double ComputeAsDesc(double value)
	{
		double result = 0.0;
		if (value < m_ScoreBuckets[m_ScoreBuckets.Length - 1])
		{
			result = 1.0;
		}
		else
		{
			for (int i = 0; i < m_ScoreBuckets.Length; i++)
			{
				if (value > m_ScoreBuckets[i])
				{
					result = (double)i / (double)m_ScoreBuckets.Length;
					break;
				}
			}
		}
		return result;
	}
}
