using System;
using System.IO;
using System.Text;

namespace Microsoft.OData.Json;

internal abstract class TextWriterWrapper : TextWriter
{
	protected TextWriter writer;

	public override Encoding Encoding => writer.Encoding;

	public override string NewLine => writer.NewLine;

	protected TextWriterWrapper(IFormatProvider formatProvider)
		: base(formatProvider)
	{
	}

	public virtual void IncreaseIndentation()
	{
	}

	public virtual void DecreaseIndentation()
	{
	}

	public override void Flush()
	{
		writer.Flush();
	}

	protected static void InternalCloseOrDispose()
	{
		throw new NotImplementedException();
	}
}
