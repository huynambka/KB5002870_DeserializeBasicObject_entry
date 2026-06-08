using System;

namespace Microsoft.Online.ServiceExtensions.ExtensibilitySchema;

[Serializable]
public enum FieldType
{
	Checkbox = 6,
	Date = 3,
	Hyperlink = 8,
	Numeric = 2,
	RadioButton = 7,
	Selection = 5,
	Text = 0,
	TextBlock = 1,
	Time = 4
}
