namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

public class TaxonomyWeb
{
	public string Name { get; set; }

	public string Path { get; set; }

	public byte[] SecurityDescriptor { get; set; }

	public bool IsRoot { get; set; }

	public int ChangeLogCrawlRole { get; set; }

	public int ChangeType { get; set; }

	public string ParentId { get; set; }

	public TaxonomyProperty[] OtherProperties { get; set; }
}
