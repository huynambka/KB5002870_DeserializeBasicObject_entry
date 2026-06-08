using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal class LocalRanker : ILocalRanker
{
	private struct SimilarityEntry
	{
		public int i;

		public int j;

		public double score;
	}

	private double _mutualContainmentWeight;

	private double _keyKeyJoinWeight;

	private double _fromColumnNameToColumnNameWeight;

	private double _fromColumnNameToTableNameWeight;

	private double _fromColumnNameToCombinedNameWeight;

	private ITokenSimilarityFunction _similarityFunc;

	public double MutualContainmentWeight
	{
		get
		{
			return _mutualContainmentWeight;
		}
		set
		{
			_mutualContainmentWeight = value;
		}
	}

	public double KeyKeyJoinWeight
	{
		get
		{
			return _keyKeyJoinWeight;
		}
		set
		{
			_keyKeyJoinWeight = value;
		}
	}

	public double FromColumnNameToTableNameWeight
	{
		get
		{
			return _fromColumnNameToTableNameWeight;
		}
		set
		{
			_fromColumnNameToTableNameWeight = value;
		}
	}

	public double FromColumnNameToColumnNameWeight
	{
		get
		{
			return _fromColumnNameToColumnNameWeight;
		}
		set
		{
			_fromColumnNameToColumnNameWeight = value;
		}
	}

	public double FromColumnNameToCombinedNameWeight
	{
		get
		{
			return _fromColumnNameToCombinedNameWeight;
		}
		set
		{
			_fromColumnNameToCombinedNameWeight = value;
		}
	}

	public ITokenSimilarityFunction TokenSimilarityFunction
	{
		get
		{
			return _similarityFunc;
		}
		set
		{
			_similarityFunc = value;
		}
	}

	internal LocalRanker()
	{
	}

	public void RankCandidate(ColumnHelperObject fromColumn, ColumnHelperObject toColumn, out double score, out LocalFeatures features)
	{
		features = CollectFeatures(fromColumn, toColumn);
		score = RankFeatures(features);
	}

	private LocalFeatures CollectFeatures(ColumnHelperObject fromColumn, ColumnHelperObject toColumn)
	{
		LocalFeatures localFeatures = new LocalFeatures();
		localFeatures.IsKeyKeyJoin = fromColumn.IsUnique;
		long cardinality = fromColumn.Cardinality;
		long cardinality2 = toColumn.Cardinality;
		localFeatures.MutualContainmentStrength = ((cardinality >= cardinality2) ? 1.0 : ((double)cardinality / (double)cardinality2));
		if (!(fromColumn.GetAttachedValue(AttachObjectKeys.TokenInfoKey) is TokenInfo[] array))
		{
			throw new InvalidOperationException("from column name has not been tokenized");
		}
		if (!(toColumn.GetAttachedValue(AttachObjectKeys.TokenInfoKey) is TokenInfo[] array2))
		{
			throw new InvalidOperationException("to column name has not been tokenized");
		}
		TableHelperObject table = toColumn.Table;
		RelationshipDetector detector = table.Detector;
		if (!(toColumn.Table.GetAttachedValue(AttachObjectKeys.TokenInfoKey) is TokenInfo[] array3))
		{
			throw new InvalidOperationException("to table name has not been tokenized");
		}
		if (array.Length > 0 && array2.Length > 0)
		{
			double num = 0.0;
			double[] similarities = GetSimilarities(array, array2);
			for (int i = 0; i < similarities.Length; i++)
			{
				num += similarities[i] * detector.GetColumnNameIdfWeight(array2[i]);
			}
			double num2 = 0.0;
			for (int j = 0; j < array2.Length; j++)
			{
				num2 += detector.GetColumnNameIdfWeight(array2[j]);
			}
			if (num <= 0.0)
			{
				localFeatures.FromColumnNameToColumnNameSimilarity = 0.0;
			}
			else if (num2 <= num)
			{
				localFeatures.FromColumnNameToColumnNameSimilarity = 1.0;
			}
			else
			{
				localFeatures.FromColumnNameToColumnNameSimilarity = num / num2;
			}
		}
		else
		{
			localFeatures.FromColumnNameToColumnNameSimilarity = 0.0;
		}
		if (array.Length > 0 && array3.Length > 0)
		{
			double num3 = 0.0;
			double[] similarities2 = GetSimilarities(array, array3);
			for (int k = 0; k < similarities2.Length; k++)
			{
				num3 += similarities2[k] * detector.GetTableNameIdfWeight(array3[k]);
			}
			double num4 = 0.0;
			for (int l = 0; l < array3.Length; l++)
			{
				num4 += detector.GetTableNameIdfWeight(array3[l]);
			}
			if (num3 <= 0.0)
			{
				localFeatures.FromColumnNameToTableNameSimilarity = 0.0;
			}
			else if (num4 <= num3)
			{
				localFeatures.FromColumnNameToTableNameSimilarity = 1.0;
			}
			else
			{
				localFeatures.FromColumnNameToTableNameSimilarity = num3 / num4;
			}
		}
		else
		{
			localFeatures.FromColumnNameToTableNameSimilarity = 0.0;
		}
		if (array.Length > 0 && (array2.Length > 0 || array3.Length > 0))
		{
			List<TokenInfo> list = new List<TokenInfo>();
			list.AddRange(array3);
			foreach (TokenInfo tokenInfo in array2)
			{
				bool flag = false;
				foreach (TokenInfo tokenInfo2 in array3)
				{
					if (tokenInfo.TokenID == tokenInfo2.TokenID)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(tokenInfo);
				}
			}
			TokenInfo[] array4 = list.ToArray();
			BitArray leftBitmap;
			BitArray rightBitmap;
			double[] similarities3 = GetSimilarities(array, array4, out leftBitmap, out rightBitmap);
			double num5 = 0.0;
			double num6 = 0.0;
			for (int num7 = 0; num7 < array.Length; num7++)
			{
				if (!leftBitmap[num7])
				{
					TokenInfo ti = array[num7];
					double maxIdfWeight = GetMaxIdfWeight(ti, detector);
					num6 += maxIdfWeight;
				}
			}
			for (int num8 = 0; num8 < array4.Length; num8++)
			{
				TokenInfo ti2 = array4[num8];
				double maxIdfWeight2 = GetMaxIdfWeight(ti2, detector);
				num6 += maxIdfWeight2;
				num5 += maxIdfWeight2 * similarities3[num8];
			}
			double fromColumnNameToCombinedNameSimilarity = ((num5 <= 0.0) ? 0.0 : ((!(num6 <= num5)) ? (num5 / num6) : 1.0));
			localFeatures.FromColumnNameToCombinedNameSimilarity = fromColumnNameToCombinedNameSimilarity;
		}
		else
		{
			localFeatures.FromColumnNameToCombinedNameSimilarity = 0.0;
		}
		return localFeatures;
	}

	private double GetMaxIdfWeight(TokenInfo ti, RelationshipDetector detector)
	{
		int tableNameDF = ti.TableNameDF;
		int columnNameDF = ti.ColumnNameDF;
		if (tableNameDF <= 0)
		{
			return detector.GetColumnNameIdfWeight(ti);
		}
		if (columnNameDF <= 0)
		{
			return detector.GetTableNameIdfWeight(ti);
		}
		return Math.Max(detector.GetColumnNameIdfWeight(ti), detector.GetTableNameIdfWeight(ti));
	}

	private double RankFeatures(LocalFeatures features)
	{
		double num = 0.0;
		num += Util.ClampBetween0And1(features.MutualContainmentStrength) * MutualContainmentWeight;
		if (features.IsKeyKeyJoin)
		{
			num += KeyKeyJoinWeight;
		}
		num += Util.ClampBetween0And1(features.FromColumnNameToColumnNameSimilarity) * FromColumnNameToColumnNameWeight;
		num += Util.ClampBetween0And1(features.FromColumnNameToTableNameSimilarity) * FromColumnNameToTableNameWeight;
		num += Util.ClampBetween0And1(features.FromColumnNameToCombinedNameSimilarity) * FromColumnNameToCombinedNameWeight;
		return (num < 0.0) ? 0.0 : num;
	}

	private double[] GetSimilarities(TokenInfo[] leftTokens, TokenInfo[] rightTokens)
	{
		BitArray leftBitmap;
		BitArray rightBitmap;
		return GetSimilarities(leftTokens, rightTokens, out leftBitmap, out rightBitmap);
	}

	private double[] GetSimilarities(TokenInfo[] leftTokens, TokenInfo[] rightTokens, out BitArray leftBitmap, out BitArray rightBitmap)
	{
		leftBitmap = null;
		rightBitmap = null;
		if (leftTokens == null || leftTokens.Length == 0)
		{
			return null;
		}
		if (rightTokens == null || rightTokens.Length == 0)
		{
			return null;
		}
		leftBitmap = new BitArray(leftTokens.Length);
		rightBitmap = new BitArray(rightTokens.Length);
		for (int i = 0; i < rightTokens.Length; i++)
		{
			for (int j = 0; j < leftTokens.Length; j++)
			{
				if (rightTokens[i] == leftTokens[j] && !leftBitmap[j])
				{
					rightBitmap[i] = true;
					leftBitmap[j] = true;
					break;
				}
			}
		}
		double[] array = new double[rightTokens.Length];
		List<SimilarityEntry> list = null;
		for (int k = 0; k < rightTokens.Length; k++)
		{
			if (rightBitmap[k])
			{
				continue;
			}
			for (int l = 0; l < leftTokens.Length; l++)
			{
				if (leftBitmap[l])
				{
					continue;
				}
				double tokenSimilarity = _similarityFunc.GetTokenSimilarity(leftTokens[l].Token, rightTokens[k].Token);
				if (tokenSimilarity > 0.7)
				{
					if (list == null)
					{
						list = new List<SimilarityEntry>();
					}
					list.Add(new SimilarityEntry
					{
						i = k,
						j = l,
						score = tokenSimilarity
					});
				}
			}
		}
		for (int m = 0; m < rightTokens.Length; m++)
		{
			if (rightBitmap[m])
			{
				array[m] = 1.0;
			}
		}
		if (list == null)
		{
			return array;
		}
		if (list.Count > 1)
		{
			list.Sort(CompareSimilarityEntry);
		}
		for (int n = 0; n < list.Count; n++)
		{
			SimilarityEntry similarityEntry = list[n];
			int i2 = similarityEntry.i;
			int j2 = similarityEntry.j;
			if (!rightBitmap[i2] && !leftBitmap[j2])
			{
				array[i2] = similarityEntry.score;
				rightBitmap[i2] = true;
				leftBitmap[j2] = true;
			}
		}
		return array;
	}

	private static int CompareSimilarityEntry(SimilarityEntry x, SimilarityEntry y)
	{
		return Math.Sign(y.score - x.score);
	}
}
