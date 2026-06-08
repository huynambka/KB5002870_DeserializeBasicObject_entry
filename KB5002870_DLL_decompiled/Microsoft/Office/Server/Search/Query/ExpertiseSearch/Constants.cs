using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

internal static class Constants
{
	internal static readonly int DefaultExpertiseMaximumRowLimit = 20;

	internal static readonly int DefaultExpertiseResultsThreshold = 10;

	internal static readonly List<string> DefaultExpertiseFileExtensionTypes = new List<string> { "ppt", "pptm", "pptx", "doc", "docm", "docx", "pdf" };

	internal static readonly List<string> DefaultExpertiseSelectProperties = new List<string> { "Title", "DisplayAuthor", "Path" };

	internal static readonly List<string> DefaultExpertiseSortProperties = new List<string> { "-[rank]", "+[docid]" };

	internal static readonly int MinimumMetadataTokens = 2;

	internal static readonly int DefaultUrlDepth = 3;

	internal static readonly int MaxStemCount = 5;

	internal static readonly int MinimumCandidateNameLength = 2;

	internal static readonly char[] IgnoreSuffixSeperators = new char[1] { '@' };

	internal static readonly char[] UrlSeperator = new char[2] { '/', '\\' };

	internal static readonly char[] LeafUrlNodeSeperator = new char[1] { '.' };

	internal static char[] QueryBuilderDelimiter = new char[1] { ' ' };

	internal static char[] MultiValuePropDelimiter = new char[1] { ';' };

	internal static readonly double StemWeight = 1.0;

	internal static readonly double NameTermOccurrenceThreshold = 0.0026;

	internal static double[] ExpertiseMetadataWeights = new double[3] { 0.5, 0.25, 0.125 };

	internal static readonly Guid[] SupportedRankingModelsIds = new Guid[2]
	{
		new Guid("C8BDD081-7379-4c71-AAC8-61B6AA6E25A6"),
		new Guid("02B657FE-924F-4b2b-BB91-4A12BAF9929A")
	};

	internal static readonly string PseudoFeedbackQueryRankingModelId = "8f6fd0bc-06f9-43cf-bbab-08c377e083f4";

	internal static readonly string FileExtensionManagedPropertyName = "FileExtension";

	internal static readonly string ContentClassManagedPropertyName = "contentclass";

	internal static readonly string DefaultPeopleContentClassRestriction = "urn:content-class:spspeople";

	internal static readonly string DefaultExpertiseScopeName = "ProfileExpertise";

	internal static readonly string[] AnnotationTokenSeparator = new string[1] { " " };

	internal static readonly string ReplacementString = "[\\(\\)\\[\\]\\.]";

	internal static readonly string TokenAnnotationName = "token";

	internal static readonly Regex RefinementExtractorRegex = new Regex(":(.*)(equals\\((.*)\\)|\\u01c2\\u01c2(.*))", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public static readonly Guid PeopleSourceGuid = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");
}
