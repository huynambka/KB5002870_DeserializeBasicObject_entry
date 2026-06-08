using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class FormatDetectorEvaluator : ProducerEvaluator<FormatDetectorOperator>
{
	private sealed class FormatDetectorProducer : CieSingleOutputProducer<FormatDetectorOperator>
	{
		private string ComponentName;

		private IUpdateableRecord holder;

		private int[] fieldMap;

		private int inputFieldPos;

		private int encodingFieldPos;

		private int uriFieldPos;

		private int formatIdFieldPos;

		private int mimeFieldPos;

		private int formatNameFieldPos;

		private int encodingOutFieldPos;

		private Guid parserSession;

		private IParserService parserService;

		private ITypeDescriptor inputFieldType;

		public FormatDetectorProducer(IEvaluationContext context, string operatorName)
			: base(context)
		{
			ComponentName = string.Format(CultureInfo.InvariantCulture, "{0} - ", new object[1] { operatorName });
		}

		protected override void Initialize()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			((RecordProducerBase<FormatDetectorOperator>)(object)this).Initialize();
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType2);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<FormatDetectorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<FormatDetectorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, recordType);
			inputFieldPos = recordType.Position(((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator.InputField);
			encodingFieldPos = recordType.Position(((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator.EncodingField);
			uriFieldPos = recordType.Position(((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator.UriField);
			inputFieldType = recordType[inputFieldPos].Type;
			formatIdFieldPos = recordType2.Position(((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator.FormatIdField);
			mimeFieldPos = recordType2.Position(((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator.MimeTypeField);
			formatNameFieldPos = recordType2.Position(((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator.FormatNameField);
			encodingOutFieldPos = recordType2.Position(((RecordProducerBase<FormatDetectorOperator>)(object)this).Operator.EncodingField);
			if ((object)recordType[inputFieldPos].Type == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType)
			{
				encodingOutFieldPos = -1;
			}
			OpenParsingSession();
		}

		private void OpenParsingSession()
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			IParserService val = FormatDetectorOperator.ParserService;
			if (val == null)
			{
				throw new FailFlowException("It was not possible to open a parsing session. The parsing service is unavailable.");
			}
			parserService = val;
			parserSession = Guid.NewGuid();
		}

		public override void ProcessRecord(IRecord record)
		{
			if (record != null)
			{
				Records.UpdateWithHolesFrom(holder, record, fieldMap);
				holder.Metadata.UpdateFrom(record.Metadata);
				Uri uri = GetUri(record);
				Encoding encoding = GetEncoding(record);
				Stream stream = ParserUtils.GetStream(record, inputFieldPos, inputFieldType, encoding);
				IFormatDescriptor val = parserService.DetectFormat(parserSession, stream, ref encoding);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2216202u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Format code for '<name>{0}</name>' is '{1}' (mime-type='{2}', name='{3}').", new object[4] { uri, val.FormatId, val.MimeType, val.FormatName });
				}
				holder[formatIdFieldPos].Value = val.FormatId;
				holder[mimeFieldPos].Value = val.MimeType;
				holder[formatNameFieldPos].Value = val.FormatName;
				((SingleOutputProducer<FormatDetectorOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
			}
		}

		private Encoding GetEncoding(IRecord record)
		{
			if (encodingOutFieldPos < 0)
			{
				return Encoding.Default;
			}
			Encoding encoding;
			if (encodingFieldPos >= 0)
			{
				string text = (string)((IFieldTuple)record)[encodingFieldPos].Value;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						encoding = Encoding.GetEncoding(text);
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
						{
							ULS.SendTraceTag(2216203u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Using provided encoding '{0}'.", new object[1] { encoding.WebName });
						}
						return encoding;
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(2216204u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)15, ComponentName + "'{0}'  is an invalid encoding name.", new object[1] { text });
						throw;
					}
				}
			}
			encoding = EncodingDetector.IdentifyEncoding(ParserUtils.GetStream(record, inputFieldPos, inputFieldType, null));
			if (encoding == null)
			{
				encoding = Encoding.UTF8;
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2216205u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Failed to detect encoding. Using UTF-8 as fallback.");
				}
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2216206u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, ComponentName + "Detected encoding is '{0}'.", new object[1] { encoding.WebName });
			}
			holder[encodingOutFieldPos].Value = encoding.WebName;
			return encoding;
		}

		private Uri GetUri(IRecord record)
		{
			IField obj = ((IFieldTuple)record)[inputFieldPos];
			IStreamField val = (IStreamField)(object)((obj is IStreamField) ? obj : null);
			if (val != null)
			{
				return val.Uri;
			}
			if (uriFieldPos >= 0)
			{
				string uriString = (string)((IFieldTuple)record)[uriFieldPos].Value;
				if (Uri.TryCreate(uriString, UriKind.RelativeOrAbsolute, out var result))
				{
					return result;
				}
			}
			return null;
		}

		protected override void ReleaseManagedResources()
		{
			if (parserService != null)
			{
				parserService.CloseSession(parserSession);
				parserService = null;
			}
			((RecordProducerBase<FormatDetectorOperator>)(object)this).ReleaseManagedResources();
		}
	}

	protected override IRecordProducer GetProducer(FormatDetectorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (op == null)
		{
			throw new ArgumentNullException("op");
		}
		return (IRecordProducer)(object)new FormatDetectorProducer(context, ((OperatorBase)(object)op).Label);
	}
}
