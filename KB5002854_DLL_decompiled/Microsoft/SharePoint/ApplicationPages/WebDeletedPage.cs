using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class WebDeletedPage : UnsecuredLayoutsPageBase, IRequiresCultureInfo
{
	protected override bool AllowNullWeb => true;

	public override RequestResources RequestResources => (RequestResources)0;

	protected override bool AllowAnonymousAccess => true;

	bool IRequiresCultureInfo.RequiresCultureInfo => false;

	protected override void InitializeCulture()
	{
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		int? value = SPRequestParameterUtility.GetValue<int?>(((Page)this).Request, "c");
		cultureInfo = ((!value.HasValue) ? SPGlobal.ServerCulture : new CultureInfo(value.Value, useUserOverride: false));
		value = SPRequestParameterUtility.GetValue<int?>(((Page)this).Request, "ui");
		cultureInfo2 = ((!value.HasValue) ? SPGlobal.ServerCulture : new CultureInfo(value.Value, useUserOverride: false));
		Utility.SetThreadCulture(cultureInfo, cultureInfo2);
	}
}
