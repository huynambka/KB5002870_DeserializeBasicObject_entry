using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.RichFields;

public static class TextualFieldPropertyCatalog
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct WordBreaker
	{
		public static readonly string Processed = "WordBreaker_Processed";

		public static readonly string TokenAnnotationName = "WordBreaker_TokenAnnotationName";

		public static readonly string AltTokenAnnotationName = "WordBreaker_AltTokenAnnotationName";

		public static readonly string AnnotateNGramsForTokenSegments = "WordBreaker_AnnotateNGramsForTokenSegments";

		public static readonly string PrefixAllQueryTerms = "WordBreaker_PrefixAllQueryTerms";
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct LanguageDetector
	{
		public static readonly string LanguageAnnotationName = "LanguageDetector_AnnotationName";

		public static readonly string LanguageAttributeName = "LanguageDetector_AttributeName";
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct TreeNodeField
	{
		public static readonly string QuerySegmentAnnotation = "TreeNodeField_QuerySegmentAnnotation";

		public static readonly string TokenAnnotationName = "TreeNodeField_TokenAnnotationName";

		public static readonly string WildcardAnnotationName = "TreeNodeField_WildcardAnnotationName";
	}
}
