using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class RteDialogMaster : MasterPage
{
	private bool m_bUseDivDialog;

	public bool UseDivDialog => m_bUseDivDialog;

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		bool? value = SPRequestParameterUtility.GetValue<bool?>(base.Request, "UseDivDialog");
		if (value.HasValue)
		{
			m_bUseDivDialog = value.Value;
		}
	}
}
