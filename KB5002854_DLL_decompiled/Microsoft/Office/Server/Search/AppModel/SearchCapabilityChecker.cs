using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.AppModel;

public class SearchCapabilityChecker : SPCapabilityChecker
{
	public static readonly Guid SearchCapabilityID = new Guid("132084D8-5DA6-4EAB-A636-3ADF44151846");

	public override Guid CapabilityID => SearchCapabilityID;

	public override IEnumerable<SPCapability> GetMissingCustomDependencies(SPWeb hostWeb)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (hostWeb == null)
		{
			throw new ArgumentNullException("hostWeb");
		}
		if (!hostWeb.IsRootWeb)
		{
			SPCapability val = new SPCapability(StringResourceManager.GetString(LocStringId.AppModel_SearchAppPermissionProvider_DisplayName), (SPCapabilityStatus)1, StringResourceManager.GetString(LocStringId.AppModel_SearchAppPermissionProvider_NonRootWebErrorMessage));
			return (IEnumerable<SPCapability>)(object)new SPCapability[1] { val };
		}
		return Enumerable.Empty<SPCapability>();
	}
}
