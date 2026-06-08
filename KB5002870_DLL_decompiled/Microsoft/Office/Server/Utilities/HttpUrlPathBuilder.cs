using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class HttpUrlPathBuilder
{
	internal interface IOwner
	{
		string AsString { get; set; }

		MonitoredCollection<string> Segments { get; }
	}

	private readonly IOwner owner;

	public string AsString
	{
		get
		{
			return owner.AsString;
		}
		set
		{
			owner.AsString = value;
		}
	}

	public IList<string> Segments => owner.Segments;

	internal HttpUrlPathBuilder(IOwner owner)
	{
		this.owner = owner;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return AsString;
	}
}
