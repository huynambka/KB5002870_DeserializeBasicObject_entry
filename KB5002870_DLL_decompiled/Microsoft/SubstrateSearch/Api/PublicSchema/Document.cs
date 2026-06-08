using System;
using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class Document : Item
{
	public string FileName { get; set; }

	public uint FileSize { get; set; }

	public string FileExtension { get; set; }

	public string Title { get; set; }

	public Contact Author { get; set; }

	public Contact LastModifiedBy { get; set; }

	public Contact CreatedBy { get; set; }

	public List<Contact> SharedWith { get; set; }

	public string SiteId { get; set; }

	public string SiteTitle { get; set; }

	public string Url { get; set; }

	public string Description { get; set; }

	public DateTimeOffset LastAccessDate { get; set; }
}
