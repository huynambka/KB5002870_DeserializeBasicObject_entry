using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ColumnSampleContainmentVerifier : ICandidateVerifier
{
	private int _numProbes;

	public int NumProbes
	{
		get
		{
			return _numProbes;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			_numProbes = value;
		}
	}

	public ColumnSampleContainmentVerifier()
	{
		NumProbes = 10;
	}

	public bool VerifyCandidate(RelationshipCandidate candidate)
	{
		if (candidate == null)
		{
			throw new ArgumentNullException("candidate");
		}
		ColumnHelperObject fromColumn = candidate.FromColumn;
		ColumnHelperObject toColumn = candidate.ToColumn;
		if (fromColumn.DataTypeClass != DataTypeClass.Integer && fromColumn.DataTypeClass != DataTypeClass.String)
		{
			return true;
		}
		RelationshipDetector detector = toColumn.Detector;
		object attachedValue = fromColumn.GetAttachedValue(AttachObjectKeys.ColumnContainmentTestStateKey);
		ColumnContainmentTestState columnContainmentTestState = attachedValue as ColumnContainmentTestState;
		if (columnContainmentTestState == null)
		{
			columnContainmentTestState = new ColumnContainmentTestState();
		}
		CollectSamplesIfNecessary(fromColumn, columnContainmentTestState);
		if (columnContainmentTestState.IsValueDistributionEmpty)
		{
			detector.DetectionStat.ColumnPairPrunedBySampleProbing++;
			return false;
		}
		string[] samplesInName = columnContainmentTestState.SamplesInName;
		long num = ProbeSamples(samplesInName, toColumn);
		bool flag;
		if (num >= samplesInName.Length)
		{
			flag = true;
		}
		else if (num <= 0)
		{
			flag = false;
		}
		else
		{
			long num2 = samplesInName.Length - num;
			long maxViolationsAllowed = detector.GetMaxViolationsAllowed(candidate);
			flag = num2 <= maxViolationsAllowed && ((fromColumn.DataTypeClass != DataTypeClass.String) ? (num2 <= 1) : (num2 <= 2));
		}
		if (!flag)
		{
			detector.DetectionStat.ColumnPairPrunedBySampleProbing++;
		}
		return flag;
	}

	private void CollectSamplesIfNecessary(ColumnHelperObject columnHelper, ColumnContainmentTestState state)
	{
		if (!state.IsValueDistributionEmpty && state.SamplesInName == null)
		{
			List<string> list = ((columnHelper.Cardinality > NumProbes + 5) ? CollectSamplesUsingItemFunction(columnHelper) : CollectSamplesUsingHeadFunction(columnHelper));
			if (list == null || list.Count == 0)
			{
				state.IsValueDistributionEmpty = true;
			}
			else
			{
				state.SamplesInName = list.ToArray();
			}
			columnHelper.SetAttachedValue(AttachObjectKeys.ColumnContainmentTestStateKey, state);
		}
	}

	private List<string> CollectSamplesUsingHeadFunction(ColumnHelperObject columnHelper)
	{
		RelationshipDetector detector = columnHelper.Detector;
		DataModelingSandbox sandbox = detector.Sandbox;
		DataModelingColumn column = columnHelper.Column;
		StringBuilder stringBuilder = new StringBuilder();
		string text = DataModelingUtil.QuoteName(column.Table.Name);
		string text2 = DataModelingUtil.QuoteName(column.Name);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "WITH MEMBER measures.X as {0}.{1}.CurrentMember.Name", text, text2);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("SELECT measures.X on 0, ");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "HEAD({0}.{1}.members, {2}) - {{{0}.{1}.[All], {0}.{1}.UNKNOWNMEMBER}} on 1", text, text2, NumProbes + 1);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " From {0}", DataModelingUtil.QuoteName(sandbox.ModelName));
		string commandText = stringBuilder.ToString();
		detector.DetectionStat.TotalHeadQueries++;
		List<string> list = new List<string>();
		using (new AutoTimer(detector.DetectionStat.HeadQueryTimer))
		{
			using (new GeminiAdomdCommand())
			{
				try
				{
					AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
					try
					{
						while (val.Read())
						{
							if (!val.IsDBNull(1))
							{
								string text3 = val.GetString(1);
								if (!string.IsNullOrEmpty(text3))
								{
									list.Add(text3);
								}
							}
						}
						return list;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (AdomdConnectionException)
				{
					return new List<string>();
				}
			}
		}
	}

	private List<string> CollectSamplesUsingItemFunction(ColumnHelperObject columnHelper)
	{
		RelationshipDetector detector = columnHelper.Detector;
		DataModelingSandbox sandbox = detector.Sandbox;
		DataModelingColumn column = columnHelper.Column;
		List<int> list = new List<int>();
		int num = NumProbes + 1;
		int maxValue = (int)((columnHelper.Cardinality > int.MaxValue) ? int.MaxValue : columnHelper.Cardinality);
		Random random = new Random();
		for (int i = 0; i < num; i++)
		{
			int item = random.Next(2, maxValue);
			if (list.Contains(item))
			{
				int j;
				for (j = 0; j < 3; j++)
				{
					item = random.Next(2, maxValue);
					if (!list.Contains(item))
					{
						break;
					}
				}
				if (j >= 3)
				{
					break;
				}
			}
			list.Add(item);
		}
		if (list.Count < num)
		{
			for (int k = 2; k < num + 2; k++)
			{
				if (!list.Contains(k))
				{
					list.Add(k);
					if (list.Count >= num)
					{
						break;
					}
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = DataModelingUtil.QuoteName(column.Table.Name);
		string text2 = DataModelingUtil.QuoteName(column.Name);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "WITH MEMBER measures.X as {0}.{1}.CurrentMember.Name", text, text2);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("SELECT measures.X on 0, ");
		stringBuilder.Append('{');
		for (int l = 0; l < list.Count; l++)
		{
			int num2 = list[l];
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.{1}.Members.Item({2})", text, text2, num2);
			if (l < list.Count - 1)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.Append('}');
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " - {{{0}.{1}.[All], {0}.{1}.UNKNOWNMEMBER}} on 1", text, text2);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " From {0}", DataModelingUtil.QuoteName(sandbox.ModelName));
		string commandText = stringBuilder.ToString();
		detector.DetectionStat.TotalHeadQueries++;
		List<string> list2 = new List<string>();
		using (new AutoTimer(detector.DetectionStat.HeadQueryTimer))
		{
			using (new GeminiAdomdCommand())
			{
				try
				{
					AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
					try
					{
						while (val.Read())
						{
							if (!val.IsDBNull(1))
							{
								string text3 = val.GetString(1);
								if (!string.IsNullOrEmpty(text3))
								{
									list2.Add(text3);
								}
							}
						}
						return list2;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (AdomdConnectionException)
				{
					return new List<string>();
				}
			}
		}
	}

	private long ProbeSamples(string[] samplesInName, ColumnHelperObject columnHelper)
	{
		RelationshipDetector detector = columnHelper.Detector;
		DataModelingSandbox sandbox = detector.Sandbox;
		DataModelingColumn column = columnHelper.Column;
		string text = DataModelingUtil.QuoteName(column.Table.Name);
		string text2 = DataModelingUtil.QuoteName(column.Name);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("with member Measures.X as count( ");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " Exists({0}.{1}.members, {{", text, text2);
		stringBuilder.AppendLine();
		for (int i = 0; i < samplesInName.Length; i++)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.{1}.&{2}", text, text2, DataModelingUtil.QuoteName(samplesInName[i]));
			if (i < samplesInName.Length - 1)
			{
				stringBuilder.Append(" , ");
			}
			stringBuilder.AppendLine();
		}
		stringBuilder.AppendLine("}))");
		stringBuilder.AppendLine("select Measures.X on 0");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " From {0}", DataModelingUtil.QuoteName(sandbox.ModelName));
		string commandText = stringBuilder.ToString();
		detector.DetectionStat.TotalProbeQueries++;
		using (new AutoTimer(detector.DetectionStat.ProbeQueryTimer))
		{
			using (new GeminiAdomdCommand())
			{
				try
				{
					AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
					try
					{
						if (val.Read() && !val.IsDBNull(0))
						{
							long @int = val.GetInt64(0);
							return @int - 1;
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (AdomdConnectionException)
				{
					return 0L;
				}
			}
		}
		return 0L;
	}
}
