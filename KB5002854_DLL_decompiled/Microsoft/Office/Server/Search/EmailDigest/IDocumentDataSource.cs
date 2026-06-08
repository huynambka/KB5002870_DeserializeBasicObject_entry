using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal interface IDocumentDataSource
{
	List<EmailDigestDocument> GetEmailDigestDocuments();

	void GetActorDataFromIndex(List<string> actorIds, List<EmailDigestDocument> documents);
}
