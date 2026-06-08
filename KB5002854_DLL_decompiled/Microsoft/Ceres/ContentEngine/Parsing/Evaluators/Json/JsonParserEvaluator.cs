using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations.Structural;
using Microsoft.Ceres.NlpBase.RichTypes;
using Newtonsoft.Json;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Json;

internal class JsonParserEvaluator : ProducerEvaluator<JsonParserOperator>
{
	internal class JsonParserRecordProducer : TransformationBasedProducer<JsonParserOperator>
	{
		private const string ReportingMetadataPrefix = "29892F8A-59A1-43CA-BD41-0E8709EBA35B:";

		private const string TenantIdCrawledPropertyName = "012357BD-1113-171D-1F25-292BB0B0B0B0:#104";

		private IUpdateableTextualField contentOutputField;

		private IUpdateableBucketField propertiesOutputField;

		private IUpdateableBucketField contentBucketOutputField;

		private IUpdateableStringField encodingOutputField;

		private IUpdateableStringField formatIdOutputField;

		private IUpdateableStringField formatNameOutputField;

		private IUpdateableStringField titleOutputField;

		private IUpdateableInt64Field contentLenghtOutputField;

		private IUpdateableStringField mimeTypeOutputField;

		private IUpdateableBooleanField isPartiallyProcessedField;

		private readonly Stopwatch stopWatch = new Stopwatch();

		private readonly JsonParser parser = new JsonParser();

		private readonly PerformanceCounter performanceCounter;

		private readonly IJsonParserConfiguration configuration;

		private int inputFieldBinaryPosition;

		private int documentIdFieldPosition;

		private int tenantIdFieldPosition;

		private int isExternalContentFieldPosition;

		internal JsonParserRecordProducer(PerformanceCounter performanceCounter, IJsonParserConfiguration configuration)
		{
			this.performanceCounter = performanceCounter;
			this.configuration = configuration;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Expected O, but got Unknown
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected O, but got Unknown
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Expected O, but got Unknown
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Expected O, but got Unknown
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Expected O, but got Unknown
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Expected O, but got Unknown
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected O, but got Unknown
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Expected O, but got Unknown
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Expected O, but got Unknown
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Expected O, but got Unknown
			inputFieldBinaryPosition = ((OperatorBase)(object)((RecordProducerBase<JsonParserOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.InputField);
			documentIdFieldPosition = ((OperatorBase)(object)((RecordProducerBase<JsonParserOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.DocumentIdField);
			tenantIdFieldPosition = ((OperatorBase)(object)((RecordProducerBase<JsonParserOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.TenantIdField);
			isExternalContentFieldPosition = ((OperatorBase)(object)((RecordProducerBase<JsonParserOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.IsExternalContentField);
			contentOutputField = (IUpdateableTextualField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.DocumentBodyField);
			propertiesOutputField = (IUpdateableBucketField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertiesField);
			encodingOutputField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.EncodingField);
			formatIdOutputField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.FormatIdField);
			formatNameOutputField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.FormatNameField);
			titleOutputField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.TitleField);
			contentLenghtOutputField = (IUpdateableInt64Field)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.ContentLengthField);
			mimeTypeOutputField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.MimeTypeField);
			contentBucketOutputField = (IUpdateableBucketField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.ContentBucketField);
			isPartiallyProcessedField = (IUpdateableBooleanField)handler.GetHolderFor(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.IsPartiallyProcessedField);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Expected O, but got Unknown
			stopWatch.Restart();
			byte[] unsafeBlobValue = ((IBlobField)((IFieldTuple)record)[inputFieldBinaryPosition]).UnsafeBlobValue;
			if (unsafeBlobValue != null)
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				IDictionary<string, object> mainStructure = ParseJsonObject(unsafeBlobValue);
				stopwatch.Stop();
				performanceCounter.Increment((Counter[])(object)new Counter[2]
				{
					(Counter)260,
					(Counter)261
				});
				performanceCounter.Increment((Counter)262, stopwatch.ElapsedMilliseconds, 1L);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(6157891u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "JSONParserEvaluator: Parsed one document in {0}ms.", new object[1] { stopWatch.ElapsedMilliseconds });
				}
				try
				{
					OutputContent outputContent = ExtractOutputDataContent(mainStructure);
					VerifyOutput(outputContent, record);
					SetOutputRecord(outputContent);
					LogDocument(outputContent, record);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(6157892u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "Failed to produce output. param: " + ex.ParamName + " stack:" + ex.StackTrace);
					EvaluationException ex2 = new EvaluationException("Failed to produce output.");
					ex2.IsTransient = true;
					throw ex2;
				}
			}
			base.SetNextRecord();
			stopWatch.Stop();
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(6157893u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "JSONParserEvaluator: Processed one record in {0}ms.", new object[1] { stopWatch.ElapsedMilliseconds });
			}
		}

