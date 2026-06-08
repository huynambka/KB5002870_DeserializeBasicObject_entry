using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPPictureLibrary : SPDocumentLibrary
{
	public override bool UseFormsForDisplay
	{
		get
		{
			object obj = base.Properties["vti_UseFormsForDisplay"];
			if (obj == null)
			{
				return true;
			}
			if ((int)obj != 0)
			{
				return true;
			}
			return false;
		}
	}

	internal SPPictureLibrary(SPListCollection lists, object[,] arrListProps, uint iRow)
		: base(lists, arrListProps, iRow)
	{
	}
}
