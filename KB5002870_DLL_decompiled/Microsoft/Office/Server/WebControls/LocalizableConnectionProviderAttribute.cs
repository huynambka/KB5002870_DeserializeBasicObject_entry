using System;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.Office.Server.WebControls;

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
				base.DisplayNameValue = StringResourceManager.GetStringWithCultureInfo(base.DisplayName, CultureInfo.CurrentUICulture);
				_replaced = true;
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

	public LocalizableConnectionProviderAttribute(string locId, Type connectionPointType)
		: base(locId, connectionPointType)
	{
	}

	public LocalizableConnectionProviderAttribute(string locId, string id, Type connectionPointType)
		: base(locId, id, connectionPointType)
	{
	}
}
