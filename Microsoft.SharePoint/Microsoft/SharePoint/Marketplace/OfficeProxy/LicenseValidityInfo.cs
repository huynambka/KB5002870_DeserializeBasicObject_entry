using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CC6 RID: 7366
	internal class LicenseValidityInfo
	{
		// Token: 0x170058C3 RID: 22723
		// (get) Token: 0x06012414 RID: 74772 RVA: 0x007029D8 File Offset: 0x00700BD8
		// (set) Token: 0x06012415 RID: 74773 RVA: 0x007029E0 File Offset: 0x00700BE0
		internal SPAppLicense LicenseResponse { get; private set; }

		// Token: 0x170058C4 RID: 22724
		// (get) Token: 0x06012416 RID: 74774 RVA: 0x007029E9 File Offset: 0x00700BE9
		// (set) Token: 0x06012417 RID: 74775 RVA: 0x007029F1 File Offset: 0x00700BF1
		internal int StatusCode { get; private set; }

		// Token: 0x06012418 RID: 74776 RVA: 0x007029FA File Offset: 0x00700BFA
		private LicenseValidityInfo()
		{
		}

		// Token: 0x06012419 RID: 74777 RVA: 0x00702A50 File Offset: 0x00700C50
		internal static LicenseValidityInfo TryGetLicenseValidityInfo(XElement assetElement, string triggeringOperation)
		{
			string text = "AppInstallInfoQuery15";
			ULS.SendTraceTag(1622740U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, triggeringOperation + "The following asset element is returned by {0} web service: {1}", new object[]
			{
				text,
				assetElement.ToString(SaveOptions.DisableFormatting)
			});
			IEnumerable<string> enumerable = LicenseRenewalServiceProtocolConstants.RequiredAttributesInAssetElement.Where<string>((string attribute) => !(from attr in assetElement.Attributes()
				select attr.Name.LocalName).Contains(attribute));
			if (enumerable.Count<string>() > 0)
			{
				ULS.SendTraceTag(1414150U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The following attributes are missing from an asset element in the responsereturned by {0} web service: {1}. These attributes were required", new object[]
				{
					text,
					string.Join(", ", enumerable)
				});
				return null;
			}
			LicenseValidityInfo licenseValidityInfo = new LicenseValidityInfo();
			string text2 = null;
			try
			{
				text2 = assetElement.Attribute(OfficeProxy.OfficeNamespace + "status").Value;
				if (text2 == null)
				{
					ULS.SendTraceTag(1622741U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code returned by {0} web service is null", new object[] { text });
					return null;
				}
				licenseValidityInfo.StatusCode = Convert.ToInt32(text2, CultureInfo.InvariantCulture);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(1414151U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code returned by {0} web service ('{1}')cannot be parsed into an integer: {2}", new object[] { text, text2, ex.Message });
				return null;
			}
			catch (OverflowException)
			{
				ULS.SendTraceTag(1414152U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code returned by {0} web service ('{1}')is too large to fit into a signed 32-bit integer", new object[] { text, text2 });
				return null;
			}
			if (!Enum.IsDefined(typeof(RequestStatus), licenseValidityInfo.StatusCode))
			{
				ULS.SendTraceTag(1414153U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code {0}, returned by {1} web service is not identifiable.", new object[] { licenseValidityInfo.StatusCode, text });
				return null;
			}
			try
			{
				licenseValidityInfo.LicenseResponse = SPAppLicense.CreateAppLicenseFromEntitlementToken(HttpUtility.HtmlDecode(assetElement.Attribute(OfficeProxy.OfficeNamespace + "etok").Value), assetElement.Attribute(OfficeProxy.OfficeNamespace + "cm").Value, assetElement.Attribute(OfficeProxy.OfficeNamespace + "pm").Value, null);
			}
			catch (ArgumentException ex2)
			{
				string value = assetElement.Attribute(OfficeProxy.OfficeNamespace + "assetid").Value;
				string text3;
				if (value != null)
				{
					text3 = string.Concat(new string[] { "A license with the asset ID ", value, " returned by ", text, " web service is malformed somehow and the license information cannot be extracted out of it completely: " });
				}
				else
				{
					text3 = "A license returned by " + text + " web service is malformed somehow and the license information cannot be extracted out of it completely: ";
				}
				text3 += ex2.Message;
				ULS.SendTraceTag(1414154U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + text3);
				return null;
			}
			return licenseValidityInfo;
		}
	}
}
