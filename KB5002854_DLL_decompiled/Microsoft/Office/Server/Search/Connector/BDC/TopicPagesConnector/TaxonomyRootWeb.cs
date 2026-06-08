using System;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

public class TaxonomyRootWeb
{
	public string Name { get; set; }

	public string Path { get; set; }

	public DateTime LastModified { get; set; }

	public byte[] SecurityDescriptor { get; set; }

	public int ChangeLogCrawlRole { get; set; }

	public int ChangeType { get; set; }

	public string ParentId { get; set; }

	public TaxonomyProperty[] OtherProperties { get; set; }
}
