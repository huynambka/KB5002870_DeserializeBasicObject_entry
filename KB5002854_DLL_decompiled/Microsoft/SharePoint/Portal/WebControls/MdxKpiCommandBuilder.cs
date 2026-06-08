using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class MdxKpiCommandBuilder
{
	private Kpi kpi;

	private AdomdConnection connection;

	private List<string> memberSlices = new List<string>();

	private List<List<string>> tupleSlices = new List<List<string>>();

	public Kpi Kpi
	{
		get
		{
			return kpi;
		}
		set
		{
			kpi = value;
		}
	}

	public AdomdConnection Connection
	{
		get
		{
			return connection;
		}
		set
		{
			connection = value;
		}
	}

	public bool HasGoalMeasureName => !string.IsNullOrEmpty(GoalMeasureName);

	public bool HasStatusMeasureName => !string.IsNullOrEmpty(StatusMeasureName);

	public bool HasTrendMeasureName => !string.IsNullOrEmpty(TrendMeasureName);

	private string CubeName => kpi.ParentCube.Name;

	private string ValueMeasureName => kpi.Properties["KPI_VALUE"].Value as string;

	private string GoalMeasureName => kpi.Properties["KPI_GOAL"].Value as string;

	private string TrendMeasureName => kpi.Properties["KPI_TREND"].Value as string;

	private string StatusMeasureName => kpi.Properties["KPI_STATUS"].Value as string;

	public AdomdCommand GetCommand()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		if (Kpi == (Kpi)null)
		{
			throw new InvalidOperationException();
		}
		if (Connection == null)
		{
			throw new InvalidOperationException();
		}
		if (CubeName.Contains("]"))
		{
			throw new InvalidOperationException();
		}
		List<AdomdParameter> list = new List<AdomdParameter>();
		StringBuilder stringBuilder = new StringBuilder("SELECT { strtomember(@V, CONSTRAINED)");
		list.Add(new AdomdParameter("V", (object)ValueMeasureName));
		if (!string.IsNullOrEmpty(GoalMeasureName))
		{
			stringBuilder.Append(", strtomember(@G, CONSTRAINED)");
			list.Add(new AdomdParameter("G", (object)GoalMeasureName));
		}
		if (!string.IsNullOrEmpty(StatusMeasureName))
		{
			stringBuilder.Append(", strtomember(@S, CONSTRAINED)");
			list.Add(new AdomdParameter("S", (object)StatusMeasureName));
		}
		if (!string.IsNullOrEmpty(TrendMeasureName))
		{
			stringBuilder.Append(", strtomember(@T, CONSTRAINED)");
			list.Add(new AdomdParameter("T", (object)TrendMeasureName));
		}
		stringBuilder.Append(" } ON COLUMNS FROM ");
		int uniqueId = 0;
		StringBuilder stringBuilder2 = null;
		bool flag = false;
		if (tupleSlices.Count > 0)
		{
			stringBuilder2 = new StringBuilder();
			bool flag2 = true;
			foreach (List<string> tupleSlice in tupleSlices)
			{
				if (tupleSlice.Count > 0)
				{
					flag = tupleSlice.Count > 1;
					if (!flag2)
					{
						stringBuilder2.Append(" , ");
					}
					flag2 = false;
					stringBuilder2.Append(" { ");
					AppendCommaDelimitedParameters(stringBuilder2, tupleSlice, list, ref uniqueId);
					stringBuilder2.Append(" } ");
				}
			}
		}
		StringBuilder stringBuilder3 = null;
		if (memberSlices.Count > 0)
		{
			stringBuilder3 = new StringBuilder();
			AppendCommaDelimitedParameters(stringBuilder3, memberSlices, list, ref uniqueId);
			ULS.SendTraceTag(926508663u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "KPI query command contains filters and/or multi-column slices. The command text is: \"{0}\"", stringBuilder);
		}
		if (stringBuilder2 != null && flag)
		{
			stringBuilder.Append(" ( SELECT ( ");
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append(" ) ON COLUMNS FROM [");
			stringBuilder.Append(CubeName);
			stringBuilder.Append("] ) ");
			stringBuilder2 = null;
		}
		else
		{
			stringBuilder.Append(" [");
			stringBuilder.Append(CubeName);
			stringBuilder.Append("] ");
		}
		if (stringBuilder2 != null || stringBuilder3 != null)
		{
			stringBuilder.Append(" Where ( ");
			if (stringBuilder3 == null)
			{
				stringBuilder.Append(stringBuilder2.ToString());
			}
			else if (stringBuilder2 == null)
			{
				stringBuilder.Append(stringBuilder3.ToString());
			}
			else
			{
				stringBuilder.Append(stringBuilder2.ToString());
				stringBuilder.Append(" , ");
				stringBuilder.Append(stringBuilder3.ToString());
			}
			stringBuilder.Append(" ) ");
		}
		AdomdCommand val = new AdomdCommand(stringBuilder.ToString(), Connection);
		foreach (AdomdParameter item in list)
		{
			val.Parameters.Add(item);
		}
		return val;
	}

	public void AddSlice(string slice)
	{
		if (slice.Trim().StartsWith("{", StringComparison.OrdinalIgnoreCase))
		{
			string[] slice2 = slice.Trim(' ', '{', '}').Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			AddSlice(slice2);
		}
		else
		{
			memberSlices.Add(slice);
		}
	}

	public void AddSlice(IEnumerable<string> slice)
	{
		tupleSlices.Add(new List<string>(slice));
	}

	private static void AppendCommaDelimitedParameters(StringBuilder builder, IEnumerable<string> parameterValues, List<AdomdParameter> parameters, ref int uniqueId)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		bool flag = true;
		checked
		{
			foreach (string parameterValue in parameterValues)
			{
				if (!flag)
				{
					builder.Append(" , ");
				}
				flag = false;
				string text = "SliceParam" + uniqueId.ToString(CultureInfo.InvariantCulture);
				builder.Append(string.Format(CultureInfo.InvariantCulture, "strtomember( @{0}, CONSTRAINED )", new object[1] { text }));
				parameters.Add(new AdomdParameter(text, (object)parameterValue));
				flag = false;
				uniqueId++;
			}
		}
	}
}
