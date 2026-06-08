using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class TenantAdminAppLicensingSpecificLicensePageBase : TenantAdminPageBase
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
				licenseManager = new SPAppLicenseManager(((UnsecuredLayoutsPageBase)this).Web);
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
		return SPRequestParameterUtility.TryGetValue<Guid>(((Page)(object)this).Request, parameterName);
	}
}
