using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class SPConnectionConsumerAttribute : ConnectionConsumerAttribute
{
	private bool _replaced;

	public override string DisplayName
	{
		get
		{
			if (!_replaced)
			{
				base.DisplayNameValue = WebPartPageResource.GetString(base.DisplayName);
				_replaced = true;
			}
			return base.DisplayName;
		}
	}

	public SPConnectionConsumerAttribute(string locId)
		: base(locId)
	{
	}

	public SPConnectionConsumerAttribute(string locId, string id)
		: base(locId, id)
	{
	}

	public SPConnectionConsumerAttribute(string locId, Type connectionPointType)
		: base(locId, connectionPointType)
	{
	}

	public SPConnectionConsumerAttribute(string locId, string id, Type connectionPointType)
		: base(locId, id, connectionPointType)
	{
	}
}
