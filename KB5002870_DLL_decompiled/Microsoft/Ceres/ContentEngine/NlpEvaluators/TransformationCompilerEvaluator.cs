using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Deployment;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.RecordSets;
using Microsoft.Ceres.NlpBase.Automata;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class TransformationCompilerEvaluator : AbstractPullEvaluator
{
	internal class CompileRecordSet : RecordSet
	{
		private const string ResourceName = "TransformationDictionary";

		private readonly TransformationCompilerOperator tco;

		private readonly IList<IRecordSet> input;

		private readonly ILogWriter logger;

		private readonly int keyPosition;

		private readonly int valuePosition;

		private readonly DictionaryAssemblyPackagerAndRepositoryWriter dictionaryAssemblyPackagerAndRepositoryWriter;

		private bool run;

		private int longestValue;

		private int longestKey;

		private int firstCodePoint;

		private int firstLongCodePoint;

		private bool lengthPreserving = true;

		public CompileRecordSet(TransformationCompilerOperator tco, IList<IRecordSet> input, ILogWriter logger)
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected O, but got Unknown
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			this.tco = tco;
			this.input = input;
			this.logger = logger;
			keyPosition = input[0].Properties.RecordSetType.RecordType.Position(tco.KeyField);
			valuePosition = ((keyPosition == 0) ? 1 : 0);
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)tco).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType);
			IUpdateableRecord val2 = RecordImplDescriptors.StandardImplementation(recordType).CreateUpdatableRecord();
			((RecordSet)this).Properties = new RecordSetProperties(((OperatorBase)(object)tco).SingleOutput.RecordSetType, (IRecord)(object)val2, val);
			if (!OperatorPropertyParseUtils.TryParseProperty<int>(tco.AssemblyMajorVersion, out var result) || !OperatorPropertyParseUtils.TryParseProperty<int>(tco.AssemblyMinorVersion, out var result2))
			{
				throw new EvaluationException("Unexpected error: failed to parse Major and Minor version.");
			}
			if (!OperatorPropertyParseUtils.TryParseProperty<int>(tco.AssemblyBuildVersion, out var result3))
			{
				result3 = -1;
			}
			if (!OperatorPropertyParseUtils.TryParseProperty<int>(tco.AssemblyRevisionVersion, out var result4))
			{
				result4 = -1;
			}
			dictionaryAssemblyPackagerAndRepositoryWriter = new DictionaryAssemblyPackagerAndRepositoryWriter(null, Path.GetFileNameWithoutExtension(tco.FileName), result, result2, result3, result4, tco.SigningKeyFile, tco.DelaySign);
		}

		protected override bool DoMoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Expected O, but got Unknown
			if (run)
			{
				return false;
			}
			run = true;
			long num = tco.MaxMemoryInBytes;
			if (num < 1048576)
			{
				ULS.SendTraceTag(2218202u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, ComponentName + ": CompileTransformation: Memory Limit of {0} bytes too low, increasing the limit to 1 MB.", new object[1] { num });
				num = 1048576L;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2218203u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": CompileTransformation: Using Memory Limit of {0} bytes.", new object[1] { num });
			}
			AutomatonGenerator val = new AutomatonGenerator(num);
			try
			{
				try
				{
					foreach (IRecord item in (IEnumerable<IRecord>)input[0])
					{
						if (item == null || item.Metadata.FlushRecord)
						{
							break;
						}
						if (((IFieldTuple)item)[keyPosition].Value == null)
						{
							continue;
						}
						string text = ((IFieldTuple)item)[keyPosition].Value.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							string text2 = ((((IFieldTuple)item)[valuePosition].Value != null) ? ((IFieldTuple)item)[valuePosition].Value.ToString() : string.Empty);
							if (firstCodePoint == 0)
							{
								firstCodePoint = text[0];
							}
							if (firstLongCodePoint == 0 && text.Length > 1)
							{
								firstLongCodePoint = text[0];
							}
							if (text.Length != text2.Length)
							{
								lengthPreserving = false;
							}
							longestKey = Math.Max(text.Length, longestKey);
							longestValue = Math.Max(text2.Length, longestValue);
							if (text != text2)
							{
								val.Add(text, text2);
							}
						}
					}
				}
				finally
				{
					val.CloseFeeding();
				}
				List<NamedBlob> list = new List<NamedBlob>();
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary["DictionaryResource"] = "TransformationDictionary";
				dictionary["DictionaryPackageVersion"] = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}", 15, 0, 0, 0);
				dictionary["LongestOutput"] = longestValue.ToString(CultureInfo.InvariantCulture);
				dictionary["LongestInput"] = longestKey.ToString(CultureInfo.InvariantCulture);
				dictionary["FirstCodePoint"] = firstCodePoint.ToString(CultureInfo.InvariantCulture);
				if (firstLongCodePoint > 0)
				{
					dictionary["FirstLongCodePoint"] = firstLongCodePoint.ToString(CultureInfo.InvariantCulture);
				}
				dictionary["LengthPreserving"] = lengthPreserving.ToString();
				list.Add(new NamedBlob
				{
					Name = "TransformationDictionary",
					Blob = val.GetAutomatonBuffer()
				});
				dictionaryAssemblyPackagerAndRepositoryWriter.BuildAssembly(tco.FileName, dictionary, list);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return false;
		}

		protected override void DoClose()
		{
			foreach (IRecordSet item in input)
			{
				item.Close();
			}
		}
	}

	private static readonly string ComponentName = typeof(TransformationCompilerEvaluator).FullName;

	protected override IRecordSet SetupOutput(Edge outputEdge, IList<IRecordSet> inputs)
	{
		TransformationCompilerOperator tco = (TransformationCompilerOperator)(object)((Evaluator)this).Op;
		return (IRecordSet)(object)new CompileRecordSet(tco, inputs, ((Evaluator)this).Context.Logger);
	}
}
