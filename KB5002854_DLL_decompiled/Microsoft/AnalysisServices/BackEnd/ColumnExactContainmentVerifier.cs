using System;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ColumnExactContainmentVerifier : ICandidateVerifier
{
	public bool VerifyCandidate(RelationshipCandidate candidate)
	{
		ColumnHelperObject fromColumn = candidate.FromColumn;
		ColumnHelperObject toColumn = candidate.ToColumn;
		RelationshipDetector detector = toColumn.Detector;
		detector.DetectionStat.TotalFullJoinQueries++;
		using (new AutoTimer(detector.DetectionStat.FullJoinQueryTimer))
		{
			long maxViolationsAllowed = detector.GetMaxViolationsAllowed(candidate);
			DataModelingSandbox sandbox = detector.Sandbox;
			DataModelingColumn column = fromColumn.Column;
			DataModelingTable table = column.Table;
			DataModelingColumn column2 = toColumn.Column;
			DataModelingTable table2 = column2.Table;
			Relationship relationship = sandbox.Relationships.GetRelationship(column, column2);
			if (relationship != null)
			{
				return true;
			}
			if (!column2.IsUnique)
			{
				return false;
			}
			using SandboxTransaction sandboxTransaction = sandbox.CreateTransaction(new SandboxTransactionProperties
			{
				Cancellability = TransactionCancellability.Never,
				RollbackBehavior = TransactionRollbackBehavior.FullRefresh,
				Description = StorageSR.TransactionDescription_DetectingRelationships,
				MaskOperations = TransactionMaskedOperations.All,
				RaiseEvents = false,
				SkipNestedSynchronization = true
			});
			DataModelingUtil.SetOneToOneWithKey(column2, table2);
			DataModelingUtil.CreateRelationship(column, column2, !sandbox.IsTabularMetadata);
			sandboxTransaction.CommitUpdates();
			sandbox.HandleProcessRecalc(skipImpactToTablesAnalyser: true);
			long num = ((!sandbox.IsTabularMetadata) ? GetReferenceIntegrityViolationCount(detector, (DataModelingSandboxAmo)sandbox.Impl, (DataModelingTableAmo)table, (DataModelingColumnAmo)column2, (DataModelingTableAmo)table2) : GetTMReferenceIntegrityViolationCount(detector, sandbox, column, table, column2, table2));
			return num <= maxViolationsAllowed;
		}
	}

	private static long GetReferenceIntegrityViolationCount(RelationshipDetector detector, DataModelingSandboxAmo sandboxImpl, DataModelingTableAmo fromTable, DataModelingColumnAmo toColumn, DataModelingTableAmo toTable)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		MeasureGroup measureGroup = fromTable.MeasureGroup;
		Measure val = null;
		foreach (Measure item in (ModelComponentCollection)measureGroup.Measures)
		{
			Measure val2 = item;
			if ((int)val2.AggregateFunction == 1 && val2.Source.Source is RowBinding)
			{
				val = val2;
				break;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("select [Measures].{0} on 0, ", DataModelingUtil.QuoteName(((NamedComponent)val).Name));
		stringBuilder.AppendFormat(" {0}.{1}.[All].& on 1 ", DataModelingUtil.QuoteName(((NamedComponent)toTable.Dimension).Name), DataModelingUtil.QuoteName(((NamedComponent)toColumn.Attribute).Name));
		stringBuilder.AppendFormat(" from {0}", DataModelingUtil.QuoteName(((NamedComponent)sandboxImpl.Cube).Name));
		string text = stringBuilder.ToString();
		using (new GeminiAdomdCommand())
		{
			AdomdConnection val3 = new AdomdConnection(sandboxImpl.Sandbox.AdomdConnectionManager.ConnectionString);
			try
			{
				val3.SessionID = ((Server)sandboxImpl.Sandbox.AMOServer).SessionID;
				val3.Open();
				AdomdCommand val4 = new AdomdCommand(text, val3);
				try
				{
					AdomdDataReader val5 = val4.ExecuteReader();
					try
					{
						if (val5.Read() && !val5.IsDBNull(1))
						{
							detector.DetectionStat.ColumnPairPrunedByExactContainment++;
							return val5.GetInt64(1);
						}
						return 0L;
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			finally
			{
				if (val3 != null && val3.State == ConnectionState.Open)
				{
					val3.Close(false);
				}
			}
		}
	}

	private static long GetTMReferenceIntegrityViolationCount(RelationshipDetector detector, DataModelingSandbox sandbox, DataModelingColumn fromColumn, DataModelingTable fromTable, DataModelingColumn toColumn, DataModelingTable toTable)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "EVALUATE ROW(\"x\", CALCULATE(DISTINCTCOUNT('{0}'{1}), USERELATIONSHIP('{0}'{1}, '{2}'{3}), ISBLANK('{2}'{3})))", fromTable.Name, DataModelingUtil.QuoteName(fromColumn.Name), toTable.Name, DataModelingUtil.QuoteName(toColumn.Name));
		using (new GeminiAdomdCommand())
		{
			AdomdConnection val = new AdomdConnection(sandbox.AdomdConnectionManager.ConnectionString);
			try
			{
				val.SessionID = ((Server)sandbox.AMOServer).SessionID;
				val.Open();
				AdomdCommand val2 = new AdomdCommand(text, val);
				try
				{
					AdomdDataReader val3 = val2.ExecuteReader();
					try
					{
						if (val3.Read() && !val3.IsDBNull(0))
						{
							detector.DetectionStat.ColumnPairPrunedByExactContainment++;
							return val3.GetInt64(0);
						}
						return 0L;
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				if (val != null && val.State == ConnectionState.Open)
				{
					val.Close(false);
				}
			}
		}
	}

	private static bool ExceedsMaxViolationAllowed(DataModelingTableAmo fromTable, long maxViolations)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		try
		{
			ErrorConfiguration val = new ErrorConfiguration();
			val.KeyNotFound = (ErrorOption)1;
			val.KeyErrorLimit = maxViolations;
			((ProcessableMajorObject)fromTable.MeasureGroup).Process((ProcessType)0, val);
		}
		catch (OperationException)
		{
			return true;
		}
		return false;
	}
}
