using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.DocViz;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal sealed class DocVizProducer : CieSingleOutputProducer<DocVizOperator>
{
	private readonly IRecordSetTypeDescriptor type;

	private int inputDocumentBinaryFieldPos;

	private int inputDocumentFileNameFieldPos;

	private IUpdateableRecord holder;

	private readonly DocVizOperator op;

	public DocVizProducer(DocVizOperator operatorInstance, IRecordSetTypeDescriptor inputType, IEvaluationContext context)
		: base(context)
	{
		type = inputType;
		op = operatorInstance;
	}

	private void InternalProcessRecord(IRecord record)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		MetroPreviewImageExtractor val = null;
		Stopwatch stopwatch = new Stopwatch();
		List<DocvizOperatorException> list = new List<DocvizOperatorException>();
		stopwatch.Start();
		try
		{
			if (record != null)
			{
				holder.Metadata.UpdateFrom(record.Metadata);
				holder.UpdateFrom(record, record.Descriptor.Count);
				IStringField val2 = (IStringField)((IFieldTuple)record)[inputDocumentFileNameFieldPos];
				using MemoryStream memoryStream = ((IBlobField)((IFieldTuple)record)[inputDocumentBinaryFieldPos]).GetBinaryStream();
				val = DocumentPreview.GetPreviewImage((Stream)memoryStream, val2.StringValue, (DocumentPreviewConfiguration)null);
				if (val == null || val.PreviewImageStream != null || val.PreviewImageStream != Stream.Null || val.PreviewImageStream.Length != 0)
				{
					holder[op.DocumentPreviewImageOutputField].Value = ((MemoryStream)val.PreviewImageStream).ToArray();
				}
				else
				{
					list.Add(new DocvizOperatorException("Document preview library did not find a suitable image"));
				}
				return;
			}
			list.Add(new DocvizOperatorException("Record is null"));
		}
		catch (Exception record2)
		{
			list.Add(new DocvizOperatorException("Document Preview Library threw an unknown exception", record2));
		}
		finally
		{
			stopwatch.Stop();
			if (list.Any())
			{
				LogPreviewExtractionFailure(stopwatch, list);
			}
			else
			{
				LogPreviewExtractionSuccess(stopwatch, val);
			}
			if (val != null)
			{
				val.Dispose();
			}
			((SingleOutputProducer<DocVizOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
		}
	}

	private static void LogPreviewExtractionFailure(Stopwatch stopwatchtimer, List<DocvizOperatorException> errors)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DocvizOperatorException error in errors)
		{
			stringBuilder.Append(error);
		}
		ULS.SendTraceTag(9188483u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "DocumentPreviewFailure - Time elapsed:{0} ms, Exception thrown {1}", new object[2] { stopwatchtimer.ElapsedMilliseconds, stringBuilder }));
	}

	private static void LogPreviewExtractionSuccess(Stopwatch stopwatchtimer, MetroPreviewImageExtractor extractorData)
	{
		long length = extractorData.PreviewImageStream.Length;
		int width = extractorData.PreviewImageSize.Width;
		int height = extractorData.PreviewImageSize.Height;
		ULS.SendTraceTag(9188484u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "DocumentPreviewSuccess - Time elapsed:{0} ms, Width:{1} Heigth:{2} Size(Bytes):{3}", stopwatchtimer.ElapsedMilliseconds, width, height, length));
	}

	protected override void Initialize()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		((RecordProducerBase<DocVizOperator>)(object)this).Initialize();
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<DocVizOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<DocVizOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<DocVizOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		inputDocumentBinaryFieldPos = type.RecordType.Position(((RecordProducerBase<DocVizOperator>)(object)this).Operator.DocumentBinaryField);
		inputDocumentFileNameFieldPos = type.RecordType.Position(((RecordProducerBase<DocVizOperator>)(object)this).Operator.DocumentFileNameField);
		if (!(type.RecordType[inputDocumentBinaryFieldPos].Type is BlobType))
		{
			throw new DocvizOperatorException("Invalid input field type: " + type.RecordType[inputDocumentBinaryFieldPos].Type);
		}
		if (!(type.RecordType[inputDocumentFileNameFieldPos].Type is StringType))
		{
			throw new DocvizOperatorException("Invalid input field type: " + type.RecordType[inputDocumentFileNameFieldPos].Type);
		}
	}

	public override void ProcessRecord(IRecord record)
	{
		InternalProcessRecord(record);
	}
}
