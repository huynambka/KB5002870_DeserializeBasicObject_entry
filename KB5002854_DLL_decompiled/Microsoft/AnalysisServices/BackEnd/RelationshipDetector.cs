using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelationshipDetector
{
	private DataModelingSandbox _sandbox;

	private RelationshipDetectionStat _stat;

	private Dictionary<DataModelingTable, TableHelperObject> _tableHelperLookup;

	private RelationshipDetectionController _controller;

	private TokenStore _tokenStore;

	private int _numTables;

	private int _numColumns;

	private List<RelationshipCandidate> _candidates;

	private List<Relationship> _declaredRelationships;

	internal RelationshipDetectionController Controller => _controller;

	internal Dictionary<DataModelingTable, TableHelperObject> TableHelperLookup => _tableHelperLookup;

	internal IList<RelationshipCandidate> CandidateList => _candidates;

	internal DataModelingSandbox Sandbox => _sandbox;

	internal RelationshipDetectionStat DetectionStat => _stat;

	internal RelationshipDetector(DataModelingSandbox sandbox, RelationshipDetectionController controller)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		if (controller == null)
		{
			throw new ArgumentNullException("controller");
		}
		_sandbox = sandbox;
		_controller = controller;
		_tableHelperLookup = new Dictionary<DataModelingTable, TableHelperObject>();
		_tokenStore = new TokenStore(ignoreCase: true);
		_numTables = sandbox.Tables.Count;
		_numColumns = 0;
		foreach (DataModelingTable table in sandbox.Tables)
		{
			_numColumns += table.Columns.Count;
		}
		_stat = new RelationshipDetectionStat();
		foreach (DataModelingTable table2 in _sandbox.Tables)
		{
			GetOrCreateTableHelperObject(table2);
		}
		GetCandidates();
		_declaredRelationships = new List<Relationship>();
		Relationship[] declaredRelationships = DataModelingUtil.GetDeclaredRelationships(_sandbox);
		if (declaredRelationships != null)
		{
			_declaredRelationships.AddRange(declaredRelationships);
		}
	}

	private void GetCandidates()
	{
		_candidates = new List<RelationshipCandidate>();
		ICandidateGenerationSimpleTests candidateGenerationTest = _controller.CandidateGenerationTest;
		ILocalPruner localPruner = _controller.LocalPruner;
		IDataFactorPolicy dataFactorPolicy = _controller.DataFactorPolicy;
		foreach (TableHelperObject value in _tableHelperLookup.Values)
		{
			foreach (TableHelperObject value2 in _tableHelperLookup.Values)
			{
				if (!candidateGenerationTest.TestTablePair(value, value2))
				{
					continue;
				}
				IEnumerable<ColumnPair> enumerable = GenerateColumnPairs(value, value2);
				foreach (ColumnPair item in enumerable)
				{
					_stat.TotalAdmittedColumnPairs++;
					UpdateTokenStore(item);
					ColumnHelperObject fromColumn = item.FromColumn;
					ColumnHelperObject toColumn = item.ToColumn;
					ILocalRanker localRanker = _controller.GetLocalRanker(fromColumn, toColumn);
					localRanker.RankCandidate(fromColumn, toColumn, out var score, out var features);
					bool flag = false;
					if (dataFactorPolicy != null)
					{
						flag = dataFactorPolicy.IsDataContainmentSufficient(fromColumn, toColumn);
						if (flag)
						{
							score = dataFactorPolicy.AdjustScore(score);
						}
					}
					if (!(score < 0.5))
					{
						RelationshipCandidate relationshipCandidate = new RelationshipCandidate(fromColumn, toColumn);
						relationshipCandidate.LocalScore = score;
						relationshipCandidate.Features = features;
						relationshipCandidate.IsDataContainmentSufficient = flag;
						if (localPruner != null && localPruner.ShouldPrune(relationshipCandidate))
						{
							_stat.ColumnPairsPrunedByLocalPruner++;
						}
						else
						{
							_candidates.Add(relationshipCandidate);
						}
					}
				}
			}
		}
		_candidates.Sort(CompareCandidateByScore);
	}

	private static int CompareCandidateByScore(RelationshipCandidate x, RelationshipCandidate y)
	{
		if (x.IsDeclared && y.IsDeclared)
		{
			return 0;
		}
		if (x.IsDeclared)
		{
			return -1;
		}
		if (y.IsDeclared)
		{
			return 1;
		}
		int num = Math.Sign(y.LocalScore - x.LocalScore);
		if (num != 0)
		{
			return num;
		}
		bool doesNameLookLikeKey = x.ToColumn.DoesNameLookLikeKey;
		bool doesNameLookLikeKey2 = y.ToColumn.DoesNameLookLikeKey;
		if (doesNameLookLikeKey && !doesNameLookLikeKey2)
		{
			return -1;
		}
		if (!doesNameLookLikeKey && doesNameLookLikeKey2)
		{
			return 1;
		}
		return 0;
	}

	internal long GetMaxViolationsAllowed(RelationshipCandidate candidate)
	{
		return _controller.GetApproximateRelationshipPolicy(candidate)?.GetMaxViolationsAllowed(candidate) ?? 0;
	}

	internal IEnumerable<RelationshipCandidate[]> DetectRelationshipCandidates(DataModelingTable[] measureTables, DataModelingTable[] dimensionTables, RelationshipDetectionArgs args)
	{
		RelationshipDetectorInstance relationshipDetectorInstance = new RelationshipDetectorInstance(this, measureTables, dimensionTables, args);
		return relationshipDetectorInstance.Run();
	}

	public static RelationshipDetector CreateDefaultDetector(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			return null;
		}
		RelationshipDetectionOptions options = new RelationshipDetectionOptions();
		RelationshipDetectionController controller = RelationshipDetectionControllerBuilder.BuildRelationshipDetectionController(options);
		return new RelationshipDetector(sandbox, controller);
	}

	public static void MergeGraphResults(IEnumerable<RelationshipDetectionResult> graphs, CrossFilterDirection crossFilterDirection, List<Relationship> relationshipsToBeCreated)
	{
		HashSet<Relationship> hashSet = new HashSet<Relationship>();
		foreach (RelationshipDetectionResult graph in graphs)
		{
			if (graph == null || graph.Relationships == null)
			{
				continue;
			}
			Relationship[] relationships = graph.Relationships;
			foreach (Relationship relationship in relationships)
			{
				if (!hashSet.Contains(relationship))
				{
					relationship.Active = true;
					relationship.CrossFilterDirection = crossFilterDirection;
					hashSet.Add(relationship);
				}
			}
		}
		relationshipsToBeCreated.AddRange(hashSet);
	}

	public IEnumerable<RelationshipDetectionResult> GetTopRelationshipGraphs(DataModelingTable[] measureTables, DataModelingTable[] dimensionTables, RelationshipDetectionArgs args)
	{
		if (measureTables == null || measureTables.Length == 0 || dimensionTables == null || dimensionTables.Length == 0)
		{
			yield break;
		}
		RelationshipDetectorInstance instance = new RelationshipDetectorInstance(this, measureTables, dimensionTables, args);
		foreach (RelationshipCandidate[] joinGraph in instance.Run())
		{
			yield return ToRelationshipDetectionResult(joinGraph);
		}
	}

	public RelationshipDetectionResult GetTopRelationships(DataModelingTable[] newTables, RelationshipDetectionArgs args)
	{
		throw new NotImplementedException();
	}

	private static RelationshipDetectionResult ToRelationshipDetectionResult(RelationshipCandidate[] joinGraph)
	{
		if (joinGraph == null || joinGraph.Length == 0)
		{
			return null;
		}
		Relationship[] array = new Relationship[joinGraph.Length];
		double num = 1.0;
		for (int i = 0; i < joinGraph.Length; i++)
		{
			RelationshipCandidate relationshipCandidate = joinGraph[i];
			if (relationshipCandidate == null || relationshipCandidate.FromColumn == null || relationshipCandidate.ToColumn == null)
			{
				return null;
			}
			array[i] = new Relationship(relationshipCandidate.FromColumn.Column, relationshipCandidate.ToColumn.Column);
			if (!relationshipCandidate.IsDataContainmentSufficient && relationshipCandidate.LocalScore < num)
			{
				num = relationshipCandidate.LocalScore;
			}
		}
		return new RelationshipDetectionResult(array, num);
	}

	[Conditional("DEBUG")]
	private static void AssertValidJoinGraph(RelationshipCandidate[] joinGraph)
	{
		for (int i = 0; i < joinGraph.Length; i++)
		{
			_ = joinGraph[i];
			for (int j = 0; j < joinGraph.Length; j++)
			{
				if (i != j)
				{
					_ = joinGraph[j];
				}
			}
		}
	}

	internal RelationshipCandidate[] GetCandidatesFromDeclaredRelationships()
	{
		if (_declaredRelationships != null && _declaredRelationships.Count > 0)
		{
			return null;
		}
		List<RelationshipCandidate> list = new List<RelationshipCandidate>();
		foreach (Relationship declaredRelationship in _declaredRelationships)
		{
			RelationshipCandidate relationshipCandidate = new RelationshipCandidate(GetColumnHelperObject(declaredRelationship.FromColumn), GetColumnHelperObject(declaredRelationship.ToColumn));
			relationshipCandidate.IsDeclared = true;
			relationshipCandidate.LocalScore = 1.0;
			list.Add(relationshipCandidate);
		}
		if (list.Count != 0)
		{
			return list.ToArray();
		}
		return null;
	}

	private ColumnHelperObject GetColumnHelperObject(DataModelingColumn col)
	{
		if (col == null)
		{
			throw new ArgumentNullException("col");
		}
		DataModelingTable table = col.Table;
		if (!_tableHelperLookup.ContainsKey(table))
		{
			throw new ArgumentOutOfRangeException("col");
		}
		TableHelperObject tableHelperObject = _tableHelperLookup[table];
		ColumnHelperObject columnHelperObject = tableHelperObject.GetColumnHelperObject(col);
		if (columnHelperObject == null)
		{
			throw new ArgumentOutOfRangeException("col");
		}
		return columnHelperObject;
	}

	internal double GetTableNameIdfWeight(TokenInfo ti)
	{
		int tableNameDF = ti.TableNameDF;
		return GetIdf(tableNameDF, _numTables);
	}

	internal double GetColumnNameIdfWeight(TokenInfo ti)
	{
		int columnNameDF = ti.ColumnNameDF;
		return GetIdf(columnNameDF, _numColumns);
	}

	private static double GetIdf(int df, int d)
	{
		return Math.Log((double)d / (double)df);
	}

	private TableHelperObject GetOrCreateTableHelperObject(DataModelingTable table)
	{
		TableHelperObject value = null;
		if (_tableHelperLookup.TryGetValue(table, out value))
		{
			return value;
		}
		if (table.Columns != null && table.Columns.Count > 0)
		{
			value = new TableHelperObject(table, this);
			_tableHelperLookup.Add(table, value);
		}
		return value;
	}

	private IEnumerable<ColumnPair> GenerateColumnPairs(TableHelperObject fromTableHelper, TableHelperObject toTableHelper)
	{
		ICandidateGenerationSimpleTests test = _controller.CandidateGenerationTest;
		foreach (ColumnHelperObject toColumn in toTableHelper.Columns)
		{
			if (!test.TestToColumn(toColumn))
			{
				continue;
			}
			foreach (ColumnHelperObject fromColumn in fromTableHelper.Columns)
			{
				if (test.TestColumnPair(fromColumn, toColumn))
				{
					yield return new ColumnPair(fromColumn, toColumn);
				}
			}
		}
	}

	private void UpdateTokenStore(ColumnPair cp)
	{
		ColumnHelperObject fromColumn = cp.FromColumn;
		TableHelperObject table = fromColumn.Table;
		ColumnHelperObject toColumn = cp.ToColumn;
		TableHelperObject table2 = toColumn.Table;
		ITokenizer tokenizer = _controller.Tokenizer;
		TokenizeColumnName(fromColumn, tokenizer, _tokenStore);
		TokenizeColumnName(toColumn, tokenizer, _tokenStore);
		TokenizeTableName(table, tokenizer, _tokenStore);
		TokenizeTableName(table2, tokenizer, _tokenStore);
	}

	private static void TokenizeColumnName(ColumnHelperObject column, ITokenizer tokenizer, TokenStore tokenStore)
	{
		TokenInfo[] array = column.GetAttachedValue(AttachObjectKeys.TokenInfoKey) as TokenInfo[];
		if (array != null)
		{
			return;
		}
		array = TokenizeName(column.Name, tokenizer, tokenStore);
		for (int i = 0; i < array.Length; i++)
		{
			if (!IsDup(array, i))
			{
				array[i].ColumnNameDF++;
			}
		}
		column.SetAttachedValue(AttachObjectKeys.TokenInfoKey, array);
	}

	private static bool IsDup(TokenInfo[] tis, int i)
	{
		bool result = false;
		TokenInfo tokenInfo = tis[i];
		for (int j = 0; j < i; j++)
		{
			if (tokenInfo == tis[j])
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private static TokenInfo[] TokenizeName(string name, ITokenizer tokenizer, TokenStore tokenStore)
	{
		string[] array = tokenizer.Tokenize(name);
		if (array == null || array.Length == 0)
		{
			return new TokenInfo[0];
		}
		TokenInfo[] array2 = new TokenInfo[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			TokenInfo tokenInfo = tokenStore.AddToken(array[i]);
			array2[i] = tokenInfo;
		}
		return array2;
	}

	private static void TokenizeTableName(TableHelperObject table, ITokenizer tokenizer, TokenStore tokenStore)
	{
		TokenInfo[] array = table.GetAttachedValue(AttachObjectKeys.TokenInfoKey) as TokenInfo[];
		if (array != null)
		{
			return;
		}
		array = TokenizeName(table.Name, tokenizer, tokenStore);
		for (int i = 0; i < array.Length; i++)
		{
			if (!IsDup(array, i))
			{
				array[i].TableNameDF++;
			}
		}
		table.SetAttachedValue(AttachObjectKeys.TokenInfoKey, array);
	}
}
