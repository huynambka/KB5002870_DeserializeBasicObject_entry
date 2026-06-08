using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal sealed class QuerySuggestionEvaluator : ProducerEvaluator<QuerySuggestionOperator>
{
	private sealed class QuerySuggestionProducer : SingleOutputProducer<QuerySuggestionOperator>
	{
		private StringBuilder querySuggestion;

		private ITreeNodeField treeNodeField;

		private IUpdateableStringField outputField;

		private IStringField queryTextField;

		private IStringField languageField;

		private readonly IRecordSetTypeDescriptor inputType;

		private IUpdateableRecord holder;

		private readonly QuerySuggestionOperator op;

		private readonly IEvaluationContext context;

		private static readonly Regex KqlOperators = new Regex("\\b(?:WORDS|NEAR|NOT|AND|OR|ALL|ANY|NONE)\\b", RegexOptions.Compiled);

		private static readonly char[] ApostropheChars = new char[2] { '\'', '’' };

		private static readonly char[] DigitChars = new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

		public QuerySuggestionProducer(QuerySuggestionOperator op, IRecordSetTypeDescriptor inputType, IEvaluationContext context)
		{
			this.inputType = inputType;
			this.op = op;
			this.context = context;
			querySuggestion = new StringBuilder(1024);
		}

		protected override void Initialize()
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Expected O, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Expected O, but got Unknown
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Expected O, but got Unknown
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Expected O, but got Unknown
			((RecordProducerBase<QuerySuggestionOperator>)(object)this).Initialize();
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<QuerySuggestionOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<QuerySuggestionOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<QuerySuggestionOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			int num = inputType.RecordType.Position(op.InputField);
			int num2 = inputType.RecordType.Position(op.QueryTextField);
			int num3 = ((RecordProducerBase<QuerySuggestionOperator>)(object)this).OutputType.RecordType.Position(op.OutputField);
			int num4 = ((RecordProducerBase<QuerySuggestionOperator>)(object)this).OutputType.RecordType.Position(op.LanguageField);
			treeNodeField = (ITreeNodeField)holder[num];
			outputField = (IUpdateableStringField)holder[num3];
			queryTextField = (IStringField)holder[num2];
			languageField = (IStringField)holder[num4];
		}

		public override void ProcessRecord(IRecord r)
		{
			holder.UpdateFrom(r, r.Descriptor.Count);
			if (treeNodeField != null)
			{
				ITextualField textualView = treeNodeField.TextualView;
				CultureInfo culture;
				try
				{
					culture = CultureInfo.GetCultureInfo(languageField.StringValue);
				}
				catch (CultureNotFoundException ex)
				{
					ULS.SendTraceTag(2218145u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, ComponentName + ": Could not get culture info for language '{0}': {1}", new object[2] { languageField.StringValue, ex });
					culture = CultureInfo.InvariantCulture;
				}
				outputField.StringValue = GetQuerySuggestion(textualView, queryTextField, culture);
			}
			base.SetNextRecord((IRecord)(object)holder);
		}

		private string GetQuerySuggestion(ITextualField inputTextual, IStringField queryText, CultureInfo culture)
		{
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			if (inputTextual == null || ((IAnnotatableField)inputTextual).AnnotationStore == null || inputTextual.TextualValue == null)
			{
				ULS.SendTraceTag(2218146u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Could not find a textual field or TreeNode with annotation store in the input; will not produce any output.");
				return string.Empty;
			}
			if (queryText == null)
			{
				ULS.SendTraceTag(2218147u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": QueryText input field was null, could not access original query text.");
				return string.Empty;
			}
			querySuggestion.Clear();
			int num = 0;
			IAnnotationStoreReader val = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReader();
			try
			{
				if (val == null)
				{
					ULS.SendTraceTag(2218177u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Annotation store reader is null; will not produce output.");
					return string.Empty;
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2218178u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": Original query: |<name>{0}</name>|", new object[1] { inputTextual.TextualValue });
					foreach (IAnnotation item in AnnotationStoreReaderConvenience.Query(val))
					{
						ULS.SendTraceTag(2218179u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": All Annotations: <name>{0}</name>", new object[1] { item });
					}
				}
				IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "spellcheck"), false);
				if (enumerable.Any())
				{
					querySuggestion.Append(queryText.StringValue);
					foreach (IAnnotation item2 in enumerable)
					{
						Range range = item2.Range;
						long start = ((Range)(ref range)).Start;
						Range range2 = item2.Range;
						string text = ((IAnnotatableField)inputTextual).Read(start, ((Range)(ref range2)).End);
						string stringValue = GetStringValue(item2.Attributes, "Fuzzy");
						Range range3 = item2.Range;
						bool flag = CheckForKqlPropertyOperator(inputTextual, ((Range)(ref range3)).End);
						bool flag2 = KqlOperators.IsMatch(text);
						if (!flag && !flag2 && text.IndexOfAny(ApostropheChars) == -1 && text.IndexOfAny(DigitChars) == -1)
						{
							DoReplacement(ref querySuggestion, text, stringValue, culture);
							num++;
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (num == 0)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
				{
					ULS.SendTraceTag(2218180u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Query not changed.");
				}
				return string.Empty;
			}
			return querySuggestion.ToString();
		}

		private bool CheckForKqlPropertyOperator(ITextualField input, long pos)
		{
			long num = ((IField)(object)input).TextLength();
			if (num > pos + 1)
			{
				SeekableTextReader contentReader = input.GetContentReader(pos, pos + 2);
				try
				{
					int num2 = ((TextReader)(object)contentReader).Read();
					int num3 = ((TextReader)(object)contentReader).Read();
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2218182u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": CheckForKqlPropertyOperator: c1={0}, c2={1}", new object[2] { num2, num3 });
					}
					int result;
					switch (num2)
					{
					case 46:
						result = ((num3 == 46) ? 1 : 0);
						break;
					default:
						result = 0;
						break;
					case 58:
					case 60:
					case 61:
					case 62:
						result = 1;
						break;
					}
					return (byte)result != 0;
				}
				finally
				{
					((IDisposable)contentReader)?.Dispose();
				}
			}
			return false;
		}

		private static void DoReplacement(ref StringBuilder suggestion, string original, string corrected, CultureInfo culture)
		{
			if (original.Length > 0 && char.IsUpper(original, 0))
			{
				char[] array = corrected.ToCharArray();
				array[0] = char.ToUpper(array[0], culture);
				corrected = new string(array);
			}
			suggestion.Replace(original, corrected);
		}

		private static string GetStringValue(IEnumerable<KeyValuePair<string, string>> attributes, string key)
		{
			foreach (KeyValuePair<string, string> attribute in attributes)
			{
				if (attribute.Key == key)
				{
					return attribute.Value;
				}
			}
			return string.Empty;
		}
	}

	private static readonly string ComponentName = typeof(QuerySuggestionEvaluator).FullName;

	protected override IRecordProducer GetProducer(QuerySuggestionOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QuerySuggestionProducer(op, type, context);
	}
}
