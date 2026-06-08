using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AnalysisServicesFilterValuesPickerContext
{
	private string odcFile;

	private string dimensionName;

	private string hierarchyName;

	private bool encodesSelectionsAsSet;

	public string OdcFile
	{
		get
		{
			return odcFile;
		}
		set
		{
			odcFile = value;
		}
	}

	public string DimensionName
	{
		get
		{
			return dimensionName;
		}
		set
		{
			dimensionName = value;
		}
	}

	public string HierarchyName
	{
		get
		{
			return hierarchyName;
		}
		set
		{
			hierarchyName = value;
		}
	}

	public bool EncodesSelectionsAsSet
	{
		get
		{
			return encodesSelectionsAsSet;
		}
		set
		{
			encodesSelectionsAsSet = value;
		}
	}
}
