using System;

namespace Microsoft.SharePoint.Portal.Administration;

internal sealed class SkuUpgradeJobException : ApplicationException
{
	internal SkuUpgradeJobException()
	{
	}

	internal SkuUpgradeJobException(string message)
		: base(message)
	{
	}
}
