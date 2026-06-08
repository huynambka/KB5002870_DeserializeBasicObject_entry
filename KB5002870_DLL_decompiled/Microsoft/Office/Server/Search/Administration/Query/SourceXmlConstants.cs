using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.Administration.Query;

internal static class SourceXmlConstants
{
	internal static class OpenSearch
	{
		internal static class UrlAttributes
		{
			public static readonly XName Template = "template";

			public static readonly XName Type = "type";

			public static readonly ISet<string> ApplicationTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/sharepoint+xml", "application/rss+xml", "application/atom+xml", "application/rdfrss+xml" };

			public static readonly XName IndexOffset = "indexOffset";
		}

		public static readonly XNamespace Namespace = "http://a9.com/-/spec/opensearch/1.1/";

		public static readonly XName OpenSearchDescription = Namespace + "OpenSearchDescription";

		public static readonly XName ShortName = Namespace + "ShortName";

		public static readonly XName LongName = Namespace + "LongName";

		public static readonly XName Description = Namespace + "Description";

		public static readonly XName Url = Namespace + "Url";

		public static readonly XName TotalResults = Namespace + "totalResults";
	}

	public static readonly XDeclaration Declaration = new XDeclaration("1.0", "utf-8", null);

	public static readonly XAttribute DefaultAttribute = new XAttribute("xmlns", OpenSearch.Namespace.NamespaceName);

	public static readonly XName Root = OpenSearch.OpenSearchDescription;
}
