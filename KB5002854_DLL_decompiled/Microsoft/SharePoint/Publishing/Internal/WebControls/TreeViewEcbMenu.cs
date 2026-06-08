using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal abstract class TreeViewEcbMenu : Menu
{
	private const string WssObjectId = "ObjectID";

	protected ObjectSerializer treeViewObject;

	protected TreeViewEcbMenu(Control ownerControl, ObjectSerializer treeViewObject)
	{
		this.treeViewObject = treeViewObject;
		((Menu)this).UseMaximumWidth = true;
		((Menu)this).NavigateUrl = "http://foo";
		((Menu)this).InitializeControlIds(ownerControl);
	}

	internal void SetupMenuItems()
	{
		setupCommonMenu();
		setupTypeSpecificMenu();
	}

	protected virtual void setupTypeSpecificMenu()
	{
	}

	private void setupCommonMenu()
	{
		string value = HttpUtility.HtmlEncode(treeViewObject.Id.Replace("'", "\\'"));
		((Menu)this).TokenNamesAndValues.Add("ObjectID", value);
	}
}
