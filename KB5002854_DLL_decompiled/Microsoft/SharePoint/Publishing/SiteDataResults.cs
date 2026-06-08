using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SiteDataResults
{
	private DataTable data;

	private bool partial;

	public DataTable Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
		}
	}

	public bool Partial
	{
		get
		{
			return partial;
		}
		set
		{
			partial = value;
		}
	}

	public SiteDataResults(DataTable value, bool isPartial)
	{
		data = value;
		partial = isPartial;
	}
}
