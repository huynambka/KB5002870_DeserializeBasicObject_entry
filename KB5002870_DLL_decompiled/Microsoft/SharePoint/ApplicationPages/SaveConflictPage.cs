using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SaveConflictPage : LayoutsPageBase
{
	protected EncodedLiteral LblConflict;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "UserId")))
		{
			throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "UserId" }));
		}
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)this).Request, "UserId");
		if (!num.HasValue)
		{
			throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "UserId" }));
		}
		if (num.Value <= 0)
		{
			return;
		}
		SPUser byIDNoThrow = ((UnsecuredLayoutsPageBase)this).Web.SiteUsers.GetByIDNoThrow(num.Value);
		if (byIDNoThrow != null)
		{
			string text = ((SPPrincipal)byIDNoThrow).Name;
			if (string.IsNullOrEmpty(text))
			{
				text = ((SPPrincipal)byIDNoThrow).LoginName;
			}
			((Literal)(object)LblConflict).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("wikisaveconflict_conflictuser", new object[1] { text });
		}
	}
}
