using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AttributeUsage(AttributeTargets.Method)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TimelineConnectionProviderAttribute : ConnectionProviderAttribute
{
	internal const string ConnectionProviderLocId = "Timeline_ConnectionConsumer_Label";

	internal const string InterfaceProvider = "ITimelineDataProvider";

	private bool _replaced;

	public override string DisplayName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!_replaced)
			{
				string text = WebPartPageResource.GetString(base.DisplayName);
				if (!string.IsNullOrEmpty(text))
				{
					base.DisplayNameValue = text;
				}
				_replaced = true;
			}
			return base.DisplayName;
		}
	}

	public TimelineConnectionProviderAttribute()
		: base("Timeline_ConnectionConsumer_Label", "ITimelineDataProvider")
	{
		base.AllowsMultipleConnections = false;
	}
}