		private IDictionary<string, object> ParseJsonObject(byte[] input)
		{
			//IL_0010: Expected O, but got Unknown
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			try
			{
				return parser.ParseProperties(input);
			}
			catch (JsonException ex)
			{
				JsonException ex2 = ex;
				ULS.SendTraceTag(6157894u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "JSONParserEvaluator: Parsing error parsing invalid JSON input stream: {0}", new object[1] { Logs.ExceptionInfo((Exception)(object)ex2) });
				EvaluationException ex3 = new EvaluationException("Parsing error parsing invalid JSON input stream.");
				ex3.IsTransient = false;
				throw ex3;
			}
		}

		private void SetOutputRecord(OutputContent outputContent)
		{
			PopulateContentField(outputContent);
			GetGoodTitle(outputContent);
			contentLenghtOutputField.Int64Value = outputContent.ContentLength;
			mimeTypeOutputField.StringValue = outputContent.MimeType;
			formatIdOutputField.StringValue = outputContent.FormatId;
			formatNameOutputField.StringValue = outputContent.FormatName;
			encodingOutputField.StringValue = outputContent.Encoding;
			isPartiallyProcessedField.BooleanValue = !string.IsNullOrEmpty(outputContent.Status) && outputContent.Status.Equals("PartiallyProcessed", StringComparison.InvariantCultureIgnoreCase);
			BucketFieldBuilder bucketFieldBuilder = new BucketFieldBuilder();
			propertiesOutputField.Clear();
			bucketFieldBuilder.Build(propertiesOutputField, outputContent.DocumentProperties);
			contentBucketOutputField.Clear();
			BucketFieldBuilder bucketFieldBuilder2 = new BucketFieldBuilder();
			bucketFieldBuilder2.Build(contentBucketOutputField, outputContent.CrawledProperties);
		}

		private bool ExtractContentProperty(object docElementValue, OutputContent outputObject)
		{
			IDictionary<string, object> dictionary = docElementValue as IDictionary<string, object>;
			if (outputObject.Content.Length != 0)
			{
				outputObject.Content += "\r\n";
			}
			long offset = outputObject.Content.Length;
			if (dictionary != null)
			{
				if (dictionary.TryGetValue("type", out var value) && !string.Equals(value as string, "richtext"))
				{
					return false;
				}
				if (dictionary.TryGetValue("value", out var value2))
				{
					IDictionary<string, object> dictionary2 = value2 as IDictionary<string, object>;
					if (dictionary2.TryGetValue("text", out var value3))
					{
						outputObject.Content += value3 as string;
					}
					if (dictionary2.TryGetValue("annotations", out var value4))
					{
						IList annotationList = value4 as IList;
						ProcessAnnotations(annotationList, outputObject, offset);
					}
				}
			}
			else
			{
				string text = docElementValue as string;
				if (!string.IsNullOrEmpty(text))
				{
					outputObject.Content += text;
				}
			}
			return true;
		}

