using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.Office.Project.PWA;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class LocalizableConnectionProviderAttribute : ConnectionProviderAttribute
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

	public LocalizableConnectionProviderAttribute(string locId)
		: base(locId)
	{
	}

	public LocalizableConnectionProviderAttribute(string locId, string id)
		: base(locId, id)
	{
	}

	public LocalizableConnectionProviderAttribute(string locId, string id, Type connectionPointType)
		: base(locId, id, connectionPointType)
	{
	}
}
