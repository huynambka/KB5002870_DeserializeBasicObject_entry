using System;
using System.Collections.Specialized;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x0200350B RID: 13579
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardWhereaboutField : SPMobileChoiceField
	{
		// Token: 0x1700A2D7 RID: 41687
		// (get) Token: 0x0601FA0C RID: 129548 RVA: 0x00AF8E5C File Offset: 0x00AF705C
		protected override StringCollection ChoiceOptionTexts
		{
			get
			{
				if (this.m_whereaboutsChoices == null)
				{
					this.m_whereaboutsChoices = new StringCollection();
					GroupBoardUtility.AddDefaultChoices(this.m_whereaboutsChoices);
					GroupBoardUtility.AddMyWhereaboutsChoices(this.ListItem, this.m_whereaboutsChoices);
				}
				return this.m_whereaboutsChoices;
			}
		}

		// Token: 0x0601FA0D RID: 129549 RVA: 0x00AF8E94 File Offset: 0x00AF7094
		protected override MobileControl CreateControlForSimpleView()
		{
			if (this.Field == null)
			{
				return null;
			}
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("MobileListItemNoTitle", new object[0]);
			}
			this.LabelControl.Text = text;
			return this.LabelControl;
		}

		// Token: 0x04019E2B RID: 106027
		private StringCollection m_whereaboutsChoices;
	}
}