		private OutputContent ExtractOutputDataContent(IDictionary<string, object> mainStructure)
		{
			OutputContent outputContent = new OutputContent();
			foreach (KeyValuePair<string, object> item in mainStructure)
			{
				if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "content").Equals(item.Key, StringComparison.InvariantCultureIgnoreCase))
				{
					if (!ExtractContentProperty(item.Value, outputContent))
					{
						return outputContent;
					}
				}
				else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "attachments").Equals(item.Key, StringComparison.InvariantCultureIgnoreCase))
				{
					if (!(item.Value is IList<object> list))
					{
						continue;
					}
					foreach (IDictionary<string, object> item2 in list)
					{
						if (item2.ContainsKey(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "content") && !ExtractContentProperty(item2[((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "content"], outputContent))
						{
							return outputContent;
						}
					}
				}
				else if (item.Key.StartsWith("29892F8A-59A1-43CA-BD41-0E8709EBA35B:"))
				{
					outputContent.MetadataProperties.Add(item);
				}
				else if (item.Key.StartsWith(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField))
				{
					outputContent.DocumentProperties.Add(item);
				}
				else
				{
					outputContent.CrawledProperties.Add(item);
				}
			}
			FilterDocumentProperties(outputContent);
			FilterMetadataProperties(outputContent);
			if (string.IsNullOrEmpty(outputContent.Status))
			{
				outputContent.Status = "OK";
			}
			return outputContent;
		}

		private void VerifyOutput(OutputContent outputContent, IRecord record)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			Guid? guid = null;
			Guid? guid2 = null;
			string text = null;
			bool flag = false;
			if (documentIdFieldPosition >= 0)
			{
				text = ((IInt64Field)((IFieldTuple)record)[documentIdFieldPosition]).Int64Value.ToString(CultureInfo.InvariantCulture);
			}
			if (tenantIdFieldPosition >= 0)
			{
				guid = ((IGuidField)((IFieldTuple)record)[tenantIdFieldPosition]).GuidValue;
			}
			if (isExternalContentFieldPosition >= 0)
			{
				flag = ((IBooleanField)((IFieldTuple)record)[isExternalContentFieldPosition]).BooleanValue;
			}
			if (flag)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(17360786u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "JsonParserOperator: Validation of tenant id for document {0} skipped - document is marked as external.", new object[1] { text });
				}
				outputContent.VerificationResult = "Skipped";
				return;
			}
			if (outputContent.CrawledProperties.TryGetValue("012357BD-1113-171D-1F25-292BB0B0B0B0:#104", out var value) && value != null)
			{
				Guid? guid3 = value as Guid?;
				if (guid3.HasValue)
				{
					guid2 = guid3;
				}
				else
				{
					string text2 = value as string;
					if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out var result))
					{
						guid2 = result;
					}
				}
			}
			string text3 = null;
			if (guid.HasValue)
			{
				if (guid2.HasValue && guid2 != guid)
				{
					text3 = $"Mismatch between crawled tenant id {guid2} and tenant id {guid} from the field in the record.";
				}
			}
			else if (guid2.HasValue)
			{
				text3 = $"Crawled tenant id {guid2} is present while tenant id filed in the record is missing.";
			}
			if (!string.IsNullOrEmpty(text3))
			{
				ULS.SendTraceTag(17360785u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "JsonParserOperator: Validation of tenant id for document {0} failed: {1}", new object[2] { text, text3 });
				outputContent.VerificationResult = "Failed";
				if (configuration.ValidateTenantId)
				{
					throw new EvaluationException(text3);
				}
			}
			else
			{
				outputContent.VerificationResult = (guid2.HasValue ? "Passed" : "Skipped");
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(17654026u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "JsonParserOperator: Validation of tenant id for document {0} succeeded - crawled tenant id {1}, tenant id in the record {2}.", new object[3] { text, guid2, guid });
				}
			}
		}

		private void FilterMetadataProperties(OutputContent outputObject)
		{
			bool flag = false;
			foreach (KeyValuePair<string, object> metadataProperty in outputObject.MetadataProperties)
			{
				try
				{
					if ("29892F8A-59A1-43CA-BD41-0E8709EBA35B:status".Equals(metadataProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.Status = metadataProperty.Value as string;
					}
					else if ("29892F8A-59A1-43CA-BD41-0E8709EBA35B:extension".Equals(metadataProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.FileExtension = metadataProperty.Value as string;
					}
					else if ("29892F8A-59A1-43CA-BD41-0E8709EBA35B:inputFileSize".Equals(metadataProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.FileSize = (long)metadataProperty.Value;
					}
					else if ("29892F8A-59A1-43CA-BD41-0E8709EBA35B:parsingTime".Equals(metadataProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						if (metadataProperty.Value is int)
						{
							outputObject.ParsingTime = (int)metadataProperty.Value;
						}
						else if (metadataProperty.Value is long)
						{
							outputObject.ParsingTime = (long)metadataProperty.Value;
						}
					}
					else if ("errorCode".Equals(metadataProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.ErrorCode = metadataProperty.Value as string;
					}
					else if ("errorMessage".Equals(metadataProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.ErrorMessage = metadataProperty.Value as string;
					}
				}
				catch (InvalidCastException ex)
				{
					if (!flag)
					{
						flag = true;
						ULS.SendTraceTag(19011164u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Unexpected data type while processing metadata properties: {0}", new object[1] { Logs.ExceptionInfo((Exception)ex) });
					}
				}
			}
		}

		private void FilterDocumentProperties(OutputContent outputObject)
		{
			bool flag = false;
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (KeyValuePair<string, object> documentProperty in outputObject.DocumentProperties)
			{
				try
				{
					if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "formatId").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.FormatId = documentProperty.Value as string;
					}
					else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "formatName").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.FormatName = documentProperty.Value as string;
					}
					else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "formatHandlerType").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.FormatHandlerType = documentProperty.Value as string;
					}
					else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "encoding").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.Encoding = documentProperty.Value as string;
					}
					else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "mimeType").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.MimeType = documentProperty.Value as string;
					}
					else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "documentClass").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.DocumentClass = documentProperty.Value as string;
					}
					else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "contentLength").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.ContentLength = (long)documentProperty.Value;
					}
					else if ((((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "isPartiallyProcessed").Equals(documentProperty.Key, StringComparison.InvariantCultureIgnoreCase))
					{
						outputObject.IsPartiallyProcessed = (bool)documentProperty.Value;
					}
					else if (!dictionary.ContainsKey(documentProperty.Key))
					{
						dictionary.Add(documentProperty);
					}
				}
				catch (InvalidCastException ex)
				{
					if (!flag)
					{
						flag = true;
						ULS.SendTraceTag(19011165u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Unexpected data type while processing document properties: {0}", new object[1] { Logs.ExceptionInfo((Exception)ex) });
					}
				}
				finally
				{
					outputObject.DocumentProperties = dictionary;
				}
			}
		}

		private void PopulateContentField(OutputContent outputContent)
		{
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			contentOutputField.ResetFieldAndAnnotations();
			try
			{
				contentOutputField.Append(outputContent.Content);
			}
			catch (ArgumentException ex)
			{
				char[] array = outputContent.Content.ToCharArray();
				bool flag = false;
				for (int i = 0; i < array.Length; i++)
				{
					if (IsInvalidCodePoint(outputContent.Content, i))
					{
						array[i] = ' ';
						flag = true;
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(20276175u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, "Did not replace invalid code point but failed appending anyway. Param: " + ex.ParamName + " stack:" + ex.StackTrace);
					throw Extensions.PreserveStackTrace((Exception)ex);
				}
				contentOutputField.Append(new string(array));
			}
			if (outputContent.AnnotationsList != null)
			{
				IAnnotationStoreReadWriter val = ((IAnnotatableField)contentOutputField).AnnotationStore.OpenReadWriter("JsonParser");
				long num = 0L;
				foreach (Annotation annotations in outputContent.AnnotationsList)
				{
					IUpdatableAnnotation val2 = ((!string.Equals(annotations.Name, "paragraph")) ? val.Create(annotations.Name, new Range(annotations.StartPosition, annotations.EndPosition), (IEnumerable<KeyValuePair<string, string>>)annotations.Properties) : val.Create(annotations.Name, new Range(annotations.StartPosition, annotations.EndPosition), (StructuralTypes)1));
					num = annotations.EndPosition;
					val.Add(val2);
				}
				long num2 = ((ITextualField)contentOutputField).ContentSize;
				if (num > ((ITextualField)contentOutputField).ContentSize)
				{
					num2 = num;
				}
				val.Checkpoint(Range.Create(num2));
				((IAnnotationStoreReader)val).Close();
			}
			contentOutputField.Seal();
		}

		private void LogDocument(OutputContent parsedContent, IRecord record)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			int num2 = 0;
			string text = string.Empty;
			string text2 = string.Empty;
			if (documentIdFieldPosition >= 0)
			{
				text = ((IInt64Field)((IFieldTuple)record)[documentIdFieldPosition]).Int64Value.ToString(CultureInfo.InvariantCulture);
			}
			if (tenantIdFieldPosition >= 0)
			{
				text2 = ((IGuidField)((IFieldTuple)record)[tenantIdFieldPosition]).GuidValue.ToString();
			}
			if (parsedContent.DocumentProperties != null)
			{
				num = parsedContent.DocumentProperties.Count;
			}
			if (parsedContent.CrawledProperties != null)
			{
				num2 = parsedContent.CrawledProperties.Count;
			}
			if (!string.Equals("OK", parsedContent.Status, StringComparison.InvariantCultureIgnoreCase) || string.Equals("Failed", parsedContent.VerificationResult))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0};{1};1;{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};{13};{14};{15}", string.Format(CultureInfo.InvariantCulture, "{0} - ", new object[1] { "JsonParserOperator" }), parsedContent.Status, text, parsedContent.FileExtension, parsedContent.FormatId, parsedContent.Encoding, parsedContent.FileSize, parsedContent.ContentLength, text2, parsedContent.ParsingTime, parsedContent.FormatHandlerType, num, num2, parsedContent.ErrorCode, parsedContent.ErrorMessage, parsedContent.VerificationResult);
				ULS.SendTraceTag(6157895u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, stringBuilder.ToString());
			}
		}

		private void GetGoodTitle(OutputContent outputContent)
		{
			if (outputContent.DocumentProperties == null)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (KeyValuePair<string, object> documentProperty in outputContent.DocumentProperties)
			{
				if (!documentProperty.Key.Equals(((RecordProducerBase<JsonParserOperator>)(object)this).Operator.PropertyNamePrefixField + "title", StringComparison.CurrentCultureIgnoreCase))
				{
					continue;
				}
				if (documentProperty.Value is IList list)
				{
					foreach (string item in list)
					{
						if (!BadTitleDetector.IsBadTitleForFormat(item, outputContent.FormatName))
						{
							titleOutputField.StringValue = item.Trim();
							hashSet.Add(documentProperty.Key);
							break;
						}
					}
				}
				else if (documentProperty.Value is string text2 && !BadTitleDetector.IsBadTitleForFormat(text2, outputContent.FormatName))
				{
					titleOutputField.StringValue = text2.Trim();
					hashSet.Add(documentProperty.Key);
				}
			}
			foreach (string item2 in hashSet)
			{
				outputContent.DocumentProperties[item2] = titleOutputField.StringValue;
			}
		}

		private static void ProcessAnnotations(IList annotationList, OutputContent outputObject, long offset)
		{
			if (outputObject.AnnotationsList == null)
			{
				outputObject.AnnotationsList = new List<Annotation>();
			}
			bool flag = false;
			foreach (Dictionary<string, object> annotation2 in annotationList)
			{
				Annotation annotation = new Annotation();
				try
				{
					if (annotation2.ContainsKey("name"))
					{
						annotation.Name = annotation2["name"] as string;
					}
					if (annotation2.ContainsKey("start"))
					{
						annotation.StartPosition = offset + (long)annotation2["start"];
					}
					if (annotation2.ContainsKey("end"))
					{
						annotation.EndPosition = offset + (long)annotation2["end"];
					}
					if (annotation2.ContainsKey("properties") && annotation2["properties"] is Dictionary<string, object> dictionary2)
					{
						annotation.Properties = new Dictionary<string, string>();
						foreach (KeyValuePair<string, object> item in dictionary2)
						{
							annotation.Properties.Add(item.Key, (string)item.Value);
						}
					}
				}
				catch (InvalidCastException ex)
				{
					if (!flag)
					{
						flag = true;
						ULS.SendTraceTag(19011166u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Unexpected data type while processing annotations: {0}", new object[1] { Logs.ExceptionInfo((Exception)ex) });
					}
					continue;
				}
				outputObject.AnnotationsList.Add(annotation);
			}
		}

		private bool IsInvalidCodePoint(string str, int pos)
		{
			if (!IsNonCharacterCodePoint(str[pos]) && (!char.IsHighSurrogate(str[pos]) || (pos != str.Length - 1 && char.IsLowSurrogate(str[pos + 1]))))
			{
				if (char.IsLowSurrogate(str[pos]))
				{
					if (pos != 0)
					{
						return !char.IsHighSurrogate(str[pos - 1]);
					}
					return true;
				}
				return false;
			}
			return true;
		}

		private bool IsNonCharacterCodePoint(char c)
		{
			if (c != '\uffff' && c != '\ufffe')
			{
				if (c >= '\ufdd0')
				{
					return c <= '\ufdef';
				}
				return false;
			}
			return true;
		}
	}

	private readonly IJsonParserConfiguration configuration;

	public JsonParserEvaluator(IJsonParserConfiguration config)
	{
		configuration = config;
	}

	protected override IRecordProducer GetProducer(JsonParserOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		string nodeName = context.NodeName;
		PerformanceCounter performanceCounter = PerformanceCounter.CreateInstance(nodeName, (Category)7);
		return (IRecordProducer)(object)new JsonParserRecordProducer(performanceCounter, configuration);
	}
}
