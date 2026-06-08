using System;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class PropertyQueryTreeCreatorProducer : TransformationBasedProducer<PropertyQueryTreeCreatorOperator>
{
	private IUpdateableTreeNodeField field;

	private readonly LogContext log = new LogContext(typeof(PropertyQueryTreeCreatorProducer));

	protected override void Initialize(TransformationHandler handler)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		field = (IUpdateableTreeNodeField)handler.GetHolderFor(((RecordProducerBase<PropertyQueryTreeCreatorOperator>)(object)this).Operator.QueryTreeFieldName);
	}

	private bool LogCorrelationId(Guid correlationIdToSet)
	{
		bool result = false;
		if (ULS.CorrelationGet() != correlationIdToSet && correlationIdToSet != Guid.Empty)
		{
			ULS.CorrelationStart(correlationIdToSet);
			result = true;
		}
		else if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(6117140u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("CorrelationStart, Not starting a correlation as either the id for correlation is already set or its value is Guid.Empty", new object[0]));
		}
		return result;
	}

	private Guid ReadCorrelationId(IRecord record)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsFieldNameSet(((RecordProducerBase<PropertyQueryTreeCreatorOperator>)(object)this).Operator.CorrelationIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[((RecordProducerBase<PropertyQueryTreeCreatorOperator>)(object)this).Operator.CorrelationIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				return guidValue.Value;
			}
		}
		return Guid.Empty;
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		bool flag = LogCorrelationId(ReadCorrelationId(record));
		try
		{
			int int32Value = ((IInt32Field)record[((RecordProducerBase<PropertyQueryTreeCreatorOperator>)(object)this).Operator.QueryTypeFieldName]).Int32Value;
			int num = int32Value;
			if (num == 1)
			{
				RangeNode<int> val = new RangeNode<int>();
				val.Start = 0;
				val.StartInclusive = true;
				RangeNode<int> firstChild = val;
				ScopeNode val2 = new ScopeNode("size");
				((TreeNode)val2).FirstChild = (TreeNode)(object)firstChild;
				ScopeNode treeNode = val2;
				field.TreeNode = (TreeNode)(object)treeNode;
			}
			else
			{
				ULS.SendTraceTag(6117141u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Unknown query type {0} selected.", new object[1] { int32Value });
			}
			base.SetNextRecord();
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}
}
