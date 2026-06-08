using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

internal static class ParsingProcessingErrors
{
	public const int GeneralParsingError = 300000;

	public const int SessionManagerInitializationError = 300001;

	public const int InvalidSession = 300002;

	public const int SessionAborted = 300003;

	public const int FormatDetectionInitializationError = 301001;

	public const int UnknownFormat = 301002;

	public const int UnsupportedFormat = 301003;

	public const int InvalidInput = 302001;

	public const int MalformedInputDocumentError = 302002;

	public const int InputSizeBeyondLimit = 302003;

	public const int MissingHandlerConfigurationPackage = 303001;

	public const int InvalidFormatHandler = 303002;

	public const int InvalidParsedContent = 304001;

	public const int InteropError = 304002;

	public const int UnexpectedError = 304003;

	public const int ParsingTimeout = 304004;

	public const int EndlessParsingError = 304005;

	public const int MaxNestedDocumentsError = 304006;

	public const int PdfInitializationError = 305001;

	public const int HtmlInitializationError = 305002;

	public const int PlainTextInitializationError = 305003;

	public const int JpegInitializationError = 305004;

	public const int FilterInitializationError = 305005;

	public const int DocxInitializationError = 305006;

	public const int XmlInitializationError = 305007;

	public const int GifInitializationError = 305008;

	public const int PptxInitializationError = 305009;

	public const int PdfError = 306001;

	public const int HtmlError = 306002;

	public const int PlainTextError = 306003;

	public const int JpegError = 306004;

	public const int FilterError = 306005;

	public const int DocxError = 306006;

	public const int XmlError = 306007;

	public const int GifError = 306008;

	public const int PptxError = 306009;

	public const int XlsError = 306010;

	public const int SandboxOutOfMemory = 307001;

	public const int UnavailableParserServer = 307002;

	public const int ClosedParserServerPool = 307003;

	public const int InvalidEncodingName = 308001;

	public const int EncodingDetectionError = 308002;

	public const int PasswordProtectedError = 308003;

	public const int InvalidDecryptionError = 308004;

	public const int OutputSizeBeyondLimit = 309001;

	public const int TooMuchInvalidCodePoint = 309002;

	public const int DocumentPartiallyProcessed = 309003;

	public static readonly IList<int> InitializationErrors;

	public static readonly IList<int> AllowedErrors;

	private static Dictionary<ParsingErrorCode, int> runtimeErrorsMap;

	static ParsingProcessingErrors()
	{
		InitializationErrors = new ReadOnlyCollection<int>(new List<int>
		{
			305006, 305005, 305008, 305002, 303002, 305004, 303001, 305001, 305003, 305009,
			305007
		});
		AllowedErrors = new ReadOnlyCollection<int>(new List<int> { 309003, 309001, 304006 });
		SetRuntimeErrorCodeMapping();
		RegisterErrors();
	}

