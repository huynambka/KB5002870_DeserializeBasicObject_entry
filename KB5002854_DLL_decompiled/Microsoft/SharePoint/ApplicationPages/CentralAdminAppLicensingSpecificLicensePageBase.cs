using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class CentralAdminAppLicensingSpecificLicensePageBase : GlobalAdminPageBase
{
	private const string ProductIdParameterName = "ProductId";

	private SPAppLicenseManager licenseManager;

	private Guid productId = Guid.Empty;

	internal SPAppLicenseManager LicenseManager
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (licenseManager == null)
			{
				licenseManager = new SPAppLicenseManager(base.Web);
			}
			return licenseManager;
		}
	}

	internal Guid ProductId
	{
		get
		{
			if (productId == Guid.Empty)
			{
				productId = GetGuidQueryParameter("ProductId");
			}
			return productId;
		}
	}

	protected Guid GetGuidQueryParameter(string parameterName)
	{
		return SPRequestParameterUtility.TryGetValue<Guid>(base.Request, parameterName);
	}
}
