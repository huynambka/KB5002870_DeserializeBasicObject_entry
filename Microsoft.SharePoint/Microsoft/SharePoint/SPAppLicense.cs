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

namespace Microsoft.SharePoint
{
	// Token: 0x020038AF RID: 14511
	[ClientCallableType(Name = "AppLicense", ServerTypeId = "{D3425BF9-FE82-4957-AFDA-5FBD21DABB85}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.All)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPAppLicense
	{
		// Token: 0x060219EF RID: 137711 RVA: 0x00BBB320 File Offset: 0x00BB9520
		internal SPAppLicense(Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, OfficeMarketplaceLicenseType omexLicenseType, string assetId, string contentMarket, string billingMarket, bool isTestLicense, bool isTokenExpired, int remainingDays, bool isLicenseExpired, string rawXMLEntitlementToken)
		{
			this.LicenseId = licenseId;
			this.TenantId = tenantId;
			this.ProductId = productId;
			this.PurchaserIdentity = purchaserIdentity;
			this.LicenseType = licenseType;
			this.MaxUserCount = maxUserCount;
			this.CurrentUserCount = currentUserCount;
			this.ExpirationDate = expirationDate;
			this.OmexLicenseType = omexLicenseType;
			this.AssetId = assetId;
			this.IsTestLicense = isTestLicense;
			this.IsTokenExpired = isTokenExpired;
			this.RemainingDays = remainingDays;
			this.IsLicenseExpired = isLicenseExpired;
			this.RawXMLLicenseToken = rawXMLEntitlementToken;
			this.ParseAdditionalTokenParams();
			this.SetMarkets(contentMarket, billingMarket);
		}

		// Token: 0x060219F0 RID: 137712 RVA: 0x00BBB3B8 File Offset: 0x00BB95B8
		internal SPAppLicense(Guid licenseId, Guid tenantId, Guid productId, SPAppLicenseType licenseType, string purchaserIdentity, int maxUserCount, int currentUserCount, DateTime expirationDate, string assetId, Guid deploymentId, DateTime licenseAcquisitionDate, DateTime tokenExpiryDate, string contentMarket, string billingMarket, string rawXMLEntitlementToken, bool isTokenExpired, bool isLicenseExpired, OfficeMarketplaceLicenseType omexLicenseType, bool isTestLicense, int remainingDays)
		{
			this.LicenseId = licenseId;
			this.TenantId = tenantId;
			this.ProductId = productId;
			this.PurchaserIdentity = purchaserIdentity;
			this.LicenseType = licenseType;
			this.MaxUserCount = maxUserCount;
			this.CurrentUserCount = currentUserCount;
			this.ExpirationDate = expirationDate;
			this.AssetId = assetId;
			this.DeploymentId = deploymentId;
			this.LicenseAcquisitionDate = licenseAcquisitionDate;
			this.TokenExpiryDate = tokenExpiryDate;
			this.RawXMLLicenseToken = rawXMLEntitlementToken;
			this.IsLicenseExpired = isLicenseExpired;
			this.IsTokenExpired = isTokenExpired;
			this.OmexLicenseType = omexLicenseType;
			this.IsTestLicense = isTestLicense;
			this.RemainingDays = remainingDays;
			this.ParseAdditionalTokenParams();
			this.SetMarkets(contentMarket, billingMarket);
		}

		// Token: 0x060219F1 RID: 137713 RVA: 0x00BBB4B8 File Offset: 0x00BB96B8
		private SPAppLicense(string rawXMLEntitlementToken, string contentMarket, string billingMarket, XElement tokenElement = null)
		{
			this.SetMarkets(contentMarket, billingMarket);
			this.RawXMLLicenseToken = rawXMLEntitlementToken;
			XElement token;
			if (tokenElement == null)
			{
				token = SPAppLicense.ExtractTokenElementFromXML(SPAppLicense.ParseAppLicenseToken(rawXMLEntitlementToken));
			}
			else
			{
				token = tokenElement;
			}
			string[] array = new string[] { "aid", "pid", "cid", "did", "ts", "et", "ad", "te" };
			IEnumerable<string> enumerable = array.Where<string>((string attribute) => !(from attr in token.Attributes()
				select attr.Name.ToString()).Contains(attribute));
			if (enumerable.Count<string>() > 0)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementAttributesMissingFromToken", new object[0]), "rawXMLEntitlementToken");
			}
			this.AssetId = token.Attribute("aid").Value;
			this.ProductId = (Guid)SPAppLicense.ExtractEntitlementField(token, "Product ID", "EntitlementTokenFieldProductId", "pid", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToGuid));
			this.PurchaserIdentity = token.Attribute("cid").Value;
			this.DeploymentId = (Guid)SPAppLicense.ExtractEntitlementField(token, "Deployment ID", "EntitlementTokenFieldDeploymentId", "did", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToGuid));
			bool flag = token.Attribute("sl") != null && (bool)SPAppLicense.ExtractEntitlementField(token, "Site license", "EntitlementTokenFieldSiteLicense", "sl", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToBoolean));
			if (token.Attribute("test") != null)
			{
				this.IsTestLicense = (bool)SPAppLicense.ExtractEntitlementField(token, "Test license", "EntitlementTokenFieldTestLicense", "test", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToBoolean));
			}
			else
			{
				this.IsTestLicense = false;
			}
			uint num = (uint)SPAppLicense.ExtractEntitlementField(token, "Total seats", "EntitlementTokenFieldTotalSeats", "ts", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToUInt));
			this.MaxUserCount = (int)(flag ? uint.MaxValue : num);
			string value = token.Attribute("et").Value;
			if (value == null)
			{
				SPAppLicense.NullAttributeValueAction("License type", "EntitlementTokenEntitlementType");
			}
			string text;
			if ((text = value) != null)
			{
				if (!(text == "Free"))
				{
					if (!(text == "Paid"))
					{
						if (!(text == "Trial"))
						{
							goto IL_0306;
						}
						this.OmexLicenseType = OfficeMarketplaceLicenseType.Trial;
						if (this.MaxUserCount == -1)
						{
							this.LicenseType = SPAppLicenseType.TrialAllUsers;
						}
						else
						{
							this.LicenseType = SPAppLicenseType.TrialMultiUser;
						}
					}
					else
					{
						this.OmexLicenseType = OfficeMarketplaceLicenseType.Paid;
						if (this.MaxUserCount == -1)
						{
							this.LicenseType = SPAppLicenseType.FullAllUsers;
						}
						else
						{
							this.LicenseType = SPAppLicenseType.FullMultiUser;
						}
					}
				}
				else
				{
					this.OmexLicenseType = OfficeMarketplaceLicenseType.Free;
					this.LicenseType = SPAppLicenseType.FullAllUsers;
				}
				this.LicenseAcquisitionDate = (DateTime)SPAppLicense.ExtractEntitlementField(token, "License acquisition date", "EntitlementTokenFieldEntitlementAcquisitionDate", "ad", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToDateTime));
				if (token.Attribute("ed") == null)
				{
					this.ExpirationDate = DateTime.MaxValue;
				}
				else
				{
					this.ExpirationDate = (DateTime)SPAppLicense.ExtractEntitlementField(token, "License expiry date", "EntitlementTokenFieldEntitlementExpiryDate", "ed", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToDateTime));
				}
				this.TokenExpiryDate = (DateTime)SPAppLicense.ExtractEntitlementField(token, "Token expiry date", "EntitlementTokenFieldTokenExpiryDate", "te", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToDateTime));
				this.ParseAdditionalTokenParams();
				return;
			}
			IL_0306:
			ULS.SendTraceTag(1343699U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "License type field in the license token is invalid");
			throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementEntitlementFieldOutOfBounds", new object[] { "EntitlementTokenEntitlementType" }));
		}

		// Token: 0x1700A8EB RID: 43243
		// (get) Token: 0x060219F2 RID: 137714 RVA: 0x00BBB8CF File Offset: 0x00BB9ACF
		// (set) Token: 0x060219F3 RID: 137715 RVA: 0x00BBB8D7 File Offset: 0x00BB9AD7
		internal Guid TenantId
		{
			get
			{
				return this.tenantId;
			}
			private set
			{
				this.tenantId = value;
			}
		}

		// Token: 0x1700A8EC RID: 43244
		// (get) Token: 0x060219F4 RID: 137716 RVA: 0x00BBB8E0 File Offset: 0x00BB9AE0
		// (set) Token: 0x060219F5 RID: 137717 RVA: 0x00BBB8E8 File Offset: 0x00BB9AE8
		internal Guid LicenseId { get; private set; }

		// Token: 0x1700A8ED RID: 43245
		// (get) Token: 0x060219F6 RID: 137718 RVA: 0x00BBB8F1 File Offset: 0x00BB9AF1
		// (set) Token: 0x060219F7 RID: 137719 RVA: 0x00BBB8F9 File Offset: 0x00BB9AF9
		internal Guid ProductId
		{
			get
			{
				return this.productId;
			}
			private set
			{
				this.productId = value;
			}
		}

		// Token: 0x1700A8EE RID: 43246
		// (get) Token: 0x060219F8 RID: 137720 RVA: 0x00BBB902 File Offset: 0x00BB9B02
		// (set) Token: 0x060219F9 RID: 137721 RVA: 0x00BBB90A File Offset: 0x00BB9B0A
		internal OfficeMarketplaceLicenseType OmexLicenseType { get; private set; }

		// Token: 0x1700A8EF RID: 43247
		// (get) Token: 0x060219FA RID: 137722 RVA: 0x00BBB913 File Offset: 0x00BB9B13
		// (set) Token: 0x060219FB RID: 137723 RVA: 0x00BBB91B File Offset: 0x00BB9B1B
		internal SPAppLicenseType LicenseType { get; private set; }

		// Token: 0x1700A8F0 RID: 43248
		// (get) Token: 0x060219FC RID: 137724 RVA: 0x00BBB924 File Offset: 0x00BB9B24
		internal int LicenseTypeRank
		{
			get
			{
				switch (this.LicenseType)
				{
				case SPAppLicenseType.FullMultiUser:
					return 2;
				case SPAppLicenseType.FullAllUsers:
					return 1;
				case SPAppLicenseType.TrialMultiUser:
					return 4;
				case SPAppLicenseType.TrialAllUsers:
					return 3;
				default:
					return 1000;
				}
			}
		}

		// Token: 0x1700A8F1 RID: 43249
		// (get) Token: 0x060219FD RID: 137725 RVA: 0x00BBB960 File Offset: 0x00BB9B60
		internal int OmexLicenseTypeRank
		{
			get
			{
				switch (this.OmexLicenseType)
				{
				case OfficeMarketplaceLicenseType.Free:
					return 2;
				case OfficeMarketplaceLicenseType.Paid:
					return 1;
				case OfficeMarketplaceLicenseType.Trial:
					return 3;
				default:
					return 1000;
				}
			}
		}

		// Token: 0x1700A8F2 RID: 43250
		// (get) Token: 0x060219FE RID: 137726 RVA: 0x00BBB993 File Offset: 0x00BB9B93
		// (set) Token: 0x060219FF RID: 137727 RVA: 0x00BBB99B File Offset: 0x00BB9B9B
		internal int MaxUserCount { get; private set; }

		// Token: 0x1700A8F3 RID: 43251
		// (get) Token: 0x06021A00 RID: 137728 RVA: 0x00BBB9A4 File Offset: 0x00BB9BA4
		// (set) Token: 0x06021A01 RID: 137729 RVA: 0x00BBB9AC File Offset: 0x00BB9BAC
		internal int CurrentUserCount { get; private set; }

		// Token: 0x1700A8F4 RID: 43252
		// (get) Token: 0x06021A02 RID: 137730 RVA: 0x00BBB9B5 File Offset: 0x00BB9BB5
		// (set) Token: 0x06021A03 RID: 137731 RVA: 0x00BBB9BD File Offset: 0x00BB9BBD
		internal string PurchaserIdentity
		{
			get
			{
				return this.purchaserIdentity;
			}
			private set
			{
				if (value == null)
				{
					this.purchaserIdentity = null;
					return;
				}
				this.purchaserIdentity = value.ToUpperInvariant();
			}
		}

		// Token: 0x1700A8F5 RID: 43253
		// (get) Token: 0x06021A04 RID: 137732 RVA: 0x00BBB9D6 File Offset: 0x00BB9BD6
		// (set) Token: 0x06021A05 RID: 137733 RVA: 0x00BBB9DE File Offset: 0x00BB9BDE
		internal DateTime ExpirationDate { get; private set; }

		// Token: 0x1700A8F6 RID: 43254
		// (get) Token: 0x06021A06 RID: 137734 RVA: 0x00BBB9E7 File Offset: 0x00BB9BE7
		// (set) Token: 0x06021A07 RID: 137735 RVA: 0x00BBB9EF File Offset: 0x00BB9BEF
		internal string AssetId
		{
			get
			{
				return this.assetId;
			}
			private set
			{
				if (value == null)
				{
					this.assetId = null;
					return;
				}
				this.assetId = value.ToUpperInvariant();
			}
		}

		// Token: 0x1700A8F7 RID: 43255
		// (get) Token: 0x06021A08 RID: 137736 RVA: 0x00BBBA08 File Offset: 0x00BB9C08
		// (set) Token: 0x06021A09 RID: 137737 RVA: 0x00BBBA10 File Offset: 0x00BB9C10
		internal Guid DeploymentId { get; private set; }

		// Token: 0x1700A8F8 RID: 43256
		// (get) Token: 0x06021A0A RID: 137738 RVA: 0x00BBBA19 File Offset: 0x00BB9C19
		// (set) Token: 0x06021A0B RID: 137739 RVA: 0x00BBBA21 File Offset: 0x00BB9C21
		internal bool IsLicenseExpired { get; private set; }

		// Token: 0x1700A8F9 RID: 43257
		// (get) Token: 0x06021A0C RID: 137740 RVA: 0x00BBBA2A File Offset: 0x00BB9C2A
		// (set) Token: 0x06021A0D RID: 137741 RVA: 0x00BBBA32 File Offset: 0x00BB9C32
		internal bool IsTokenExpired { get; private set; }

		// Token: 0x1700A8FA RID: 43258
		// (get) Token: 0x06021A0E RID: 137742 RVA: 0x00BBBA3B File Offset: 0x00BB9C3B
		internal bool IsUnlimitedTime
		{
			get
			{
				return this.ExpirationDate == DateTime.MaxValue;
			}
		}

		// Token: 0x1700A8FB RID: 43259
		// (get) Token: 0x06021A0F RID: 137743 RVA: 0x00BBBA4D File Offset: 0x00BB9C4D
		// (set) Token: 0x06021A10 RID: 137744 RVA: 0x00BBBA55 File Offset: 0x00BB9C55
		internal int RemainingDays { get; private set; }

		// Token: 0x1700A8FC RID: 43260
		// (get) Token: 0x06021A11 RID: 137745 RVA: 0x00BBBA5E File Offset: 0x00BB9C5E
		// (set) Token: 0x06021A12 RID: 137746 RVA: 0x00BBBA66 File Offset: 0x00BB9C66
		internal DateTime LicenseAcquisitionDate { get; private set; }

		// Token: 0x1700A8FD RID: 43261
		// (get) Token: 0x06021A13 RID: 137747 RVA: 0x00BBBA6F File Offset: 0x00BB9C6F
		// (set) Token: 0x06021A14 RID: 137748 RVA: 0x00BBBA77 File Offset: 0x00BB9C77
		internal DateTime TokenExpiryDate { get; private set; }

		// Token: 0x1700A8FE RID: 43262
		// (get) Token: 0x06021A15 RID: 137749 RVA: 0x00BBBA80 File Offset: 0x00BB9C80
		// (set) Token: 0x06021A16 RID: 137750 RVA: 0x00BBBA88 File Offset: 0x00BB9C88
		internal string ContentMarket
		{
			get
			{
				return this.contentMarket;
			}
			private set
			{
				if (value == null)
				{
					this.contentMarket = null;
					return;
				}
				this.contentMarket = value;
			}
		}

		// Token: 0x1700A8FF RID: 43263
		// (get) Token: 0x06021A17 RID: 137751 RVA: 0x00BBBA9C File Offset: 0x00BB9C9C
		// (set) Token: 0x06021A18 RID: 137752 RVA: 0x00BBBAA4 File Offset: 0x00BB9CA4
		internal string BillingMarket
		{
			get
			{
				return this.billingMarket;
			}
			private set
			{
				if (value == null)
				{
					this.billingMarket = null;
					return;
				}
				this.billingMarket = value;
			}
		}

		// Token: 0x1700A900 RID: 43264
		// (get) Token: 0x06021A19 RID: 137753 RVA: 0x00BBBAB8 File Offset: 0x00BB9CB8
		// (set) Token: 0x06021A1A RID: 137754 RVA: 0x00BBBAC0 File Offset: 0x00BB9CC0
		internal bool IsTestLicense { get; private set; }

		// Token: 0x1700A901 RID: 43265
		// (get) Token: 0x06021A1B RID: 137755 RVA: 0x00BBBAC9 File Offset: 0x00BB9CC9
		internal SPAppLicenseKey UniqueKey
		{
			get
			{
				return new SPAppLicenseKey(this.ProductId, this.DeploymentId, this.PurchaserIdentity);
			}
		}

		// Token: 0x1700A902 RID: 43266
		// (get) Token: 0x06021A1C RID: 137756 RVA: 0x00BBBAE2 File Offset: 0x00BB9CE2
		// (set) Token: 0x06021A1D RID: 137757 RVA: 0x00BBBAEA File Offset: 0x00BB9CEA
		internal AppSubscriptionStatus SubscriptionStatus { get; private set; }

		// Token: 0x1700A903 RID: 43267
		// (get) Token: 0x06021A1E RID: 137758 RVA: 0x00BBBAF3 File Offset: 0x00BB9CF3
		// (set) Token: 0x06021A1F RID: 137759 RVA: 0x00BBBAFB File Offset: 0x00BB9CFB
		[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.All)]
		public string RawXMLLicenseToken { get; private set; }

		// Token: 0x06021A20 RID: 137760 RVA: 0x00BBBB04 File Offset: 0x00BB9D04
		private void SetMarkets(string newContentMarket, string newBillingMarket)
		{
			try
			{
				if (!string.IsNullOrEmpty(newBillingMarket))
				{
					this.BillingMarket = new RegionInfo(newBillingMarket).Name;
				}
				else
				{
					this.BillingMarket = newBillingMarket;
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(3547736U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Unsupported billing market: {0}", new object[] { newBillingMarket });
				throw;
			}
			try
			{
				if (!string.IsNullOrEmpty(newContentMarket))
				{
					this.ContentMarket = new CultureInfo(newContentMarket).Name;
				}
				else
				{
					this.ContentMarket = newContentMarket;
				}
			}
			catch (CultureNotFoundException)
			{
				ULS.SendTraceTag(3547737U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Unsupported content market: {0}", new object[] { newContentMarket });
				throw;
			}
		}

		// Token: 0x06021A21 RID: 137761 RVA: 0x00BBBBC0 File Offset: 0x00BB9DC0
		private static object ExtractEntitlementField(XElement token, string fieldName, string localizedFieldName, string attributeName, SPAppLicense.EntitlementFieldConversionDelegate convert)
		{
			string value = token.Attribute(attributeName).Value;
			if (value == null)
			{
				SPAppLicense.NullAttributeValueAction(fieldName, localizedFieldName);
			}
			return convert(value, fieldName, localizedFieldName);
		}

		// Token: 0x06021A22 RID: 137762 RVA: 0x00BBBBF4 File Offset: 0x00BB9DF4
		private static void NullAttributeValueAction(string fieldName, string localizedFieldName)
		{
			SPAppLicense.ExceptionAction(localizedFieldName, string.Format(CultureInfo.InvariantCulture, "{0} field in the license token is null", new object[] { fieldName }), "AppManagementMissingEntitlementField", null);
		}

		// Token: 0x06021A23 RID: 137763 RVA: 0x00BBBC28 File Offset: 0x00BB9E28
		private static void ExceptionAction(string localizedFieldName, string traceMessage, string localizedExceptionMessage, Exception innerException = null)
		{
			ULS.SendTraceTag(1343700U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, traceMessage);
			if (innerException == null)
			{
				throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, localizedExceptionMessage, new object[] { localizedFieldName }));
			}
			throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, localizedExceptionMessage, new object[] { localizedFieldName }), innerException);
		}

		// Token: 0x06021A24 RID: 137764 RVA: 0x00BBBC90 File Offset: 0x00BB9E90
		private static object ConvertToGuid(string attributeValue, string fieldName, string localizedFieldName)
		{
			Guid guid = default(Guid);
			try
			{
				guid = XmlConvert.ToGuid(attributeValue);
			}
			catch (FormatException ex)
			{
				string text = "AppManagementMalformedEntitlementField";
				SPAppLicense.ExceptionAction(localizedFieldName, string.Format(CultureInfo.InvariantCulture, "{0} field in the license token cannot be parsed into a GUID", new object[] { fieldName }), text, ex);
			}
			return guid;
		}

		// Token: 0x06021A25 RID: 137765 RVA: 0x00BBBCF0 File Offset: 0x00BB9EF0
		private static object ConvertToBoolean(string attributeValue, string fieldName, string localizedFieldName)
		{
			bool flag = false;
			try
			{
				flag = XmlConvert.ToBoolean(attributeValue);
			}
			catch (FormatException ex)
			{
				string text = "AppManagementMalformedEntitlementField";
				SPAppLicense.ExceptionAction(localizedFieldName, string.Format(CultureInfo.InvariantCulture, "{0} field in the license token does not represent a Boolean value", new object[] { fieldName }), text, ex);
			}
			return flag;
		}

		// Token: 0x06021A26 RID: 137766 RVA: 0x00BBBD4C File Offset: 0x00BB9F4C
		private static object ConvertToUInt(string attributeValue, string fieldName, string localizedFieldName)
		{
			uint num = 0U;
			try
			{
				num = Convert.ToUInt32(attributeValue, CultureInfo.InvariantCulture);
			}
			catch (FormatException ex)
			{
				string text = "AppManagementMalformedEntitlementField";
				SPAppLicense.ExceptionAction(localizedFieldName, string.Format(CultureInfo.InvariantCulture, "{0} field in the license token does not represent an unsigned integer value", new object[] { fieldName }), text, ex);
			}
			catch (OverflowException)
			{
				string text2 = "AppManagementEntitlementFieldOutOfBounds";
				SPAppLicense.ExceptionAction(localizedFieldName, string.Format(CultureInfo.InvariantCulture, "{0} field in the license token is out of bounds of unsigned integer type", new object[] { fieldName }), text2, null);
			}
			return num;
		}

		// Token: 0x06021A27 RID: 137767 RVA: 0x00BBBDE8 File Offset: 0x00BB9FE8
		private static object ConvertToDateTime(string attributeValue, string fieldName, string localizedFieldName)
		{
			DateTime dateTime = default(DateTime);
			try
			{
				dateTime = XmlConvert.ToDateTime(attributeValue, XmlDateTimeSerializationMode.Utc);
			}
			catch (FormatException ex)
			{
				string text = "AppManagementMalformedEntitlementField";
				SPAppLicense.ExceptionAction(localizedFieldName, string.Format(CultureInfo.InvariantCulture, "{0} field in the license token is empty or does not represent a valid datetime value", new object[] { fieldName }), text, ex);
			}
			return dateTime;
		}

		// Token: 0x06021A28 RID: 137768 RVA: 0x00BBBE4C File Offset: 0x00BBA04C
		private void ParseAdditionalTokenParams()
		{
			XElement xelement = (string.IsNullOrEmpty(this.RawXMLLicenseToken) ? null : SPAppLicense.ExtractTokenElementFromXML(SPAppLicense.ParseAppLicenseToken(this.RawXMLLicenseToken)));
			if (OfficeMarketplaceLicenseType.Paid == this.OmexLicenseType && DateTime.MaxValue != this.ExpirationDate)
			{
				XAttribute xattribute = ((xelement != null) ? xelement.Attribute("ss") : null);
				string text = ((xattribute != null) ? xattribute.Value : AppSubscriptionStatus.Active.ToString());
				AppSubscriptionStatus appSubscriptionStatus;
				if (Enum.TryParse<AppSubscriptionStatus>(text, out appSubscriptionStatus))
				{
					this.SubscriptionStatus = appSubscriptionStatus;
				}
				else
				{
					ULS.SendTraceTag(3549407U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The subscription status field of a subscription license was not parsable into a 'AppSubscriptionStatus' enum. Defaulting to Active");
					this.SubscriptionStatus = AppSubscriptionStatus.Active;
				}
				if (this.SubscriptionStatus == AppSubscriptionStatus.NotSubscription)
				{
					ULS.SendTraceTag(3549408U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The subscription status field of a subscription license was set to 'NotSubscription'. Defaulting to Active");
					this.SubscriptionStatus = AppSubscriptionStatus.Active;
					return;
				}
			}
			else
			{
				this.SubscriptionStatus = AppSubscriptionStatus.NotSubscription;
			}
		}

		// Token: 0x06021A29 RID: 137769 RVA: 0x00BBBF28 File Offset: 0x00BBA128
		internal SPAppLicense UpdateTokenOrientedProperties(SPAppLicense licenseCreatedFromToken, bool skipBillingMarketIfNullOrEmpty = false)
		{
			this.LicenseType = licenseCreatedFromToken.LicenseType;
			this.MaxUserCount = licenseCreatedFromToken.MaxUserCount;
			this.ExpirationDate = licenseCreatedFromToken.ExpirationDate;
			this.AssetId = licenseCreatedFromToken.AssetId;
			this.LicenseAcquisitionDate = licenseCreatedFromToken.LicenseAcquisitionDate;
			this.TokenExpiryDate = licenseCreatedFromToken.TokenExpiryDate;
			this.ContentMarket = licenseCreatedFromToken.ContentMarket;
			if (!skipBillingMarketIfNullOrEmpty || !string.IsNullOrEmpty(licenseCreatedFromToken.BillingMarket))
			{
				this.BillingMarket = licenseCreatedFromToken.BillingMarket;
			}
			this.RawXMLLicenseToken = licenseCreatedFromToken.RawXMLLicenseToken;
			return this;
		}

		// Token: 0x06021A2A RID: 137770 RVA: 0x00BBBFB2 File Offset: 0x00BBA1B2
		internal static SPAppLicense CreateAppLicenseFromEntitlementToken(string rawXMLEntitlementToken, string contentMarket = null, string billingMarket = null, XElement tokenElement = null)
		{
			return new SPAppLicense(rawXMLEntitlementToken, contentMarket, billingMarket, tokenElement);
		}

		// Token: 0x06021A2B RID: 137771 RVA: 0x00BBBFC0 File Offset: 0x00BBA1C0
		internal static XElement ParseAppLicenseToken(string rawXMLEntitlementToken)
		{
			if (string.IsNullOrEmpty(rawXMLEntitlementToken) || rawXMLEntitlementToken.Length > 512)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementMalformedEntitlementToken", new object[0]), "rawXMLEntitlementToken");
			}
			XElement xelement;
			try
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
				xmlReaderSettings.XmlResolver = xmlSecureResolver;
				xelement = XElement.Load(XmlReader.Create(new StringReader(rawXMLEntitlementToken), xmlReaderSettings));
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(1343697U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Raw XML token is malformed and cannot be parsed");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMalformedEntitlementToken", new object[0]), "rawXMLEntitlementToken", ex);
			}
			return xelement;
		}

		// Token: 0x06021A2C RID: 137772 RVA: 0x00BBC080 File Offset: 0x00BBA280
		internal static XElement ExtractTokenElementFromXML(XElement fullToken)
		{
			XElement xelement = fullToken.XPathSelectElement("./t");
			if (xelement == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementEntitlementInformationMissingFromToken", new object[0]), "fullToken");
			}
			return xelement;
		}

		// Token: 0x06021A2D RID: 137773 RVA: 0x00BBC0C0 File Offset: 0x00BBA2C0
		internal static bool IsTestToken(string rawXMLEntitlementToken, out XElement fullLicenseToken)
		{
			fullLicenseToken = SPAppLicense.ParseAppLicenseToken(rawXMLEntitlementToken);
			XElement xelement = SPAppLicense.ExtractTokenElementFromXML(fullLicenseToken);
			if (xelement.Attribute("test") != null)
			{
				bool flag = (bool)SPAppLicense.ExtractEntitlementField(xelement, "Test license", "EntitlementTokenFieldTestLicense", "test", new SPAppLicense.EntitlementFieldConversionDelegate(SPAppLicense.ConvertToBoolean));
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06021A2E RID: 137774 RVA: 0x00BBC11C File Offset: 0x00BBA31C
		internal static string InjectDeploymentId(XElement fullLicenseToken, Guid deploymentId)
		{
			SPAppLicense.ExtractTokenElementFromXML(fullLicenseToken).SetAttributeValue("did", deploymentId.ToString());
			return fullLicenseToken.ToString(SaveOptions.DisableFormatting);
		}

		// Token: 0x06021A2F RID: 137775 RVA: 0x00BBC148 File Offset: 0x00BBA348
		internal static bool CheckEqualityForDateTimePropertyOfAppLicenses(DateTime dt1, DateTime dt2)
		{
			return Math.Abs(dt1.Subtract(dt2).TotalMilliseconds) <= 5.0;
		}

		// Token: 0x0401B0E1 RID: 110817
		private const string TokenXPath = "./t";

		// Token: 0x0401B0E2 RID: 110818
		private const string AssetIdAttributeName = "aid";

		// Token: 0x0401B0E3 RID: 110819
		private const string ProductIdAttributeName = "pid";

		// Token: 0x0401B0E4 RID: 110820
		private const string PurchaserIdAttributeName = "cid";

		// Token: 0x0401B0E5 RID: 110821
		private const string DeploymentIdAttributeName = "did";

		// Token: 0x0401B0E6 RID: 110822
		private const string MaxUserCountAttributeName = "ts";

		// Token: 0x0401B0E7 RID: 110823
		private const string SiteLicenseAttributeName = "sl";

		// Token: 0x0401B0E8 RID: 110824
		private const string LicenseTypeAttributeName = "et";

		// Token: 0x0401B0E9 RID: 110825
		private const string LicenseAcquisitionDateAttributeName = "ad";

		// Token: 0x0401B0EA RID: 110826
		private const string TokenExpiryDateAttributeName = "te";

		// Token: 0x0401B0EB RID: 110827
		private const string ExpirationDateAttributeName = "ed";

		// Token: 0x0401B0EC RID: 110828
		private const string TestLicenseAttributeName = "test";

		// Token: 0x0401B0ED RID: 110829
		private const string SubscriptionStatusAttributeName = "ss";

		// Token: 0x0401B0EE RID: 110830
		private const string Free = "Free";

		// Token: 0x0401B0EF RID: 110831
		private const string Paid = "Paid";

		// Token: 0x0401B0F0 RID: 110832
		private const string Trial = "Trial";

		// Token: 0x0401B0F1 RID: 110833
		private const string None = "None";

		// Token: 0x0401B0F2 RID: 110834
		private const double DateComparisonDifferenceToleranceInMilliseconds = 5.0;

		// Token: 0x0401B0F3 RID: 110835
		private string purchaserIdentity;

		// Token: 0x0401B0F4 RID: 110836
		private string assetId;

		// Token: 0x0401B0F5 RID: 110837
		private string contentMarket;

		// Token: 0x0401B0F6 RID: 110838
		private string billingMarket;

		// Token: 0x0401B0F7 RID: 110839
		protected Guid tenantId;

		// Token: 0x0401B0F8 RID: 110840
		protected Guid productId;

		// Token: 0x020038B0 RID: 14512
		// (Invoke) Token: 0x06021A31 RID: 137777
		private delegate object EntitlementFieldConversionDelegate(string attributeValue, string fieldName, string localizedFieldName);
	}
}
