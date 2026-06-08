using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.Parsing.Component;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class DocumentParserEvaluator : ProducerEvaluator<DocumentParserOperator>
{
	internal sealed class DocumentParserProducer : CieSingleOutputProducer<DocumentParserOperator>
	{
		private const string DocParserErrorTagFieldParam = "Docparsing/ErrorTagsField";

		private const string DocParserMaxOutputSizeParam = "DocParserMaxOutputSize";

		public const string UnknownDocumentId = "(unknown document identification)";

		private string partialProcessingPropertyName;

		private string ComponentName;

		private IUpdateableRecord holder;

		private int[] fieldMap;

		private int inputDataFieldPos;

		private int inputEncodingFieldPos;

		private int outputEncodingFieldPos;

		private int inputFormatIdFieldPos;

		private int inputIntDocIdFieldPos;

		private int inputIdFieldPos;

		private int inputFileExtensionFieldPos;

		private int inputTenantIdFieldPos;

		private int outputFormatIdFieldPos;

		private int outputMimeFieldPos;

		private int outputFormatNameFieldPos;

		private int outputContentLengthFieldPos;

		private int outputContentFieldPos;

		private int outputTitleFieldPos;

		private int outputPropertiesFieldPos;

		private int outputEmbeddedPropertiesFieldPos;

		private int outputArtifactsFieldPos;

		private int baseUriFieldPos;

		private int classifyRelevantFieldPos;

		private int classifyTitleFieldPos;

		private int outputErrorsFieldPos;

		private int outputIsPartiallyProcessesFieldPos;

		private ITypeDescriptor inputFieldType;

		private Guid parserSession;

		private IParserService parserService;

		private ParsingConfiguration configuration;

		private readonly Stopwatch timer = new Stopwatch();

		private readonly Random sampleFormat = new Random();

		private string errorTagFieldName;

		public DocumentParserProducer(IEvaluationContext context, DocumentParserOperator op)
			: base(context)
		{
			string text = "UnknownFlow";
			if (((OperatorBase)(object)op).Owner != null && !string.IsNullOrWhiteSpace(((OperatorBase)(object)op).Owner.Name))
			{
				text = ((OperatorBase)(object)op).Owner.Name;
			}
			ComponentName = string.Format(CultureInfo.InvariantCulture, "[{0}] {1} - ", new object[2]
			{
				text,
				((OperatorBase)(object)op).Label
			});
		}

		protected override void Initialize()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			((RecordProducerBase<DocumentParserOperator>)(object)this).Initialize();
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<DocumentParserOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)((RecordProducerBase<DocumentParserOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType2);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<DocumentParserOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<DocumentParserOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, recordType);
			inputDataFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.InputField);
			inputEncodingFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EncodingField);
			inputFormatIdFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FormatIdField);
			inputIdFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.IdField);
			inputIntDocIdFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.IntIdField);
			inputFileExtensionFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FileExtensionField);
			inputTenantIdFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.TenantIdInputField);
			baseUriFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.BaseUriField);
			classifyRelevantFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ClassifyRelevantField);
			classifyTitleFieldPos = recordType.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ClassifyTitleField);
			inputFieldType = recordType[inputDataFieldPos].Type;
			outputTitleFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.TitleField);
			outputContentFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ContentField);
			outputPropertiesFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PropertiesField);
			outputEmbeddedPropertiesFieldPos = -1;
			if (!string.IsNullOrEmpty(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EmbeddedPropertiesField))
			{
				outputEmbeddedPropertiesFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EmbeddedPropertiesField);
			}
			outputFormatIdFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FormatIdField);
			outputIsPartiallyProcessesFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.IsPartiallyProcessedField);
			outputFormatNameFieldPos = -1;
			if (!string.IsNullOrEmpty(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FormatNameField))
			{
				outputFormatNameFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FormatNameField);
			}
			outputContentLengthFieldPos = -1;
			if (!string.IsNullOrEmpty(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ContentLengthField))
			{
				outputContentLengthFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ContentLengthField);
			}
			outputMimeFieldPos = -1;
			if (!string.IsNullOrEmpty(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.MimeTypeField))
			{
				outputMimeFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.MimeTypeField);
			}
			outputArtifactsFieldPos = -1;
			if (!string.IsNullOrEmpty(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ArtifactsField))
			{
				outputArtifactsFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ArtifactsField);
			}
			outputEncodingFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EncodingField);
			if ((object)recordType[inputDataFieldPos].Type == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType)
			{
				outputEncodingFieldPos = -1;
			}
			outputErrorsFieldPos = -1;
			if (!string.IsNullOrEmpty(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ParsingErrorsField))
			{
				outputErrorsFieldPos = recordType2.Position(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.ParsingErrorsField);
			}
			partialProcessingPropertyName = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PropertyNamePrefix + "IsPartiallyProcessed";
			errorTagFieldName = base.Context.GetProperty((object)"Docparsing/ErrorTagsField") as string;
			SetupParsingConfiguration();
			OpenParsingSession();
		}

		private void OpenParsingSession()
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			IParserService val = DocumentParserOperator.ParserService;
			if (val == null)
			{
				throw new FailFlowException("It was not possible to open a parsing session. The parsing service is unavailable.");
			}
			parserService = val;
			parserSession = Guid.NewGuid();
		}

		private void FillTenantId(IRecord record, DocumentData documentData)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			documentData.tenantId = Guid.Empty;
			if (inputTenantIdFieldPos >= 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[inputTenantIdFieldPos]).GuidValue;
				if (guidValue.HasValue)
				{
					documentData.tenantId = guidValue.Value;
				}
			}
		}

		private void SetupParsingConfiguration()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Expected O, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0314: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_0361: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0398: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			int? num = (int?)base.Context.GetProperty((object)"DocParserMaxOutputSize");
			if (num.HasValue && num.Value != ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.MaxOutputSize)
			{
				ULS.SendTraceTag(21039000u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, ComponentName + ": Parameter {0} overriden to: {1}", new object[2] { "DocParserMaxOutputSize", num });
			}
			else
			{
				num = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.MaxOutputSize;
			}
			ParsingConfiguration val = new ParsingConfiguration();
			val.MaxInputSize = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.MaxInputSize;
			val.MaxOutputSize = num.Value;
			val.MaxBinaryArtifactsOutputSize = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.MaxBinaryArtifactsOutputSize;
			val.MaxBinaryArtifactInputSize = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.MaxBinaryArtifactInputSize;
			configuration = val;
			TimeSpan timeSpan = TimeSpan.FromMinutes(1.0);
			bool flag = Flighting.IsFeatureEnabled("TWSTapCountsExtraction", timeSpan);
			FormatHandlerFeatures val2 = (FormatHandlerFeatures)0;
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlBreakParagraphOnConsecutiveBr)
			{
				val2 = (FormatHandlerFeatures)(val2 | 1);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlBreakParagraphOnTableCell)
			{
				val2 = (FormatHandlerFeatures)(val2 | 2);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlExtractComment)
			{
				val2 = (FormatHandlerFeatures)(val2 | 8);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlExtractForm)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x20);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlExtractFrame)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x2000);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlExtractList)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x40);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlExtractObject)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x4000);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlExtractStyle)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x400);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlExtractTable)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x800);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlRemoveHiddenContent)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x8000);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlRemoveNoIndexContent)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x1000);
			}
			configuration[(DocumentClass)1].Features = val2;
			val2 = (FormatHandlerFeatures)0;
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PortableDocumentExtractComment)
			{
				val2 = (FormatHandlerFeatures)(val2 | 8);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PortableDocumentExtractForm)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x20);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PortableDocumentExtractStructure)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x200);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PortableDocumentExtractStyle)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x400);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PortableDocumentExtractTable)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x800);
			}
			configuration[(DocumentClass)3].Features = val2;
			val2 = (FormatHandlerFeatures)0;
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PowerPointMetroExtractComment)
			{
				val2 = (FormatHandlerFeatures)(val2 | 8);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PowerPointMetroExtractStyle)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x400);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PowerPointMetroExtractTable)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x800);
			}
			if (flag)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x100000);
			}
			configuration[(DocumentClass)2].Features = val2;
			val2 = (FormatHandlerFeatures)65536;
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FilterBasedExtractStyle)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x400);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FilterBasedExtractNumericCell)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x80);
			}
			configuration[(DocumentClass)5].Features = val2;
			val2 = (FormatHandlerFeatures)0;
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.WordMetroExtractComment)
			{
				val2 = (FormatHandlerFeatures)(val2 | 8);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.WordMetroExtractStyle)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x400);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.WordMetroExtractTable)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x800);
			}
			if (flag)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x100000);
			}
			configuration[(DocumentClass)0].Features = val2;
			val2 = (FormatHandlerFeatures)0;
			if (flag)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x100000);
			}
			configuration[(DocumentClass)8].Features = val2;
			val2 = (FormatHandlerFeatures)0;
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.XmlExtractCData)
			{
				val2 = (FormatHandlerFeatures)(val2 | 4);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.XmlExtractComment)
			{
				val2 = (FormatHandlerFeatures)(val2 | 8);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.XmlExtractElement)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x10);
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.XmlExtractRootElementAsMetadata)
			{
				val2 = (FormatHandlerFeatures)(val2 | 0x100);
			}
			configuration[(DocumentClass)4].Features = val2;
			configuration[(DocumentClass)1].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.HtmlTimeout * 1000;
			configuration[(DocumentClass)5].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FilterBasedTimeout * 1000;
			configuration[(DocumentClass)6].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.OthersTimeout * 1000;
			configuration[(DocumentClass)3].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PortableDocumentTimeout * 1000;
			configuration[(DocumentClass)2].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PowerPointMetroTimeout * 1000;
			configuration[(DocumentClass)0].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.WordMetroTimeout * 1000;
			configuration[(DocumentClass)4].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.XmlTimeout * 1000;
			configuration[(DocumentClass)7].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.TextTimeout * 1000;
			configuration[(DocumentClass)8].Timeout = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.OthersTimeout * 1000;
		}

		private void FillEncoding(IRecord inputRecord, IRecord outputRecord, DocumentData documentData, ContentHandler contentHandler)
		{
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Expected O, but got Unknown
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Expected O, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected O, but got Unknown
			if (outputEncodingFieldPos < 0)
			{
				documentData.encoding = Encoding.UTF8;
				return;
			}
			IUpdateableBooleanField isPartiallyProcessed = null;
			if (outputIsPartiallyProcessesFieldPos >= 0)
			{
				isPartiallyProcessed = (IUpdateableBooleanField)((IFieldTuple)outputRecord)[outputIsPartiallyProcessesFieldPos];
			}
			documentData.encoding = null;
			if (inputEncodingFieldPos >= 0)
			{
				string text = (string)((IFieldTuple)inputRecord)[inputEncodingFieldPos].Value;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						documentData.encoding = Encoding.GetEncoding(text);
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
						{
							ULS.SendTraceTag(3688472u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Using provided encoding '{0}'.", new object[1] { documentData.encoding.WebName });
						}
					}
					catch (ArgumentException e)
					{
						ParsingPerformanceMonitor.ParsingError((FormatHandlerType)0, string.Empty, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing, compound: false, 0);
						LogException(documentData.docId, e);
						EvaluationException e2 = ParsingProcessingErrors.CreateError(308001, documentData.docId, text);
						LogDhrOrThrowEvaluationException(e2, (IUpdateableBucketField)((IFieldTuple)outputRecord)[outputPropertiesFieldPos], isPartiallyProcessed, documentData, contentHandler, isNested: false);
					}
				}
			}
			try
			{
				using Stream inputText = ParserUtils.GetStream(inputRecord, inputDataFieldPos, inputFieldType, null);
				documentData.encoding = EncodingDetector.IdentifyEncoding(inputText);
			}
			catch (Exception ex)
			{
				string text2 = string.Format(CultureInfo.CurrentCulture, "Encoding detection error: {0}", new object[1] { LogUtils.FormatException(ex) });
				ParsingPerformanceMonitor.ParsingError((FormatHandlerType)0, string.Empty, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing, compound: false, 0);
				LogException(documentData.docId, ex);
				EvaluationException e3 = ParsingProcessingErrors.CreateError(308002, documentData.docId, text2);
				LogDhrOrThrowEvaluationException(e3, (IUpdateableBucketField)((IFieldTuple)outputRecord)[outputPropertiesFieldPos], isPartiallyProcessed, documentData, contentHandler, isNested: false);
			}
			if (documentData.encoding == null)
			{
				documentData.encoding = Encoding.UTF8;
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(3688475u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Failed to detect encoding. Using UTF-8 as fallback.");
				}
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(3688476u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Detected encoding is '{0}'.", new object[1] { documentData.encoding.WebName });
			}
			holder[outputEncodingFieldPos].Value = documentData.encoding.WebName;
		}

		private void Parse(string documentId, string fileExtension, Stream data, string formatId, Encoding encoding, IDocumentFeatures features, IContentHandler contentHandler)
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected O, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			if (string.IsNullOrEmpty(formatId))
			{
				IParserService obj = parserService;
				Guid guid = parserSession;
				ParserDocument val = new ParserDocument(documentId, data, features);
				val.Encoding = encoding;
				val.FileExtension = fileExtension;
				obj.Parse(guid, (IParserDocument)(object)val, contentHandler, configuration);
			}
			else
			{
				IParserService obj2 = parserService;
				Guid guid2 = parserSession;
				ParserDocument val2 = new ParserDocument(documentId, data, formatId, features);
				val2.Encoding = encoding;
				val2.FileExtension = fileExtension;
				obj2.Parse(guid2, (IParserDocument)(object)val2, contentHandler, configuration);
			}
		}

		private void InitializeIsPartiallyProcessed(IUpdateableBucketField properties, IUpdateableBooleanField isPartiallyProcessedField)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			bool flag = !((IField)isPartiallyProcessedField).IsNull() && isPartiallyProcessedField.BooleanValue;
			int num = ((IBucketField)properties).Position(partialProcessingPropertyName);
			if (num >= 0)
			{
				flag &= ((IUpdateableBooleanField)((IBucketField)properties)[num]).BooleanValue;
			}
			isPartiallyProcessedField.BooleanValue = flag;
			if (num >= 0)
			{
				((IUpdateableBooleanField)((IBucketField)properties)[num]).BooleanValue = flag;
			}
			else
			{
				properties.AddField(partialProcessingPropertyName, (IField)(object)StandardFields.GetStandardBooleanField((bool?)flag), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
			}
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_03a6: Expected O, but got Unknown
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0432: Expected O, but got Unknown
			//IL_0434: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0487: Expected O, but got Unknown
			//IL_0489: Unknown result type (might be due to invalid IL or missing references)
			//IL_0527: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected O, but got Unknown
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Expected O, but got Unknown
			//IL_0643: Unknown result type (might be due to invalid IL or missing references)
			//IL_0649: Invalid comparison between Unknown and I4
			//IL_060d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Expected O, but got Unknown
			//IL_065a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0660: Invalid comparison between Unknown and I4
			//IL_0671: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Expected O, but got Unknown
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Expected O, but got Unknown
			//IL_079e: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a5: Expected O, but got Unknown
			if (record == null)
			{
				return;
			}
			DocumentData documentData = new DocumentData();
			documentData.docIntId = GetDocIntId(record);
			documentData.docId = ScrubId(GetId(record), documentData.docIntId);
			FillTenantId(record, documentData);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(3688477u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Parsing: '{0}'", new object[1] { documentData.docId });
			}
			ParsingPerformanceMonitor.NewRequest(parserSession);
			timer.Restart();
			IUpdateableBucketField val = (IUpdateableBucketField)holder[outputPropertiesFieldPos];
			val.Clear();
			IUpdateableListField val2 = null;
			if (outputEmbeddedPropertiesFieldPos >= 0)
			{
				val2 = (IUpdateableListField)holder[outputEmbeddedPropertiesFieldPos];
				val2.Clear();
			}
			IUpdateableListField<Exception> val3 = null;
			if (outputErrorsFieldPos >= 0)
			{
				val3 = (IUpdateableListField<Exception>)(object)holder[outputErrorsFieldPos];
				((IUpdateableListField)val3).Clear();
			}
			IUpdateableBooleanField val4 = null;
			if (outputIsPartiallyProcessesFieldPos >= 0)
			{
				val4 = (IUpdateableBooleanField)holder[outputIsPartiallyProcessesFieldPos];
				val4.BooleanValue = false;
			}
			Records.UpdateWithHolesFrom(holder, record, fieldMap);
			holder.Metadata.UpdateFrom(record.Metadata);
			string formatId = ((inputFormatIdFieldPos < 0) ? null : ((string)((IFieldTuple)record)[inputFormatIdFieldPos].Value));
			IUpdateableTextualField val5 = (IUpdateableTextualField)holder[outputContentFieldPos];
			InitializeIsPartiallyProcessed(val, val4);
			IUpdateableTextualField val6 = (IUpdateableTextualField)holder[outputContentFieldPos];
			ContentHandler contentHandler = new ContentHandler(((OperatorBase)(object)((RecordProducerBase<DocumentParserOperator>)(object)this).Operator).Label, val6);
			contentHandler.DocumentId = documentData.docId;
			contentHandler.FormatIdFieldName = ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FormatIdField;
			LinkResolverAnnotationProcessor linkResolverAnnotationProcessor = new LinkResolverAnnotationProcessor();
			if (baseUriFieldPos >= 0)
			{
				linkResolverAnnotationProcessor.BaseUri = (string)((IFieldTuple)record)[baseUriFieldPos].Value;
			}
			contentHandler.AnnotationProcessor = linkResolverAnnotationProcessor;
			IDocumentFeatures val7 = (IDocumentFeatures)(object)new DocumentFeatures();
			if (classifyRelevantFieldPos >= 0)
			{
				val7.ClassifyRelevantContent = (bool)((IFieldTuple)record)[classifyRelevantFieldPos].Value;
			}
			if (classifyTitleFieldPos >= 0)
			{
				val7.ClassifyTitle = (bool)((IFieldTuple)record)[classifyTitleFieldPos].Value;
			}
			val7.ExtractImages = VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)30, documentData.tenantId.ToString());
			documentData.fileExtension = null;
			if (inputFileExtensionFieldPos >= 0)
			{
				documentData.fileExtension = (string)((IFieldTuple)record)[inputFileExtensionFieldPos].Value;
			}
			try
			{
				string id = GetId(record);
				if (!string.IsNullOrEmpty(documentData.fileExtension))
				{
					if (documentData.fileExtension.Equals("aspx", StringComparison.OrdinalIgnoreCase))
					{
						documentData.fileExtension = Path.GetExtension(id);
					}
				}
				else
				{
					documentData.fileExtension = Path.GetExtension(id);
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(6692999u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, $"{ComponentName}: The file extension was not recognized. Message: {ex.Message}");
			}
			documentData.contentOutputSize = 0L;
			FillEncoding(record, (IRecord)(object)holder, documentData, contentHandler);
			Stream stream = ParserUtils.GetStream(record, inputDataFieldPos, inputFieldType, documentData.encoding);
			documentData.contentInputSize = stream.Length;
			List<EvaluationException> list = new List<EvaluationException>();
			try
			{
				Parse(documentData.docId, documentData.fileExtension, stream, formatId, documentData.encoding, val7, (IContentHandler)(object)contentHandler);
				timer.Stop();
			}
			catch (EndlessParsingException ex2)
			{
				EndlessParsingException e = ex2;
				ParsingPerformanceMonitor.ParsingTimeout(contentHandler.FormatHandlerType, contentHandler.FormatId, contentHandler.IsCompound, contentHandler.EmbeddedCount);
				LogException(documentData.docId, (Exception)(object)e);
				EvaluationException ex3 = LogAndCreateStopProcessingException((Exception)(object)e, documentData, contentHandler, 304005);
				throw ex3;
			}
			catch (TimeoutException e2)
			{
				ParsingPerformanceMonitor.ParsingTimeout(contentHandler.FormatHandlerType, contentHandler.FormatId, contentHandler.IsCompound, contentHandler.EmbeddedCount);
				LogException(documentData.docId, e2);
				EvaluationException ex4 = LogAndCreateStopProcessingException(e2, documentData, contentHandler, 304004);
				throw ex4;
			}
			catch (AbortSessionException ex5)
			{
				AbortSessionException ex6 = ex5;
				ParsingPerformanceMonitor.ParsingError(contentHandler.FormatHandlerType, contentHandler.FormatId, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing, contentHandler.IsCompound, contentHandler.EmbeddedCount);
				LogException(documentData.docId, (Exception)(object)ex6);
				LogAndCreateStopProcessingException((Exception)(object)ex6, documentData, contentHandler, 300003);
				throw new FailFlowException((Exception)(object)ex6);
			}
			catch (ParsingException ex7)
			{
				ParsingException ex8 = ex7;
				EvaluationException item = ParsingProcessingErrors.CreateError(ex8.ErrorCode, (Exception)(object)ex8, documentData.docId, ((Exception)(object)ex8).Message);
				LogException(documentData.docId, (Exception)(object)ex8);
				list.Add(item);
			}
			catch (Exception ex9)
			{
				LogException(documentData.docId, ex9);
				list.Add(ParsingProcessingErrors.CreateError(300000, ex9, documentData.docId, ex9.Message));
			}
			finally
			{
				documentData.contentOutputSize = ((ITextualField)holder[outputContentFieldPos]).ContentSize * 2;
				stream.Close();
			}
			if (contentHandler.InvalidCodePointCharCount > 0)
			{
				ULS.SendTraceTag(3688479u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, ComponentName + "Invalid code points were found while parsing the document ({0} characters)", new object[1] { contentHandler.InvalidCodePointCharCount });
				if ((float)contentHandler.InvalidCodePointCharCount / (float)documentData.contentOutputSize > 0.05f)
				{
					EvaluationException item2 = ParsingProcessingErrors.CreateError(309002, documentData.docId, contentHandler.InvalidCodePointCharCount, documentData.contentOutputSize);
					list.Add(item2);
				}
			}
			if (CheckParsingStatus(val6, contentHandler, documentData.contentOutputSize, list, val, val3, val4, documentData.docId, documentData) && (int)contentHandler.ResultStatus == 0)
			{
				string text = BuildDhrSuccessMessageformat(documentData, contentHandler);
				if (LogDocumentHealthReport(contentHandler.FormatId))
				{
					ULS.SendTraceTag(6693000u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, text);
				}
			}
			val5.SetProperty("StyleExtracted", (((int)contentHandler.DocumentClass == 5 && ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.FilterBasedExtractStyle) || ((int)contentHandler.DocumentClass == 2 && ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PowerPointMetroExtractStyle) || ((int)contentHandler.DocumentClass == 0 && ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.WordMetroExtractStyle)).ToString(CultureInfo.InvariantCulture), true);
			holder[outputTitleFieldPos].Value = contentHandler.Title;
			holder[outputFormatIdFieldPos].Value = contentHandler.FormatId;
			if (outputFormatNameFieldPos >= 0)
			{
				holder[outputFormatNameFieldPos].Value = contentHandler.FormatName;
			}
			if (outputContentLengthFieldPos >= 0)
			{
				holder[outputContentLengthFieldPos].Value = contentHandler.InputLength;
			}
			if (outputMimeFieldPos >= 0)
			{
				holder[outputMimeFieldPos].Value = contentHandler.MimeType;
			}
			contentHandler.GetProperties(val, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.PropertyNamePrefix);
			if (outputEmbeddedPropertiesFieldPos >= 0)
			{
				contentHandler.GetEmbeddedProperties(val2, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EmbeddedPropertyNamePrefix);
			}
			if (outputArtifactsFieldPos >= 0)
			{
				IUpdateableListField val8 = (IUpdateableListField)holder[outputArtifactsFieldPos];
				val8.Clear();
				contentHandler.GetArtifacts(val8);
			}
			((SingleOutputProducer<DocumentParserOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
		}

		private bool LogDocumentHealthReport(string formatId)
		{
			if (string.Equals(formatId, "txt", StringComparison.OrdinalIgnoreCase))
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)100))
				{
					return true;
				}
				return sampleFormat.Next(1000) == 0;
			}
			return true;
		}

		private string GetId(IRecord record)
		{
			string text = string.Empty;
			if (inputIdFieldPos >= 0)
			{
				text = (string)((IFieldTuple)record)[inputIdFieldPos].Value;
			}
			else
			{
				IField obj = ((IFieldTuple)record)[inputDataFieldPos];
				IStreamField val = (IStreamField)(object)((obj is IStreamField) ? obj : null);
				if (val != null && val.Uri != null)
				{
					text = val.Uri.OriginalString;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text.Replace(" ", "%20");
			}
			return "(unknown document identification)";
		}

		internal static string ScrubId(string id, string fallback)
		{
			if (string.IsNullOrEmpty(id) || id == "(unknown document identification)")
			{
				return "(unknown document identification)";
			}
			if (id.StartsWith("exchange://", StringComparison.OrdinalIgnoreCase))
			{
				int num = id.LastIndexOf('/');
				if (num < 0)
				{
					return id;
				}
				return id.Substring(0, num);
			}
			if (string.IsNullOrEmpty(fallback))
			{
				return id.GetHashCode().ToString();
			}
			return fallback;
		}

		private void MarkPartiallyProcessed(IUpdateableBooleanField partiallyProcessedField, IUpdateableBucketField properties, bool isPartiallyProcessed)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing)
			{
				IUpdateableBooleanField val = (IUpdateableBooleanField)((IBucketField)properties)[partialProcessingPropertyName];
				isPartiallyProcessed |= partiallyProcessedField.BooleanValue;
				isPartiallyProcessed |= val.BooleanValue;
				val.BooleanValue = isPartiallyProcessed;
				partiallyProcessedField.BooleanValue = isPartiallyProcessed;
			}
		}

		internal void SetErrorTag(IUpdateableBucketField properties, int errorId, string formatId)
		{
			if (errorTagFieldName != null)
			{
				string errorTag = ParsingProcessingErrors.GetErrorTag(errorId, formatId);
				if (!(((IBucketField)properties)[errorTagFieldName] is IUpdateableListField<string> val))
				{
					IUpdateableListField<string> val2 = ((FieldImplDescriptorBase<ListType>)(object)StandardFields.ListDescriptor<string>((ITypeDescriptor)(object)BuiltInTypes.StringType)).CreateField() as IUpdateableListField<string>;
					val2.Add(errorTag);
					properties.AddField(errorTagFieldName, (IField)(object)val2, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType));
				}
				else
				{
					val.Add(errorTag);
				}
			}
		}

		private bool CheckParsingStatus(IUpdateableTextualField content, ContentHandler contentHandler, long contentSize, List<EvaluationException> errorsHappened, IUpdateableBucketField properties, IUpdateableListField<Exception> errorsToReport, IUpdateableBooleanField isPartiallyProcessed, string docId, DocumentData documentData)
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			errorsHappened.InsertRange(0, contentHandler.GetErrors());
			foreach (EvaluationException item in errorsHappened)
			{
				LogDhrOrThrowEvaluationException(item, properties, isPartiallyProcessed, documentData, contentHandler, isNested: false);
			}
			EvaluationException ex = contentHandler.GetEmbeddedErrors().FirstOrDefault();
			if (ex != null)
			{
				EvaluationException ex2 = ParsingProcessingErrors.CreateError((ParsingErrorCode)42, (Exception)(object)ex, documentData.docId, "Error while parsing embedded document.");
				errorsHappened.Add(ex2);
				LogDhrOrThrowEvaluationException(ex2, properties, isPartiallyProcessed, documentData, contentHandler, isNested: true);
			}
			if (errorsHappened.Count > 0)
			{
				errorsToReport.Add((Exception)(object)errorsHappened.First());
			}
			if (AllowedErrorsOnly(errorsHappened))
			{
				ParsingPerformanceMonitor.DocumentParsed(parserSession, contentHandler.InputLength, contentSize, timer.ElapsedMilliseconds, contentHandler.FormatId, contentHandler.FormatHandlerType, contentHandler.Sandboxed, contentHandler.IsCompound, contentHandler.EmbeddedCount, contentHandler.ResultStatus, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing);
			}
			else
			{
				IncreaseParsingErrorPerformanceCounter(errorsHappened, contentHandler);
			}
			if (content != null)
			{
				content.Seal();
			}
			return errorsHappened.Count == 0;
		}

		private void LogException(string docId, Exception e)
		{
			ULS.SendTraceTag(3688480u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "{0} exception when trying to invoke parsing service for docId={1}. {2}", new object[3]
			{
				ComponentName,
				docId,
				Logs.ExceptionInfo(e)
			});
		}

		internal static string GetExceptionTypeString(Exception e)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			if (e == null)
			{
				return string.Empty;
			}
			string text = string.Empty;
			ParsingException ex = (ParsingException)(object)((e is ParsingException) ? e : null);
			DocParsingEvaluationException ex2 = e as DocParsingEvaluationException;
			if (ex != null)
			{
				text = $"(ErrorCode={ex.ErrorCode}, InternalErrorCode=0x{ex.InternalErrorCode:X8})";
			}
			else if (ex2 != null)
			{
				text = $"(InternalErrorCode=0x{ex2.InternalErrorCode:X8})";
			}
			return string.Concat(e.GetType(), text, ",", GetExceptionTypeString(e.InnerException));
		}

		private void LogDhrOrThrowEvaluationException(EvaluationException e, IUpdateableBucketField properties, IUpdateableBooleanField isPartiallyProcessed, DocumentData documentData, ContentHandler contentHandler, bool isNested)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			if ((int)contentHandler.FormatHandlerType == 6)
			{
				ULSEvent.eventSearch_DocumentParsingExcelGenericFailed.Send(((object)e).ToString());
			}
			else if ((int)contentHandler.FormatHandlerType == 7)
			{
				ULSEvent.eventSearch_DocumentParsingExcelLegacyFailed.Send(((object)e).ToString());
			}
			if (((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing)
			{
				string exceptionTypeString = GetExceptionTypeString((Exception)(object)e);
				string text = BuildDhrNoneSuccessMessageformat(e.ErrorId, isNested ? ("Error in embedded document: " + exceptionTypeString) : exceptionTypeString, documentData, contentHandler);
				ULS.SendTraceTag(3688481u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, text);
				SetErrorTag(properties, e.ErrorId, contentHandler.FormatId);
				MarkPartiallyProcessed(isPartiallyProcessed, properties, isPartiallyProcessed: true);
				return;
			}
			throw e;
		}

		private EvaluationException LogAndCreateStopProcessingException(Exception e, DocumentData documentData, ContentHandler contentHandler, int errorCode)
		{
			EvaluationException ex = ParsingProcessingErrors.CreateError(errorCode, e, documentData.docId);
			string text = BuildDhrNoneSuccessMessageformat(ex.ErrorId, GetExceptionTypeString((Exception)(object)ex), documentData, contentHandler);
			ULS.SendTraceTag(6848706u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, text);
			return ex;
		}

		private void IncreaseParsingErrorPerformanceCounter(IEnumerable<EvaluationException> errors, ContentHandler contentHandler)
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			if (errors.Any((EvaluationException e) => e.ErrorId == 301003))
			{
				ParsingPerformanceMonitor.UnsupportedFormat(((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing, contentHandler.IsCompound);
			}
			else if (errors.Any((EvaluationException e) => ParsingProcessingErrors.InitializationErrors.Contains(e.ErrorId)))
			{
				EvaluationException ex = errors.First((EvaluationException e) => ParsingProcessingErrors.InitializationErrors.Contains(e.ErrorId));
				ParsingPerformanceMonitor.InitializationError(contentHandler.FormatId, Logs.ExceptionInfo((Exception)(object)ex), contentHandler.FormatHandlerType, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing);
			}
			else
			{
				ParsingPerformanceMonitor.ParsingError(contentHandler.FormatHandlerType, contentHandler.FormatId, ((RecordProducerBase<DocumentParserOperator>)(object)this).Operator.EnablePartialProcessing, contentHandler.IsCompound, contentHandler.EmbeddedCount);
			}
		}

		private bool AllowedErrorsOnly(IEnumerable<EvaluationException> errors)
		{
			return errors.All((EvaluationException e) => ParsingProcessingErrors.AllowedErrors.Contains(e.ErrorId));
		}

		protected override void ReleaseManagedResources()
		{
			if (parserService != null)
			{
				parserService.CloseSession(parserSession);
			}
			((RecordProducerBase<DocumentParserOperator>)(object)this).ReleaseManagedResources();
		}

		private string BuildDhrSuccessMessageformat(DocumentData documentData, ContentHandler contentHandler)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}:{1}:1:{2}:{3}:{4}:{5}:{6}:{7}:{8}:{9}:{10}:{11}", ComponentName, contentHandler.ResultStatus, documentData.docIntId.Replace("ssic://", string.Empty), FileExtensionHelper.GetLoggableFileExtension(documentData.fileExtension), contentHandler.FormatId, documentData.encoding, documentData.contentInputSize, documentData.contentOutputSize, documentData.tenantId, timer.ElapsedMilliseconds, contentHandler.FormatHandlerType, contentHandler.EmbeddedCount);
			return stringBuilder.ToString();
		}

		private string BuildDhrNoneSuccessMessageformat(int errorCode, string errorMessage, DocumentData documentData, ContentHandler contentHandler)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			StringBuilder stringBuilder = new StringBuilder();
			documentData.contentOutputSize = ((ITextualField)holder[outputContentFieldPos]).ContentSize * 2;
			stringBuilder.AppendFormat("{0}:{1}:1:{2}:{3}:{4}:{5}:{6}:{7}:{8}:{9}:{10}:{11}:{12}:{13}", ComponentName, contentHandler.ResultStatus, documentData.docIntId.Replace("ssic://", string.Empty), FileExtensionHelper.GetLoggableFileExtension(documentData.fileExtension), contentHandler.FormatId, documentData.encoding, documentData.contentInputSize, documentData.contentOutputSize, documentData.tenantId, timer.ElapsedMilliseconds, contentHandler.FormatHandlerType, errorCode, errorMessage, contentHandler.EmbeddedCount);
			return stringBuilder.ToString();
		}

		private string GetDocIntId(IRecord record)
		{
			if (inputIntDocIdFieldPos >= 0)
			{
				return (string)((IFieldTuple)record)[inputIntDocIdFieldPos].Value;
			}
			return string.Empty;
		}
	}

	private sealed class DocumentData
	{
		public string docIntId;

		public string docId;

		public Guid tenantId;

		public Encoding encoding;

		public string fileExtension;

		public long contentInputSize;

		public long contentOutputSize;
	}

	public const string PartialProcessingPropertyName = "IsPartiallyProcessed";

	protected override IRecordProducer GetProducer(DocumentParserOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (op == null)
		{
			throw new ArgumentNullException("op");
		}
		return (IRecordProducer)(object)new DocumentParserProducer(context, op);
	}
}
