using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Services;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class RefinementIntervalSplitEvaluator : ProducerEvaluator<RefinementIntervalSplitOperator>
{
	private sealed class RefinementIntervalSplitProducer : TransformationBasedProducer<RefinementIntervalSplitOperator>
	{
		private IUpdateableListField<string> holder;

		private int customRefinersPosition;

		private int refinersPosition;

		protected override void Initialize(TransformationHandler handler)
		{
			holder = (IUpdateableListField<string>)(object)handler.GetHolderFor(((RecordProducerBase<RefinementIntervalSplitOperator>)(object)this).Operator.RefinersField);
			customRefinersPosition = ((RecordProducerBase<RefinementIntervalSplitOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<RefinementIntervalSplitOperator>)(object)this).Operator.CustomRefinersField);
			refinersPosition = ((RecordProducerBase<RefinementIntervalSplitOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<RefinementIntervalSplitOperator>)(object)this).Operator.RefinersField);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			((IUpdateableListField)holder).Clear();
			IListField<CustomRefiner> val = (IListField<CustomRefiner>)(object)((IFieldTuple)record)[customRefinersPosition];
			IUpdateableListField<string> val2 = (IUpdateableListField<string>)(object)((IFieldTuple)record)[refinersPosition];
			bool flag = false;
			int count = ((IListField)val2).Count;
			for (int i = 0; i < count; i++)
			{
				bool flag2 = false;
				string text = val2[i];
				int num = text.IndexOf('(');
				string text2 = ((num < 0) ? text : text.Substring(0, num));
				foreach (CustomRefiner item in val.FieldEnumerable)
				{
					string refinerName = item.RefinerName;
					if (!refinerName.Equals(text2))
					{
						continue;
					}
					if (item.Validate())
					{
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(2199650u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Update refiner specification for property");
						}
						holder.Add(CreateRefinerString(text2, item));
						flag2 = true;
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(2199651u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Custom refiner is invalid and will be disregarded");
					}
					break;
				}
				if (!flag2)
				{
					holder.Add(val2[i]);
				}
			}
			if (!flag)
			{
				((IUpdateableField)holder).UpdateFrom(((IFieldTuple)record)[refinersPosition]);
			}
			base.SetNextRecord();
		}

		private static string CreateRefinerString(string refinerName, CustomRefiner customRefiner)
		{
			SortedSet<IComparable> sortedSet = new SortedSet<IComparable>();
			List<RefinementInterval> refinementIntervals = customRefiner.RefinementIntervals;
			foreach (RefinementInterval item in refinementIntervals)
			{
				sortedSet.Add(item.Lower);
				sortedSet.Add(item.Upper);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(refinerName);
			stringBuilder.Append("(discretize=manual");
			foreach (IComparable item2 in sortedSet)
			{
				stringBuilder.Append("/");
				if (item2 is long)
				{
					stringBuilder.Append(item2);
				}
				else if (item2 is DateTime)
				{
					stringBuilder.Append(((DateTime)(object)item2).ToString("yyyy-MM-ddTHH:mm:ss"));
				}
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}
	}

	private static string componentName = typeof(RefinementIntervalSplitEvaluator).FullName;

	protected override IRecordProducer GetProducer(RefinementIntervalSplitOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new RefinementIntervalSplitProducer();
	}
}
