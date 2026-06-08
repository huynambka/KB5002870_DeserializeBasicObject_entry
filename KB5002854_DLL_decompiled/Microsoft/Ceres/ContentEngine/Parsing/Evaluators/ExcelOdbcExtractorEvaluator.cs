using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Properties;
using Microsoft.Ceres.ContentEngine.Util.FlightControl;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class ExcelOdbcExtractorEvaluator : ProducerEvaluator<ExcelOdbcExtractorOperator>
{
	private class ExcelOdbcExtractorProducer : SingleOutputProducer<ExcelOdbcExtractorOperator>
	{
		private delegate void FileParsingWorker(string fileName, IRecord record, IUpdateableTextualField outputTextualField);

		private delegate void DeleteWorker();

		private int inputFieldPos;

		private int inputDataFieldPos;

		private int inputIdFieldPos;

		private IUpdateableRecord holder;

		private IUpdateableStringField outputField;

		private string savedFileName;

		private bool isFeatureEnabled;

		private string temporaryDirectory;

		private long fileSaveTime;

		private long fileDeleteTime;

		private static long totalCount;

		private static long failedCount;

		private static long partiallyProcessedCount;

		private ITypeDescriptor inputFieldType;

		private IParserService parserService;

		private ParsingConfiguration configuration;

		private Guid parserSession;

		protected override void Initialize()
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Expected O, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Expected O, but got Unknown
			((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).Initialize();
			inputDataFieldPos = ((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).Operator.InputField);
			inputFieldPos = ((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).Operator.ExcelFileFieldName);
			inputIdFieldPos = ((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).Operator.IdField);
			inputFieldType = ((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType[inputDataFieldPos].Type;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			outputField = (IUpdateableStringField)holder[((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Count];
			isFeatureEnabled = FeatureControl.IsFeatureEnabled((Feature)1);
			if (!isFeatureEnabled)
			{
				ULS.SendTraceTag(3551810u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "[EXCEL ODBC]:[FEATURECHECK]:[DISABLED]");
				return;
			}
			ULS.SendTraceTag(3551811u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "[EXCEL ODBC]:[FEATURECHECK]:[ENABLED]");
			SetExcelFileSaveLocation();
			SetupParsingConfiguration();
			OpenParsingSession();
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			if (!isFeatureEnabled)
			{
				holder.UpdateFrom(record, ((IFieldTuple)record).Count);
				outputField.StringValue = string.Empty;
				base.SetNextRecord((IRecord)(object)holder);
				return;
			}
			holder.UpdateFrom(record, ((IFieldTuple)record).Count);
			string stringValue = ((IStringField)((IFieldTuple)record)[inputFieldPos]).StringValue;
			if (string.IsNullOrEmpty(stringValue))
			{
				base.SetNextRecord((IRecord)(object)holder);
				return;
			}
			TextualField textualField = new TextualField();
			FileParsingWorker fileParsingWorker = Process;
			IAsyncResult asyncResult = fileParsingWorker.BeginInvoke(stringValue, record, (IUpdateableTextualField)(object)textualField, null, null);
			if (!asyncResult.IsCompleted)
			{
				asyncResult.AsyncWaitHandle.WaitOne(30000, exitContext: false);
				if (!asyncResult.IsCompleted)
				{
					Interlocked.Increment(ref partiallyProcessedCount);
					ULS.SendTraceTag(4063584u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "[EXCEL ODBC] Timeout. File: {0}. File save time :{1} ms", new object[2] { savedFileName, fileSaveTime });
				}
			}
			fileParsingWorker.EndInvoke(asyncResult);
			asyncResult.AsyncWaitHandle.Close();
			if (textualField.TextualValue != null)
			{
				outputField.StringValue = ((object)textualField.TextualValue).ToString();
			}
			DeleteWorker deleteWorker = DeleteFile;
			IAsyncResult asyncResult2 = deleteWorker.BeginInvoke(null, null);
			if (!asyncResult2.IsCompleted)
			{
				asyncResult2.AsyncWaitHandle.WaitOne(5000, exitContext: false);
				if (!asyncResult2.IsCompleted)
				{
					ULS.SendTraceTag(4063585u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "[EXCEL ODBC] Timeout. File: {0}. File delete time :{1} ms", new object[2] { savedFileName, fileDeleteTime });
				}
			}
			deleteWorker.EndInvoke(asyncResult2);
			asyncResult2.AsyncWaitHandle.Close();
			base.SetNextRecord((IRecord)(object)holder);
		}

		private void Process(string fileName, IRecord record, IUpdateableTextualField outputTetualField)
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Expected O, but got Unknown
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Invalid comparison between Unknown and I4
			try
			{
				Interlocked.Increment(ref totalCount);
				Stream stream = ParserUtils.GetStream(record, inputDataFieldPos, inputFieldType, null);
				Stopwatch stopwatch = Stopwatch.StartNew();
				savedFileName = SaveFileTemporarily(stream, fileName);
				stopwatch.Stop();
				fileSaveTime = stopwatch.ElapsedMilliseconds;
				if (string.IsNullOrEmpty(savedFileName))
				{
					Interlocked.Increment(ref failedCount);
					return;
				}
				Stream stream2 = new MemoryStream(Encoding.ASCII.GetBytes(savedFileName));
				string text = ((IFieldTuple)record)[inputIdFieldPos].Value.ToString();
				ContentHandler contentHandler = new ContentHandler(((OperatorBase)(object)((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).Operator).Label, outputTetualField);
				contentHandler.DocumentId = text;
				ContentHandler contentHandler2 = contentHandler;
				IDocumentFeatures val = (IDocumentFeatures)(object)new DocumentFeatures();
				ParserDocument val2 = new ParserDocument(text, stream2, Encoding.ASCII, "odbcexcel", val);
				parserService.Parse(parserSession, (IParserDocument)(object)val2, (IContentHandler)(object)contentHandler2, configuration);
				if ((int)contentHandler2.ResultStatus == 3)
				{
					Interlocked.Increment(ref partiallyProcessedCount);
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				Interlocked.Increment(ref failedCount);
				ULS.SendTraceTag(3551813u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "[EXCEL ODBC] Error in parsing document: {0}. File save time :{1} ms. Performance up to now, Total Files: {2}, Partially Processed: {3}, Failed: {4}", new object[5] { ex3.Message, fileSaveTime, totalCount, partiallyProcessedCount, failedCount });
			}
		}

		private void DeleteFile()
		{
			try
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				File.Delete(savedFileName);
				stopwatch.Stop();
				fileDeleteTime = stopwatch.ElapsedMilliseconds;
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(4063586u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "[EXCEL ODBC] Error removing the temporary document {0}, {1}", new object[2] { savedFileName, ex3.Message });
			}
		}

		private string SaveFileTemporarily(Stream fileStream, string fileName)
		{
			try
			{
				string text = temporaryDirectory + "\\" + Path.GetFileName(fileName);
				using (FileStream destination = File.Create(text))
				{
					fileStream.CopyTo(destination);
				}
				return text;
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(3551815u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "[EXCEL ODBC] Error saving the temporary document, {0}, {1}", new object[2] { fileName, ex3.Message });
			}
			return string.Empty;
		}

		private void SetExcelFileSaveLocation()
		{
			try
			{
				string text = GlobalProperties.Instance.Resolve("${serverRoot}").Replace("/", "\\");
				string[] array = text.Split(new string[1] { "\\Data\\" }, StringSplitOptions.RemoveEmptyEntries);
				string text2 = string.Empty;
				if (array.Length == 2)
				{
					text2 = array[0];
				}
				temporaryDirectory = text2 + "\\Search\\ParserServer\\Temp";
				if (!Directory.Exists(temporaryDirectory))
				{
					Directory.CreateDirectory(temporaryDirectory);
				}
				ULS.SendTraceTag(4063587u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "[EXCEL ODBC] Temporary Directory :{0}", new object[1] { temporaryDirectory });
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(4063616u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "[EXCEL ODBC] Unable to set temporary directory, {0}", new object[1] { ex3.Message });
			}
		}

		private void OpenParsingSession()
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			IParserService val = ExcelOdbcExtractorOperator.ParserService;
			if (val == null)
			{
				throw new FailFlowException("[EXCEL ODBC] It was not possible to open a parsing session. The parsing service is unavailable.");
			}
			parserService = val;
			parserSession = Guid.NewGuid();
		}

		private void SetupParsingConfiguration()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			ParsingConfiguration val = new ParsingConfiguration();
			val.MaxInputSize = 0;
			val.MaxOutputSize = 2000000;
			configuration = val;
			configuration[(DocumentClass)6].Timeout = 25000;
			configuration[(DocumentClass)6].EmbeddedOutputMode = (EmbeddedOutputMode)0;
		}

		protected override void ReleaseManagedResources()
		{
			if (isFeatureEnabled && parserService != null)
			{
				parserService.CloseSession(parserSession);
			}
			((RecordProducerBase<ExcelOdbcExtractorOperator>)(object)this).ReleaseManagedResources();
		}

		public override void Flush()
		{
			fileSaveTime = 0L;
			fileDeleteTime = 0L;
			savedFileName = string.Empty;
			base.Flush();
		}
	}

	protected override IRecordProducer GetProducer(ExcelOdbcExtractorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ExcelOdbcExtractorProducer();
	}
}
