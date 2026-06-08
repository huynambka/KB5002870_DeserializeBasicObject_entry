using System;
using System.Collections.Generic;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPWebPartValidator : PDPValidation
{
	public static PDPWebPartValidator GetInstance(SPListItem pdpItem)
	{
		if (pdpItem == null)
		{
			return null;
		}
		bool flag = false;
		List<string> incompleteItems = new List<string>();
		ISharePointListItem instance = SharePointListItem.GetInstance(pdpItem);
		foreach (WebPart openWebPart in WSSWebPartUtility.GetOpenWebParts<WebPart>(instance))
		{
			if (openWebPart is IPDPWebPartValidation validator)
			{
				flag = true;
				ValidateWebPart(openWebPart.ClientName, validator, incompleteItems);
			}
		}
		if (!flag)
		{
			return null;
		}
		return new PDPWebPartValidator(pdpItem.Name, PDPSharePointItem.GetDisplayName(pdpItem), incompleteItems);
	}

	protected static void ValidateWebPart(string webPartName, IPDPWebPartValidation validator, List<string> incompleteItems)
	{
		try
		{
			if (!validator.IsComplete())
			{
				incompleteItems.AddRange(validator.GetIncompleteItems());
			}
		}
		catch (Exception ex)
		{
			string formatStr = $"An exception occured while validation the web part {webPartName}: {ex.GetStringForULS()}";
			PJUtility.SendTraceTag(1647864115u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, formatStr);
		}
	}

	protected PDPWebPartValidator(string aspName, string pdpTitle, List<string> incompleteItems)
		: base(aspName, pdpTitle)
	{
		foreach (string incompleteItem in incompleteItems)
		{
			AddInvalidItem(incompleteItem);
		}
	}
}
