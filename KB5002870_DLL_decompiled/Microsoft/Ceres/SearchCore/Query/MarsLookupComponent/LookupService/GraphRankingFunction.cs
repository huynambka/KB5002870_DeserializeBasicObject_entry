using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class GraphRankingFunction
{
	private static readonly LogContext log = GraphRankingModelJson.LogContext;

	public static double Min(List<double> values)
	{
		return values.Min();
	}

	public static double Max(List<double> values)
	{
		return values.Max();
	}

	public static double Sum(List<double> values)
	{
		return values.Sum();
	}

	public static double Average(List<double> values)
	{
		return values.Average();
	}

	public static double TimeDecay(double halftime, Edge edge)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return TimeDecay(halftime, edge, DateTime.UtcNow);
	}

	internal static double TimeDecay(double halftime, Edge edge, DateTime timeInUtcNow)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		EdgeProperties properties = ((Edge)(ref edge)).Properties;
		DateTime time = ((EdgeProperties)(ref properties)).Time;
		if (timeInUtcNow <= time)
		{
			return 1.0;
		}
		double totalHours = timeInUtcNow.Subtract(time).TotalHours;
		return halftime / (totalHours + halftime);
	}

	public static double EdgeTime(Edge edge)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		long timeNowInTicks = GraphRankingModelJson.TimeNowInTicks;
		EdgeProperties properties = ((Edge)(ref edge)).Properties;
		long num = (timeNowInTicks - ((EdgeProperties)(ref properties)).Time.Ticks) / 10000000;
		long num2 = 3204608L;
		long num3 = num2 - 1987200;
		long num4 = num3 - 1175040;
		long num5;
		if (num >= 0)
		{
			num5 = ((num >= 0 && num <= 5184000) ? (8388608 - num) : ((num > 5184000 && num <= 124416000) ? (num2 - (num - 5184000) / 60) : ((num <= 124416000 || num > 4354560000L) ? (num4 - (num - 4354560000L) / 31536000) : (num3 - (num - 124416000) / 3600))));
		}
		else
		{
			ULSCat msoulscat_SEARCH_Logs = ULSCat.msoulscat_SEARCH_Logs;
			LogContext obj = log;
			object[] array = new object[5]
			{
				((Edge)(ref edge)).ObjectId,
				null,
				null,
				null,
				null
			};
			EdgeProperties properties2 = ((Edge)(ref edge)).Properties;
			array[1] = ((EdgeProperties)(ref properties2)).Time;
			EdgeProperties properties3 = ((Edge)(ref edge)).Properties;
			array[2] = ((EdgeProperties)(ref properties3)).Time.Ticks;
			array[3] = GraphRankingModelJson.TimeNowInTicks;
			array[4] = num;
			ULS.SendTraceTag(6100514u, (ULSCatBase)(object)msoulscat_SEARCH_Logs, (ULSTraceLevel)10, obj.Format("Edge pointing to DocId = '{0}', TimeStamp = '{1}', TimeInTicks = '{2}', NowInTicks = '{3}'. AgeInSeconds = '{4}'. The edge time seems to be in the future.", array));
			num5 = 8388608L;
		}
		if (log.IsVerboseExEnabled())
		{
			ULSCat msoulscat_SEARCH_Logs2 = ULSCat.msoulscat_SEARCH_Logs;
			LogContext obj2 = log;
			object[] array2 = new object[5]
			{
				((Edge)(ref edge)).ObjectId,
				null,
				null,
				null,
				null
			};
			EdgeProperties properties4 = ((Edge)(ref edge)).Properties;
			array2[1] = ((EdgeProperties)(ref properties4)).Time;
			EdgeProperties properties5 = ((Edge)(ref edge)).Properties;
			array2[2] = ((EdgeProperties)(ref properties5)).Time.Ticks;
			array2[3] = GraphRankingModelJson.TimeNowInTicks;
			array2[4] = num5;
			ULS.SendTraceTag(6100515u, (ULSCatBase)(object)msoulscat_SEARCH_Logs2, (ULSTraceLevel)200, obj2.Format("Edge pointing to DocId = '{0}', with EdgeTime = '{1}', EdgeTimeInTicks = '{2}', TimeNowInTicks = '{3}', EdgeRank = '{4}'", array2));
		}
		return num5;
	}

	public static double EdgeWeight(Edge edge)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		EdgeProperties properties = ((Edge)(ref edge)).Properties;
		return ((EdgeProperties)(ref properties)).Weight;
	}

	public static double One(Edge edge)
	{
		return 1.0;
	}
}
