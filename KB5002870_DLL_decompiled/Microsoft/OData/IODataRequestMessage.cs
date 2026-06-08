using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Microsoft.OData;

public interface IODataRequestMessage
{
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Users will never have to instantiate these; the rule does not apply.")]
	IEnumerable<KeyValuePair<string, string>> Headers { get; }

	Uri Url { get; set; }

	string Method { get; set; }

	string GetHeader(string headerName);

	void SetHeader(string headerName, string headerValue);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is intentionally a method.")]
	Stream GetStream();
}
