using System;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class InputFieldReader
{
	private delegate Stream InternalGetStream(IRecord record);

	private delegate TextReader InternalGetReader(IRecord record);

	private delegate long InternalGetLength(IRecord record);

	private readonly ILogWriter logger;

	private readonly IRecordTypeDescriptor recordTypeDescriptor;

	private readonly int inputFieldPosition;

	private int encodingFieldPosition;

	private readonly InternalGetStream getStreamMethod;

	private readonly InternalGetReader getReaderMethod;

	private readonly InternalGetLength getLengthMethod;

	private readonly long maxContentSize;

	private static Encoding DefaultEncoding => Encoding.UTF8;

	public ITypeDescriptor InputFieldType { get; private set; }

	public string EncodingName { get; private set; }

	public InputFieldReader(IRecordTypeDescriptor recordType, string inputField, long maxContentSize, ILogWriter logger)
	{
		this.logger = logger;
		recordTypeDescriptor = recordType;
		inputFieldPosition = recordType.Position(inputField);
		InputFieldType = recordType[inputFieldPosition].Type;
		encodingFieldPosition = -1;
		this.maxContentSize = maxContentSize;
		if (((object)InputFieldType).Equals((object)StreamType.Singleton))
		{
			getStreamMethod = GetStreamFromStream;
			getReaderMethod = GetReaderFromStreamOrBlob;
			getLengthMethod = GetLengthFromStream;
			return;
		}
		if (((object)InputFieldType).Equals((object)BuiltInTypes.StringType))
		{
			getStreamMethod = GetStreamFromString;
			getReaderMethod = GetReaderFromString;
			getLengthMethod = GetLengthFromString;
			return;
		}
		if (((object)InputFieldType).Equals((object)BuiltInTypes.BlobType))
		{
			getStreamMethod = GetStreamFromBlob;
			getReaderMethod = GetReaderFromStreamOrBlob;
			getLengthMethod = GetLengthFromBlob;
			return;
		}
		if (((object)InputFieldType).Equals((object)TextualType.Singleton))
		{
			getStreamMethod = GetStreamFromTextual;
			getReaderMethod = GetReaderFromTextual;
			getLengthMethod = GetLengthFromTextual;
			return;
		}
		string message = string.Format(CultureInfo.InvariantCulture, "'{0}' type is not supported as a data input field type.", new object[1] { InputFieldType.TypeName });
		throw new ArgumentException(message);
	}

	public void SetEncodingField(string encodingField)
	{
		encodingFieldPosition = recordTypeDescriptor.Position(encodingField);
	}

	public IField GetInputField(IRecord record)
	{
		return ((IFieldTuple)record)[inputFieldPosition];
	}

	private Encoding GetEncoding(IRecord record)
	{
		if ((object)InputFieldType == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType || (object)InputFieldType == (AbstractTypeDescriptor)(object)TextualType.Singleton)
		{
			return DefaultEncoding;
		}
		Encoding encoding;
		if (encodingFieldPosition >= 0)
		{
			string text = (string)((IFieldTuple)record)[encodingFieldPosition].Value;
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					EncodingName = text;
					encoding = Encoding.GetEncoding(text);
					logger.Verbose("Using provided encoding '{0}'.", new object[1] { encoding.WebName });
					return encoding;
				}
				catch (ArgumentException)
				{
					logger.Info("'{0}' is an invalid encoding name.", new object[1] { text });
					throw;
				}
			}
		}
		encoding = EncodingDetector.IdentifyEncoding(ParserUtils.GetStream(record, inputFieldPosition, InputFieldType, null));
		if (encoding == null)
		{
			encoding = DefaultEncoding;
			EncodingName = DefaultEncoding.WebName;
			logger.Info("Failed to detect encoding. Using '{0}' as fallback.", new object[1] { EncodingName });
		}
		else
		{
			EncodingName = encoding.WebName;
			logger.Verbose("Detected encoding is '{0}'.", new object[1] { encoding.WebName });
		}
		return encoding;
	}

	public void VerifyInputSize(IRecord record)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (maxContentSize <= 0 || getLengthMethod(record) <= maxContentSize)
		{
			return;
		}
		string text = string.Empty;
		IField obj = ((IFieldTuple)record)[inputFieldPosition];
		IStreamField val = (IStreamField)(object)((obj is IStreamField) ? obj : null);
		if (val != null)
		{
			text = val.Uri.ToString();
		}
		string text2 = ((!((object)InputFieldType).Equals((object)StreamType.Singleton) && !((object)InputFieldType).Equals((object)BuiltInTypes.BlobType)) ? "characters" : "bytes");
		throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Input read error (document '{0}'): the data length exceeds the maximum allowed size ({1} {2}).", new object[3] { text, maxContentSize, text2 }));
	}

	public Stream GetStream(IRecord record)
	{
		VerifyInputSize(record);
		return getStreamMethod(record);
	}

	private Stream GetStreamFromStream(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((IStreamField)((IFieldTuple)record)[inputFieldPosition]).Stream;
	}

	private Stream GetStreamFromBlob(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((IBlobField)((IFieldTuple)record)[inputFieldPosition]).GetBinaryStream();
	}

	private Stream GetStreamFromString(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		IStringField val = (IStringField)((IFieldTuple)record)[inputFieldPosition];
		string data = ((((IField)val).Value != null) ? ((IField)val).Value.ToString() : string.Empty);
		return GetMemoryStream(data);
	}

	private Stream GetStreamFromTextual(IRecord record)
	{
		return GetMemoryStream(GetReaderFromTextual(record).ReadToEnd());
	}

	private static MemoryStream GetMemoryStream(string data)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] preamble = DefaultEncoding.GetPreamble();
		memoryStream.Write(preamble, 0, preamble.Length);
		byte[] bytes = DefaultEncoding.GetBytes(data);
		memoryStream.Write(bytes, 0, bytes.Length);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	public TextReader GetReader(IRecord record)
	{
		VerifyInputSize(record);
		return getReaderMethod(record);
	}

	private TextReader GetReaderFromStreamOrBlob(IRecord record)
	{
		return new StreamReader(GetStream(record), GetEncoding(record));
	}

	private TextReader GetReaderFromString(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		IStringField val = (IStringField)((IFieldTuple)record)[inputFieldPosition];
		string s = ((((IField)val).Value != null) ? ((IField)val).Value.ToString() : string.Empty);
		return new StringReader(s);
	}

	private TextReader GetReaderFromTextual(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return (TextReader)(object)((IContentReaderCursorField)(ITextualField)((IFieldTuple)record)[inputFieldPosition]).ContentReader;
	}

	public long GetLength(IRecord record)
	{
		return getLengthMethod(record);
	}

	private long GetLengthFromStream(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((IStreamField)((IFieldTuple)record)[inputFieldPosition]).Length;
	}

	private long GetLengthFromBlob(IRecord record)
	{
		return GetStreamFromBlob(record).Length;
	}

	private long GetLengthFromString(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		IStringField val = (IStringField)((IFieldTuple)record)[inputFieldPosition];
		return (((IField)val).Value != null) ? ((IField)val).Value.ToString().Length : 0;
	}

	private long GetLengthFromTextual(IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((ITextualField)((IFieldTuple)record)[inputFieldPosition]).ContentSize;
	}
}
