using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.AnnotationPrimitives;
using Microsoft.Ceres.ContentEngine.AnnotationPrimitives.Predicates;
using Microsoft.Ceres.ContentEngine.NlpOperators.AnnotationResolver;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.AnnotationResolver;

internal class AnnotationResolverProducer : SingleOutputProducer<AnnotationResolverOperator>
{
	private const char Separator = ';';

	private readonly AnnotationResolverOperator op;

	private readonly IRecordSetTypeDescriptor type;

	private int inputFieldPos;

	private Dictionary<string, AbstractPredicate> predicates;

	private static string GetPredicateName(string entityName, string ruleName)
	{
		return entityName + "." + ruleName;
	}

	internal AnnotationResolverProducer(AnnotationResolverOperator op, IRecordSetTypeDescriptor type)
	{
		this.op = op;
		this.type = type;
	}

	protected override void Initialize()
	{
		((RecordProducerBase<AnnotationResolverOperator>)(object)this).Initialize();
		inputFieldPos = type.RecordType.Position(op.InputField);
		predicates = new Dictionary<string, AbstractPredicate>();
		foreach (PropertyRule rule in op.Rules)
		{
			predicates.Add(GetPredicateName(rule.Entity, rule.Rule), PredicateFactory.Create(rule.Rule));
		}
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		IField val = ((IFieldTuple)record)[inputFieldPos];
		if (val.Value == null)
		{
			base.SetNextRecord(record);
			return;
		}
		ITreeNodeField val2 = (ITreeNodeField)(object)((val is ITreeNodeField) ? val : null);
		IUpdateableTextualField val3 = ((val2 == null) ? ((IUpdateableTextualField)val) : ((IUpdateableTextualField)val2.TextualView));
		foreach (PropertyRule rule in op.Rules)
		{
			ApplyRule(val3, rule.Entity, predicates[GetPredicateName(rule.Entity, rule.Rule)]);
		}
		if (((ITextualField)val3).GetProperty("resolved") == null)
		{
			val3.SetProperty("resolved", op.Entity, true);
		}
		else
		{
			val3.SetProperty("resolved", ';' + ((ITextualField)val3).GetProperty("resolved"), true);
		}
		base.SetNextRecord(record);
	}

	private void ApplyRule(IUpdateableTextualField data, string entity, AbstractPredicate predicate)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		IAnnotationStoreReadWriter val = ((IAnnotatableField)data).AnnotationStore.OpenReadWriter(((OperatorBase)(object)op).Label);
		IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query((IAnnotationStoreReader)(object)val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == op.Entity), false);
		IEnumerable<IAnnotation> enumerable2;
		switch (entity)
		{
		case "resolved":
		{
			if (((ITextualField)data).GetProperty("resolved") == null)
			{
				return;
			}
			List<string> resolvedList = ((ITextualField)data).GetProperty("resolved").Split(';').ToList();
			enumerable2 = AnnotationStoreReaderConvenience.Query((IAnnotationStoreReader)(object)val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name != op.Entity && resolvedList.Contains(x.Name)), false);
			break;
		}
		case "*":
			enumerable2 = AnnotationStoreReaderConvenience.Query((IAnnotationStoreReader)(object)val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name != op.Entity), false);
			break;
		default:
			enumerable2 = AnnotationStoreReaderConvenience.Query((IAnnotationStoreReader)(object)val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == entity), false);
			break;
		}
		foreach (IAnnotation filteredAnnotation in predicate.GetFilteredAnnotations(enumerable, enumerable2))
		{
			val.Remove(filteredAnnotation);
		}
		val.Checkpoint(Range.MaxRange);
		((IAnnotationStoreReader)val).Close();
	}
}
