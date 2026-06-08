using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class PeopleRecallEvaluator : QueryPipelineEvaluatorBase<PeopleRecallOperator>
{
	private sealed class PeopleRecallProducer : QueryPipelineProducerBase<PeopleRecallOperator>
	{
		private int m_inputFieldIndex;

		private int m_sourceIdFieldIndex;

		private int m_rankingModelFieldIndex;

		private int m_correlationIdInputFieldIndex;

		private int m_parentCorrelationIdFieldIndex;

		private IUpdateableRecord m_extractsHolder;

		private static string componentName = typeof(PeopleRecallProducer).FullName;

		private static readonly string NamePropertyRestriction = "ProfileName";

		internal static readonly string[] AnnotationTokenSeparator = new string[1] { " " };

		private static readonly Dictionary<Guid, string> SupportedRankingModelsPropertyMap = new Dictionary<Guid, string>
		{
			{
				new Guid("0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53"),
				NamePropertyRestriction
			},
			{
				new Guid("5DF7BA10-55D6-4da1-B55F-896F7BCB486B"),
				NamePropertyRestriction
			}
		};

		internal PeopleRecallProducer(IQueryPipelineService queryPipelineService)
			: base(queryPipelineService)
		{
		}

		private static TokenNode GetTokenNode(IAnnotation annotation, string token)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			TokenNode val = new TokenNode(token);
			Range range = annotation.Range;
			((TreeNode)val).Start = ((Range)(ref range)).Start;
			Range range2 = annotation.Range;
			((TreeNode)val).End = ((Range)(ref range2)).End;
			return val;
		}

		private void WriteToAnnotationStore(IAnnotationStoreReadWriter writer, IEnumerable<IRecord> producer)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			foreach (IRecord item in producer)
			{
				writer.AddCommand(Extracts.ToAnnotationCommand(writer, item, (AnnotationDetail)2, '/', '/', null));
			}
		}

		private IEnumerable<IRecord> GenerateScopeAnnotations(ITextualField nameField, IUpdateableRecord holder, IAnnotationStoreReader reader, string scopeName)
		{
			IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
			IAnnotation[] annotations = AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.AnnotationName), false).ToArray();
			try
			{
				IAnnotation[] array = annotations;
				foreach (IAnnotation annotation in array)
				{
					Range range = annotation.Range;
					long start = ((Range)(ref range)).Start;
					Range range2 = annotation.Range;
					string annotationToken = ((IAnnotatableField)nameField).Read(start, ((Range)(ref range2)).End);
					if (!string.IsNullOrEmpty(annotationToken))
					{
						attributes.Clear();
						attributes.AddField(scopeName, (IField)(object)StandardFields.GetStandardStringField(annotationToken), (ITypeDescriptor)(object)BuiltInTypes.StringType);
						Range range3 = annotation.Range;
						long start2 = ((Range)(ref range3)).Start;
						Range range4 = annotation.Range;
						((IRecord)(object)holder).SetText(nameField, new Range(start2, ((Range)(ref range4)).End));
						Range range5 = annotation.Range;
						((IRecord)(object)holder).SetStart(((Range)(ref range5)).Start);
						Range range6 = annotation.Range;
						((IRecord)(object)holder).SetEnd(((Range)(ref range6)).End);
						((IRecord)(object)holder).SetName(scopeName);
						yield return (IRecord)(object)holder;
					}
				}
			}
			finally
			{
			}
		}

		private bool ScopeRestriction(TreeNodeField inputQueryTreeNodeField, IAnnotation annotation, string attributeName, out string errMessage)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected O, but got Unknown
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Expected O, but got Unknown
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Expected O, but got Unknown
			errMessage = null;
			Range range = annotation.Range;
			long start = ((Range)(ref range)).Start;
			Range range2 = annotation.Range;
			long end = ((Range)(ref range2)).End;
			TreeNode treePredecessor;
			StringNode stringNodeAncestor;
			ScopeNode scopeNodeAncestor;
			TreeNode val = TreeNodeField.CommonAncestor(inputQueryTreeNodeField.TreeNode, start, end, out treePredecessor, out stringNodeAncestor, out scopeNodeAncestor);
			if (scopeNodeAncestor != null)
			{
				return true;
			}
			AndNode val2 = new AndNode();
			((TreeNode)val2).Start = start;
			((TreeNode)val2).End = end;
			AndNode val3 = val2;
			OrNode val4 = (OrNode)(object)((val is OrNode) ? val : null);
			if (val4 == null)
			{
				if (val == treePredecessor.FirstChild)
				{
					((TreeNode)val3).FirstChild = treePredecessor.FirstChild;
					((TreeNode)val3).NextSibling = treePredecessor.FirstChild.NextSibling;
					treePredecessor.FirstChild.NextSibling = null;
					treePredecessor.FirstChild = (TreeNode)(object)val3;
				}
				else
				{
					((TreeNode)val3).FirstChild = treePredecessor.NextSibling;
					((TreeNode)val3).NextSibling = treePredecessor.NextSibling.NextSibling;
					treePredecessor.NextSibling.NextSibling = null;
					treePredecessor.NextSibling = (TreeNode)(object)val3;
				}
			}
			else
			{
				((TreeNode)val3).FirstChild = val.FirstChild;
				((TreeNode)val3).NextSibling = val.FirstChild.NextSibling;
				val.FirstChild.NextSibling = null;
				val.FirstChild = (TreeNode)(object)val3;
			}
			string value = annotation.Attributes.First((KeyValuePair<string, string> x) => x.Key.Equals(attributeName, StringComparison.InvariantCulture)).Value;
			string[] array = value.Split(AnnotationTokenSeparator, StringSplitOptions.RemoveEmptyEntries);
			TreeNode node;
			if (array.Length > 1)
			{
				AndNode val5 = new AndNode();
				string[] array2 = array;
				foreach (string token in array2)
				{
					((GroupNode)val5).AddNode((TreeNode)(object)GetTokenNode(annotation, token));
				}
				node = (TreeNode)(object)val5;
			}
			else
			{
				node = (TreeNode)(object)GetTokenNode(annotation, value);
			}
			ScopeNode val6 = new ScopeNode(annotation.Name);
			((UnaryNode)val6).Node = node;
			ScopeNode val7 = val6;
			((GroupNode)val3).AddNode((TreeNode)(object)val7);
			return true;
		}

		private bool UpdateTreeWithPropertyRestriction(IAnnotationStoreReader reader, TreeNodeField inputQueryTreeNodeField, string annotationName, out string errMessage)
		{
			errMessage = null;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200076u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Attempting to update query tree with Scope."));
			}
			bool flag = false;
			foreach (IAnnotation item in AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation annotation) => annotation.Name == annotationName), false))
			{
				flag = ScopeRestriction(inputQueryTreeNodeField, item, annotationName, out errMessage);
				if (flag && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200) && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200077u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Succesfully updated query tree."));
				}
			}
			return flag;
		}

		private bool ProcessCore(IRecord inputRecord, string propertyRestriction, out string errMessage)
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			bool result = true;
			errMessage = null;
			IField obj = inputRecord[((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.InputField];
			ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			if (val == null)
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "Field Type {0} in the input record is invalid.", new object[1] { ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.InputField });
				return false;
			}
			ITextualField textualView = val.TextualView;
			if (textualView == null || ((IAnnotatableField)textualView).AnnotationStore == null)
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "Textual View of input field: {0} is invalid.", new object[1] { ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.InputField });
				return false;
			}
			try
			{
				IAnnotationStoreReader val2 = ((IAnnotatableField)textualView).AnnotationStore.OpenReader();
				try
				{
					IAnnotationStoreReadWriter val3 = ((IAnnotatableField)textualView).AnnotationStore.OpenReadWriter(((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.Label);
					try
					{
						IEnumerable<IRecord> producer = GenerateScopeAnnotations(textualView, m_extractsHolder, val2, propertyRestriction);
						WriteToAnnotationStore(val3, producer);
						val3.Checkpoint(Range.MaxRange);
						if (val != null)
						{
							result = UpdateTreeWithPropertyRestriction(val2, (TreeNodeField)(object)val, propertyRestriction, out errMessage);
						}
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
			catch (Exception ex)
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to update query tree with scope: {1}", new object[2] { ex.Message, propertyRestriction });
				result = false;
			}
			finally
			{
				((IRecord)(object)m_extractsHolder).Clear();
			}
			return result;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			m_inputFieldIndex = ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.InputField);
			m_sourceIdFieldIndex = ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.SourceIdFieldName);
			m_rankingModelFieldIndex = ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.RankingModelField);
			m_correlationIdInputFieldIndex = ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.CorrelationIdField);
			m_parentCorrelationIdFieldIndex = ((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleRecallOperator>)(object)this).Operator.ParentCorrelationIdField);
			m_extractsHolder = Extracts.CreateRecord((AnnotationDetail)3);
		}

		public override void ProcessRecordCore(IRecord inputRecord)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected O, but got Unknown
			string errMessage = null;
			bool flag = false;
			Guid guid = ((IGuidField)((IFieldTuple)inputRecord)[m_correlationIdInputFieldIndex]).GuidValue ?? Guid.Empty;
			Guid guid2 = ((IGuidField)((IFieldTuple)inputRecord)[m_parentCorrelationIdFieldIndex]).GuidValue ?? Guid.Empty;
			bool flag2 = object.Equals(guid, guid2);
			Guid result = Guid.Empty;
			IStringField val = (IStringField)((IFieldTuple)inputRecord)[m_rankingModelFieldIndex];
			if (!((IField)val).IsNull())
			{
				Guid.TryParse(val.StringValue, out result);
			}
			if (flag2 && SupportedRankingModelsPropertyMap.ContainsKey(result) && !ProcessCore(inputRecord, SupportedRankingModelsPropertyMap[result], out errMessage))
			{
				ULS.SendTraceTag(2200078u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Failed to restrict the recall for substrate query with correlation Id: {0} for ranking model: {1}. Reason: {2}", new object[3] { guid, result, errMessage }));
			}
			((TransformationBasedProducer<PeopleRecallOperator>)this).SetNextRecord();
		}
	}

	internal PeopleRecallEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(PeopleRecallOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PeopleRecallProducer(base.QueryPipelineService);
	}
}
