using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal sealed class ODataRawInputContext : ODataInputContext
{
	private const int BufferSize = 4096;

	private readonly ODataPayloadKind readerPayloadKind;

	private readonly Encoding encoding;

	private Stream stream;

	private TextReader textReader;

	public Stream Stream => stream;

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	public ODataRawInputContext(ODataFormat format, ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
		: base(format, messageInfo, messageReaderSettings)
	{
		try
		{
			stream = messageInfo.MessageStream;
			encoding = messageInfo.Encoding;
			readerPayloadKind = messageInfo.PayloadKind;
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsCatchableExceptionType(e))
			{
				messageInfo.MessageStream.Dispose();
			}
			throw;
		}
	}

	internal override ODataAsynchronousReader CreateAsynchronousReader()
	{
		return CreateAsynchronousReaderImplementation();
	}

	internal override Task<ODataAsynchronousReader> CreateAsynchronousReaderAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateAsynchronousReaderImplementation());
	}

	internal override ODataBatchReader CreateBatchReader(string batchBoundary)
	{
		return CreateBatchReaderImplementation(batchBoundary, synchronous: true);
	}

	internal override Task<ODataBatchReader> CreateBatchReaderAsync(string batchBoundary)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateBatchReaderImplementation(batchBoundary, synchronous: false));
	}

	internal override object ReadValue(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
	{
		return ReadValueImplementation(expectedPrimitiveTypeReference);
	}

	internal override Task<object> ReadValueAsync(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
	{
		return TaskUtils.GetTaskForSynchronousOperation(() => ReadValueImplementation(expectedPrimitiveTypeReference));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			try
			{
				if (textReader != null)
				{
					textReader.Dispose();
				}
				else if (stream != null)
				{
					stream.Dispose();
				}
			}
			finally
			{
				textReader = null;
				stream = null;
			}
		}
		base.Dispose(disposing);
	}

	private ODataAsynchronousReader CreateAsynchronousReaderImplementation()
	{
		return new ODataAsynchronousReader(this, encoding);
	}

	private ODataBatchReader CreateBatchReaderImplementation(string batchBoundary, bool synchronous)
	{
		return new ODataBatchReader(this, batchBoundary, encoding, synchronous);
	}

	private object ReadValueImplementation(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((expectedPrimitiveTypeReference == null) ? (readerPayloadKind == ODataPayloadKind.BinaryValue) : ((int)ExtensionMethods.PrimitiveKind(expectedPrimitiveTypeReference) == 1))
		{
			return ReadBinaryValue();
		}
		textReader = ((encoding == null) ? new StreamReader(stream) : new StreamReader(stream, encoding));
		return ReadRawValue(expectedPrimitiveTypeReference);
	}

	private byte[] ReadBinaryValue()
	{
		long num = 0L;
		List<byte[]> list = new List<byte[]>();
		int num2;
		byte[] array;
		do
		{
			array = new byte[4096];
			num2 = stream.Read(array, 0, array.Length);
			num += num2;
			list.Add(array);
		}
		while (num2 == array.Length);
		array = new byte[num];
		for (int i = 0; i < list.Count - 1; i++)
		{
			Buffer.BlockCopy(list[i], 0, array, i * 4096, 4096);
		}
		Buffer.BlockCopy(list[list.Count - 1], 0, array, (list.Count - 1) * 4096, num2);
		return array;
	}

	private object ReadRawValue(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
	{
		string text = textReader.ReadToEnd();
		if (expectedPrimitiveTypeReference != null && base.MessageReaderSettings.EnablePrimitiveTypeConversion)
		{
			return ODataRawValueUtils.ConvertStringToPrimitive(text, expectedPrimitiveTypeReference);
		}
		return text;
	}
}
