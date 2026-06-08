using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Project.PWA;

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
				string localizedString = PJUtility.GetLocalizedString(base.DisplayName);
				if (localizedString != null)
				{
					base.DisplayNameValue = localizedString;
					_replaced = true;
				}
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
