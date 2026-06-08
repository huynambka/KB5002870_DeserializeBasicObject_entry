using System;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.Transformers;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

public class AnchorTextQueryPropertiesProducer : SingleOutputProducer<AnchorTextQueryPropertiesOperator>
{
	private const char CompleteMatchGlueCharacter = 'º';

	private const int idealBufferLength = 1024;

	private static string componentName = typeof(AnchorTextQueryPropertiesProducer).FullName;

	private IUpdateableRecord holder;

	private int anchorTextCompleteFieldPos;

	private int queryTreeFieldPos;

	private char[] buffer;

	private ITransformer transformer;

	private IUpdateableStringField anchorField;

	private IUpdateableTreeNodeField treeNodeField;

	internal AnchorTextQueryPropertiesProducer(IEvaluationContext context)
	{
	}

	protected override void Initialize()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).Initialize();
		transformer = TransformerFactory.Instance.Get((Transformation)2);
		buffer = new char[1024];
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		anchorTextCompleteFieldPos = ((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).Operator.AnchorTextCompleteField);
		if (anchorTextCompleteFieldPos == -1)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in schema", new object[1] { ((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).Operator.AnchorTextCompleteField }));
		}
		ref IUpdateableStringField reference = ref anchorField;
		IUpdateableField obj = holder[anchorTextCompleteFieldPos];
		reference = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
		queryTreeFieldPos = ((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).Operator.QueryTreeField);
		if (queryTreeFieldPos == -1)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in schema", new object[1] { ((RecordProducerBase<AnchorTextQueryPropertiesOperator>)(object)this).Operator.QueryTreeField }));
		}
		ref IUpdateableTreeNodeField reference2 = ref treeNodeField;
		IUpdateableField obj2 = holder[queryTreeFieldPos];
		reference2 = (IUpdateableTreeNodeField)(object)((obj2 is IUpdateableTreeNodeField) ? obj2 : null);
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		holder.UpdateFrom(record);
		if (treeNodeField != null && ((ITreeNodeField)treeNodeField).TextualView != null)
		{
			IAnnotationStoreReader val = ((IAnnotatableField)((ITreeNodeField)treeNodeField).TextualView).AnnotationStore.OpenReader();
			try
			{
				TransformingSeekableTextReader normalizingReader = transformer.GetNormalizingReader(((IContentReaderCursorField)((ITreeNodeField)treeNodeField).TextualView).ContentReader);
				try
				{
					long num = -1L;
					int num2 = 0;
					foreach (IAnnotation item in val.Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "token"), (SortOrder)1, true))
					{
						Range range = item.Range;
						if (((Range)(ref range)).Start >= num)
						{
							long num3 = 1024L;
							long num4 = num2;
							Range range2 = item.Range;
							if (num3 < num4 + ((Range)(ref range2)).Length + 1)
							{
								ref char[] array = ref buffer;
								long num5 = buffer.Length;
								Range range3 = item.Range;
								Array.Resize(ref array, (int)(num5 + ((Range)(ref range3)).Length + 256));
							}
							buffer[num2++] = 'º';
							Range range4 = item.Range;
							((SeekableTextReader)normalizingReader).Seek(((Range)(ref range4)).Start);
							char[] array2 = buffer;
							int index = num2;
							Range range5 = item.Range;
							int num6 = ((TextReader)(object)normalizingReader).Read(array2, index, (int)((Range)(ref range5)).Length);
							num2 = ((num6 != 0) ? (num2 + num6) : (num2 - 1));
							Range range6 = item.Range;
							num = ((Range)(ref range6)).End;
						}
					}
					if (num2 > 0)
					{
						anchorField.StringValue = new string(buffer, 0, num2);
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(2199952u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Anchortext complete match property");
						}
					}
					if (buffer.Length > 10240)
					{
						Array.Resize(ref buffer, 1024);
					}
				}
				finally
				{
					((IDisposable)normalizingReader)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		base.SetNextRecord((IRecord)(object)holder);
	}
}
