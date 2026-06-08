using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListFilterValuesPickerUIContextBase
{
	private bool multiValue;

	private bool showEmptyValue;

	public bool MultiValue
	{
		get
		{
			return multiValue;
		}
		set
		{
			multiValue = value;
		}
	}

	public bool ShowEmptyValue
	{
		get
		{
			return showEmptyValue;
		}
		set
		{
			showEmptyValue = value;
		}
	}
}
