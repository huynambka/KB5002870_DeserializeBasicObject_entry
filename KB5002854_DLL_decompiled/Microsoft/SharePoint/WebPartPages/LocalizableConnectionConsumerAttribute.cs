using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AttributeUsage(AttributeTargets.Method)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class LocalizableConnectionConsumerAttribute : ConnectionConsumerAttribute
{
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

	public LocalizableConnectionConsumerAttribute(string displayName)
		: base(displayName)
	{
	}

	public LocalizableConnectionConsumerAttribute(string displayName, string id)
		: base(displayName, id)
	{
	}

	public LocalizableConnectionConsumerAttribute(string displayName, Type connectionPointType)
		: base(displayName, connectionPointType)
	{
	}

	public LocalizableConnectionConsumerAttribute(string displayName, string id, Type connectionPointType)
		: base(displayName, id, connectionPointType)
	{
	}
}
