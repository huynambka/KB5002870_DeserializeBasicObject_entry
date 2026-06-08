using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Project.Server.Library;

internal class WSSWebPartUtility
{
	protected static ISharePointWebPartUtility webPartUtility = SharePointWebPartUtility.GetInstance();

	internal static ISharePointWebPartUtility UtilityMethods => webPartUtility;

	public static IEnumerable<T> GetOpenWebParts<T>(ISharePointListItem sharePointList) where T : WebPart
	{
		List<T> list = new List<T>();
		foreach (WebPart item2 in sharePointList.WebPartList())
		{
			if (UtilityMethods.IsWebPartOpenInWSS(item2) && item2 is T item)
			{
				list.Add(item);
			}
		}
		return list;
	}
}