	private static void RegisterErrors()
	{
		Func<string, Exception, Exception> createExceptionDelegate = (string msg, Exception innerException) => (Exception)((innerException == null) ? new EvaluationException(msg) : new EvaluationException(msg, innerException));
		Func<string, Exception, Exception> createExceptionDelegate2 = (string msg, Exception innerException) => (Exception)((innerException == null) ? new EvaluationException(msg) : new DocParsingEvaluationException(msg, innerException));
		ProcessingErrors.RegisterError(300000, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(300001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(300002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(300003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(301001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(301002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(301003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(302001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(303001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(303002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(304001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(304002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(304003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305004, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305005, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305006, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305007, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305008, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(305009, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306004, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306005, Resources.SF_DocumentParserError, createExceptionDelegate2);
		ProcessingErrors.RegisterError(306006, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306007, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306009, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306010, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(306008, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(307001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(307002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(307003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(304006, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(309003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(309001, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(304004, Resources.SF_TimeOut, createExceptionDelegate);
		ProcessingErrors.RegisterError(304005, Resources.SF_EndlessParsingError, createExceptionDelegate);
		ProcessingErrors.RegisterError(308001, Resources.SF_DocumentParserErrorInvalidEncodingName, createExceptionDelegate);
		ProcessingErrors.RegisterError(308002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(309002, Resources.SF_TooMuchInvalidCodePoint, createExceptionDelegate);
		ProcessingErrors.RegisterError(308004, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(308003, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(302002, Resources.SF_DocumentParserError, createExceptionDelegate);
		ProcessingErrors.RegisterError(302003, Resources.SF_DocumentParserError, createExceptionDelegate);
	}

	private static void SetRuntimeErrorCodeMapping()
	{
		Dictionary<ParsingErrorCode, int> dictionary = new Dictionary<ParsingErrorCode, int>();
		dictionary.Add((ParsingErrorCode)23, 306006);
		dictionary.Add((ParsingErrorCode)22, 305006);
		dictionary.Add((ParsingErrorCode)21, 306005);
		dictionary.Add((ParsingErrorCode)20, 305005);
		dictionary.Add((ParsingErrorCode)6, 301001);
		dictionary.Add((ParsingErrorCode)27, 306008);
		dictionary.Add((ParsingErrorCode)26, 305008);
		dictionary.Add((ParsingErrorCode)14, 306002);
		dictionary.Add((ParsingErrorCode)13, 305002);
		dictionary.Add((ParsingErrorCode)17, 304002);
		dictionary.Add((ParsingErrorCode)4, 303002);
		dictionary.Add((ParsingErrorCode)2, 302001);
		dictionary.Add((ParsingErrorCode)9, 304001);
		dictionary.Add((ParsingErrorCode)1, 300002);
		dictionary.Add((ParsingErrorCode)19, 306004);
		dictionary.Add((ParsingErrorCode)18, 305004);
		dictionary.Add((ParsingErrorCode)3, 303001);
		dictionary.Add((ParsingErrorCode)12, 306001);
		dictionary.Add((ParsingErrorCode)11, 305001);
		dictionary.Add((ParsingErrorCode)16, 306003);
		dictionary.Add((ParsingErrorCode)15, 305003);
		dictionary.Add((ParsingErrorCode)29, 306009);
		dictionary.Add((ParsingErrorCode)28, 305009);
		dictionary.Add((ParsingErrorCode)33, 307001);
		dictionary.Add((ParsingErrorCode)34, 307002);
		dictionary.Add((ParsingErrorCode)35, 307003);
		dictionary.Add((ParsingErrorCode)10, 300003);
		dictionary.Add((ParsingErrorCode)5, 300001);
		dictionary.Add((ParsingErrorCode)32, 304003);
		dictionary.Add((ParsingErrorCode)7, 301002);
		dictionary.Add((ParsingErrorCode)8, 301003);
		dictionary.Add((ParsingErrorCode)25, 306007);
		dictionary.Add((ParsingErrorCode)24, 305007);
		dictionary.Add((ParsingErrorCode)30, 306010);
		dictionary.Add((ParsingErrorCode)40, 304006);
		dictionary.Add((ParsingErrorCode)39, 308002);
		dictionary.Add((ParsingErrorCode)41, 309001);
		dictionary.Add((ParsingErrorCode)42, 309003);
		dictionary.Add((ParsingErrorCode)43, 308003);
		dictionary.Add((ParsingErrorCode)44, 308004);
		dictionary.Add((ParsingErrorCode)45, 302002);
		dictionary.Add((ParsingErrorCode)46, 302003);
		runtimeErrorsMap = dictionary;
	}

	public static int GetMapping(ParsingErrorCode errorCode)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (runtimeErrorsMap.TryGetValue(errorCode, out var value))
		{
			return value;
		}
		return 0;
	}

	public static EvaluationException CreateError(int id, params object[] args)
	{
		return CreateError(id, null, args);
	}

	public static EvaluationException CreateError(int id, Exception innerException, params object[] args)
	{
		Exception ex = ProcessingErrors.CreateError(id, innerException, args);
		return (EvaluationException)(object)((ex is EvaluationException) ? ex : null);
	}

	public static EvaluationException CreateError(ParsingErrorCode errorCode, Exception innerException, params object[] args)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = GetMapping(errorCode);
		if (num == 0)
		{
			num = 300000;
		}
		return CreateError(num, innerException, args);
	}

	public static EvaluationException CreateError(ParsingErrorCode errorCode, params object[] args)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return CreateError(errorCode, null, args);
	}

	public static string GetErrorTag(int errorId, string formatId)
	{
		if (string.IsNullOrEmpty(formatId) || errorId == 301002)
		{
			formatId = "noformat";
		}
		string text;
		switch (errorId)
		{
		case 300000:
		case 300001:
		case 300002:
		case 300003:
		case 301001:
		case 302001:
		case 303001:
		case 303002:
		case 304001:
		case 304002:
		case 304003:
		case 305001:
		case 305002:
		case 305003:
		case 305004:
		case 305005:
		case 305006:
		case 305007:
		case 305008:
		case 305009:
		case 306001:
		case 306002:
		case 306003:
		case 306004:
		case 306005:
		case 306006:
		case 306007:
		case 306008:
		case 306009:
		case 306010:
		case 307001:
		case 307002:
		case 307003:
		case 309003:
			text = "parsererror";
			break;
		case 301002:
			text = "parserunknowntype";
			break;
		case 301003:
			text = "parserunsupportedtype";
			break;
		case 302002:
			text = "parsermalformed";
			break;
		case 304004:
		case 304005:
			text = "parsertimeout";
			break;
		case 302003:
			text = "parserinputsize";
			break;
		case 304006:
		case 309001:
			text = "parseroutputsize";
			break;
		case 308001:
		case 308002:
		case 309002:
			text = "parserinvalidunicode";
			break;
		case 308003:
		case 308004:
			text = "parserencrypted";
			break;
		default:
			text = "parsererror";
			break;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { text, formatId });
	}
}
