using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class QueryBuilderHelper
{
	private QueryBuilderHelper()
	{
	}

	internal static void AddToQuery(StringBuilder builder, bool excludeObsolete, string contentTypeId)
	{
		if (excludeObsolete)
		{
			builder.Append("<And>");
			AddExcludeObsoleteToQuery(builder);
		}
		AddMatchContentTypeToQuery(builder, contentTypeId);
		if (excludeObsolete)
		{
			builder.Append("</And>");
		}
	}

	internal static void AddIncludeOnlyEverPublishedItemsToQuery(StringBuilder builder)
	{
		builder.AppendFormat("<Geq><FieldRef Name='{0}'/><Value Type='Integer'>{1}</Value></Geq>", "_UIVersion", 512);
	}

	internal static void AddExcludeFolderToQuery(StringBuilder builder)
	{
		builder.Append("<Neq><FieldRef Name=\"FSObjType\"></FieldRef><Value Type=\"Integer\">1</Value></Neq>");
	}

	internal static void AddExcludeObsoleteToQuery(StringBuilder builder)
	{
		builder.AppendFormat("<Neq><FieldRef Name='{0}'/><Value Type='Boolean'>1</Value></Neq>", "PublishingHidden");
	}

	internal static void AddMatchContentTypeToQuery(StringBuilder builder, string contentTypeId)
	{
		builder.AppendFormat("<Eq><FieldRef Name='{0}'/><Value Type='ContentTypeId'>{1}</Value></Eq>", "ContentTypeId", SPHttpUtility.HtmlEncode(contentTypeId));
	}

	internal static void AddMatchFileExtensionToQuery(StringBuilder builder, string fileExtensionWithNoDot)
	{
		builder.AppendFormat("<Eq><FieldRef Name='{0}'/><Value Type='Text'>{1}</Value></Eq>", "File_x0020_Type", SPHttpUtility.HtmlEncode(fileExtensionWithNoDot));
	}

	internal static void AddMatchAssociatedContenTypeToQuery(StringBuilder builder, SPContentType contentType)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.AppendFormat("<Contains><FieldRef Name='{0}'/><Value Type='String'>{1}</Value></Contains>", "PublishingAssociatedContentType", ";#" + ((object)contentType.Id/*cast due to .constrained prefix*/).ToString() + ";#");
	}

	internal static void AddOrderByDirAndTitle(StringBuilder builder)
	{
		builder.AppendFormat("<OrderBy><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"{0}\" /></OrderBy>", "Title");
	}

	internal static void AddCompareUIVersionToQuery(StringBuilder builder, int version)
	{
		builder.AppendFormat("<Or><Eq><FieldRef Name=\"{0}\"></FieldRef><Value Type=\"MultiChoice\">{1}</Value></Eq><IsNull><FieldRef Name=\"{0}\"></FieldRef></IsNull></Or>", "UIVersion", version);
	}
}
