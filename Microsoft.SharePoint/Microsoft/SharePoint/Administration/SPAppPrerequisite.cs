using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200073E RID: 1854
	internal class SPAppPrerequisite
	{
		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x06004858 RID: 18520 RVA: 0x00237FE8 File Offset: 0x002361E8
		internal string CapabilityId
		{
			get
			{
				return this.capabilityId;
			}
		}

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x06004859 RID: 18521 RVA: 0x00237FF0 File Offset: 0x002361F0
		// (set) Token: 0x0600485A RID: 18522 RVA: 0x00237FF8 File Offset: 0x002361F8
		internal Version CapabilityVersion
		{
			get
			{
				return this.capabilityVersion;
			}
			private set
			{
				this.capabilityVersion = value;
			}
		}

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x0600485B RID: 18523 RVA: 0x00238001 File Offset: 0x00236201
		internal AppPrerequisiteType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x0600485C RID: 18524 RVA: 0x00238009 File Offset: 0x00236209
		// (set) Token: 0x0600485D RID: 18525 RVA: 0x00238011 File Offset: 0x00236211
		internal bool ShouldLog
		{
			get
			{
				return this.shouldLog;
			}
			set
			{
				this.shouldLog = value;
			}
		}

		// Token: 0x0600485E RID: 18526 RVA: 0x0023801C File Offset: 0x0023621C
		internal SPAppPrerequisite(XElement xelement, bool shouldLog)
		{
			if (xelement == null)
			{
				throw new ArgumentNullException("xelement");
			}
			XAttribute xattribute = xelement.Attribute("ID");
			if (xattribute == null || string.IsNullOrWhiteSpace(xattribute.Value))
			{
				ULS.SendTraceTag(1360283U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Attribute ID is missing.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_PrerequisiteIdMissing", new object[0]));
			}
			XAttribute xattribute2 = xelement.Attribute("Type");
			if (xattribute2 == null || string.IsNullOrWhiteSpace(xattribute2.Value))
			{
				ULS.SendTraceTag(1979537U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Attribute Type is missing.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_PrerequisiteTypeMissing", new object[0]));
			}
			string value = xattribute.Value;
			Guid empty = Guid.Empty;
			string value2 = xattribute2.Value;
			string text;
			if ((text = value2) != null)
			{
				if (!(text == "Feature"))
				{
					if (!(text == "AutoProvisioning"))
					{
						if (!(text == "Capability"))
						{
							goto IL_0157;
						}
						this.capabilityId = SPAppPrerequisite.ParseGuid(value).ToString("B");
						this.type = AppPrerequisiteType.Capability;
					}
					else
					{
						this.capabilityId = value;
						this.type = AppPrerequisiteType.AutoProvisioning;
					}
				}
				else
				{
					this.capabilityId = SPAppPrerequisite.ParseGuid(value).ToString("B");
					this.type = AppPrerequisiteType.Feature;
				}
				XAttribute xattribute3 = xelement.Attribute("MinimumVersion");
				if (xattribute3 == null || string.IsNullOrWhiteSpace(xattribute3.Value))
				{
					this.CapabilityVersion = null;
				}
				else
				{
					string value3 = xattribute3.Value;
					if (!Version.TryParse(value3, out this.capabilityVersion))
					{
						ULS.SendTraceTag(1360285U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid capability version {0}", new object[] { value3 });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_InvalidPrerequisiteVersion", new object[] { value3 }));
					}
				}
				this.shouldLog = shouldLog;
				return;
			}
			IL_0157:
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_InvalidTypeValue", new object[] { value2 }));
		}

		// Token: 0x0600485F RID: 18527 RVA: 0x0023823C File Offset: 0x0023643C
		private static Guid ParseGuid(string idString)
		{
			Guid guid;
			if (!Guid.TryParse(idString, out guid))
			{
				ULS.SendTraceTag(1360284U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App prerequisite ID {0}", new object[] { idString });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_InvalidPrerequisiteId", new object[] { idString }));
			}
			return guid;
		}

		// Token: 0x06004860 RID: 18528 RVA: 0x00238297 File Offset: 0x00236497
		internal SPAppPrerequisite(string capabilityId, Version capabilityVersion, AppPrerequisiteType type, bool shouldLog)
		{
			this.capabilityId = capabilityId;
			this.capabilityVersion = capabilityVersion;
			this.type = type;
			this.shouldLog = shouldLog;
		}

		// Token: 0x06004861 RID: 18529 RVA: 0x002382BC File Offset: 0x002364BC
		internal virtual List<SPCapability> CheckMissingCapabilities(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
		{
			List<SPCapability> list = new List<SPCapability>();
			bool flag;
			switch (this.Type)
			{
			case AppPrerequisiteType.Feature:
				flag = this.RunFeatureCheckers(prerequisitesCheckingContext, out list);
				break;
			case AppPrerequisiteType.AutoProvisioning:
				flag = this.RunDeploymentCheckers(prerequisitesCheckingContext, out list);
				break;
			default:
				flag = this.RunCapabilityCheckers(prerequisitesCheckingContext, out list);
				break;
			}
			if (!flag && list.Count == 0)
			{
				ULS.SendTraceTag(1979546U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: CheckMissingCapabilities: No matching capability was found for pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
				list.Add(new SPCapability(this.CapabilityId, null, this.CapabilityVersion, SPCapabilityStatus.Unavailable, this.CapabilityType));
			}
			return list;
		}

		// Token: 0x06004862 RID: 18530 RVA: 0x00238380 File Offset: 0x00236580
		private bool RunDeploymentCheckers(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, out List<SPCapability> missingCapabilities)
		{
			missingCapabilities = new List<SPCapability>();
			SPCapability spcapability = null;
			if (!prerequisitesCheckingContext.DeploymentCapabilities.TryGetValue(this.CapabilityId, out spcapability))
			{
				ULS.SendTraceTag(2368291U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunDeploymentCheckers: No matching capability was found for pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
				return false;
			}
			ULS.SendTraceTag(2368290U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunDeploymentCheckers: Found capability for pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
			if (spcapability.Status != SPCapabilityStatus.Enabled)
			{
				missingCapabilities.Add(spcapability);
				return false;
			}
			return true;
		}

		// Token: 0x06004863 RID: 18531 RVA: 0x00238454 File Offset: 0x00236654
		internal bool RunFeatureCheckers(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, out List<SPCapability> missingCapabilities)
		{
			missingCapabilities = new List<SPCapability>();
			string text = null;
			SPCapability matchingCapability = this.GetMatchingCapability(prerequisitesCheckingContext.EnabledFeatureDictionary);
			if (matchingCapability != null)
			{
				if (this.IsCompatible(matchingCapability))
				{
					return true;
				}
				text = matchingCapability.Name;
			}
			SPCapability matchingCapability2 = this.GetMatchingCapability(prerequisitesCheckingContext.DisabledFeatureDictionary);
			if (matchingCapability2 != null)
			{
				if (this.IsCompatible(matchingCapability2))
				{
					missingCapabilities.Add(matchingCapability2);
					return false;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = matchingCapability2.Name;
				}
			}
			SPCapability matchingCapability3 = this.GetMatchingCapability(prerequisitesCheckingContext.UnavailableFeatureDictionary);
			if (matchingCapability3 != null)
			{
				if (this.IsCompatible(matchingCapability3))
				{
					missingCapabilities.Add(matchingCapability3);
					return false;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = matchingCapability3.Name;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				missingCapabilities.Add(new SPCapability(this.CapabilityId, text, this.capabilityVersion, SPCapabilityStatus.Unavailable, this.CapabilityType));
			}
			return false;
		}

		// Token: 0x06004864 RID: 18532 RVA: 0x00238519 File Offset: 0x00236719
		private bool IsCompatible(SPCapability capability)
		{
			return this.CapabilityVersion == null || capability.Version == null || this.CapabilityVersion <= capability.Version;
		}

		// Token: 0x06004865 RID: 18533 RVA: 0x0023854C File Offset: 0x0023674C
		private SPCapability GetCompatibleCapability(List<SPCapability> capabilityList)
		{
			if (capabilityList != null)
			{
				foreach (SPCapability spcapability in capabilityList)
				{
					if (this.IsCompatible(spcapability))
					{
						return spcapability;
					}
				}
			}
			return null;
		}

		// Token: 0x06004866 RID: 18534 RVA: 0x002385A8 File Offset: 0x002367A8
		private SPCapability GetMatchingCapability(Dictionary<string, List<SPCapability>> capabilityDictioanry)
		{
			SPCapability spcapability = null;
			List<SPCapability> list = null;
			if (capabilityDictioanry.TryGetValue(this.CapabilityId, out list))
			{
				spcapability = this.GetCompatibleCapability(list);
				if (spcapability != null)
				{
					ULS.SendTraceTag(2368320U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: GetMatchingCapability: Found capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Cannot find a compatible version of the capability with Id = '{0}', Type='{1}'. ", new object[] { this.CapabilityId, this.CapabilityVersion });
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Expected version: {0}; available version: ", new object[] { this.CapabilityVersion });
					foreach (SPCapability spcapability2 in list)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[] { spcapability2.Version });
					}
					ULS.SendTraceTag(1869662U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, stringBuilder.ToString());
					if (list.Count > 0)
					{
						spcapability = list[0];
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2368321U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: GetMatchingCapability: No capability was found that matches pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
			}
			return spcapability;
		}

		// Token: 0x06004867 RID: 18535 RVA: 0x0023875C File Offset: 0x0023695C
		private bool RunCapabilityCheckers(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext, out List<SPCapability> missingCapabilities)
		{
			missingCapabilities = new List<SPCapability>();
			List<SPCapability> list = null;
			if (prerequisitesCheckingContext.KnownCapabilityCheckerResults.TryGetValue(this.CapabilityId, out list))
			{
				SPCapability compatibleCapability = this.GetCompatibleCapability(list);
				ULS.SendTraceTag(2368322U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: Found known custom capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
				if (compatibleCapability.Status == SPCapabilityStatus.Enabled)
				{
					return true;
				}
				missingCapabilities.AddRange(compatibleCapability.SubCapabilities);
				return false;
			}
			else
			{
				ULS.SendTraceTag(2368323U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: no known custom capability was found that matches pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
				SPCapabilityChecker capabilityChecker = prerequisitesCheckingContext.GetCapabilityChecker(this.CapabilityId);
				if (capabilityChecker == null)
				{
					ULS.SendTraceTag(2368325U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: No capability checker was found that can check the capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
					return false;
				}
				ULS.SendTraceTag(2368324U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAppPrerequisite: RunCapabilityCheckers: Found a capability checker that can check the capability matching pre-req Id='{0}', Type='{1}', Version='{2}'.", new object[] { this.CapabilityId, this.Type, this.CapabilityVersion }));
				try
				{
					missingCapabilities = capabilityChecker.GetMissingCapabilities(prerequisitesCheckingContext, this.ShouldLog);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2424986U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Caught an exception while calling SPCapabilityChecker.GetMissingCapabilities(): {0}", new object[] { ex.ToString() });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_CapabilityCheckerOrPermissionProviderError", new object[0]), ex);
				}
				SPCapability spcapability = new SPCapability(capabilityChecker.CapabilityID, string.Empty, this.CapabilityVersion, (missingCapabilities.Count == 0) ? SPCapabilityStatus.Enabled : SPCapabilityStatus.Unavailable);
				SPAppPrerequisitesCheckingContext.AddCapability(prerequisitesCheckingContext.KnownCapabilityCheckerResults, spcapability);
				if (missingCapabilities.Count == 0)
				{
					return true;
				}
				spcapability.SubCapabilities.AddRange(missingCapabilities);
				return false;
			}
		}

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x06004868 RID: 18536 RVA: 0x002389A8 File Offset: 0x00236BA8
		private SPCapabilityType CapabilityType
		{
			get
			{
				switch (this.Type)
				{
				case AppPrerequisiteType.Feature:
					return SPCapabilityType.Feature;
				case AppPrerequisiteType.AutoProvisioning:
					return SPCapabilityType.AutoProvisioning;
				case AppPrerequisiteType.Capability:
					return SPCapabilityType.Capability;
				default:
					return SPCapabilityType.Unknown;
				}
			}
		}

		// Token: 0x04002D4D RID: 11597
		private string capabilityId;

		// Token: 0x04002D4E RID: 11598
		private Version capabilityVersion;

		// Token: 0x04002D4F RID: 11599
		private bool shouldLog;

		// Token: 0x04002D50 RID: 11600
		private AppPrerequisiteType type;
	}
}
