using System.Text;

namespace AngleSharp.Html;

internal sealed class TextDataSetEntry : FormDataSetEntry
{
	private readonly string _value;

	public TextDataSetEntry(string name, string value, string type)
		: base(name, type)
	{
		_value = value;
	}

	public override bool Contains(string boundary, Encoding encoding)
	{
		if (_value == null)
		{
			return false;
		}
		return _value.Contains(boundary);
	}

	public override void Accept(IFormDataSetVisitor visitor)
	{
		visitor.Text(this, _value);
	}
}
