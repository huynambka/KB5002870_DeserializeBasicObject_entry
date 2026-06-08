namespace Microsoft.SharePoint.Translation;

internal class SgmlAttribute
{
	internal string Content { get; private set; }

	internal int ValueStartPosition { get; private set; }

	internal string Name { get; private set; }

	internal string Value { get; private set; }

	internal bool IsTranslatable { get; private set; }

	internal SgmlAttribute(string content, string name, string value, bool isTranslatable, int valueStartPosition)
	{
		Content = content;
		Name = name;
		Value = value;
		IsTranslatable = isTranslatable;
		ValueStartPosition = valueStartPosition;
	}
}
