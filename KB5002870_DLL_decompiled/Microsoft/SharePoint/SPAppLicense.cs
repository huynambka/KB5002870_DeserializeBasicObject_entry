using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppLicense", ServerTypeId = "{D3425BF9-FE82-4957-AFDA-5FBD21DABB85}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.All)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPAppLicense
{
	private delegate object EntitlementFieldConversionDelegate(string attributeValue, string fieldName, string localizedFieldName);

	private const string TokenXPath = "./t";

	private const string AssetIdAttributeName = "aid";

	private const string ProductIdAttributeName = "pid";

	private const string PurchaserIdAttributeName = "cid";

	private const string DeploymentIdAttributeName = "did";

	private const string MaxUserCountAttributeName = "ts";

	private const string SiteLicenseAttributeName = "sl";

	private const string LicenseTypeAttributeName = "et";

	private const string LicenseAcquisitionDateAttributeName = "ad";

	private const string TokenExpiryDateAttributeName = "te";

	private const string ExpirationDateAttributeName = "ed";

	private const string TestLicenseAttributeName = "test";

	private const string SubscriptionStatusAttributeName = "ss";

	private const string Free = "Free";

	private const string Paid = "Paid";

	private const string Trial = "Trial";

	private const string None = "None";

	private const double DateComparisonDifferenceToleranceInMilliseconds = 5.0;

	private string purchaserIdentity;

	private string assetId;

	private string contentMarket;

	private string billingMarket;

	protected Guid tenantId;

	protected Guid productId;

	internal Guid TenantId
	{
		get
		{
			return tenantId;
		}
		private set
		{
			tenantId = value;
		}
	}

	internal Guid LicenseId { get; private set; }

	internal Guid ProductId
	{
		get
		{
			return productId;
		}
		private set
		{
			productId = value;
		}
	}

	internal OfficeMarketplaceLicenseType OmexLicenseType { get; private set; }

	internal SPAppLicenseType LicenseType { get; private set; }

	internal int LicenseTypeRank => LicenseType switch
	{
		SPAppLicenseType.FullAllUsers => 1, 
		SPAppLicenseType.FullMultiUser => 2, 
		SPAppLicenseType.TrialAllUsers => 3, 
		SPAppLicenseType.TrialMultiUser => 4, 
		_ => 1000, 
	};

	internal int OmexLicenseTypeRank => OmexLicenseType switch
	{
		OfficeMarketplaceLicenseType.Paid => 1, 
		OfficeMarketplaceLicenseType.Free => 2, 
		OfficeMarketplaceLicenseType.Trial => 3, 
		_ => 1000, 
	};

	internal int MaxUserCount { get; private set; }

	internal int CurrentUserCount { get; private set; }

	internal string PurchaserIdentity
	{
		get
		{
			return purchaserIdentity;
		}
		private set
		{
			if (value == null)
			{
				purchaserIdentity = null;
			}
			else
			{
				purchaserIdentity = value.ToUpperInvariant();
			}
		}
	}

	internal DateTime ExpirationDate { get; private set; }

	internal string AssetId
	{
		get
		{
			return assetId;
		}
		private set
		{
			if (value == null)
			{
				assetId = null;
			}
			else
			{
				assetId = value.ToUpperInvariant();
			}
		}
	}

	internal Guid DeploymentId { get; private set; }

	internal bool IsLicenseExpired { get; private set; }

	internal bool IsTokenExpired { get; private set; }

	internal bool IsUnlimitedTime => ExpirationDate == DateTime.MaxValue;

	internal int RemainingDays { get; private set; }

	internal DateTime LicenseAcquisitionDate { get; private set; }

	internal DateTime TokenExpiryDate { get; private set; }

	internal string ContentMarket
	{
		get
		{
			return contentMarket;
		}
		private set
		{
			if (value == null)
			{
				contentMarket = null;
			}
			else
			{
				contentMarket = value;
			}
		}
	}

	internal string BillingMarket
	{
		get
		{
			return billingMarket;
		}
		private set
		{
			if (value == null)
			{
				billingMarket = null;
			}
			else
			{
				billingMarket = value;
			}
		}
	}

	internal bool IsTestLicense { get; private set; }

	internal SPAppLicenseKey UniqueKey => new SPAppLicenseKey(ProductId, DeploymentId, PurchaserIdentity);

	internal AppSubscriptionStatus SubscriptionStatus { get; private set; }

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.All)]
	public string RawXMLLicenseToken { get; private set; }

	internal SPAppLicense(Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, OfficeMarketplaceLicenseType omexLicenseType, string assetId, string contentMarket, string billingMarket, bool isTestLicense, bool isTokenExpired, int remainingDays, bool isLicenseExpired, string rawXMLEntitlementToken)
	{
		LicenseId = licenseId;
		TenantId = tenantId;
		ProductId = productId;
		PurchaserIdentity = purchaserIdentity;
		LicenseType = licenseType;
		MaxUserCount = maxUserCount;
		CurrentUserCount = currentUserCount;
		ExpirationDate = expirationDate;
		OmexLicenseType = omexLicenseType;
		AssetId = assetId;
		IsTestLicense = isTestLicense;
		IsTokenExpired = isTokenExpired;
		RemainingDays = remainingDays;
		IsLicenseExpired = isLicenseExpired;
		RawXMLLicenseToken = rawXMLEntitlementToken;
		ParseAdditionalTokenParams();
		SetMarkets(contentMarket, billingMarket);
	}

	internal SPAppLicense(Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, string assetId, Guid deploymentId, DateTime licenseAcquisitionDate, DateTime tokenExpiryDate, string contentMarket, string billingMarket, string rawXMLEntitlementToken, bool isTokenExpired, bool isLicenseExpired, OfficeMarketplaceLicenseType omexLicenseType, bool isTestLicense, int remainingDays)
	{
		LicenseId = licenseId;
		TenantId = tenantId;
		ProductId = productId;
		PurchaserIdentity = purchaserIdentity;
		LicenseType = licenseType;
		MaxUserCount = maxUserCount;
		CurrentUserCount = currentUserCount;
		ExpirationDate = expirationDate;
		AssetId = assetId;
		DeploymentId = deploymentId;
		LicenseAcquisitionDate = licenseAcquisitionDate;
		TokenExpiryDate = tokenExpiryDate;
		RawXMLLicenseToken = rawXMLEntitlementToken;
		IsLicenseExpired = isLicenseExpired;
		IsTokenExpired = isTokenExpired;
		OmexLicenseType = omexLicenseType;
		IsTestLicense = isTestLicense;
		RemainingDays = remainingDays;
		ParseAdditionalTokenParams();
		SetMarkets(contentMarket, billingMarket);
	}

	private SPAppLicense(string rawXMLEntitlementToken, string contentMarket, string billingMarket, XElement tokenElement = null)
	{
		SetMarkets(contentMarket, billingMarket);
		RawXMLLicenseToken = rawXMLEntitlementToken;
		XElement token;
		if (tokenElement == null)
		{
			token = ExtractTokenElementFromXML(ParseAppLicenseToken(rawXMLEntitlementToken));
		}
		else
		{
			token = tokenElement;
		}
		string[] source = new string[8] { "aid", "pid", "cid", "did", "ts", "et", "ad", "te" };
		IEnumerable<string> source2 = source.Where((string attribute) => !(from attr in token.Attributes()
			select attr.Name.ToString()).Contains(attribute));
		if (source2.Count() > 0)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementAttributesMissingFromToken"), "rawXMLEntitlementToken");
		}
		AssetId = token.Attribute("aid").Value;
		ProductId = (Guid)ExtractEntitlementField(token, "Product ID", "EntitlementTokenFieldProductId", "pid", ConvertToGuid);
		PurchaserIdentity = token.Attribute("cid").Value;
		DeploymentId = (Guid)ExtractEntitlementField(token, "Deployment ID", "EntitlementTokenFieldDeploymentId", "did", ConvertToGuid);
		bool flag = token.Attribute("sl") != null && (bool)ExtractEntitlementField(token, "Site license", "EntitlementTokenFieldSiteLicense", "sl", ConvertToBoolean);
		if (token.Attribute("test") != null)
		{
			IsTestLicense = (bool)ExtractEntitlementField(token, "Test license", "EntitlementTokenFieldTestLicense", "test", ConvertToBoolean);
		}
		else
		{
			IsTestLicense = false;
		}
		uint num = (uint)ExtractEntitlementField(token, "Total seats", "EntitlementTokenFieldTotalSeats", "ts", ConvertToUInt);
		MaxUserCount = (flag ? (-1) : ((int)num));
		string value = token.Attribute("et").Value;
		if (value == null)
		{
			NullAttributeValueAction("License type", "EntitlementTokenEntitlementType");
		}
		switch (value)
		{
		case "Free":
			OmexLicenseType = OfficeMarketplaceLicenseType.Free;
			LicenseType = SPAppLicenseType.FullAllUsers;
			break;
		case "Paid":
			OmexLicenseType = OfficeMarketplaceLicenseType.Paid;
			if (MaxUserCount == -1)
			{
				LicenseType = SPAppLicenseType.FullAllUsers;
			}
			else
			{
				LicenseType = SPAppLicenseType.FullMultiUser;
			}
			break;
		case "Trial":
			OmexLicenseType = OfficeMarketplaceLicenseType.Trial;
			if (MaxUserCount == -1)
			{
				LicenseType = SPAppLicenseType.TrialAllUsers;
			}
			else
			{
				LicenseType = SPAppLicenseType.TrialMultiUser;
			}
			break;
		default:
			ULS.SendTraceTag(1343699u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "License type field in the license token is invalid");
			throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementEntitlementFieldOutOfBounds", "EntitlementTokenEntitlementType"));
		}
		LicenseAcquisitionDate = (DateTime)ExtractEntitlementField(token, "License acquisition date", "EntitlementTokenFieldEntitlementAcquisitionDate", "ad", ConvertToDateTime);
		if (token.Attribute("ed") == null)
		{
			ExpirationDate = DateTime.MaxValue;
		}
		else
		{
			ExpirationDate = (DateTime)ExtractEntitlementField(token, "License expiry date", "EntitlementTokenFieldEntitlementExpiryDate", "ed", ConvertToDateTime);
		}
		TokenExpiryDate = (DateTime)ExtractEntitlementField(token, "Token expiry date", "EntitlementTokenFieldTokenExpiryDate", "te", ConvertToDateTime);
		ParseAdditionalTokenParams();
	}

	private void SetMarkets(string newContentMarket, string newBillingMarket)
	{
		try
		{
			if (!string.IsNullOrEmpty(newBillingMarket))
			{
				BillingMarket = new RegionInfo(newBillingMarket).Name;
			}
			else
			{
				BillingMarket = newBillingMarket;
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(3547736u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Unsupported billing market: {0}", newBillingMarket);
			throw;
		}
		try
		{
			if (!string.IsNullOrEmpty(newContentMarket))
			{
				ContentMarket = new CultureInfo(newContentMarket).Name;
			}
			else
			{
				ContentMarket = newContentMarket;
			}
		}
		catch (CultureNotFoundException)
		{
			ULS.SendTraceTag(3547737u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Unsupported content market: {0}", newContentMarket);
			throw;
		}
	}

	private static object ExtractEntitlementField(XElement token, string fieldName, string localizedFieldName, string attributeName, EntitlementFieldConversionDelegate convert)
	{
		string value = token.Attribute(attributeName).Value;
		if (value == null)
		{
			NullAttributeValueAction(fieldName, localizedFieldName);
		}
		return convert(value, fieldName, localizedFieldName);
	}

	private static void NullAttributeValueAction(string fieldName, string localizedFieldName)
	{
		ExceptionAction(localizedFieldName, string.Format(CultureInfo.InvariantCulture, "{0} field in the license token is null", new object[1] { fieldName }), "AppManagementMissingEntitlementField");
	}

	private static void ExceptionAction(string localizedFieldName, string traceMessage, string localizedExceptionMessage, Exception innerException = null)
	{
		ULS.SendTraceTag(1343700u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, traceMessage);
		if (innerException == null)
		{
			throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, localizedExceptionMessage, localizedFieldName));
		}
		throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, localizedExceptionMessage, localizedFieldName), innerException);
	}

	private static object ConvertToGuid(string attributeValue, string fieldName, string localizedFieldName)
	{
		Guid guid = default(Guid);
		try
		{
			guid = XmlConvert.ToGuid(attributeValue);
		}
		catch (FormatException innerException)
		{
			ExceptionAction(localizedFieldName, localizedExceptionMessage: "AppManagementMalformedEntitlementField", traceMessage: string.Format(CultureInfo.InvariantCulture, "{0} field in the license token cannot be parsed into a GUID", new object[1] { fieldName }), innerException: innerException);
		}
		return guid;
	}

	private static object ConvertToBoolean(string attributeValue, string fieldName, string localizedFieldName)
	{
		bool flag = false;
		try
		{
			flag = XmlConvert.ToBoolean(attributeValue);
		}
		catch (FormatException innerException)
		{
			ExceptionAction(localizedFieldName, localizedExceptionMessage: "AppManagementMalformedEntitlementField", traceMessage: string.Format(CultureInfo.InvariantCulture, "{0} field in the license token does not represent a Boolean value", new object[1] { fieldName }), innerException: innerException);
		}
		return flag;
	}

	private static object ConvertToUInt(string attributeValue, string fieldName, string localizedFieldName)
	{
		uint num = 0u;
		try
		{
			num = Convert.ToUInt32(attributeValue, CultureInfo.InvariantCulture);
		}
		catch (FormatException innerException)
		{
			ExceptionAction(localizedFieldName, localizedExceptionMessage: "AppManagementMalformedEntitlementField", traceMessage: string.Format(CultureInfo.InvariantCulture, "{0} field in the license token does not represent an unsigned integer value", new object[1] { fieldName }), innerException: innerException);
		}
		catch (OverflowException)
		{
			ExceptionAction(localizedFieldName, localizedExceptionMessage: "AppManagementEntitlementFieldOutOfBounds", traceMessage: string.Format(CultureInfo.InvariantCulture, "{0} field in the license token is out of bounds of unsigned integer type", new object[1] { fieldName }));
		}
		return num;
	}

	private static object ConvertToDateTime(string attributeValue, string fieldName, string localizedFieldName)
	{
		DateTime dateTime = default(DateTime);
		try
		{
			dateTime = XmlConvert.ToDateTime(attributeValue, XmlDateTimeSerializationMode.Utc);
		}
		catch (FormatException innerException)
		{
			ExceptionAction(localizedFieldName, localizedExceptionMessage: "AppManagementMalformedEntitlementField", traceMessage: string.Format(CultureInfo.InvariantCulture, "{0} field in the license token is empty or does not represent a valid datetime value", new object[1] { fieldName }), innerException: innerException);
		}
		return dateTime;
	}

	private void ParseAdditionalTokenParams()
	{
		XElement xElement = (string.IsNullOrEmpty(RawXMLLicenseToken) ? null : ExtractTokenElementFromXML(ParseAppLicenseToken(RawXMLLicenseToken)));
		if (OfficeMarketplaceLicenseType.Paid == OmexLicenseType && DateTime.MaxValue != ExpirationDate)
		{
			XAttribute xAttribute = xElement?.Attribute("ss");
			string value = ((xAttribute != null) ? xAttribute.Value : AppSubscriptionStatus.Active.ToString());
			if (Enum.TryParse<AppSubscriptionStatus>(value, out var result))
			{
				SubscriptionStatus = result;
			}
			else
			{
				ULS.SendTraceTag(3549407u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The subscription status field of a subscription license was not parsable into a 'AppSubscriptionStatus' enum. Defaulting to Active");
				SubscriptionStatus = AppSubscriptionStatus.Active;
			}
			if (SubscriptionStatus == AppSubscriptionStatus.NotSubscription)
			{
				ULS.SendTraceTag(3549408u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The subscription status field of a subscription license was set to 'NotSubscription'. Defaulting to Active");
				SubscriptionStatus = AppSubscriptionStatus.Active;
			}
		}
		else
		{
			SubscriptionStatus = AppSubscriptionStatus.NotSubscription;
		}
	}

	internal SPAppLicense UpdateTokenOrientedProperties(SPAppLicense licenseCreatedFromToken, bool skipBillingMarketIfNullOrEmpty = false)
	{
		LicenseType = licenseCreatedFromToken.LicenseType;
		MaxUserCount = licenseCreatedFromToken.MaxUserCount;
		ExpirationDate = licenseCreatedFromToken.ExpirationDate;
		AssetId = licenseCreatedFromToken.AssetId;
		LicenseAcquisitionDate = licenseCreatedFromToken.LicenseAcquisitionDate;
		TokenExpiryDate = licenseCreatedFromToken.TokenExpiryDate;
		ContentMarket = licenseCreatedFromToken.ContentMarket;
		if (!skipBillingMarketIfNullOrEmpty || !string.IsNullOrEmpty(licenseCreatedFromToken.BillingMarket))
		{
			BillingMarket = licenseCreatedFromToken.BillingMarket;
		}
		RawXMLLicenseToken = licenseCreatedFromToken.RawXMLLicenseToken;
		return this;
	}

	internal static SPAppLicense CreateAppLicenseFromEntitlementToken(string rawXMLEntitlementToken, string contentMarket = null, string billingMarket = null, XElement tokenElement = null)
	{
		return new SPAppLicense(rawXMLEntitlementToken, contentMarket, billingMarket, tokenElement);
	}

	internal static XElement ParseAppLicenseToken(string rawXMLEntitlementToken)
	{
		if (string.IsNullOrEmpty(rawXMLEntitlementToken) || rawXMLEntitlementToken.Length > 512)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementMalformedEntitlementToken"), "rawXMLEntitlementToken");
		}
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
			xmlReaderSettings.XmlResolver = xmlResolver;
			return XElement.Load(XmlReader.Create(new StringReader(rawXMLEntitlementToken), xmlReaderSettings));
		}
		catch (XmlException innerException)
		{
			ULS.SendTraceTag(1343697u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Raw XML token is malformed and cannot be parsed");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMalformedEntitlementToken"), "rawXMLEntitlementToken", innerException);
		}
	}

	internal static XElement ExtractTokenElementFromXML(XElement fullToken)
	{
		XElement xElement = fullToken.XPathSelectElement("./t");
		if (xElement == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementEntitlementInformationMissingFromToken"), "fullToken");
		}
		return xElement;
	}

	internal static bool IsTestToken(string rawXMLEntitlementToken, out XElement fullLicenseToken)
	{
		fullLicenseToken = ParseAppLicenseToken(rawXMLEntitlementToken);
		XElement xElement = ExtractTokenElementFromXML(fullLicenseToken);
		if (xElement.Attribute("test") != null && (bool)ExtractEntitlementField(xElement, "Test license", "EntitlementTokenFieldTestLicense", "test", ConvertToBoolean))
		{
			return true;
		}
		return false;
	}

	internal static string InjectDeploymentId(XElement fullLicenseToken, Guid deploymentId)
	{
		ExtractTokenElementFromXML(fullLicenseToken).SetAttributeValue("did", deploymentId.ToString());
		return fullLicenseToken.ToString(SaveOptions.DisableFormatting);
	}

	internal static bool CheckEqualityForDateTimePropertyOfAppLicenses(DateTime dt1, DateTime dt2)
	{
		return Math.Abs(dt1.Subtract(dt2).TotalMilliseconds) <= 5.0;
	}
}
