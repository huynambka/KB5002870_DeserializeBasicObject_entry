using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class LocalizableConnectionProviderAttribute : ConnectionProviderAttribute
{
	private bool replaced;

	public override string DisplayName
	{
		get
		{
			if (!replaced)
			{
				base.DisplayNameValue = StringResourceManager.GetString(base.DisplayNameValue);
				replaced = true;
			}
			return base.DisplayName;
		}
	}

	public LocalizableConnectionProviderAttribute(string displayNameResourceId)
		: base(displayNameResourceId)
	{
	}

	public LocalizableConnectionProviderAttribute(string displayNameResourceId, string id)
		: base(displayNameResourceId, id)
	{
	}

	public LocalizableConnectionProviderAttribute(string displayNameResourceId, Type connectionPointType)
		: base(displayNameResourceId, connectionPointType)
	{
	}

	public LocalizableConnectionProviderAttribute(string displayNameResourceId, string id, Type connectionPointType)
		: base(displayNameResourceId, id, connectionPointType)
	{
	}
}
