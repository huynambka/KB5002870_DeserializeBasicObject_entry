using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal static class EcmDocumentRouterRuleCache
{
	private static Dictionary<Guid, VerifiableEcmDocumentRouterRuleCollection> s_CachedRules = new Dictionary<Guid, VerifiableEcmDocumentRouterRuleCollection>(10);

	internal static EcmDocumentRouterRuleCollection GetRulesForWeb(EcmDocumentRoutingWeb edrWeb)
	{
		if (edrWeb == null)
		{
			return null;
		}
		EcmDocumentRouterRuleCollection ecmDocumentRouterRuleCollection = null;
		SPWeb contextWeb = edrWeb.ContextWeb;
		if (edrWeb.IsRoutingEnabled)
		{
			lock (s_CachedRules)
			{
				Guid iD = contextWeb.ID;
				DateTime dateTime = DateTime.MinValue;
				SPList routingRuleList = edrWeb.RoutingRuleList;
				DateTime lastItemModifiedDate = routingRuleList.LastItemModifiedDate;
				if (s_CachedRules.ContainsKey(iD))
				{
					VerifiableEcmDocumentRouterRuleCollection verifiableEcmDocumentRouterRuleCollection = s_CachedRules[iD];
					if (verifiableEcmDocumentRouterRuleCollection != null)
					{
						dateTime = verifiableEcmDocumentRouterRuleCollection.LastModified;
						ecmDocumentRouterRuleCollection = verifiableEcmDocumentRouterRuleCollection.RuleCollection;
					}
				}
				if (dateTime < lastItemModifiedDate)
				{
					ecmDocumentRouterRuleCollection = new EcmDocumentRouterRuleCollection(edrWeb, forCaching: true);
					VerifiableEcmDocumentRouterRuleCollection value = new VerifiableEcmDocumentRouterRuleCollection(ecmDocumentRouterRuleCollection, lastItemModifiedDate);
					s_CachedRules[iD] = value;
				}
			}
		}
		return ecmDocumentRouterRuleCollection;
	}
}
