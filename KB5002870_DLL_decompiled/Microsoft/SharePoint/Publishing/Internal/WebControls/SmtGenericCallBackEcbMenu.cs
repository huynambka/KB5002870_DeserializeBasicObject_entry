using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtGenericCallBackEcbMenu : SmtEcbMenu
{
	internal SmtGenericCallBackEcbMenu(Control namingContainer, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject)
		: base(namingContainer, smtPageControl, treeViewObject)
	{
		((Menu)this).TemplateId = "OLLoadingTemplate";
	}

	protected override void setupTypeSpecificMenu()
	{
		((Menu)this).TokenNamesAndValues.Add("TEMPLATECLIENTID", ((Control)(object)((Menu)this).Template).ClientID);
		((Menu)this).TokenNamesAndValues.Add("MENUCLIENTID", ((Control)(object)this).ClientID);
	}
}
