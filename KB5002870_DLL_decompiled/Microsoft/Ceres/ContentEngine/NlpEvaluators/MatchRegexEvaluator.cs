using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichFields;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class MatchRegexEvaluator : ProducerEvaluator<MatchRegexOperator>
{
	internal class MatchRegexProducer : AbstractExtractingProducer<MatchRegexOperator>
	{
		private Regex matcher;

		public override int TransitiveMovePrefix => 0;

		public override bool ImplementsMove => false;

		public MatchRegexProducer(IEvaluationContext context, MatchRegexOperator op, IRecordSetTypeDescriptor outputType)
			: base(context, RequiredContext.FieldOnly, (AbstractExtractingOperator<MatchRegexOperator>)op)
		{
		}

		protected override void Initialize()
		{
			base.Initialize();
			RegexOptions regexOptions = RegexOptions.None;
			foreach (RegexOptions regexOption in ((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.RegexOptions)
			{
				regexOptions |= regexOption;
			}
			matcher = new Regex(((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Pattern, regexOptions);
		}

		public override IEnumerable<IRecord> Process(IRecord inputRecord, IField field, IUpdateableRecord holder, IAnnotationStoreReader reader, IAnnotation scopeAnnotation)
		{
			Range window = ((scopeAnnotation != null) ? scopeAnnotation.Range : Range.TotalRange);
			string input = (((Range)(ref window)).IsTotalRange() ? ((object)field).ToString() : ((object)field).ToString().Substring((int)((Range)(ref window)).Start, (int)((Range)(ref window)).Length));
			((IRecord)(object)holder).SetName(((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.AnnotationName);
			((IRecord)(object)holder).SetOrigin(((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Label);
			((IRecord)(object)holder).SetType("semantic");
			Match match = matcher.Match(input);
			while (match.Success)
			{
				((IRecord)(object)holder).SetStart(match.Index + ((Range)(ref window)).Start);
				((IRecord)(object)holder).SetEnd(match.Index + match.Length + ((Range)(ref window)).Start);
				if (((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.AnnotationName == string.Empty)
				{
					((IRecord)(object)holder).SetName("match");
				}
				if (!string.IsNullOrEmpty(((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Attributes))
				{
					((IRecord)(object)holder).SetAttributes(ParseMatchMeta(match.Result(((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Attributes), ((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Separator.Value), int.MaxValue);
				}
				if (!string.IsNullOrEmpty(((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Replacement))
				{
					((IRecord)(object)holder).SetText(match.Result(((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Replacement));
				}
				else if (((RecordProducerBase<MatchRegexOperator>)(object)this).Operator.Replacement == string.Empty)
				{
					((IRecord)(object)holder).SetText(field, new Range((long)match.Index, (long)(match.Index + match.Length)));
				}
				if (holder != null)
				{
					yield return (IRecord)(object)holder;
				}
				match = match.NextMatch();
			}
		}

		private static IEnumerable<KeyValuePair<string, string>> ParseMatchMeta(string meta, char metaSeparator)
		{
			if (!string.IsNullOrEmpty(meta))
			{
				SyntaxHandler splitter = new SyntaxHandler(metaSeparator, '\\');
				string[] m = splitter.Split(meta);
				int len = m.Length;
				if ((len & 1) != 0)
				{
					len--;
				}
				for (int i = 0; i < len; i += 2)
				{
					yield return new KeyValuePair<string, string>(m[i], m[i + 1]);
				}
			}
		}
	}

	protected override IRecordProducer GetProducer(MatchRegexOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new MatchRegexProducer(context, op, type);
	}
}
