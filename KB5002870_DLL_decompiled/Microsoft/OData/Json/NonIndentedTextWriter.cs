using System.IO;

namespace Microsoft.OData.Json;

internal sealed class NonIndentedTextWriter : TextWriterWrapper
{
	public NonIndentedTextWriter(TextWriter writer)
		: base(writer.FormatProvider)
	{
		base.writer = writer;
	}

	public override void Write(string s)
	{
		writer.Write(s);
	}

	public override void Write(char value)
	{
		writer.Write(value);
	}

	public override void WriteLine()
	{
	}
}
