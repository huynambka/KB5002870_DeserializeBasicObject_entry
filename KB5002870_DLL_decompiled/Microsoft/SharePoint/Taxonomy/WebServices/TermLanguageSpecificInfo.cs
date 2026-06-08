using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TermLanguageSpecificInfo
{
	private string lcid;

	private string description;

	private string labels;

	public string Lc
	{
		get
		{
			return lcid;
		}
		set
		{
			lcid = value;
		}
	}

	public string Ds
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public string Ln
	{
		get
		{
			return labels;
		}
		set
		{
			labels = value;
		}
	}
}
