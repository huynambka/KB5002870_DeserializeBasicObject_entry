using System;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

public class TaxonomyTerm
{
	public string SeoProperty_InternetSearchEngineInclusion;

	public DateTime Created { get; set; }

	public string Title { get; set; }

	public string SeoProperty_Name { get; set; }

	public string SeoProperty_Title { get; set; }

	public string SeoProperty_BrowserTitle { get; set; }

	public string SeoProperty_Description { get; set; }

	public string SeoProperty_Keywords { get; set; }

	public int SeoProperty_Priority { get; set; }

	public string SeoProperty_ChangeFrequency { get; set; }

	public string Name { get; set; }

	public string Path { get; set; }

	public DateTime LastModified { get; set; }

	public byte[] SecurityDescriptor { get; set; }

	public string Extension { get; set; }

	public int ChangeLogCrawlRole { get; set; }

	public int ChangeType { get; set; }

	public string ParentId { get; set; }

	public string CustomProperty { get; set; }

	public string UniqueWebId { get; set; }

	public TaxonomyProperty[] OtherProperties { get; set; }
}
