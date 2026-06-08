using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class LocalizableConnectionProviderAttribute : ConnectionProviderAttribute
{
	private bool _isLocalizedDisplayNameLoaded;

	public override string DisplayName
	{
		get
		{
			if (!_isLocalizedDisplayNameLoaded)
			{
				base.DisplayNameValue = InternalHelper.GetString(base.DisplayName);
				_isLocalizedDisplayNameLoaded = true;
			}
			return base.DisplayName;
		}
	}

	public LocalizableConnectionProviderAttribute(string resourceId)
		: base(resourceId)
	{
	}

	public LocalizableConnectionProviderAttribute(string resourceId, string id)
		: base(resourceId, id)
	{
	}

	public LocalizableConnectionProviderAttribute(string resourceId, Type connectionPointType)
		: base(resourceId, connectionPointType)
	{
	}

	public LocalizableConnectionProviderAttribute(string resourceId, string id, Type connectionPointType)
		: base(resourceId, id, connectionPointType)
	{
	}
}
