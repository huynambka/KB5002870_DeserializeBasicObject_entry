using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PickerDialogMaster : MasterPage
{
	protected Button btnOk;

	private string helpKey;

	public Button BtnOk => btnOk;

	public string HelpKey
	{
		get
		{
			return helpKey;
		}
		set
		{
			helpKey = value;
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
	}
}
