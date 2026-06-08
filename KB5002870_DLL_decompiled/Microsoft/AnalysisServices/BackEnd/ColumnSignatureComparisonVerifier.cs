using System;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ColumnSignatureComparisonVerifier : ICandidateVerifier
{
	private Hasher[] _hashers;

	public ColumnSignatureComparisonVerifier(int numSignatures)
	{
		if (numSignatures <= 0)
		{
			throw new ArgumentOutOfRangeException("numSignatures");
		}
		_hashers = HashFamily.GenerateHashFunctions(numSignatures);
	}

	public bool VerifyCandidate(RelationshipCandidate candidate)
	{
		ColumnHelperObject fromColumn = candidate.FromColumn;
		ColumnHelperObject toColumn = candidate.ToColumn;
		ColumnContainmentTestState columnContainmentTestState = Prepare(fromColumn);
		if (columnContainmentTestState.IsValueDistributionEmpty)
		{
			return false;
		}
		ColumnContainmentTestState columnContainmentTestState2 = Prepare(toColumn);
		if (columnContainmentTestState2.IsValueDistributionEmpty)
		{
			return false;
		}
		int[] signatures = columnContainmentTestState.Signatures;
		int[] signatures2 = columnContainmentTestState2.Signatures;
		RelationshipDetector detector = toColumn.Detector;
		int i = 0;
		for (int num = signatures.Length; i < num; i++)
		{
			if (signatures[i] < signatures2[i])
			{
				detector.DetectionStat.ColumnPairPrunedBySignatureComparison++;
				return false;
			}
		}
		return true;
	}

	private ColumnContainmentTestState Prepare(ColumnHelperObject columnHelper)
	{
		object attachedValue = columnHelper.GetAttachedValue(AttachObjectKeys.ColumnContainmentTestStateKey);
		ColumnContainmentTestState columnContainmentTestState = attachedValue as ColumnContainmentTestState;
		if (columnContainmentTestState == null)
		{
			columnContainmentTestState = new ColumnContainmentTestState();
		}
		if (columnContainmentTestState.IsValueDistributionEmpty)
		{
			return columnContainmentTestState;
		}
		if (columnContainmentTestState.Signatures != null)
		{
			return columnContainmentTestState;
		}
		RelationshipDetector detector = columnHelper.Detector;
		DataModelingSandbox sandbox = detector.Sandbox;
		DataModelingColumn column = columnHelper.Column;
		StringBuilder stringBuilder = new StringBuilder();
		string text = DataModelingUtil.QuoteName(column.Table.Name);
		string text2 = DataModelingUtil.QuoteName(column.Name);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "WITH MEMBER measures.X as {0}.{1}.CurrentMember.Name", text, text2);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("SELECT measures.X on 0, ");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.{1}.members - {{{0}.{1}.[All], {0}.{1}.UNKNOWNMEMBER}} on 1", text, text2);
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " From {0}", DataModelingUtil.QuoteName(sandbox.ModelName));
		string commandText = stringBuilder.ToString();
		detector.DetectionStat.TotalScanQueries++;
		using (new AutoTimer(detector.DetectionStat.ScanQueryTimer))
		{
			using (new GeminiAdomdCommand())
			{
				try
				{
					AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
					try
					{
						int num = _hashers.Length;
						int[] array = new int[num];
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = int.MaxValue;
						}
						bool flag = false;
						while (val.Read())
						{
							if (val.IsDBNull(1))
							{
								continue;
							}
							string text3 = val.GetString(1);
							if (text3.Length <= 0)
							{
								continue;
							}
							flag = true;
							int hashCode = text3.GetHashCode();
							for (int j = 0; j < num; j++)
							{
								int hashCode2 = _hashers[j].GetHashCode(hashCode);
								if (hashCode2 < array[j])
								{
									array[j] = hashCode2;
								}
							}
						}
						if (flag)
						{
							columnContainmentTestState.IsValueDistributionEmpty = false;
							columnContainmentTestState.Signatures = array;
						}
						else
						{
							columnContainmentTestState.IsValueDistributionEmpty = true;
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (AdomdConnectionException)
				{
					return new ColumnContainmentTestState();
				}
			}
		}
		columnHelper.SetAttachedValue(AttachObjectKeys.ColumnContainmentTestStateKey, columnContainmentTestState);
		return columnContainmentTestState;
	}
}
