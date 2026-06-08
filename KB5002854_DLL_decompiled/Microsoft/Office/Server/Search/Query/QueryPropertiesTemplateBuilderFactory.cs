using System;
using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

internal static class QueryPropertiesTemplateBuilderFactory
{
	public static readonly string WebRootPseudoHost = "webroot";

	public static IQueryPropertiesTemplateBuilder CreateBuilder(Uri queryPropertiesUri)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (queryPropertiesUri == null)
		{
			throw new ArgumentNullException("queryPropertiesUri");
		}
		if (string.Compare(queryPropertiesUri.Host, WebRootPseudoHost, StringComparison.Ordinal) != 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Query_DisallowedQueryPropertiesTemplateUrlHostFormat), new object[2] { "The specified URL contains a disallowed host. The only allowed value is &quot;{0}&quot;.", WebRootPseudoHost }));
		}
		IQueryPropertiesTemplateBuilder queryPropertiesTemplateBuilder = null;
		string scheme = queryPropertiesUri.Scheme;
		if (string.Compare(scheme, ResultsWebPartQueryPropertiesTemplateBuilder.UriScheme, StringComparison.Ordinal) == 0)
		{
			return new ResultsWebPartQueryPropertiesTemplateBuilder(queryPropertiesUri);
		}
		if (string.Compare(scheme, SiteSearchQueryPropertiesTemplateBuilder.UriScheme, StringComparison.Ordinal) == 0)
		{
			return new SiteSearchQueryPropertiesTemplateBuilder();
		}
		if (string.Compare(scheme, FileQueryPropertiesTemplateBuilder.UriScheme, StringComparison.Ordinal) == 0)
		{
			return new FileQueryPropertiesTemplateBuilder(queryPropertiesUri);
		}
		string text = string.Join(",", ResultsWebPartQueryPropertiesTemplateBuilder.UriScheme, SiteSearchQueryPropertiesTemplateBuilder.UriScheme, FileQueryPropertiesTemplateBuilder.UriScheme);
		throw new SPException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Query_InvalidQueryPropertiesTemplateUriSchemaFormat), new object[2] { queryPropertiesUri, text }));
	}
}
