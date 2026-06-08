using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TSMTReturnObject
{
	private string error = string.Empty;

	private object content;

	private object otherData;

	public string Error
	{
		get
		{
			return error;
		}
		set
		{
			error = value;
		}
	}

	public object Content
	{
		get
		{
			return content;
		}
		set
		{
			content = value;
		}
	}

	public object OtherData
	{
		get
		{
			return otherData;
		}
		set
		{
			otherData = value;
		}
	}

	public object PinData { get; set; }

	public object NewKeywordId { get; set; }
}
