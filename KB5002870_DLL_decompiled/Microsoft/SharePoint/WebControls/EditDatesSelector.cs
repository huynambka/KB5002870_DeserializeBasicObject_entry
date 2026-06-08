using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class EditDatesSelector : PlaceHolder
{
	private bool m_renderInEditDatesMode;

	public bool RenderInEditDatesMode
	{
		get
		{
			return m_renderInEditDatesMode;
		}
		set
		{
			m_renderInEditDatesMode = value;
			SetVisibility();
		}
	}

	private void SetVisibility()
	{
		Visible = (SPRequestParameterUtility.QueryStringEquals(Context.Request, "EditDates", "1", StringComparison.OrdinalIgnoreCase) ? RenderInEditDatesMode : (!RenderInEditDatesMode));
	}

	public EditDatesSelector()
	{
		SetVisibility();
	}
}
