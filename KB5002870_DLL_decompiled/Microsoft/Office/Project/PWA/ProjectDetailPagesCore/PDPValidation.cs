using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPValidation
{
	private string name;

	private string title;

	private List<string> invalidItems;

	public bool PageHasValidationErrors => 0 != invalidItems.Count;

	protected static T[] GetWebParts<T>(SPListItem pdpItem) where T : WebPart
	{
		List<T> list = new List<T>();
		ISharePointListItem instance = SharePointListItem.GetInstance(pdpItem);
		foreach (T openWebPart in WSSWebPartUtility.GetOpenWebParts<T>(instance))
		{
			list.Add(openWebPart);
		}
		return list.ToArray();
	}

	protected PDPValidation(string aspName, string pdpTitle)
	{
		name = aspName;
		title = pdpTitle;
		invalidItems = new List<string>();
	}

	protected void AddInvalidItem(string itemName)
	{
		invalidItems.Add(itemName);
	}

	public IValidationPage GetValidationErrors()
	{
		if (PageHasValidationErrors)
		{
			return new ValidationPage(name, title, invalidItems.ToArray());
		}
		return null;
	}
}
