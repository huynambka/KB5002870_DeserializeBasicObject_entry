using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001030 RID: 4144
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPClaimProvider
	{
		// Token: 0x0600A753 RID: 42835 RVA: 0x0043C3BA File Offset: 0x0043A5BA
		protected SPClaimProvider(string displayName)
		{
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "displayName");
			}
			this.m_DisplayName = displayName;
		}

		// Token: 0x170032DC RID: 13020
		// (get) Token: 0x0600A754 RID: 42836 RVA: 0x0043C3FA File Offset: 0x0043A5FA
		// (set) Token: 0x0600A755 RID: 42837 RVA: 0x0043C416 File Offset: 0x0043A616
		public string DisplayName
		{
			get
			{
				if (this.m_DisplayName == null)
				{
					this.m_DisplayName = this.Name;
				}
				return this.m_DisplayName;
			}
			internal set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
				}
				this.m_DisplayName = value;
			}
		}

		// Token: 0x170032DD RID: 13021
		// (get) Token: 0x0600A756 RID: 42838 RVA: 0x0043C450 File Offset: 0x0043A650
		public SPProviderSchema Schema
		{
			get
			{
				SPProviderSchema spproviderSchema = new SPProviderSchema();
				if (!this.SupportsSearch)
				{
					if (!this.SupportsResolve)
					{
						goto IL_004D;
					}
				}
				try
				{
					this.FillSchema(spproviderSchema);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1714582904U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error retrieving schema for claim provider: {0}, {1)", new object[] { this.Name, ex });
					throw;
				}
				IL_004D:
				spproviderSchema.ProviderName = this.Name;
				spproviderSchema.DisplayName = this.GetLocalizedDisplayName();
				spproviderSchema.SupportsHierarchy = this.SupportsHierarchy;
				ULS.SendTraceTag(1667838315U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Schema retrieved for '{0}' claim provider.", new object[] { this.Name }));
				return spproviderSchema;
			}
		}

		// Token: 0x170032DE RID: 13022
		// (get) Token: 0x0600A757 RID: 42839
		public abstract string Name { get; }

		// Token: 0x170032DF RID: 13023
		// (get) Token: 0x0600A758 RID: 42840 RVA: 0x0043C514 File Offset: 0x0043A714
		public virtual bool SupportsDynamicClaims
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170032E0 RID: 13024
		// (get) Token: 0x0600A759 RID: 42841 RVA: 0x0043C517 File Offset: 0x0043A717
		public virtual bool SupportsUserKey
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170032E1 RID: 13025
		// (get) Token: 0x0600A75A RID: 42842
		public abstract bool SupportsEntityInformation { get; }

		// Token: 0x170032E2 RID: 13026
		// (get) Token: 0x0600A75B RID: 42843
		public abstract bool SupportsHierarchy { get; }

		// Token: 0x170032E3 RID: 13027
		// (get) Token: 0x0600A75C RID: 42844 RVA: 0x0043C51A File Offset: 0x0043A71A
		public virtual bool SupportsUserSpecificHierarchy
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170032E4 RID: 13028
		// (get) Token: 0x0600A75D RID: 42845
		public abstract bool SupportsResolve { get; }

		// Token: 0x170032E5 RID: 13029
		// (get) Token: 0x0600A75E RID: 42846
		public abstract bool SupportsSearch { get; }

		// Token: 0x0600A75F RID: 42847 RVA: 0x0043C520 File Offset: 0x0043A720
		internal static bool TryGetBooleanConfigurationSwitch(SPPersistedObject item, string key, out bool value)
		{
			bool flag = false;
			value = false;
			if (string.IsNullOrEmpty(key))
			{
				return flag;
			}
			string text = item.Properties[key] as string;
			if (null != item && item.Properties != null && text != null)
			{
				flag = true;
				if (string.Equals(text, "true", StringComparison.OrdinalIgnoreCase))
				{
					value = true;
				}
				else if (string.Equals(text, "false", StringComparison.OrdinalIgnoreCase))
				{
					value = false;
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(9244891U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unexpected value set for boolean setting. Setting: '{0}', Value: '{1}'", new object[] { key, text });
				}
			}
			return flag;
		}

		// Token: 0x0600A760 RID: 42848 RVA: 0x0043C5B4 File Offset: 0x0043A7B4
		internal SPProviderHierarchyTree CreateSPProviderHierarchyTree(string hierarchyNodeID)
		{
			SPProviderHierarchyTree spproviderHierarchyTree;
			if (string.IsNullOrEmpty(hierarchyNodeID))
			{
				spproviderHierarchyTree = new SPProviderHierarchyTree(this.Name);
				spproviderHierarchyTree.Name = this.GetLocalizedDisplayName();
			}
			else
			{
				spproviderHierarchyTree = new SPProviderHierarchyTree(this.Name);
				spproviderHierarchyTree.HierarchyNodeID = hierarchyNodeID;
			}
			return spproviderHierarchyTree;
		}

		// Token: 0x0600A761 RID: 42849 RVA: 0x0043C5FC File Offset: 0x0043A7FC
		internal void TestSPProviderHierarchyTreeValidity(SPProviderHierarchyTree tree, string hierarchyNodeID)
		{
			if (!string.IsNullOrEmpty(hierarchyNodeID) && !string.IsNullOrEmpty(tree.HierarchyNodeID) && !string.Equals(hierarchyNodeID, tree.HierarchyNodeID, StringComparison.Ordinal))
			{
				throw new SPClaimProviderException();
			}
			if (string.IsNullOrEmpty(hierarchyNodeID) != string.IsNullOrEmpty(tree.HierarchyNodeID))
			{
				throw new SPClaimProviderException();
			}
			if (!string.Equals(tree.ProviderName, this.Name))
			{
				throw new SPClaimProviderException();
			}
			if (!this.SupportsHierarchy && !tree.IsLeaf)
			{
				throw new SPClaimProviderException();
			}
		}

		// Token: 0x0600A762 RID: 42850 RVA: 0x0043C67C File Offset: 0x0043A87C
		internal bool IsDynamicClaimInternal(Uri context, SPClaim claim)
		{
			if (!this.SupportsDynamicClaims)
			{
				ULS.SendTraceTag(4498128U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Someone called SPClaimProvider.IsDynamicClaim on a claim provider that does not support dynamic claims. Claim provider name: {0}", new object[] { this.Name });
				throw new NotImplementedException();
			}
			string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(claim.OriginalIssuer);
			if (!string.Equals(issuerIdentifier, this.Name, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(4498129U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimProvider.IsDynamicClaim is returning false because the supplied claim original issuer is not this claim provider. Supplied claim original issuer: {0} Claim provider name: {1}", new object[] { issuerIdentifier, this.Name });
				return false;
			}
			return this.IsDynamicClaim(context, claim);
		}

		// Token: 0x0600A763 RID: 42851 RVA: 0x0043C710 File Offset: 0x0043A910
		internal BitArray GetDynamicClaimsForEntityInternal(Uri context, SPClaim entity, List<SPClaim> inputClaims)
		{
			if (!this.SupportsDynamicClaims)
			{
				ULS.SendTraceTag(4498130U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Someone called SPClaimProvider.CheckClaimsForEntity on a claim provider that does not support dynamic claims. Claim provider name: {0}", new object[] { this.Name });
				throw new NotImplementedException();
			}
			BitArray dynamicClaimsForEntity;
			using (new SPMonitoredScope("SPClaimProvider.GetDynamicClaimsForEntity()"))
			{
				try
				{
					dynamicClaimsForEntity = this.GetDynamicClaimsForEntity(context, entity, inputClaims);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(4498131U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex);
					throw;
				}
			}
			return dynamicClaimsForEntity;
		}

		// Token: 0x0600A764 RID: 42852 RVA: 0x0043C7A4 File Offset: 0x0043A9A4
		protected SPClaim CreateClaim(string claimType, string value, string valueType)
		{
			return new SPClaim(claimType, value, valueType, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, this.Name));
		}

		// Token: 0x0600A765 RID: 42853 RVA: 0x0043C7C8 File Offset: 0x0043A9C8
		protected PickerEntity CreatePickerEntity()
		{
			return new PickerEntity
			{
				ProviderName = this.Name,
				ProviderDisplayName = this.GetLocalizedDisplayName()
			};
		}

		// Token: 0x0600A766 RID: 42854 RVA: 0x0043C7F4 File Offset: 0x0043A9F4
		protected static bool EntityTypesContain(string[] entityTypes, string requestedEntityType)
		{
			bool flag = false;
			if (entityTypes == null)
			{
				flag = true;
			}
			else
			{
				foreach (string text in entityTypes)
				{
					if (SPClaimEntityTypes.Equals(requestedEntityType, text))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600A767 RID: 42855 RVA: 0x0043C82C File Offset: 0x0043AA2C
		protected virtual SPClaim CreateClaimForArguments(SPClaimArguments arguments)
		{
			return null;
		}

		// Token: 0x0600A768 RID: 42856 RVA: 0x0043C82F File Offset: 0x0043AA2F
		protected virtual SPClaim GetUserKeyForEntity(SPClaim entity)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A769 RID: 42857 RVA: 0x0043C836 File Offset: 0x0043AA36
		protected virtual void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			localizedName = null;
		}

		// Token: 0x0600A76A RID: 42858
		protected abstract void FillSchema(SPProviderSchema schema);

		// Token: 0x0600A76B RID: 42859
		protected abstract void FillClaimTypes(List<string> claimTypes);

		// Token: 0x0600A76C RID: 42860
		protected abstract void FillClaimValueTypes(List<string> claimValueTypes);

		// Token: 0x0600A76D RID: 42861
		protected abstract void FillEntityTypes(List<string> entityTypes);

		// Token: 0x0600A76E RID: 42862
		protected abstract void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims);

		// Token: 0x0600A76F RID: 42863 RVA: 0x0043C849 File Offset: 0x0043AA49
		protected virtual void FillClaimsForEntity(Uri context, SPClaim entity, SPClaimProviderContext claimProviderContext, List<SPClaim> claims)
		{
			this.FillClaimsForEntity(context, entity, claims);
		}

		// Token: 0x0600A770 RID: 42864
		protected abstract void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy);

		// Token: 0x0600A771 RID: 42865
		protected abstract void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved);

		// Token: 0x0600A772 RID: 42866
		protected abstract void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved);

		// Token: 0x0600A773 RID: 42867
		protected abstract void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree);

		// Token: 0x0600A774 RID: 42868 RVA: 0x0043C855 File Offset: 0x0043AA55
		protected virtual bool IsDynamicClaim(Uri context, SPClaim claim)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600A775 RID: 42869 RVA: 0x0043C85C File Offset: 0x0043AA5C
		protected virtual BitArray GetDynamicClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> inputClaims)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600A776 RID: 42870 RVA: 0x0043C864 File Offset: 0x0043AA64
		public string GetLocalizedDisplayName()
		{
			string text = null;
			SPResource.GetString("AllUserClaimProviderName", new object[0]);
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			if (currentUICulture == null)
			{
				ULS.SendTraceTag(898127U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Thread has no ui culture using default non localized name.");
				text = this.DisplayName;
			}
			else
			{
				using (new SPMonitoredScope("SPClaimProvider.GetLocalizedDisplayName()"))
				{
					try
					{
						this.FillDefaultLocalizedDisplayName(currentUICulture, out text);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.GetLocalizedDisplayName()", ex.Message);
						throw;
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(898128U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No localized display name found so using default non localized name.");
					text = this.DisplayName;
				}
			}
			return text;
		}

		// Token: 0x0600A777 RID: 42871 RVA: 0x0043C934 File Offset: 0x0043AB34
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			bool flag = false;
			SPClaimProvider spclaimProvider = obj as SPClaimProvider;
			if (spclaimProvider != null)
			{
				flag = spclaimProvider.Name == this.Name;
			}
			return flag;
		}

		// Token: 0x0600A778 RID: 42872 RVA: 0x0043C960 File Offset: 0x0043AB60
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x0600A779 RID: 42873 RVA: 0x0043C970 File Offset: 0x0043AB70
		public string[] ClaimTypes()
		{
			List<string> list = new List<string>();
			if (this.SupportsSearch || this.SupportsResolve || this.SupportsEntityInformation)
			{
				using (new SPMonitoredScope("SPClaimProvider.FillClaimTypes()"))
				{
					try
					{
						this.FillClaimTypes(list);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillClaimTypes()", ex.Message);
						throw;
					}
				}
			}
			if (this.SupportsUserKey)
			{
				try
				{
					string claimTypeForUserKey = this.GetClaimTypeForUserKey();
					if (!string.IsNullOrEmpty(claimTypeForUserKey))
					{
						list.Add(claimTypeForUserKey);
					}
				}
				catch (Exception ex2)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillClaimTypes() for SupportsUserKey", ex2.Message);
					throw;
				}
			}
			ULS.SendTraceTag(1667838316U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Claim types retrieved for '{0}' claim provider.", new object[] { this.Name }));
			return list.ToArray();
		}

		// Token: 0x0600A77A RID: 42874 RVA: 0x0043CA80 File Offset: 0x0043AC80
		public string[] ClaimValueTypes()
		{
			List<string> list = new List<string>();
			if (this.SupportsSearch || this.SupportsResolve || this.SupportsEntityInformation)
			{
				using (new SPMonitoredScope("SPClaimProvider.FillClaimValueTypes()"))
				{
					try
					{
						this.FillClaimValueTypes(list);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillClaimValueTypes()", ex.Message);
						throw;
					}
				}
			}
			ULS.SendTraceTag(1667838317U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Claim value types retrieved for '{0}' claim provider.", new object[] { this.Name }));
			return list.ToArray();
		}

		// Token: 0x0600A77B RID: 42875 RVA: 0x0043CB40 File Offset: 0x0043AD40
		public string[] EntityTypes()
		{
			List<string> list = new List<string>();
			if (this.SupportsSearch || this.SupportsResolve)
			{
				using (new SPMonitoredScope("SPClaimProvider.FillEntityTypes()"))
				{
					try
					{
						this.FillEntityTypes(list);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillEntityTypes()", ex.Message);
						throw;
					}
				}
			}
			ULS.SendTraceTag(1667838318U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Entity types retrieved for '{0}' claim provider.", new object[] { this.Name }));
			return list.ToArray();
		}

		// Token: 0x0600A77C RID: 42876 RVA: 0x0043CBF8 File Offset: 0x0043ADF8
		public SPClaim CreateClaim(SPClaimArguments arguments)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			SPClaim spclaim = null;
			using (new SPMonitoredScope("SPClaimProvider.CreateClaim()"))
			{
				try
				{
					spclaim = this.CreateClaimForArguments(arguments);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.CreateClaim()", ex.Message);
					throw;
				}
			}
			return spclaim;
		}

		// Token: 0x0600A77D RID: 42877 RVA: 0x0043CC74 File Offset: 0x0043AE74
		public SPClaim UserKeyForEntity(SPClaim entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (!this.SupportsUserKey)
			{
				return null;
			}
			SPClaim spclaim = null;
			using (new SPMonitoredScope("SPClaimProvider.FillUserKeyForEntity()"))
			{
				try
				{
					spclaim = this.GetUserKeyForEntity(entity);
					if (!SPClaimTypes.Equals(spclaim.ClaimType, this.GetClaimTypeForUserKey()))
					{
						throw new InvalidOperationException(SPResource.GetString("ClaimProviderUserKeyInvalidClaim", new object[0]));
					}
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillUserKeyForEntity()", ex.Message);
					throw;
				}
			}
			return spclaim;
		}

		// Token: 0x0600A77E RID: 42878 RVA: 0x0043CD20 File Offset: 0x0043AF20
		public virtual string GetClaimTypeForUserKey()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A77F RID: 42879 RVA: 0x0043CD28 File Offset: 0x0043AF28
		public SPClaim[] GetClaimsForEntity(Uri context, SPClaim entity, SPClaimProviderContext claimProviderContext)
		{
			if (!this.SupportsEntityInformation)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (claimProviderContext == null)
			{
				throw new ArgumentNullException("claimProviderContext");
			}
			List<SPClaim> list = new List<SPClaim>();
			using (new SPMonitoredScope("SPClaimProvider.FillClaimsForEntity()"))
			{
				try
				{
					this.FillClaimsForEntity(context, entity, claimProviderContext, list);
				}
				catch (Exception ex)
				{
					if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
					{
						ULS.SendTraceTag(6889799U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProvider.FillClaimsForEntity: Request for entity claims failed with sign-in exception. Exception: {0}", new object[] { ex.ToString() });
					}
					else
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillClaimsForEntity()", ex.Message);
					}
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A780 RID: 42880 RVA: 0x0043CE14 File Offset: 0x0043B014
		public SPClaim[] GetClaimsForEntity(Uri context, SPClaim entity)
		{
			if (!this.SupportsEntityInformation)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			List<SPClaim> list = new List<SPClaim>();
			using (new SPMonitoredScope("SPClaimProvider.FillClaimsForEntity()"))
			{
				try
				{
					this.FillClaimsForEntity(context, entity, list);
				}
				catch (Exception ex)
				{
					if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
					{
						ULS.SendTraceTag(6889800U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProvider.FillClaimsForEntity: Request for entity claims failed with sign-in exception. Exception: {0}", new object[] { ex.ToString() });
					}
					else
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillClaimsForEntity()", ex.Message);
					}
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A781 RID: 42881 RVA: 0x0043CEF0 File Offset: 0x0043B0F0
		public SPProviderHierarchyTree GetHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels)
		{
			if (!this.SupportsHierarchy)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (numberOfLevels < 1)
			{
				throw new ArgumentOutOfRangeException("numberOfLevels");
			}
			SPProviderHierarchyTree spproviderHierarchyTree = this.CreateSPProviderHierarchyTree(hierarchyNodeID);
			using (new SPMonitoredScope("SPClaimProvider.FillHierarchy()"))
			{
				try
				{
					this.FillHierarchy(context, entityTypes, hierarchyNodeID, numberOfLevels, spproviderHierarchyTree);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillHierarchy()", ex.Message);
					throw;
				}
			}
			this.TestSPProviderHierarchyTreeValidity(spproviderHierarchyTree, hierarchyNodeID);
			return spproviderHierarchyTree;
		}

		// Token: 0x0600A782 RID: 42882 RVA: 0x0043CFA0 File Offset: 0x0043B1A0
		public PickerEntity[] Resolve(Uri context, string[] entityTypes, string resolveInput)
		{
			if (!this.SupportsResolve)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (resolveInput == null)
			{
				throw new ArgumentNullException("resolveInput");
			}
			List<PickerEntity> list = new List<PickerEntity>();
			using (new SPMonitoredScope("SPClaimProvider.FillResolve()"))
			{
				try
				{
					this.FillResolve(context, entityTypes, resolveInput, list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillResolve()", ex.Message);
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A783 RID: 42883 RVA: 0x0043D048 File Offset: 0x0043B248
		public PickerEntity[] Resolve(Uri context, string[] entityTypes, SPClaim resolveInput)
		{
			if (!this.SupportsResolve)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (resolveInput == null)
			{
				throw new ArgumentNullException("resolveInput");
			}
			List<PickerEntity> list = new List<PickerEntity>();
			using (new SPMonitoredScope("SPClaimProvider.FillResolveClaim()"))
			{
				try
				{
					this.FillResolve(context, entityTypes, resolveInput, list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillResolveClaim()", ex.Message);
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A784 RID: 42884 RVA: 0x0043D0F0 File Offset: 0x0043B2F0
		public SPProviderHierarchyTree Search(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount)
		{
			if (!this.SupportsSearch)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (maxCount < 0)
			{
				throw new ArgumentOutOfRangeException("maxCount");
			}
			SPProviderHierarchyTree spproviderHierarchyTree = this.CreateSPProviderHierarchyTree(hierarchyNodeID);
			using (new SPMonitoredScope("SPClaimProvider.FillSearch()"))
			{
				if (maxCount != 0)
				{
					try
					{
						this.FillSearch(context, entityTypes, searchPattern, hierarchyNodeID, maxCount, spproviderHierarchyTree);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillSearch()", ex.Message);
						throw;
					}
				}
			}
			this.TestSPProviderHierarchyTreeValidity(spproviderHierarchyTree, hierarchyNodeID);
			return spproviderHierarchyTree;
		}

		// Token: 0x040060B7 RID: 24759
		private string m_DisplayName;
	}
}
