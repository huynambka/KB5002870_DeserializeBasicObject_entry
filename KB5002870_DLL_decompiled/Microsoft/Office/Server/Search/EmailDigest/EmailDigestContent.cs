using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.EmailDigest.Common;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class EmailDigestContent : ContentBase
{
	[DataMember]
	internal List<EmailDigestDocument> Documents { get; set; }

	[DataMember]
	internal override Dictionary<string, string> CommonStrings => EmailDigestUtils.CommonStrings();

	public new void Dispose()
	{
		base.Dispose();
		if (Documents == null)
		{
			return;
		}
		foreach (EmailDigestDocument document in Documents)
		{
			document.Dispose();
		}
	}
}
