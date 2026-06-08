using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPWebServiceAction))]
[Guid("6D64D383-411D-4cb9-80B6-3CD67E216F68")]
[TargetSchemaVersion("16.0.25.0")]
[TargetUpgradableObject(typeof(SPWebService))]
internal class SPWebServiceSequence : SPPersistedObjectWssSequence
{
	private SPWebService m_webService;

	internal static readonly Type[] s_rgSortedTypes = new Type[2]
	{
		typeof(SPAdministrationWebApplication),
		typeof(SPWebApplication)
	};

	private SPWebService WebService
	{
		get
		{
			if (m_webService == null)
			{
				m_webService = base.UpgradableObject as SPWebService;
			}
			return m_webService;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		List<SPWebApplication> list = new List<SPWebApplication>(WebService.WebApplications);
		SPUpgradableComparer<SPWebApplication> comparer = new SPUpgradableComparer<SPWebApplication>(s_rgSortedTypes);
		list.Sort(comparer);
		base.HierarchyManager.AddNextLevelObjects(WebService, list);
	}
}
