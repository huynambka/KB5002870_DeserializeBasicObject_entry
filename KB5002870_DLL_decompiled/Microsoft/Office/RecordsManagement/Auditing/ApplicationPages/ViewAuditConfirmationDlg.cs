using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Auditing.ApplicationPages;

public class ViewAuditConfirmationDlg : LayoutsPageBase
{
	private const int ExtentionsPerListItem = 3;

	protected Label Message2;

	protected Label Message4;

	protected BulletedList BlockedExtensions;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!int.TryParse(((Page)this).Request.QueryString["RetentionDays"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			result = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.MaxAuditLogTrimmingRetention;
		}
		Message2.Text = string.Format(CultureInfo.CurrentCulture, Utility.GetResourceString(PolicyResourceManager.Ids.ViewAuditConfirmationDlg_RetentionMsg), new object[1] { result });
		PopulateBlockedExtensions();
	}

	private void PopulateBlockedExtensions()
	{
		StringBuilder stringBuilder = new StringBuilder(30);
		Collection<string> blockedViewAuditFileExtensions = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.BlockedViewAuditFileExtensions;
		if (blockedViewAuditFileExtensions != null)
		{
			int num = 0;
			foreach (string item in blockedViewAuditFileExtensions)
			{
				num++;
				if (num > 1)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(item);
				if (num == 3)
				{
					BlockedExtensions.Items.Add(stringBuilder.ToString().ToUpper(CultureInfo.CurrentCulture));
					num = 0;
					stringBuilder.Clear();
				}
			}
			if (stringBuilder.Length > 0)
			{
				BlockedExtensions.Items.Add(stringBuilder.ToString().ToUpper(CultureInfo.CurrentCulture));
			}
		}
		if (!((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.ListViewAuditEnabled)
		{
			BlockedExtensions.Items.Add(Utility.GetResourceString(PolicyResourceManager.Ids.ViewAuditConfirmationDlg_BlockListsCaption));
		}
		BulletedList blockedExtensions = BlockedExtensions;
		bool visible = (Message4.Visible = BlockedExtensions.Items.Count > 0);
		blockedExtensions.Visible = visible;
	}
}
