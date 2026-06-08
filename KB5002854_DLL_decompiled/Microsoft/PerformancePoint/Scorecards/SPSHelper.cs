using System;
using Microsoft.SharePoint;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
public static class SPSHelper
{
	private const string ReportContentTypeId = "0x01010058DDEB47312E4967BFC1576B96E8C3D4";

	public static readonly int NumberOfPercentClauses = 5;

	private static readonly SPFieldType[] IgnoredFieldTypes = (SPFieldType[])(object)new SPFieldType[17]
	{
		default(SPFieldType),
		(SPFieldType)3,
		(SPFieldType)17,
		(SPFieldType)13,
		(SPFieldType)16,
		(SPFieldType)21,
		(SPFieldType)23,
		(SPFieldType)18,
		(SPFieldType)22,
		(SPFieldType)24,
		(SPFieldType)19,
		(SPFieldType)26,
		(SPFieldType)25,
		(SPFieldType)14,
		(SPFieldType)26,
		(SPFieldType)33,
		(SPFieldType)12
	};

	public static string GetAsAbsoluteUrl(string url)
	{
		return GetAsAbsoluteUrl(url, SPContext.Current.Site);
	}

	public static string GetAsAbsoluteUrl(string url, SPSite parentSite)
	{
		if (parentSite == null)
		{
			throw new ArgumentNullException("parentSite");
		}
		string result = url;
		Uri result2 = null;
		if (!Uri.TryCreate(url, UriKind.Absolute, out result2))
		{
			result = parentSite.MakeFullUrl(url);
		}
		return result;
	}

	public static string FindReportsLibraryUrl()
	{
		SPList val = FindList("0x01010058DDEB47312E4967BFC1576B96E8C3D4");
		if (val != null)
		{
			return val.DefaultViewUrl;
		}
		return null;
	}

	private static SPList FindList(string contentType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = default(SPContentTypeId);
		((SPContentTypeId)(ref contentTypeId))._002Ector(contentType);
		return FindList(contentTypeId);
	}

	private static SPList FindList(SPContentTypeId contentTypeId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		foreach (SPList item in (SPBaseCollection)SPContext.Current.Web.Lists)
		{
			SPList val2 = item;
			foreach (SPContentType item2 in (SPBaseCollection)val2.ContentTypes)
			{
				SPContentType val3 = item2;
				SPContentTypeId id = val3.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(contentTypeId))
				{
					val = val2;
					break;
				}
			}
			if (val != null)
			{
				break;
			}
		}
		return val;
	}

	public static bool IgnoreField(SPField field)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!field.Hidden && !string.IsNullOrEmpty(field.Title))
		{
			return Array.IndexOf(IgnoredFieldTypes, field.Type) != -1;
		}
		return true;
	}

	public static string GetFieldTypeAsString(SPField field)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		SPFieldCalculated val = (SPFieldCalculated)(object)((field is SPFieldCalculated) ? field : null);
		if (val != null)
		{
			return ((object)val.OutputType).ToString();
		}
		return field.TypeAsString;
	}

	internal static bool CheckDomainCompatability(string siteUrl)
	{
		bool result = true;
		try
		{
			if (SPContext.Current != null && !SPSite.ValidateDomainCompatibility(SPContext.Current.Site.Url, siteUrl))
			{
				result = false;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}
}
