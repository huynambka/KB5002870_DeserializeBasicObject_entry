using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DialogAdminPageBase : GlobalAdminPageBase
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.IsPopUI && Page.Master.FindControl("PlaceHolderMain") is ContentPlaceHolder contentPlaceHolder)
		{
			if (contentPlaceHolder.FindControl("DlgOkay") is Button button)
			{
				button.Visible = true;
			}
			Control control = contentPlaceHolder.FindControl("idWebApplicationSelectorSection");
			InputFormSection val = (InputFormSection)(object)((control is InputFormSection) ? control : null);
			if (val != null)
			{
				((Control)(object)val).Visible = false;
			}
		}
	}

	protected void EndOperation(SPLongOperation longOperation, string strProposedRedirect, SPRedirectFlags rgfRedirect, HttpContext context, string query)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (longOperation == null)
		{
			throw new ArgumentNullException("longOperation");
		}
		if (strProposedRedirect == null)
		{
			throw new ArgumentNullException("strProposedRedirect");
		}
		if (base.IsPopUI)
		{
			longOperation.End(SPUtility.AppendDialogToUrl(strProposedRedirect), rgfRedirect, context, query);
		}
		else
		{
			longOperation.End(strProposedRedirect, rgfRedirect, context, query);
		}
	}

	protected void EndOperation(int ret)
	{
		if (base.IsPopUI)
		{
			Page.Response.Clear();
			Page.Response.Write(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose({0}, null);</script>", new object[1] { ret }));
			Page.Response.End();
		}
		else
		{
			RedirectOnOK();
		}
	}

	protected void EndOperation()
	{
		EndOperation(1);
	}
}
