using System;
using System.Globalization;
using Cil;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities;

internal class SPUnifiedAppsOfficeBundleQosEvent : SPUnifiedAppsOfficeBundleQosEventBase
{
	[LoggingField(LogProperty = true)]
	internal string BundleGenerationTimeUTC { get; set; }

	[LoggingField(LogProperty = true)]
	internal string BundleLastUpdatedTimeUTC { get; set; }

	[LoggingField(LogProperty = true)]
	internal string SPSiteId { get; set; }

	internal SPUnifiedAppsOfficeBundleQosEvent()
		: base(SPFeatureId.UnifiedApp_SPUnifiedAppsOfficeBundleStatus)
	{
		BundleGenerationTimeUTC = DateTime.MaxValue.ToString("o", CultureInfo.InvariantCulture);
		BundleLastUpdatedTimeUTC = DateTime.MaxValue.ToString("o", CultureInfo.InvariantCulture);
	}
}
