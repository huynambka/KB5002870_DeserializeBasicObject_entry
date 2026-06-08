using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.OData;

public sealed class ODataAsynchronousReader
{
	private readonly ODataRawInputContext rawInputContext;

	private readonly IServiceProvider container;

	internal ODataAsynchronousReader(ODataRawInputContext rawInputContext, Encoding encoding)
	{
		if (encoding != null)
		{
			ReaderValidationUtils.ValidateEncodingSupportedInAsync(encoding);
		}
		this.rawInputContext = rawInputContext;
		container = rawInputContext.Container;
	}

	public ODataAsynchronousResponseMessage CreateResponseMessage()
	{
		VerifyCanCreateResponseMessage(synchronousCall: true);
		return CreateResponseMessageImplementation();
	}

	public Task<ODataAsynchronousResponseMessage> CreateResponseMessageAsync()
	{
		VerifyCanCreateResponseMessage(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateResponseMessageImplementation());
	}

	private void ValidateReaderNotDisposed()
	{
		rawInputContext.VerifyNotDisposed();
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!rawInputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataAsyncReader_SyncCallOnAsyncReader);
			}
		}
		else if (rawInputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataAsyncReader_AsyncCallOnSyncReader);
		}
	}

	private void VerifyCanCreateResponseMessage(bool synchronousCall)
	{
		ValidateReaderNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (!rawInputContext.ReadingResponse)
		{
			throw new ODataException(Strings.ODataAsyncReader_CannotCreateResponseWhenNotReadingResponse);
		}
	}

	private ODataAsynchronousResponseMessage CreateResponseMessageImplementation()
	{
		ReadInnerEnvelope(out var statusCode, out var headers);
		return ODataAsynchronousResponseMessage.CreateMessageForReading(rawInputContext.Stream, statusCode, headers, container);
	}

	private void ReadInnerEnvelope(out int statusCode, out IDictionary<string, string> headers)
	{
		string responseLine = ReadFirstNonEmptyLine();
		statusCode = ParseResponseLine(responseLine);
		headers = ReadHeaders();
	}

	private string ReadFirstNonEmptyLine()
	{
		string text = ReadLine();
		while (text.Length == 0)
		{
			text = ReadLine();
		}
		return text;
	}

	private int ParseResponseLine(string responseLine)
	{
		if (responseLine.Length == 0)
		{
			throw new ODataException(Strings.ODataAsyncReader_InvalidResponseLine(responseLine));
		}
		int num = responseLine.IndexOf(' ');
		if (num <= 0 || responseLine.Length - 3 <= num)
		{
			throw new ODataException(Strings.ODataAsyncReader_InvalidResponseLine(responseLine));
		}
		int num2 = responseLine.IndexOf(' ', num + 1);
		if (num2 < 0 || num2 - num - 1 <= 0 || responseLine.Length - 1 <= num2)
		{
			throw new ODataException(Strings.ODataAsyncReader_InvalidResponseLine(responseLine));
		}
		string text = responseLine.Substring(0, num);
		string text2 = responseLine.Substring(num + 1, num2 - num - 1);
		if (string.CompareOrdinal("HTTP/1.1", text) != 0)
		{
			throw new ODataException(Strings.ODataAsyncReader_InvalidHttpVersionSpecified(text, "HTTP/1.1"));
		}
		if (!int.TryParse(text2, out var result))
		{
			throw new ODataException(Strings.ODataAsyncReader_NonIntegerHttpStatusCode(text2));
		}
		return result;
	}

	private IDictionary<string, string> ReadHeaders()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		string text = ReadLine();
		while (!string.IsNullOrEmpty(text))
		{
			ValidateHeaderLine(text, out var headerName, out var headerValue);
			if (dictionary.ContainsKey(headerName))
			{
				throw new ODataException(Strings.ODataAsyncReader_DuplicateHeaderFound(headerName));
			}
			dictionary.Add(headerName, headerValue);
			text = ReadLine();
		}
		return dictionary;
	}

	private static void ValidateHeaderLine(string headerLine, out string headerName, out string headerValue)
	{
		int num = headerLine.IndexOf(':');
		if (num <= 0)
		{
			throw new ODataException(Strings.ODataAsyncReader_InvalidHeaderSpecified(headerLine));
		}
		headerName = headerLine.Substring(0, num).Trim();
		headerValue = headerLine.Substring(num + 1).Trim();
	}

	private string ReadLine()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = ReadByte();
		while (true)
		{
			switch (num)
			{
			case 10:
				throw new ODataException(Strings.ODataAsyncReader_InvalidNewLineEncountered('\n'));
			case 13:
				num = ReadByte();
				if (num != 10)
				{
					throw new ODataException(Strings.ODataAsyncReader_InvalidNewLineEncountered('\r'));
				}
				return stringBuilder.ToString();
			case -1:
				throw new ODataException(Strings.ODataAsyncReader_UnexpectedEndOfInput);
			}
			stringBuilder.Append((char)num);
			num = ReadByte();
		}
	}

	private int ReadByte()
	{
		return rawInputContext.Stream.ReadByte();
	}
}
