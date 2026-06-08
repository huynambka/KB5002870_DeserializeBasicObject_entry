using System;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class VerifiableEcmDocumentRouterRuleCollection
{
	private EcmDocumentRouterRuleCollection collection;

	private DateTime lastModified;

	internal EcmDocumentRouterRuleCollection RuleCollection => collection;

	internal DateTime LastModified => lastModified;

	internal VerifiableEcmDocumentRouterRuleCollection(EcmDocumentRouterRuleCollection coll, DateTime dt)
	{
		collection = coll;
		lastModified = dt;
	}
}
