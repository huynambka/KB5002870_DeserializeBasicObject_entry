using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class RteDialogPageBase : LayoutsPageBase
{
	private bool m_bUseDivDialog;

	protected override bool AllowAnonymousAccess => true;

	protected bool UseDivDialog => m_bUseDivDialog;

	protected override void InitializeCulture()
	{
		((Page)this).InitializeCulture();
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "LCID");
		if (num.HasValue)
		{
			CultureInfo cultureInfo = new CultureInfo(num.Value);
			SPUtility.SetThreadCulture(cultureInfo, cultureInfo);
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		((LayoutsPageBase)this).OnLoad(args);
		bool? value = SPRequestParameterUtility.GetValue<bool?>(((Page)this).Request, "UseDivDialog");
		if (value.HasValue)
		{
			m_bUseDivDialog = value.Value;
		}
	}
}
