using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class LicenseValidityInfo
{
	internal SPAppLicense LicenseResponse { get; private set; }

	internal int StatusCode { get; private set; }

	private LicenseValidityInfo()
	{
	}

	internal static LicenseValidityInfo TryGetLicenseValidityInfo(XElement assetElement, string triggeringOperation)
	{
		string text = "AppInstallInfoQuery15";
		ULS.SendTraceTag(1622740u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, triggeringOperation + "The following asset element is returned by {0} web service: {1}", text, assetElement.ToString(SaveOptions.DisableFormatting));
		IEnumerable<string> enumerable = LicenseRenewalServiceProtocolConstants.RequiredAttributesInAssetElement.Where((string attribute) => !(from attr in assetElement.Attributes()
			select attr.Name.LocalName).Contains(attribute));
		if (enumerable.Count() > 0)
		{
			ULS.SendTraceTag(1414150u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The following attributes are missing from an asset element in the responsereturned by {0} web service: {1}. These attributes were required", text, string.Join(", ", enumerable));
			return null;
		}
		LicenseValidityInfo licenseValidityInfo = new LicenseValidityInfo();
		string text2 = null;
		try
		{
			text2 = assetElement.Attribute(OfficeProxy.OfficeNamespace + "status").Value;
			if (text2 == null)
			{
				ULS.SendTraceTag(1622741u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code returned by {0} web service is null", text);
				return null;
			}
			licenseValidityInfo.StatusCode = Convert.ToInt32(text2, CultureInfo.InvariantCulture);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1414151u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code returned by {0} web service ('{1}')cannot be parsed into an integer: {2}", text, text2, ex.Message);
			return null;
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(1414152u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code returned by {0} web service ('{1}')is too large to fit into a signed 32-bit integer", text, text2);
			return null;
		}
		if (!Enum.IsDefined(typeof(RequestStatus), licenseValidityInfo.StatusCode))
		{
			ULS.SendTraceTag(1414153u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + "The status code {0}, returned by {1} web service is not identifiable.", licenseValidityInfo.StatusCode, text);
			return null;
		}
		try
		{
			licenseValidityInfo.LicenseResponse = SPAppLicense.CreateAppLicenseFromEntitlementToken(HttpUtility.HtmlDecode(assetElement.Attribute(OfficeProxy.OfficeNamespace + "etok").Value), assetElement.Attribute(OfficeProxy.OfficeNamespace + "cm").Value, assetElement.Attribute(OfficeProxy.OfficeNamespace + "pm").Value);
			return licenseValidityInfo;
		}
		catch (ArgumentException ex3)
		{
			string value = assetElement.Attribute(OfficeProxy.OfficeNamespace + "assetid").Value;
			string text3 = ((value == null) ? ("A license returned by " + text + " web service is malformed somehow and the license information cannot be extracted out of it completely: ") : ("A license with the asset ID " + value + " returned by " + text + " web service is malformed somehow and the license information cannot be extracted out of it completely: "));
			text3 += ex3.Message;
			ULS.SendTraceTag(1414154u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, triggeringOperation + text3);
			return null;
		}
	}
}
