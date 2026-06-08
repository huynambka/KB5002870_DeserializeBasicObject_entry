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

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPClaimProvider
{
	private string m_DisplayName;

	public string DisplayName
	{
		get
		{
			if (m_DisplayName == null)
			{
				m_DisplayName = Name;
			}
			return m_DisplayName;
		}
		internal set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
			}
			m_DisplayName = value;
		}
	}

	public SPProviderSchema Schema
	{
		get
		{
			SPProviderSchema sPProviderSchema = new SPProviderSchema();
			if (SupportsSearch || SupportsResolve)
			{
				try
				{
					FillSchema(sPProviderSchema);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1714582904u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error retrieving schema for claim provider: {0}, {1)", Name, ex);
					throw;
				}
			}
			sPProviderSchema.ProviderName = Name;
			sPProviderSchema.DisplayName = GetLocalizedDisplayName();
			sPProviderSchema.SupportsHierarchy = SupportsHierarchy;
			ULS.SendTraceTag(1667838315u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Schema retrieved for '{0}' claim provider.", new object[1] { Name }));
			return sPProviderSchema;
		}
	}

	public abstract string Name { get; }

	public virtual bool SupportsDynamicClaims => false;

	public virtual bool SupportsUserKey => false;

	public abstract bool SupportsEntityInformation { get; }

	public abstract bool SupportsHierarchy { get; }

	public virtual bool SupportsUserSpecificHierarchy => false;

	public abstract bool SupportsResolve { get; }

	public abstract bool SupportsSearch { get; }

	protected SPClaimProvider(string displayName)
	{
		if (displayName == null)
		{
			throw new ArgumentNullException("displayName");
		}
		if (string.IsNullOrEmpty(displayName))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "displayName");
		}
		m_DisplayName = displayName;
	}

	internal static bool TryGetBooleanConfigurationSwitch(SPPersistedObject item, string key, out bool value)
	{
		bool result = false;
		value = false;
		if (string.IsNullOrEmpty(key))
		{
			return result;
		}
		string text = item.Properties[key] as string;
		if (null != item && item.Properties != null && text != null)
		{
			result = true;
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
				result = false;
				ULS.SendTraceTag(9244891u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Unexpected value set for boolean setting. Setting: '{0}', Value: '{1}'", key, text);
			}
		}
		return result;
	}

	internal SPProviderHierarchyTree CreateSPProviderHierarchyTree(string hierarchyNodeID)
	{
		SPProviderHierarchyTree sPProviderHierarchyTree = null;
		if (string.IsNullOrEmpty(hierarchyNodeID))
		{
			sPProviderHierarchyTree = new SPProviderHierarchyTree(Name);
			sPProviderHierarchyTree.Name = GetLocalizedDisplayName();
		}
		else
		{
			sPProviderHierarchyTree = new SPProviderHierarchyTree(Name);
			sPProviderHierarchyTree.HierarchyNodeID = hierarchyNodeID;
		}
		return sPProviderHierarchyTree;
	}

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
		if (!string.Equals(tree.ProviderName, Name))
		{
			throw new SPClaimProviderException();
		}
		if (!SupportsHierarchy && !tree.IsLeaf)
		{
			throw new SPClaimProviderException();
		}
	}

	internal bool IsDynamicClaimInternal(Uri context, SPClaim claim)
	{
		if (!SupportsDynamicClaims)
		{
			ULS.SendTraceTag(4498128u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Someone called SPClaimProvider.IsDynamicClaim on a claim provider that does not support dynamic claims. Claim provider name: {0}", Name);
			throw new NotImplementedException();
		}
		string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(claim.OriginalIssuer);
		if (!string.Equals(issuerIdentifier, Name, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(4498129u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPClaimProvider.IsDynamicClaim is returning false because the supplied claim original issuer is not this claim provider. Supplied claim original issuer: {0} Claim provider name: {1}", issuerIdentifier, Name);
			return false;
		}
		return IsDynamicClaim(context, claim);
	}

	internal BitArray GetDynamicClaimsForEntityInternal(Uri context, SPClaim entity, List<SPClaim> inputClaims)
	{
		if (!SupportsDynamicClaims)
		{
			ULS.SendTraceTag(4498130u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Someone called SPClaimProvider.CheckClaimsForEntity on a claim provider that does not support dynamic claims. Claim provider name: {0}", Name);
			throw new NotImplementedException();
		}
		using (new SPMonitoredScope("SPClaimProvider.GetDynamicClaimsForEntity()"))
		{
			try
			{
				return GetDynamicClaimsForEntity(context, entity, inputClaims);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(4498131u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ex);
				throw;
			}
		}
	}

	protected SPClaim CreateClaim(string claimType, string value, string valueType)
	{
		return new SPClaim(claimType, value, valueType, SPOriginalIssuers.Format(SPOriginalIssuerType.ClaimProvider, Name));
	}

	protected PickerEntity CreatePickerEntity()
	{
		PickerEntity pickerEntity = new PickerEntity();
		pickerEntity.ProviderName = Name;
		pickerEntity.ProviderDisplayName = GetLocalizedDisplayName();
		return pickerEntity;
	}

	protected static bool EntityTypesContain(string[] entityTypes, string requestedEntityType)
	{
		bool result = false;
		if (entityTypes == null)
		{
			result = true;
		}
		else
		{
			foreach (string entityTypeTwo in entityTypes)
			{
				if (SPClaimEntityTypes.Equals(requestedEntityType, entityTypeTwo))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	protected virtual SPClaim CreateClaimForArguments(SPClaimArguments arguments)
	{
		return null;
	}

	protected virtual SPClaim GetUserKeyForEntity(SPClaim entity)
	{
		throw new NotImplementedException();
	}

	protected virtual void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
	{
		if (culture == null)
		{
			throw new ArgumentNullException("culture");
		}
		localizedName = null;
	}

	protected abstract void FillSchema(SPProviderSchema schema);

	protected abstract void FillClaimTypes(List<string> claimTypes);

	protected abstract void FillClaimValueTypes(List<string> claimValueTypes);

	protected abstract void FillEntityTypes(List<string> entityTypes);

	protected abstract void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims);

	protected virtual void FillClaimsForEntity(Uri context, SPClaim entity, SPClaimProviderContext claimProviderContext, List<SPClaim> claims)
	{
		FillClaimsForEntity(context, entity, claims);
	}

	protected abstract void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy);

	protected abstract void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved);

	protected abstract void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved);

	protected abstract void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree);

	protected virtual bool IsDynamicClaim(Uri context, SPClaim claim)
	{
		throw new NotSupportedException();
	}

	protected virtual BitArray GetDynamicClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> inputClaims)
	{
		throw new NotSupportedException();
	}

	public string GetLocalizedDisplayName()
	{
		string localizedName = null;
		SPResource.GetString("AllUserClaimProviderName");
		CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
		if (currentUICulture == null)
		{
			ULS.SendTraceTag(898127u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Thread has no ui culture using default non localized name.");
			localizedName = DisplayName;
		}
		else
		{
			using (new SPMonitoredScope("SPClaimProvider.GetLocalizedDisplayName()"))
			{
				try
				{
					FillDefaultLocalizedDisplayName(currentUICulture, out localizedName);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.GetLocalizedDisplayName()", ex.Message);
					throw;
				}
			}
			if (string.IsNullOrEmpty(localizedName))
			{
				ULS.SendTraceTag(898128u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "No localized display name found so using default non localized name.");
				localizedName = DisplayName;
			}
		}
		return localizedName;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is SPClaimProvider sPClaimProvider)
		{
			result = sPClaimProvider.Name == Name;
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return Name.GetHashCode();
	}

	public string[] ClaimTypes()
	{
		List<string> list = new List<string>();
		if (SupportsSearch || SupportsResolve || SupportsEntityInformation)
		{
			using (new SPMonitoredScope("SPClaimProvider.FillClaimTypes()"))
			{
				try
				{
					FillClaimTypes(list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillClaimTypes()", ex.Message);
					throw;
				}
			}
		}
		if (SupportsUserKey)
		{
			try
			{
				string claimTypeForUserKey = GetClaimTypeForUserKey();
				if (!string.IsNullOrEmpty(claimTypeForUserKey))
				{
					list.Add(claimTypeForUserKey);
				}
			}
			catch (Exception ex2)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillClaimTypes() for SupportsUserKey", ex2.Message);
				throw;
			}
		}
		ULS.SendTraceTag(1667838316u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Claim types retrieved for '{0}' claim provider.", new object[1] { Name }));
		return list.ToArray();
	}

	public string[] ClaimValueTypes()
	{
		List<string> list = new List<string>();
		if (SupportsSearch || SupportsResolve || SupportsEntityInformation)
		{
			using (new SPMonitoredScope("SPClaimProvider.FillClaimValueTypes()"))
			{
				try
				{
					FillClaimValueTypes(list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillClaimValueTypes()", ex.Message);
					throw;
				}
			}
		}
		ULS.SendTraceTag(1667838317u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Claim value types retrieved for '{0}' claim provider.", new object[1] { Name }));
		return list.ToArray();
	}

	public string[] EntityTypes()
	{
		List<string> list = new List<string>();
		if (SupportsSearch || SupportsResolve)
		{
			using (new SPMonitoredScope("SPClaimProvider.FillEntityTypes()"))
			{
				try
				{
					FillEntityTypes(list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillEntityTypes()", ex.Message);
					throw;
				}
			}
		}
		ULS.SendTraceTag(1667838318u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Entity types retrieved for '{0}' claim provider.", new object[1] { Name }));
		return list.ToArray();
	}

	public SPClaim CreateClaim(SPClaimArguments arguments)
	{
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		SPClaim sPClaim = null;
		using (new SPMonitoredScope("SPClaimProvider.CreateClaim()"))
		{
			try
			{
				return CreateClaimForArguments(arguments);
			}
			catch (Exception ex)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.CreateClaim()", ex.Message);
				throw;
			}
		}
	}

	public SPClaim UserKeyForEntity(SPClaim entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (!SupportsUserKey)
		{
			return null;
		}
		SPClaim sPClaim = null;
		using (new SPMonitoredScope("SPClaimProvider.FillUserKeyForEntity()"))
		{
			try
			{
				sPClaim = GetUserKeyForEntity(entity);
				if (!SPClaimTypes.Equals(sPClaim.ClaimType, GetClaimTypeForUserKey()))
				{
					throw new InvalidOperationException(SPResource.GetString("ClaimProviderUserKeyInvalidClaim"));
				}
				return sPClaim;
			}
			catch (Exception ex)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillUserKeyForEntity()", ex.Message);
				throw;
			}
		}
	}

	public virtual string GetClaimTypeForUserKey()
	{
		throw new NotImplementedException();
	}

	public SPClaim[] GetClaimsForEntity(Uri context, SPClaim entity, SPClaimProviderContext claimProviderContext)
	{
		if (!SupportsEntityInformation)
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
				FillClaimsForEntity(context, entity, claimProviderContext, list);
			}
			catch (Exception ex)
			{
				if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
				{
					ULS.SendTraceTag(6889799u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProvider.FillClaimsForEntity: Request for entity claims failed with sign-in exception. Exception: {0}", ex.ToString());
				}
				else
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillClaimsForEntity()", ex.Message);
				}
				throw;
			}
		}
		return list.ToArray();
	}

	public SPClaim[] GetClaimsForEntity(Uri context, SPClaim entity)
	{
		if (!SupportsEntityInformation)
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
				FillClaimsForEntity(context, entity, list);
			}
			catch (Exception ex)
			{
				if (SPSecurityTokenServiceFailureUtilities.IsTokenIssuanceFailureExceptionInNameSpace(ex, "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure"))
				{
					ULS.SendTraceTag(6889800u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPClaimProvider.FillClaimsForEntity: Request for entity claims failed with sign-in exception. Exception: {0}", ex.ToString());
				}
				else
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillClaimsForEntity()", ex.Message);
				}
				throw;
			}
		}
		return list.ToArray();
	}

	public SPProviderHierarchyTree GetHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels)
	{
		if (!SupportsHierarchy)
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
		SPProviderHierarchyTree sPProviderHierarchyTree = CreateSPProviderHierarchyTree(hierarchyNodeID);
		using (new SPMonitoredScope("SPClaimProvider.FillHierarchy()"))
		{
			try
			{
				FillHierarchy(context, entityTypes, hierarchyNodeID, numberOfLevels, sPProviderHierarchyTree);
			}
			catch (Exception ex)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillHierarchy()", ex.Message);
				throw;
			}
		}
		TestSPProviderHierarchyTreeValidity(sPProviderHierarchyTree, hierarchyNodeID);
		return sPProviderHierarchyTree;
	}

	public PickerEntity[] Resolve(Uri context, string[] entityTypes, string resolveInput)
	{
		if (!SupportsResolve)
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
				FillResolve(context, entityTypes, resolveInput, list);
			}
			catch (Exception ex)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillResolve()", ex.Message);
				throw;
			}
		}
		return list.ToArray();
	}

	public PickerEntity[] Resolve(Uri context, string[] entityTypes, SPClaim resolveInput)
	{
		if (!SupportsResolve)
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
				FillResolve(context, entityTypes, resolveInput, list);
			}
			catch (Exception ex)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillResolveClaim()", ex.Message);
				throw;
			}
		}
		return list.ToArray();
	}

	public SPProviderHierarchyTree Search(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount)
	{
		if (!SupportsSearch)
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
		SPProviderHierarchyTree sPProviderHierarchyTree = CreateSPProviderHierarchyTree(hierarchyNodeID);
		using (new SPMonitoredScope("SPClaimProvider.FillSearch()"))
		{
			if (maxCount != 0)
			{
				try
				{
					FillSearch(context, entityTypes, searchPattern, hierarchyNodeID, maxCount, sPProviderHierarchyTree);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillSearch()", ex.Message);
					throw;
				}
			}
		}
		TestSPProviderHierarchyTreeValidity(sPProviderHierarchyTree, hierarchyNodeID);
		return sPProviderHierarchyTree;
	}
}
