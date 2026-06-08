using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D9A RID: 3482
	internal static class QueryXmlBuilder
	{
		// Token: 0x0600960B RID: 38411 RVA: 0x00405444 File Offset: 0x00403644
		internal static void BuildDateRegionSection(StringBuilder bldr, DateTime begin, DateTime end, string beginFieldName, string endFieldName)
		{
			QueryXmlBuilder.AppendOpenTag(bldr, "Geq");
			bldr.AppendFormat("<FieldRef Name=\"{0}\" />", endFieldName);
			bldr.AppendFormat("<Value Type=\"{0}\">{1}</Value>", "DateTime", SPUtility.CreateISO8601DateTimeFromSystemDateTime(begin));
			QueryXmlBuilder.AppendCloseTag(bldr, "Geq");
			QueryXmlBuilder.AppendOpenTag(bldr, "Lt");
			bldr.AppendFormat("<FieldRef Name=\"{0}\" />", beginFieldName);
			bldr.AppendFormat("<Value Type=\"{0}\">{1}</Value>", "DateTime", SPUtility.CreateISO8601DateTimeFromSystemDateTime(end));
			QueryXmlBuilder.AppendCloseTag(bldr, "Lt");
		}

		// Token: 0x0600960C RID: 38412 RVA: 0x004054C8 File Offset: 0x004036C8
		internal static void BuildIDRangeSection(StringBuilder builder, long from, long to)
		{
			QueryXmlBuilder.AppendOpenTag(builder, "And");
			QueryXmlBuilder.AppendOpenTag(builder, "Geq");
			builder.AppendFormat("<FieldRef Name=\"{0}\" />", "ID");
			builder.AppendFormat("<Value Type=\"{0}\">{1}</Value>", SPFieldType.Counter.ToString(), from.ToString(CultureInfo.InvariantCulture));
			QueryXmlBuilder.AppendCloseTag(builder, "Geq");
			QueryXmlBuilder.AppendOpenTag(builder, "Lt");
			builder.AppendFormat("<FieldRef Name=\"{0}\" />", "ID");
			builder.AppendFormat("<Value Type=\"{0}\">{1}</Value>", SPFieldType.Counter.ToString(), to.ToString(CultureInfo.InvariantCulture));
			QueryXmlBuilder.AppendCloseTag(builder, "Lt");
			QueryXmlBuilder.AppendCloseTag(builder, "And");
		}

		// Token: 0x0600960D RID: 38413 RVA: 0x0040557F File Offset: 0x0040377F
		internal static void BuildExceptionItemSection(StringBuilder builder, string fieldName, IEnumerable<int> ids)
		{
			QueryXmlBuilder.BuildInSection(builder, fieldName, false, ids);
		}

		// Token: 0x0600960E RID: 38414 RVA: 0x0040558C File Offset: 0x0040378C
		internal static void BuildInSection(StringBuilder builder, string fieldName, bool isLookup, IEnumerable<int> ids)
		{
			QueryXmlBuilder.AppendOpenTag(builder, "In");
			if (isLookup)
			{
				builder.AppendFormat("<FieldRef Name=\"{0}\" LookupId=\"True\" />", fieldName);
			}
			else
			{
				builder.AppendFormat("<FieldRef Name=\"{0}\" />", fieldName);
			}
			QueryXmlBuilder.AppendOpenTag(builder, "Values");
			foreach (int num in ids)
			{
				builder.AppendFormat("<Value Type=\"{0}\">{1}</Value>", "Integer", num);
			}
			QueryXmlBuilder.AppendCloseTag(builder, "Values");
			QueryXmlBuilder.AppendCloseTag(builder, "In");
		}

		// Token: 0x0600960F RID: 38415 RVA: 0x00405630 File Offset: 0x00403830
		internal static void AppendOpenTag(StringBuilder bldr, string tagName)
		{
			bldr.Append("<");
			bldr.Append(tagName);
			bldr.Append(">");
		}

		// Token: 0x06009610 RID: 38416 RVA: 0x00405652 File Offset: 0x00403852
		internal static void AppendCloseTag(StringBuilder bldr, string tagName)
		{
			bldr.Append("</");
			bldr.Append(tagName);
			bldr.Append(">");
		}

		// Token: 0x04005388 RID: 21384
		private const string fieldFormat = "<FieldRef Name=\"{0}\" />";

		// Token: 0x04005389 RID: 21385
		private const string lookupFieldFormat = "<FieldRef Name=\"{0}\" LookupId=\"True\" />";

		// Token: 0x0400538A RID: 21386
		private const string valueFormat = "<Value Type=\"{0}\">{1}</Value>";
	}
}
