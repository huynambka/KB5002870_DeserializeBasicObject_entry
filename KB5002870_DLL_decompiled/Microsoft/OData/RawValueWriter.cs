using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using Microsoft.Spatial;

namespace Microsoft.OData;

internal sealed class RawValueWriter : IDisposable
{
	private readonly ODataMessageWriterSettings settings;

	private readonly Stream stream;

	private readonly Encoding encoding;

	private TextWriter textWriter;

	internal TextWriter TextWriter => textWriter;

	internal RawValueWriter(ODataMessageWriterSettings settings, Stream stream, Encoding encoding)
	{
		this.settings = settings;
		this.stream = stream;
		this.encoding = encoding;
		InitializeTextWriter();
	}

	public void Dispose()
	{
		textWriter.Dispose();
		textWriter = null;
	}

	internal void Start()
	{
		if (settings.HasJsonPaddingFunction())
		{
			textWriter.Write(settings.JsonPCallback);
			textWriter.Write("(");
		}
	}

	internal void End()
	{
		if (settings.HasJsonPaddingFunction())
		{
			textWriter.Write(")");
		}
	}

	internal void WriteRawValue(object value)
	{
		if (value is ODataEnumValue oDataEnumValue)
		{
			textWriter.Write(oDataEnumValue.Value);
			return;
		}
		if (value is Geometry || value is Geography)
		{
			PrimitiveConverter.Instance.TryWriteAtom(value, textWriter);
			return;
		}
		if (ODataRawValueUtils.TryConvertPrimitiveToString(value, out var result))
		{
			textWriter.Write(result);
			return;
		}
		throw new ODataException(Strings.ODataUtils_CannotConvertValueToRawString(value.GetType().FullName));
	}

	internal void Flush()
	{
		if (TextWriter != null)
		{
			TextWriter.Flush();
		}
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "We create a NonDisposingStream which doesn't need to be disposed, even though it's IDisposable.")]
	private void InitializeTextWriter()
	{
		Stream stream = ((!MessageStreamWrapper.IsNonDisposingStream(this.stream) && !(this.stream is AsyncBufferedStream)) ? MessageStreamWrapper.CreateNonDisposingStream(this.stream) : this.stream);
		textWriter = new StreamWriter(stream, encoding);
	}
}
