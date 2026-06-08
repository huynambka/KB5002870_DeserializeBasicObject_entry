using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ClientCallableType(Name = "TileData", ServerTypeId = "{9786D53B-4147-4e57-9D94-1D9F335D42B3}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TileData
{
	private IList<KeyValuePair<string, string>> customFieldList;

	[ClientCallableProperty]
	public int ID { get; set; }

	[ClientCallableProperty]
	public string Title { get; set; }

	[ClientCallableProperty]
	public string BackgroundImageLocation { get; set; }

	[ClientCallableProperty]
	public IEnumerable<string> BackgroundCollageImageLocations { get; set; }

	[ClientCallableProperty]
	public string BodyText { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public string LinkLocation { get; set; }

	public TileLaunchBehavior LaunchBehavior { get; set; }

	[ClientCallableProperty]
	public int TileOrder { get; set; }

	public int BackgroundImageClusterLeft { get; set; }

	public int BackgroundImageClusterTop { get; set; }

	[ClientCallableProperty]
	public bool BackgroundImageRendersAsIcon { get; set; }

	[ClientCallableProperty]
	public bool IsWide { get; set; }

	[ClientCallableProperty]
	public bool HoverDisabled { get; set; }

	[ClientCallableProperty]
	public bool TransparentOverlay { get; set; }

	public Guid VisibilityFeatureID { get; set; }

	public TileData()
	{
		customFieldList = new List<KeyValuePair<string, string>>();
	}

	public void AddCustomField(string fieldName, string fieldValue)
	{
		customFieldList.Add(new KeyValuePair<string, string>(fieldName, fieldValue));
	}

	internal void WriteTo(StringBuilder jsonBuilder)
	{
		jsonBuilder.Append("{");
		WriteIntValue(jsonBuilder, "ID", ID);
		WriteStringValue(jsonBuilder, "Title", SPHttpUtility.HtmlEncode(Title));
		WriteStringValue(jsonBuilder, "BackgroundImageLocation", BackgroundImageLocation);
		if (BackgroundCollageImageLocations != null)
		{
			TryWriteEnumerable(jsonBuilder, "BackgroundCollageImageLocations", BackgroundCollageImageLocations);
		}
		WriteStringValueIf(!string.IsNullOrEmpty(BodyText), jsonBuilder, "BodyText", BodyText);
		WriteStringValue(jsonBuilder, "Description", SPHttpUtility.HtmlEncode(Description));
		WriteStringValue(jsonBuilder, "LinkLocation", LinkLocation);
		WriteIntArray(jsonBuilder, "LaunchBehavior", new int[1] { (int)LaunchBehavior });
		WriteIntValue(jsonBuilder, "TileOrder", TileOrder);
		if (BackgroundImageClusterLeft >= 0 && BackgroundImageClusterTop >= 0)
		{
			WriteIntValue(jsonBuilder, "BackgroundImageClusterX", BackgroundImageClusterLeft);
			WriteIntValue(jsonBuilder, "BackgroundImageClusterY", BackgroundImageClusterTop);
		}
		WriteIntValueIf(BackgroundImageRendersAsIcon, jsonBuilder, "BackgroundImageRendersAsIcon", 1);
		WriteIntValueIf(IsWide, jsonBuilder, "IsWide", 1);
		WriteIntValueIf(HoverDisabled, jsonBuilder, "HoverDisabled", 1);
		WriteIntValueIf(TransparentOverlay, jsonBuilder, "TransparentOverlay", 1);
		foreach (KeyValuePair<string, string> customField in customFieldList)
		{
			WriteStringValue(jsonBuilder, customField.Key, customField.Value);
		}
		jsonBuilder.Append("}");
	}

	private void WriteIntValueIf(bool condition, StringBuilder jsonBuilder, string name, int value)
	{
		if (condition)
		{
			WriteIntValue(jsonBuilder, name, value);
		}
	}

	private void WriteIntValue(StringBuilder jsonBuilder, string name, int value)
	{
		jsonBuilder.Append("\"");
		jsonBuilder.Append(name);
		jsonBuilder.Append("\":\"");
		jsonBuilder.Append(value);
		jsonBuilder.Append("\",");
	}

	private void WriteStringValueIf(bool condition, StringBuilder jsonBuilder, string name, string value)
	{
		if (condition)
		{
			WriteStringValue(jsonBuilder, name, value);
		}
	}

	private void WriteStringValue(StringBuilder jsonBuilder, string name, string value)
	{
		jsonBuilder.Append("\"");
		jsonBuilder.Append(name);
		jsonBuilder.Append("\":\"");
		if (!string.IsNullOrEmpty(value))
		{
			jsonBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(value));
		}
		jsonBuilder.Append("\",");
	}

	private void TryWriteEnumerable<T>(StringBuilder jsonBuilder, string name, IEnumerable<T> enumerable)
	{
		IEnumerator<T> enumerator = enumerable.GetEnumerator();
		bool flag = true;
		if (!enumerator.MoveNext())
		{
			return;
		}
		jsonBuilder.Append("\"");
		jsonBuilder.Append(name);
		jsonBuilder.Append("\": [");
		do
		{
			if (!flag)
			{
				jsonBuilder.Append(",");
			}
			else
			{
				flag = false;
			}
			jsonBuilder.Append("\"");
			jsonBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(enumerator.Current.ToString()));
			jsonBuilder.Append("\"");
		}
		while (enumerator.MoveNext());
		jsonBuilder.Append("],");
	}

	private void WriteIntArray(StringBuilder jsonBuilder, string name, int[] values)
	{
		jsonBuilder.Append("\"");
		jsonBuilder.Append(name);
		jsonBuilder.Append("\": [");
		if (values != null)
		{
			for (int i = 0; i < values.Length; i++)
			{
				if (i > 0)
				{
					jsonBuilder.Append(",");
				}
				jsonBuilder.Append("\"");
				jsonBuilder.Append(values[i]);
				jsonBuilder.Append("\"");
			}
		}
		jsonBuilder.Append("],");
	}
}
