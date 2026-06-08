using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Utilities.Mime;

internal class MimeHeaderReader
{
	private enum ReadState
	{
		ReadName,
		SkipWS,
		ReadValue,
		ReadLF,
		ReadWS,
		EOF
	}

	private string value;

	private byte[] buffer = new byte[1024];

	private int maxOffset;

	private string name;

	private int offset;

	private ReadState readState;

	private Stream stream;

	public string Value => value;

	public string Name => name;

	public MimeHeaderReader(Stream stream)
	{
		if (stream == null)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("stream");
		}
		this.stream = stream;
	}

	public void Close()
	{
		stream.Close();
		readState = ReadState.EOF;
	}

	public bool Read(int maxBuffer, ref int remaining)
	{
		name = null;
		value = null;
		while (readState != ReadState.EOF)
		{
			if (offset == maxOffset)
			{
				maxOffset = stream.Read(buffer, 0, buffer.Length);
				offset = 0;
				if (BufferEnd())
				{
					break;
				}
			}
			if (ProcessBuffer(maxBuffer, ref remaining))
			{
				break;
			}
		}
		return value != null;
	}

	private bool ProcessBuffer(int maxBuffer, ref int remaining)
	{
		int num = offset;
		int num2 = maxOffset;
		int i = num;
		byte b;
		object[] array;
		int num3;
		switch (readState)
		{
		case ReadState.ReadName:
			for (; i < num2; i++)
			{
				b = buffer[i];
				if (b == 58)
				{
					goto IL_004a;
				}
				if (b >= 65 && b <= 90)
				{
					b += 32;
					buffer[i] = b;
					continue;
				}
				if (b >= 33 && b <= 126)
				{
					continue;
				}
				goto IL_009a;
			}
			AppendName(Encoding.UTF8.GetString(buffer, num, i - num), maxBuffer, ref remaining);
			readState = ReadState.ReadName;
			break;
		case ReadState.SkipWS:
			while (i < num2)
			{
				if (buffer[i] == 9 || buffer[i] == 32)
				{
					i++;
					continue;
				}
				goto case ReadState.ReadValue;
			}
			readState = ReadState.SkipWS;
			break;
		case ReadState.ReadValue:
			num = i;
			for (; i < num2; i++)
			{
				switch (buffer[i])
				{
				case 13:
					break;
				case 10:
					throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new FormatException(SR.GetString("MimeReaderMalformedHeader")));
				default:
					continue;
				}
				goto IL_019b;
			}
			AppendValue(Encoding.UTF8.GetString(buffer, num, i - num), maxBuffer, ref remaining);
			readState = ReadState.ReadValue;
			break;
		case ReadState.ReadLF:
			if (i < num2)
			{
				if (buffer[i] != 10)
				{
					throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new FormatException(SR.GetString("MimeReaderMalformedHeader")));
				}
				i++;
				goto case ReadState.ReadWS;
			}
			readState = ReadState.ReadLF;
			break;
		case ReadState.ReadWS:
			if (i < num2)
			{
				if (buffer[i] != 32 && buffer[i] != 9)
				{
					readState = ReadState.ReadName;
					offset = i;
					return true;
				}
				goto case ReadState.ReadValue;
			}
			readState = ReadState.ReadWS;
			break;
		case ReadState.EOF:
			{
				readState = ReadState.EOF;
				offset = i;
				return true;
			}
			IL_004a:
			AppendName(Encoding.UTF8.GetString(buffer, num, i - num), maxBuffer, ref remaining);
			i++;
			goto case ReadState.SkipWS;
			IL_009a:
			if (name == null && b == 13)
			{
				i++;
				if (i >= num2 || buffer[i] != 10)
				{
					throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new FormatException(SR.GetString("MimeReaderMalformedHeader")));
				}
				goto case ReadState.EOF;
			}
			array = new object[2]
			{
				buffer[i],
				null
			};
			num3 = buffer[i];
			array[1] = num3.ToString("X", CultureInfo.InvariantCulture);
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new FormatException(SR.GetString("MimeHeaderInvalidCharacter", array)));
			IL_019b:
			AppendValue(Encoding.UTF8.GetString(buffer, num, i - num), maxBuffer, ref remaining);
			i++;
			goto case ReadState.ReadLF;
		}
		offset = i;
		return false;
	}

	private bool BufferEnd()
	{
		if (maxOffset == 0)
		{
			if (readState != ReadState.ReadWS && readState != ReadState.ReadValue)
			{
				throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new FormatException(SR.GetString("MimeReaderMalformedHeader")));
			}
			readState = ReadState.EOF;
			return true;
		}
		return false;
	}

	public void Reset(Stream inputStream)
	{
		if (inputStream == null)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperArgumentNull("inputStream");
		}
		if (readState != ReadState.EOF)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new InvalidOperationException(SR.GetString("MimeReaderResetCalledBeforeEOF")));
		}
		stream = inputStream;
		readState = ReadState.ReadName;
		maxOffset = 0;
		offset = 0;
	}

	private void AppendValue(string headerValue, int maxBuffer, ref int remaining)
	{
		DecrementBufferQuota(maxBuffer, ref remaining, headerValue.Length * 2);
		if (value == null)
		{
			value = headerValue;
		}
		else
		{
			value += headerValue;
		}
	}

	private void AppendName(string headerName, int maxBuffer, ref int remaining)
	{
		DecrementBufferQuota(maxBuffer, ref remaining, headerName.Length * 2);
		if (name == null)
		{
			name = headerName;
		}
		else
		{
			name += headerName;
		}
	}

	private static void DecrementBufferQuota(int maxBuffer, ref int remaining, int size)
	{
		if (remaining - size <= 0)
		{
			remaining = 0;
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new XmlException(SR.GetString("MtomBufferQuotaExceeded", maxBuffer)));
		}
		remaining -= size;
	}
}
