using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class Field : IField
{
	private string name;

	private object value;

	private int? lcid;

	private Guid? propertySet;

	public object Value => value;

	public int? LCID => lcid;

	public string Name => name;

	public Guid? PropertySet => propertySet;

	internal Field(string name, object value)
	{
		Util.EnsureNotNullOrEmpty("name", name);
		this.name = name;
		this.value = value;
		lcid = null;
		propertySet = null;
	}

	internal Field(string name, object value, string culture)
		: this(name, value)
	{
		if (!string.IsNullOrEmpty(culture))
		{
			CultureInfo cultureInfo = new CultureInfo(culture);
			lcid = cultureInfo.LCID;
		}
	}

	internal Field(string name, object value, string culture, Guid propertySet)
		: this(name, value, culture)
	{
		this.propertySet = propertySet;
	}
}
