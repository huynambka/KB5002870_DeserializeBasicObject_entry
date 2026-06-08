using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ZoomBuilderPage : LayoutsPageBase
{
	private bool m_bUseDivDialog;

	protected override bool AllowAnonymousAccess => true;

	protected bool UseDivDialog => m_bUseDivDialog;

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
