namespace Microsoft.AnalysisServices.BackEnd;

internal class Attribute : MarkupTag
{
	private string _value;

	public override MarkupTagType Type => MarkupTagType.Attribute;

	public string Value => _value;

	internal Attribute(string prefix, string localName, string value)
	{
		SetName(prefix, localName);
		_value = value;
	}
}
