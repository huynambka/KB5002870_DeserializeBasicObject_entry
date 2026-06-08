using System;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class LocalizableConnectionConsumerAttribute : ConnectionConsumerAttribute
{
	private bool _replaced;

	public override string DisplayName
	{
		get
		{
			if (!_replaced)
			{
				base.DisplayNameValue = StringResourceManager.GetStringByStringId(base.DisplayName, CultureInfo.CurrentUICulture);
				_replaced = true;
			}
			return base.DisplayName;
		}
	}

	public LocalizableConnectionConsumerAttribute(string locId)
		: base(locId)
	{
	}

	public LocalizableConnectionConsumerAttribute(string locId, string id)
		: base(locId, id)
	{
	}

	public LocalizableConnectionConsumerAttribute(string locId, Type connectionPointType)
		: base(locId, connectionPointType)
	{
	}

	public LocalizableConnectionConsumerAttribute(string locId, string id, Type connectionPointType)
		: base(locId, id, connectionPointType)
	{
	}
}
