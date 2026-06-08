using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[ClientCallableType(ServerTypeId = "{B9A996E5-9ED0-409E-9227-F714EFF8A334}", Name = "RecentDocument")]
internal sealed class MruDocsData
{
	[ClientCallableProperty(SetProperty = false, Name = "Id")]
	public int ID { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string FileName { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string LinkLocation { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool IsPinned { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime TimeStamp { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string Application { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string IconUrl { get; set; }

	public MruDocsData()
	{
	}

	internal MruDocsData(int id, string fileName, string linkLocation, string application, bool isPinned, DateTime timeStamp, string iconUrl)
	{
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentException("fileName should not be null or empty", "fileName");
		}
		if (string.IsNullOrEmpty(linkLocation))
		{
			throw new ArgumentException("linkLocation should not be null or empty", "linkLocation");
		}
		if (application == null)
		{
			throw new ArgumentException("application should not be null", "application");
		}
		if (string.IsNullOrEmpty(iconUrl))
		{
			throw new ArgumentException("iconUrl should not be null or empty", "iconUrl");
		}
		ID = id;
		FileName = fileName;
		LinkLocation = linkLocation;
		Application = application;
		IsPinned = isPinned;
		TimeStamp = timeStamp;
		IconUrl = iconUrl;
	}

	internal void WriteTo(StringBuilder jsonBuilder)
	{
		if (jsonBuilder == null)
		{
			throw new ArgumentException("jsonBuilder should not be null", "jsonBuilder");
		}
		jsonBuilder.Append("{");
		WriteJsonValue(jsonBuilder, "ID", ID, isStringValue: false);
		jsonBuilder.Append(",");
		WriteJsonValue(jsonBuilder, "FileName", FileName, isStringValue: true);
		jsonBuilder.Append(",");
		WriteJsonValue(jsonBuilder, "LinkLocation", LinkLocation, isStringValue: true);
		jsonBuilder.Append(",");
		WriteJsonValue(jsonBuilder, "Application", Application, isStringValue: true);
		jsonBuilder.Append(",");
		WriteJsonValue(jsonBuilder, "IsPinned", IsPinned, isStringValue: false);
		jsonBuilder.Append(",");
		WriteJsonValue(jsonBuilder, "IconUrl", IconUrl, isStringValue: true);
		jsonBuilder.Append("}");
	}

	private static void WriteJsonValue(StringBuilder jsonBuilder, string name, object value, bool isStringValue)
	{
		jsonBuilder.Append("\"");
		jsonBuilder.Append(name);
		jsonBuilder.Append("\":\"");
		if (isStringValue)
		{
			string text = value as string;
			jsonBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
		}
		else
		{
			jsonBuilder.Append(value);
		}
		jsonBuilder.Append("\"");
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true, OperationType = OperationType.Read, Name = "GetRecentDocs")]
	internal static IEnumerable<MruDocsData> GetMruDocs(SPRequestUserContext context)
	{
		return MruDocsWebPart.GetMruDocsData();
	}
}
