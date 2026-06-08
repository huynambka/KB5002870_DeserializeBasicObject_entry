using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class QueryXmlBuilder
{
	private const string fieldFormat = "<FieldRef Name=\"{0}\" />";

	private const string lookupFieldFormat = "<FieldRef Name=\"{0}\" LookupId=\"True\" />";

	private const string valueFormat = "<Value Type=\"{0}\">{1}</Value>";

	internal static void BuildDateRegionSection(StringBuilder bldr, DateTime begin, DateTime end, string beginFieldName, string endFieldName)
	{
		AppendOpenTag(bldr, "Geq");
		bldr.AppendFormat("<FieldRef Name=\"{0}\" />", endFieldName);
		bldr.AppendFormat("<Value Type=\"{0}\">{1}</Value>", "DateTime", SPUtility.CreateISO8601DateTimeFromSystemDateTime(begin));
		AppendCloseTag(bldr, "Geq");
		AppendOpenTag(bldr, "Lt");
		bldr.AppendFormat("<FieldRef Name=\"{0}\" />", beginFieldName);
		bldr.AppendFormat("<Value Type=\"{0}\">{1}</Value>", "DateTime", SPUtility.CreateISO8601DateTimeFromSystemDateTime(end));
		AppendCloseTag(bldr, "Lt");
	}

	internal static void BuildIDRangeSection(StringBuilder builder, long from, long to)
	{
		AppendOpenTag(builder, "And");
		AppendOpenTag(builder, "Geq");
		builder.AppendFormat("<FieldRef Name=\"{0}\" />", "ID");
		builder.AppendFormat("<Value Type=\"{0}\">{1}</Value>", SPFieldType.Counter.ToString(), from.ToString(CultureInfo.InvariantCulture));
		AppendCloseTag(builder, "Geq");
		AppendOpenTag(builder, "Lt");
		builder.AppendFormat("<FieldRef Name=\"{0}\" />", "ID");
		builder.AppendFormat("<Value Type=\"{0}\">{1}</Value>", SPFieldType.Counter.ToString(), to.ToString(CultureInfo.InvariantCulture));
		AppendCloseTag(builder, "Lt");
		AppendCloseTag(builder, "And");
	}

	internal static void BuildExceptionItemSection(StringBuilder builder, string fieldName, IEnumerable<int> ids)
	{
		BuildInSection(builder, fieldName, isLookup: false, ids);
	}

	internal static void BuildInSection(StringBuilder builder, string fieldName, bool isLookup, IEnumerable<int> ids)
	{
		AppendOpenTag(builder, "In");
		if (isLookup)
		{
			builder.AppendFormat("<FieldRef Name=\"{0}\" LookupId=\"True\" />", fieldName);
		}
		else
		{
			builder.AppendFormat("<FieldRef Name=\"{0}\" />", fieldName);
		}
		AppendOpenTag(builder, "Values");
		foreach (int id in ids)
		{
			builder.AppendFormat("<Value Type=\"{0}\">{1}</Value>", "Integer", id);
		}
		AppendCloseTag(builder, "Values");
		AppendCloseTag(builder, "In");
	}

	internal static void AppendOpenTag(StringBuilder bldr, string tagName)
	{
		bldr.Append("<");
		bldr.Append(tagName);
		bldr.Append(">");
	}

	internal static void AppendCloseTag(StringBuilder bldr, string tagName)
	{
		bldr.Append("</");
		bldr.Append(tagName);
		bldr.Append(">");
	}
}
