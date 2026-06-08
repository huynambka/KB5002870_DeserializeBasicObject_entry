using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

internal class ExportSettingsConverter : JavaScriptConverter
{
	public override IEnumerable<Type> SupportedTypes => new Type[1] { typeof(ExportSettings) };

	public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
	{
		string text = dictionary["DashboardLink"].ToString();
		if (!string.IsNullOrEmpty(text))
		{
			int num = text.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
			int length = text.Length - num - 5;
			dictionary["PageTitle"] = SPHttpUtility.UrlKeyValueDecode(text.Substring(num, length));
			dictionary["DashboardLink"] = text.Replace("[", "%5b").Replace("]", "%5d");
		}
		else
		{
			dictionary["PageTitle"] = string.Empty;
			dictionary["DashboardLink"] = string.Empty;
		}
		ExportSettings exportSettings = new ExportSettings();
		exportSettings.DashboardLink = serializer.ConvertToType<string>(dictionary["DashboardLink"]);
		exportSettings.ExportFormat = serializer.ConvertToType<ExportFormat>(dictionary["ExportFormat"]);
		exportSettings.PageTitle = serializer.ConvertToType<string>(dictionary["PageTitle"]);
		exportSettings.WebPartTitle = serializer.ConvertToType<string>(dictionary["WebPartTitle"]);
		exportSettings.ViewHeight = serializer.ConvertToType<string>(dictionary["ViewHeight"]);
		exportSettings.ViewWidth = serializer.ConvertToType<string>(dictionary["ViewWidth"]);
		return exportSettings;
	}

	public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
	{
		if (!(obj is ExportSettings exportSettings))
		{
			throw new ArgumentException("Argument is not of type ExportSettings", "obj");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DashboardLink", exportSettings.DashboardLink);
		dictionary.Add("ExportFormat", exportSettings.ExportFormat);
		dictionary.Add("PageTitle", exportSettings.PageTitle);
		dictionary.Add("WebPartTitle", exportSettings.WebPartTitle);
		dictionary.Add("ViewWidth", exportSettings.ViewWidth);
		dictionary.Add("ViewHeight", exportSettings.ViewHeight);
		return dictionary;
	}
}
