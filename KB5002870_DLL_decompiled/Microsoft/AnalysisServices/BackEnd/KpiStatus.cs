using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class KpiStatus
{
	private const string IFCONDITION2T_UDM = "if(ISBLANK({0}),BLANK(),\r\n                    If({0}<{1},{2},\r\n\t                If({0}<{3},{4},{5})\r\n                )\r\n            )\r\n            ";

	private const string IFCONDITION4T_UDM = "if(ISBLANK({0}),BLANK(),\r\n                If({0}<{1},\r\n\t                If({0}<{2},{3},{4}),\r\n\t                If({0}<{5},{6},\r\n\t\t                If({0}<{7},{8},{9})\r\n\t                )\r\n                )\r\n            )\r\n            ";

	private const string IFCONDITION8T_UDM = "if(ISBLANK({0}),BLANK(),\r\n                If({0}<{1},\r\n\t                If({0}<{2},\r\n\t\t                If({0}<{3},{4},{5}),\r\n\t\t                    If({0}<{6},{7},{8})\r\n\t                    ),\r\n\t                    If({0}<{9},\r\n\t\t                    If({0}<{10},{11},{12}),\r\n\t\t                        If({0}<{13},{14},\r\n\t\t\t                        If({0}<{15},{16},{17})\r\n\t\t                )\r\n\t                )\r\n                )\r\n            )\r\n            ";

	private const string IFCONDITION2T_TABULAR = "var x={0} return\r\n            if(ISBLANK(x),BLANK(),\r\n                    If(x<{1},{2},\r\n\t                If(x<{3},{4},{5})\r\n                )\r\n            )\r\n            ";

	private const string IFCONDITION4T_TABULAR = "var x={0} return\r\n            if(ISBLANK(x),BLANK(),\r\n                If(x<{1},\r\n\t                If(x<{2},{3},{4}),\r\n\t                If(x<{5},{6},\r\n\t\t                If(x<{7},{8},{9})\r\n\t                    )\r\n                    )\r\n                )\r\n                ";

	private const string IFCONDITION8T_TABULAR = "var x={0} return\r\n            if(ISBLANK(x),BLANK(),\r\n                If(x<{1},\r\n\t                If(x<{2},\r\n\t\t                If(x<{3},{4},{5}),\r\n\t\t                    If(x<{6},{7},{8})\r\n\t                    ),\r\n\t                    If(x<{9},\r\n\t\t                    If(x<{10},{11},{12}),\r\n\t\t                        If(x<{13},{14},\r\n\t\t\t                        If(x<{15},{16},{17})\r\n\t\t                )\r\n\t                )\r\n                )\r\n            )\r\n            ";

	private static readonly int[] LINEAR_VALUES_2T = new int[3] { -1, 0, 1 };

	private static readonly int[] LINEAR_VALUES_4T = new int[5] { -2, -1, 0, 1, 2 };

	private static readonly int[] CENTERED_VALUES_4T = new int[5] { -1, 0, 1, 0, -1 };

	private static readonly int[] CENTERED_VALUES_8T = new int[9] { -2, -1, 0, 1, 2, 1, 0, -1, -2 };

	private static readonly KpiStatus defaultInstance = new KpiStatus(KpiStatusType.Linear, KpiThresholdType.Percentage, KpiThresholdOrdering.Ascending, new double[2] { 33.0, 66.0 });

	private readonly KpiStatusType type;

	private readonly KpiThresholdType thresholdType;

	private readonly double[] thresholds;

	private readonly KpiThresholdOrdering thresholdOrdering;

	private static int _kpiSyntaxCompatLevel = 1200;

	public KpiStatusType Type => type;

	public int Steps => thresholds.Length + 1;

	public KpiThresholdType ThresholdType => thresholdType;

	public KpiThresholdOrdering ThresholdOrdering => thresholdOrdering;

	public int KpiSyntaxCompatLevel
	{
		get
		{
			return _kpiSyntaxCompatLevel;
		}
		set
		{
			_kpiSyntaxCompatLevel = value;
		}
	}

	public static KpiStatus Default => defaultInstance;

	private static string IFCONDITION2T
	{
		get
		{
			if (_kpiSyntaxCompatLevel < 1200)
			{
				return "if(ISBLANK({0}),BLANK(),\r\n                    If({0}<{1},{2},\r\n\t                If({0}<{3},{4},{5})\r\n                )\r\n            )\r\n            ";
			}
			return "var x={0} return\r\n            if(ISBLANK(x),BLANK(),\r\n                    If(x<{1},{2},\r\n\t                If(x<{3},{4},{5})\r\n                )\r\n            )\r\n            ";
		}
	}

	private static string IFCONDITION4T
	{
		get
		{
			if (_kpiSyntaxCompatLevel < 1200)
			{
				return "if(ISBLANK({0}),BLANK(),\r\n                If({0}<{1},\r\n\t                If({0}<{2},{3},{4}),\r\n\t                If({0}<{5},{6},\r\n\t\t                If({0}<{7},{8},{9})\r\n\t                )\r\n                )\r\n            )\r\n            ";
			}
			return "var x={0} return\r\n            if(ISBLANK(x),BLANK(),\r\n                If(x<{1},\r\n\t                If(x<{2},{3},{4}),\r\n\t                If(x<{5},{6},\r\n\t\t                If(x<{7},{8},{9})\r\n\t                    )\r\n                    )\r\n                )\r\n                ";
		}
	}

	private static string IFCONDITION8T
	{
		get
		{
			if (_kpiSyntaxCompatLevel < 1200)
			{
				return "if(ISBLANK({0}),BLANK(),\r\n                If({0}<{1},\r\n\t                If({0}<{2},\r\n\t\t                If({0}<{3},{4},{5}),\r\n\t\t                    If({0}<{6},{7},{8})\r\n\t                    ),\r\n\t                    If({0}<{9},\r\n\t\t                    If({0}<{10},{11},{12}),\r\n\t\t                        If({0}<{13},{14},\r\n\t\t\t                        If({0}<{15},{16},{17})\r\n\t\t                )\r\n\t                )\r\n                )\r\n            )\r\n            ";
			}
			return "var x={0} return\r\n            if(ISBLANK(x),BLANK(),\r\n                If(x<{1},\r\n\t                If(x<{2},\r\n\t\t                If(x<{3},{4},{5}),\r\n\t\t                    If(x<{6},{7},{8})\r\n\t                    ),\r\n\t                    If(x<{9},\r\n\t\t                    If(x<{10},{11},{12}),\r\n\t\t                        If(x<{13},{14},\r\n\t\t\t                        If(x<{15},{16},{17})\r\n\t\t                )\r\n\t                )\r\n                )\r\n            )\r\n            ";
		}
	}

	public KpiStatus(KpiStatusType statusType, KpiThresholdType statusThresholdType, KpiThresholdOrdering statusThresholdOrdering, double[] thresholdValues)
	{
		if (thresholdValues == null)
		{
			throw new ArgumentNullException("thresholdValues");
		}
		switch (statusType)
		{
		case KpiStatusType.Linear:
		case KpiStatusType.LinearReversed:
			if (thresholdValues.Length != 2 && thresholdValues.Length != 4)
			{
				throw new ArgumentException("2 or 4 thresholds are needed for a Linear or LinearReversed status", "thresholdValues");
			}
			break;
		case KpiStatusType.Centered:
		case KpiStatusType.CenteredReversed:
			if (thresholdValues.Length != 4 && thresholdValues.Length != 8)
			{
				throw new ArgumentException("4 or 8 thresholds are needed for a Centered or CenteredReverse status", "thresholdValues");
			}
			break;
		default:
			throw new ArgumentOutOfRangeException("statusType");
		}
		type = statusType;
		thresholdType = statusThresholdType;
		thresholdOrdering = statusThresholdOrdering;
		thresholds = (double[])thresholdValues.Clone();
	}

	public double[] GetThresholds()
	{
		return (double[])thresholds.Clone();
	}

	internal string ToMdxExpression(string kpiName)
	{
		bool flag = type == KpiStatusType.LinearReversed || type == KpiStatusType.CenteredReversed;
		bool flag2 = type == KpiStatusType.Centered || type == KpiStatusType.CenteredReversed;
		bool flag3 = (!flag2 && thresholds.Length == 4) || (flag2 && thresholds.Length == 8);
		double[] array;
		switch (thresholdOrdering)
		{
		case KpiThresholdOrdering.Ascending:
			array = thresholds;
			break;
		case KpiThresholdOrdering.Descending:
			array = thresholds.Reverse().ToArray();
			flag = !flag;
			break;
		default:
			throw new InvalidOperationException("Unsupported KpiThresholdOrdering");
		}
		int[] array2 = (flag2 ? ((!flag3) ? CENTERED_VALUES_4T : CENTERED_VALUES_8T) : ((!flag3) ? LINEAR_VALUES_2T : LINEAR_VALUES_4T));
		if (flag)
		{
			array2 = array2.Select((int value) => -value).ToArray();
		}
		Func<string, double?, double?, string> conditionGenerator;
		switch (thresholdType)
		{
		case KpiThresholdType.Percentage:
			conditionGenerator = LinearPercentThresholdCondition;
			break;
		case KpiThresholdType.Absolute:
			conditionGenerator = LinearAbsoluteThresholdCondition;
			break;
		default:
			return string.Empty;
		}
		return GenerateMdxCaseExpression(kpiName, array, array2, conditionGenerator);
	}

	internal string ToDaxExpression(string kpiName, string tableName)
	{
		bool flag = type == KpiStatusType.LinearReversed || type == KpiStatusType.CenteredReversed;
		bool flag2 = type == KpiStatusType.Centered || type == KpiStatusType.CenteredReversed;
		bool flag3 = (!flag2 && thresholds.Length == 4) || (flag2 && thresholds.Length == 8);
		double[] source;
		switch (thresholdOrdering)
		{
		case KpiThresholdOrdering.Ascending:
			source = thresholds;
			break;
		case KpiThresholdOrdering.Descending:
			source = thresholds.Reverse().ToArray();
			flag = !flag;
			break;
		default:
			throw new InvalidOperationException("Unsupported KpiThresholdOrdering");
		}
		int[] array = (flag2 ? ((!flag3) ? CENTERED_VALUES_4T : CENTERED_VALUES_8T) : ((!flag3) ? LINEAR_VALUES_2T : LINEAR_VALUES_4T));
		if (flag)
		{
			array = array.Select((int value) => -value).ToArray();
		}
		if (thresholdType == KpiThresholdType.Percentage)
		{
			source = source.Select((double thredsHold) => thredsHold / 100.0).ToArray();
		}
		return GenerateDaxCaseExpression(kpiName, tableName, source, array, thresholdType);
	}

	internal IEnumerable<KeyValuePair<string, string>> SaveToAnnotations()
	{
		yield return new KeyValuePair<string, string>("KpiStatusType", type.ToString());
		yield return new KeyValuePair<string, string>("KpiThresholdType", thresholdType.ToString());
		yield return new KeyValuePair<string, string>("KpiThresholdOrdering", thresholdOrdering.ToString());
		yield return new KeyValuePair<string, string>("KpiThresholdCount", thresholds.Length.ToString(CultureInfo.InvariantCulture));
		for (int i = 0; i < thresholds.Length; i++)
		{
			string annotationKey = string.Format(CultureInfo.InvariantCulture, "KpiThreshold_{0}", i);
			yield return new KeyValuePair<string, string>(annotationKey, thresholds[i].ToString(CultureInfo.InvariantCulture));
		}
	}

	internal static KpiStatus FromAnnotations(IDictionary<string, string> annotations)
	{
		KpiStatusType statusType = (KpiStatusType)Enum.Parse(typeof(KpiStatusType), annotations["KpiStatusType"]);
		KpiThresholdType statusThresholdType = (KpiThresholdType)Enum.Parse(typeof(KpiThresholdType), annotations["KpiThresholdType"]);
		KpiThresholdOrdering statusThresholdOrdering = (KpiThresholdOrdering)Enum.Parse(typeof(KpiThresholdOrdering), annotations["KpiThresholdOrdering"]);
		int num = int.Parse(annotations["KpiThresholdCount"], CultureInfo.InvariantCulture);
		double[] array = new double[num];
		for (int i = 0; i < num; i++)
		{
			string key = string.Format(CultureInfo.InvariantCulture, "KpiThreshold_{0}", i);
			array[i] = double.Parse(annotations[key], CultureInfo.InvariantCulture);
		}
		return new KpiStatus(statusType, statusThresholdType, statusThresholdOrdering, array);
	}

	private static string GenerateMdxCaseExpression(string kpiName, double[] thresholds, int[] values, Func<string, double?, double?, string> conditionGenerator)
	{
		if (string.IsNullOrEmpty(kpiName))
		{
			throw new ArgumentNullException("kpiName");
		}
		if (thresholds == null)
		{
			throw new ArgumentNullException("thresholds");
		}
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		if (conditionGenerator == null)
		{
			throw new ArgumentNullException("conditionGenerator");
		}
		if (thresholds.Length != values.Length - 1)
		{
			throw new ArgumentException("The number of thresholds needs to be one less than the number of values.");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Case ");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "When IsEmpty(KpiValue(\"{0}\")) Then Null ", kpiName);
		for (int i = 0; i < thresholds.Length; i++)
		{
			double? arg = null;
			if (i > 0)
			{
				arg = thresholds[i - 1];
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "When {0} Then {1} ", conditionGenerator(kpiName, arg, thresholds[i]), values[i]);
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Else {0} End", values[values.Length - 1]);
		return stringBuilder.ToString();
	}

	private static string LinearPercentThresholdCondition(string kpiName, double? lowerBound, double? upperBound)
	{
		return GeneralThresholdCondition(kpiName, lowerBound, upperBound, "KpiValue(\"{0}\") * 100 / KpiGoal(\"{0}\") >= {1} And KpiValue(\"{0}\") * 100 / KpiGoal(\"{0}\") < {2}", "KpiValue(\"{0}\") * 100 / KpiGoal(\"{0}\") >= {1}", "KpiValue(\"{0}\") * 100 / KpiGoal(\"{0}\") < {1}");
	}

	private static string LinearAbsoluteThresholdCondition(string kpiName, double? lowerBound, double? upperBound)
	{
		return GeneralThresholdCondition(kpiName, lowerBound, upperBound, "KpiValue(\"{0}\") >= {1} And KpiValue(\"{0}\") < {2}", "KpiValue(\"{0}\") >= {1}", "KpiValue(\"{0}\") < {1}");
	}

	private static string GeneralThresholdCondition(string kpiName, double? lowerBound, double? upperBound, string bothBoundsFormatString, string lowerBoundOnlyFormatString, string upperBoundOnlyFormatString)
	{
		if (lowerBound.HasValue)
		{
			double value = lowerBound.Value;
			if (upperBound.HasValue)
			{
				double value2 = upperBound.Value;
				return string.Format(CultureInfo.InvariantCulture, bothBoundsFormatString, kpiName, value, value2);
			}
			return string.Format(CultureInfo.InvariantCulture, lowerBoundOnlyFormatString, kpiName, value);
		}
		if (upperBound.HasValue)
		{
			_ = upperBound.Value;
			return string.Format(CultureInfo.InvariantCulture, upperBoundOnlyFormatString, kpiName, upperBound);
		}
		throw new ArgumentNullException("One of the bounds must be non-null");
	}

	private static string GenerateDaxCaseExpression(string kpiName, string tableName, double[] thresholds, int[] values, KpiThresholdType thresholdType)
	{
		if (string.IsNullOrEmpty(kpiName))
		{
			throw new ArgumentNullException("kpiName");
		}
		if (thresholds == null)
		{
			throw new ArgumentNullException("thresholds");
		}
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		if (thresholds.Length != values.Length - 1)
		{
			throw new ArgumentException("The number of thresholds needs to be one less than the number of values.");
		}
		string text = ((thresholdType != KpiThresholdType.Percentage) ? string.Format(CultureInfo.InvariantCulture, "'{0}'[{1}]", tableName, SandboxNameValidators.EscapeSpecialCharacters(kpiName)) : string.Format(CultureInfo.InvariantCulture, "'{0}'[{1}]/'{0}'[_{1} Goal]", tableName, SandboxNameValidators.EscapeSpecialCharacters(kpiName)));
		return thresholds.Count() switch
		{
			2 => string.Format(CultureInfo.InvariantCulture, IFCONDITION2T, text, thresholds[0], values[0], thresholds[1], values[1], values[2]), 
			4 => string.Format(CultureInfo.InvariantCulture, IFCONDITION4T, text, thresholds[1], thresholds[0], values[0], values[1], thresholds[2], values[2], thresholds[3], values[3], values[4]), 
			_ => string.Format(CultureInfo.InvariantCulture, IFCONDITION8T, text, thresholds[3], thresholds[1], thresholds[0], values[0], values[1], thresholds[2], values[2], values[3], thresholds[5], thresholds[4], values[4], values[5], thresholds[6], values[6], thresholds[7], values[7], values[8]), 
		};
	}
}
