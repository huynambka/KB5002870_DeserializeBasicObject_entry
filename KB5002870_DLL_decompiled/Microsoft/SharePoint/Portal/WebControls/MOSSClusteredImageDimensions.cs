using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class MOSSClusteredImageDimensions
{
	internal static class NotesCallout
	{
		internal const string ImageHtml = "<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-100px !important;position:absolute;\"  /></span>";
	}

	internal static class Rect
	{
		internal const string ImageHtml = "<span style=\"height:8px;width:8px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-364px !important;position:absolute;\"  /></span>";
	}

	internal static class RibbonBlog32
	{
		internal const string ImgStyle = "left:-0px !important;top:-164px !important;position:absolute;";

		internal const string SpanStyle = "height:32px;width:32px;position:relative;display:inline-block;overflow:hidden;";

		internal static string ImageUrl = MossFgImgUrl;
	}

	internal static class RibbonUserProfile16
	{
		internal const string ImageHtml = "<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-196px !important;position:absolute;\"  /></span>";
	}

	internal static class OrgChart
	{
		internal const string ImageHtml = "<span style=\"height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-116px !important;position:absolute;\"  /></span>";
	}

	internal static class QuicktagILikeIt32
	{
		internal const string ImageUrl = "/_layouts/15/images/mossfgimg.png?rev=43";

		internal const string ImgStyle = "left:-0px !important;top:-132px !important;position:absolute;";

		internal const string SpanStyle = "height:32px;width:32px;position:relative;display:inline-block;overflow:hidden;";
	}

	internal static class SocialTag
	{
		internal const string ImageHtml = "<span style=\"height:20px;width:20px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-280px !important;position:absolute;\"  /></span>";
	}

	internal static class SocialTagsAndNotes32
	{
		internal const string ImageUrl = "/_layouts/15/images/mossfgimg.png?rev=43";

		internal const string ImgStyle = "left:-0px !important;top:-300px !important;position:absolute;";

		internal const string SpanStyle = "height:32px;width:32px;position:relative;display:inline-block;overflow:hidden;";
	}

	internal static class SocialTagsAndNotesHas32
	{
		internal const string ImageUrl = "/_layouts/15/images/mossfgimg.png?rev=43";

		internal const string ImgStyle = "left:-0px !important;top:-332px !important;position:absolute;";

		internal const string SpanStyle = "height:32px;width:32px;position:relative;display:inline-block;overflow:hidden;";
	}

	internal static class WelcomeArrow
	{
		internal const string ImageUrl = "/_layouts/15/images/mossfgimg.png?rev=43";

		internal const int Width = 5;

		internal const int Height = 3;

		internal const int OffsetX = 0;

		internal const int OffsetY = 372;
	}

	internal static class WelcomeArrowHover
	{
		internal const string ImageUrl = "/_layouts/15/images/mossfgimg.png?rev=43";

		internal const int Width = 5;

		internal const int Height = 3;

		internal const int OffsetX = 0;

		internal const int OffsetY = 375;
	}

	internal static class FollowQAT
	{
		internal const string ImageName = "spcommon.png";

		internal const string ThemeKey = "spcommon";

		internal const int Width = 16;

		internal const int Height = 16;

		internal const int OffsetX = 218;

		internal const int OffsetY = 48;

		internal const int HoverOffsetX = 217;

		internal const int HoverOffsetY = 192;
	}

	internal static string MossFgImgUrl = SPUtility.ContextLayoutsFolder + "/images/mossfgimg.png";
}
