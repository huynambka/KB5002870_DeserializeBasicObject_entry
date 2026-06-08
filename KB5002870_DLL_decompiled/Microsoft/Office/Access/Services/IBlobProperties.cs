using System;
using System.Collections.Specialized;

namespace Microsoft.Office.Access.Services;

public interface IBlobProperties
{
	Uri Url { get; }

	string Name { get; }

	string Container { get; }

	long Length { get; }

	DateTime LastModifiedUtc { get; }

	NameValueCollection Properties { get; }
}
