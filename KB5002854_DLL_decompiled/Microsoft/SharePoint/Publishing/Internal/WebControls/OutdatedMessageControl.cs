using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class OutdatedMessageControl : FileMessageControl, IPostBackEventHandler
{
	internal const string UpdateMasterPostBackKey = "UpdateMaster";

	private DesignFile pageLayoutDesign;

	internal OutdatedMessageControl(FileMessage fileMessage, DesignFile pageLayoutDesignFile)
		: base(fileMessage)
	{
		pageLayoutDesign = pageLayoutDesignFile;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "UpdateMaster")
		{
			pageLayoutDesign.RefreshMaster();
			Visible = false;
		}
	}

	internal override string GenerateMessage()
	{
		string postBackClientHyperlink = Page.ClientScript.GetPostBackClientHyperlink(this, "UpdateMaster");
		return string.Format(CultureInfo.CurrentCulture, base.GenerateMessage(), new object[1] { postBackClientHyperlink });
	}
}
