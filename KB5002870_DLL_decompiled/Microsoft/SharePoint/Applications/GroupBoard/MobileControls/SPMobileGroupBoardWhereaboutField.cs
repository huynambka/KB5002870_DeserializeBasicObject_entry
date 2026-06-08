using System;
using System.Collections.Specialized;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class SPMobileGroupBoardWhereaboutField : SPMobileChoiceField
{
	private StringCollection m_whereaboutsChoices;

	protected override StringCollection ChoiceOptionTexts
	{
		get
		{
			if (m_whereaboutsChoices == null)
			{
				m_whereaboutsChoices = new StringCollection();
				GroupBoardUtility.AddDefaultChoices(m_whereaboutsChoices);
				GroupBoardUtility.AddMyWhereaboutsChoices(ListItem, m_whereaboutsChoices);
			}
			return m_whereaboutsChoices;
		}
	}

	protected override MobileControl CreateControlForSimpleView()
	{
		if (Field == null)
		{
			return null;
		}
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString("MobileListItemNoTitle");
		}
		LabelControl.Text = text;
		return LabelControl;
	}
}
