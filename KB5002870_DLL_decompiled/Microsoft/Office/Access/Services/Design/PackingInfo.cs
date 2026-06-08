using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Design;

public class PackingInfo
{
	private readonly Dictionary<string, string> m_Properties = new Dictionary<string, string>();

	public string AppTitle { get; set; }

	public string AppVersion { get; set; }

	public string AppType { get; set; }

	public DataIncludingOption DataOption { get; set; }

	public Guid ProductID { get; set; }

	public Guid DacID { get; set; }

	public PageTemplateType PageTemplate { get; set; }

	public Dictionary<string, string> Properties => m_Properties;

	public void AddProperties(Dictionary<string, string> properties)
	{
		foreach (KeyValuePair<string, string> property in properties)
		{
			Properties[property.Key] = property.Value;
		}
	}

	public PackingInfo(string title, bool includeData, string appType)
	{
		AppTitle = title;
		AppVersion = "1.0.0.0";
		DataOption = ((!includeData) ? DataIncludingOption.None : DataIncludingOption.All);
		AppType = appType;
		ProductID = Guid.NewGuid();
		DacID = Guid.NewGuid();
	}
}
