using System;
using System.Collections.Specialized;

namespace Microsoft.Office.Access.Services;

internal abstract class BlobProperties : IBlobProperties
{
	public Uri Url { get; private set; }

	public string Name { get; private set; }

	public string Container { get; private set; }

	public long Length { get; private set; }

	public DateTime LastModifiedUtc { get; private set; }

	public NameValueCollection Properties { get; private set; }

	internal BlobProperties(NameValueCollection properties)
	{
		Properties = properties ?? new NameValueCollection();
	}

	protected BlobProperties(Uri url, string name, string container, long length, DateTime lastModifiedDate, NameValueCollection properties)
		: this(properties)
	{
		Url = url;
		Name = name;
		Container = container;
		Length = length;
		LastModifiedUtc = lastModifiedDate;
	}
}
