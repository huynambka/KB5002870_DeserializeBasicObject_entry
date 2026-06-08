using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPClaimProviderOperations
{
	private static SPProviderSearchArguments ArgumentsForClaimProvider(SPProviderSearchArguments[] searchArguments, string provider)
	{
		foreach (SPProviderSearchArguments sPProviderSearchArguments in searchArguments)
		{
			if (string.Equals(sPProviderSearchArguments.ProviderName, provider))
			{
				return sPProviderSearchArguments;
			}
		}
		return null;
	}

	private static List<SPProviderHierarchyTree> ListRedistributeHierarchy(List<SPProviderHierarchyTree> list, Uri context, SPClaimProviderManager manager)
	{
		if (manager.HierarchyProvider != null)
		{
			SPProviderHierarchyTree sPProviderHierarchyTree = PeoplePickerDialog.CreateClaimHierarchyProviderTree(manager.HierarchyProvider);
			try
			{
				List<SPProviderHierarchyTree> list2 = new List<SPProviderHierarchyTree>(list);
				manager.HierarchyProvider.FillHierarchy(context, list2, sPProviderHierarchyTree);
				manager.HierarchyProvider.FillMetadata(context, sPProviderHierarchyTree);
				list = list2;
				list.Add(sPProviderHierarchyTree);
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(1718759798u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Claims call manager.HierarchyProvider.FillHierarchy failed", ex.Message, ex.StackTrace);
			}
		}
		return list;
	}

	internal static bool IsDynamicClaim(Uri context, string login)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		ULS.SendTraceTag(4498132u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Checking a login string to see if it represents a dynamic claim. Context: {0}, Login: {1}", context, login);
		if (!SPClaimEncodingManager.IsEncodedClaim(login))
		{
			ULS.SendTraceTag(4498134u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The supplied login string is not an encoded claim. Context: {0}, Login: {1}", context, login);
			return false;
		}
		SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(login);
		if (sPClaim == null)
		{
			ULS.SendTraceTag(4498135u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The supplied login string was an encoded claim, but SPClaimEncodingManager.DecodeClaim returned null. Context: {0}, Login: {1}", context, login);
			return false;
		}
		return IsDynamicClaim(context, SPClaimProviderOperationOptions.None, sPClaim);
	}

	internal static bool IsDynamicClaim(Uri context, SPClaimProviderOperationOptions options, SPClaim claim)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		ULS.SendTraceTag(4498136u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Checking a claim to see if it is issued dynamically. Context: {0}, Claim: {1}", context, claim.ToString(full: true));
		bool result = false;
		List<string> list = new List<string>();
		using (new SPMonitoredScope("SPClaimProviderOperations.IsDynamicClaim()"))
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, options, null))
			{
				if (item.SupportsDynamicClaims && item.IsDynamicClaimInternal(context, claim))
				{
					ULS.SendTraceTag(4498138u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Claim provider said a claim was dynamic. Claim provider name: {0}, Claim: {1}", item.Name, claim.ToString(full: true));
					result = true;
					list.Add(item.Name);
				}
			}
			if (list.Count > 1)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string item2 in list)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(item2);
				}
				ULS.SendTraceTag(4498139u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Multiple claim providers say a claim is dynamic! Claim provider names: '{0}', Claim: {1}", stringBuilder.ToString(), claim.ToString(full: true));
			}
		}
		return result;
	}

	internal static BitArray GetDynamicClaimsForEntity(Uri context, SPClaimProviderOperationOptions options, SPClaim claim, List<SPClaim> inputClaims)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		if (inputClaims == null)
		{
			throw new ArgumentNullException("inputClaims");
		}
		BitArray bitArray = new BitArray(inputClaims.Count);
		using (new SPMonitoredScope("SPClaimProviderOperations.GetDynamicClaimsForEntity()", TraceSeverity.Medium))
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, options, null))
			{
				if (!item.SupportsDynamicClaims)
				{
					continue;
				}
				BitArray dynamicClaimsForEntityInternal = item.GetDynamicClaimsForEntityInternal(context, claim, inputClaims);
				if (dynamicClaimsForEntityInternal == null)
				{
					return null;
				}
				if (dynamicClaimsForEntityInternal.Count != bitArray.Count)
				{
					ULS.SendTraceTag(4498141u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimProvider.GetDynamicClaimsForEntityInternal returned a bitmask of an unexpected length. We are ignoring this bitmask and continuing to process, but be aware this claim provider is not conforming to required behavior and needs developer attention. Claim provider name: {0} Expected length: {1}, Actual length: {2}", item.Name, bitArray.Count, dynamicClaimsForEntityInternal.Count);
					continue;
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(4498142u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPClaimProvider.GetDynamicClaimsForEntityInternal returned a valid claims bitmask. Claim provider name: {0}, Current return bitmask: {1}, Provider bitmask: {2}", item.Name, bitArray.ToBitString(), dynamicClaimsForEntityInternal.ToBitString(), bitArray.Or(dynamicClaimsForEntityInternal).ToBitString());
				}
				bitArray = bitArray.Or(dynamicClaimsForEntityInternal);
			}
			return bitArray;
		}
	}

	internal static PickerEntity[] ResolveValue(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, string resolveInput)
	{
		SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(22389786u), ULSCat.msoulscat_WSS_Resolve, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22389787u), ULSCat.msoulscat_WSS_Resolve, "resolveInput", resolveInput);
		using (new SPMonitoredScope("SPClaimProviderOperations.Resolve()"))
		{
			List<PickerEntity> list = new List<PickerEntity>();
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				if (item.SupportsResolve)
				{
					if (flag && item.GetType() == typeof(SPFormsClaimProvider))
					{
						SPFormsClaimProvider sPFormsClaimProvider = item as SPFormsClaimProvider;
						list.AddRange(sPFormsClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
					}
					else if (flag && item.GetType() == typeof(SPAllUserClaimProvider))
					{
						SPAllUserClaimProvider sPAllUserClaimProvider = item as SPAllUserClaimProvider;
						list.AddRange(sPAllUserClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
					}
					else
					{
						list.AddRange(item.Resolve(context, entityTypes, resolveInput));
					}
				}
			}
			return list.ToArray();
		}
	}

	internal static PickerEntity[] ResolveValue(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, SPClaim resolveInput)
	{
		SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(22389788u), ULSCat.msoulscat_WSS_Resolve, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22389789u), ULSCat.msoulscat_WSS_Resolve, "resolveInput", resolveInput);
		using (new SPMonitoredScope("SPClaimProviderOperations.ResolveClaim()"))
		{
			List<PickerEntity> list = new List<PickerEntity>();
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				if (item.SupportsResolve)
				{
					if (flag && item.GetType() == typeof(SPFormsClaimProvider))
					{
						SPFormsClaimProvider sPFormsClaimProvider = item as SPFormsClaimProvider;
						list.AddRange(sPFormsClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
					}
					else if (flag && item.GetType() == typeof(SPAllUserClaimProvider))
					{
						SPAllUserClaimProvider sPAllUserClaimProvider = item as SPAllUserClaimProvider;
						list.AddRange(sPAllUserClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
					}
					else
					{
						list.AddRange(item.Resolve(context, entityTypes, resolveInput));
					}
				}
			}
			return list.ToArray();
		}
	}

	public static bool IsClaimsMode(Uri context)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		bool result = false;
		using (new SPMonitoredScope("SPClaimProviderOperations.IsClaimsMode()"))
		{
			SPWebApplication sPWebApplication = SPWebApplication.Lookup(context, fallbackToHttpContext: true);
			if (null != sPWebApplication)
			{
				result = sPWebApplication.UseClaimsAuthentication;
			}
		}
		return result;
	}

	public static string[] ClaimTypes(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
	{
		using (new SPMonitoredScope("SPClaimProviderOperations.ClaimTypes()"))
		{
			HashSet<string> hashSet = new HashSet<string>(SPClaimProviderManager.BasicClaimTypes);
			string[] array = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				array = item.ClaimTypes();
				if (array != null)
				{
					hashSet.UnionWith(array);
				}
			}
			string[] array2 = new string[hashSet.Count];
			hashSet.CopyTo(array2);
			return array2;
		}
	}

	public static string[] ClaimValueTypes(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
	{
		using (new SPMonitoredScope("SPClaimProviderOperations.ClaimValueTypes()"))
		{
			HashSet<string> hashSet = new HashSet<string>(SPClaimProviderManager.BasicClaimValueTypes);
			string[] array = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				array = item.ClaimValueTypes();
				if (array != null)
				{
					hashSet.UnionWith(array);
				}
			}
			string[] array2 = new string[hashSet.Count];
			hashSet.CopyTo(array2);
			return array2;
		}
	}

	public static string[] EntityTypes(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
	{
		using (new SPMonitoredScope("SPClaimProviderOperations.EntityTypes()"))
		{
			HashSet<string> hashSet = new HashSet<string>();
			string[] array = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				array = item.EntityTypes();
				if (array != null)
				{
					hashSet.UnionWith(array);
				}
			}
			string[] array2 = new string[hashSet.Count];
			hashSet.CopyTo(array2);
			return array2;
		}
	}

	public static SPProviderSchema[] ProviderSchemas(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
	{
		using (new SPMonitoredScope("SPClaimProviderOperations.ProviderSchemas()"))
		{
			List<SPProviderSchema> list = new List<SPProviderSchema>();
			SPProviderSchema sPProviderSchema = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				if (item.SupportsSearch || item.SupportsResolve)
				{
					sPProviderSchema = item.Schema;
					list.Add(sPProviderSchema);
				}
			}
			return list.ToArray();
		}
	}

	public static SPProviderSchema HierarchyProviderSchema()
	{
		SPProviderSchema result = null;
		using (new SPMonitoredScope("SPClaimProviderOperations.HierarchyProviderSchema()"))
		{
			if (SPClaimProviderManager.Local.HierarchyProvider != null)
			{
				result = SPClaimProviderManager.Local.HierarchyProvider.Schema;
			}
		}
		return result;
	}

	public static SPClaim CreateClaim(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, SPClaimArguments arguments)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		SPClaim result = null;
		using (new SPMonitoredScope("SPClaimProviderOperations.CreateClaim()"))
		{
			List<SPClaim> list = new List<SPClaim>();
			SPClaim sPClaim = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				sPClaim = null;
				try
				{
					sPClaim = item.CreateClaim(arguments);
				}
				catch (Exception)
				{
					sPClaim = null;
				}
				if (sPClaim != null)
				{
					list.Add(sPClaim);
				}
			}
			if (1 == list.Count)
			{
				result = list[0];
			}
		}
		return result;
	}

	public static SPClaim[] ClaimsForEntity(Uri context, SPClaim entity, SPClaimProviderContext claimProviderContext)
	{
		return ClaimsForEntity(context, SPClaimProviderOperationOptions.None, null, entity, claimProviderContext);
	}

	internal static SPClaim[] ClaimsForEntity(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, SPClaim entity, SPClaimProviderContext claimProviderContext)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		using (new SPMonitoredScope("SPClaimProviderOperations.ClaimsForEntity()"))
		{
			List<SPClaim> list = new List<SPClaim>();
			SPClaim[] array = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			IPrincipal currentPrincipal = null;
			try
			{
				currentPrincipal = Thread.CurrentPrincipal;
				Thread.CurrentPrincipal = null;
				foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					if (item.SupportsEntityInformation)
					{
						array = ((claimProviderContext != null) ? item.GetClaimsForEntity(context, entity, claimProviderContext) : item.GetClaimsForEntity(context, entity));
						if (array != null)
						{
							list.AddRange(array);
						}
					}
				}
			}
			finally
			{
				Thread.CurrentPrincipal = currentPrincipal;
			}
			return list.ToArray();
		}
	}

	internal static SPClaim[] ClaimsForEntity(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, SPClaim entity)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		using (new SPMonitoredScope("SPClaimProviderOperations.ClaimsForEntity()"))
		{
			List<SPClaim> list = new List<SPClaim>();
			SPClaim[] array = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			IPrincipal currentPrincipal = null;
			try
			{
				currentPrincipal = Thread.CurrentPrincipal;
				Thread.CurrentPrincipal = null;
				foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					if (item.SupportsEntityInformation)
					{
						array = item.GetClaimsForEntity(context, entity);
						if (array != null)
						{
							list.AddRange(array);
						}
					}
				}
			}
			finally
			{
				Thread.CurrentPrincipal = currentPrincipal;
			}
			return list.ToArray();
		}
	}

	public static SPClaim[] ClaimsForEntity(Uri context, SPClaim entity)
	{
		return ClaimsForEntity(context, SPClaimProviderOperationOptions.None, null, entity);
	}

	public static SPProviderHierarchyTree[] GetHierarchy(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, int numberOfLevels)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (numberOfLevels < 1)
		{
			throw new ArgumentOutOfRangeException("numberOfLevels");
		}
		return GetHierarchy(context, mode, providerNames, entityTypes, numberOfLevels, restrictUserSpecificHierarchy: false);
	}

	public static SPProviderHierarchyTree[] GetHierarchy(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, int numberOfLevels, bool restrictUserSpecificHierarchy)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (numberOfLevels < 1)
		{
			throw new ArgumentOutOfRangeException("numberOfLevels");
		}
		using (new SPMonitoredScope("SPClaimProviderOperations.GetHierarchyRoots()"))
		{
			List<SPProviderHierarchyTree> list = new List<SPProviderHierarchyTree>();
			SPProviderHierarchyTree sPProviderHierarchyTree = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			if (local.HierarchyProvider != null)
			{
				sPProviderHierarchyTree = PeoplePickerDialog.CreateClaimHierarchyProviderTree(local.HierarchyProvider);
				list.Add(sPProviderHierarchyTree);
			}
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				if (item.SupportsHierarchy)
				{
					int numberOfLevels2 = ((restrictUserSpecificHierarchy && item.SupportsUserSpecificHierarchy) ? 1 : numberOfLevels);
					sPProviderHierarchyTree = item.GetHierarchy(context, entityTypes, null, numberOfLevels2);
					list.Add(sPProviderHierarchyTree);
				}
				else
				{
					sPProviderHierarchyTree = new SPProviderHierarchyTree(item.Name);
					sPProviderHierarchyTree.Name = item.GetLocalizedDisplayName();
					list.Add(sPProviderHierarchyTree);
				}
			}
			return list.ToArray();
		}
	}

	public static SPProviderHierarchyTree GetHierarchy(Uri context, SPClaimProviderOperationOptions mode, string providerName, string[] entityTypes, string hierarchyNodeID, int numberOfLevels)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (providerName == null)
		{
			throw new ArgumentNullException("providerName");
		}
		if (numberOfLevels < 1)
		{
			throw new ArgumentOutOfRangeException("numberOfLevels");
		}
		SPProviderHierarchyTree sPProviderHierarchyTree = null;
		using (new SPMonitoredScope("SPClaimProviderOperations.GetHierarchyNode()"))
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			if (local.HierarchyProvider != null && (string.Equals(providerName, local.HierarchyProvider.Name, StringComparison.OrdinalIgnoreCase) || string.Equals(providerName, SPClaimHierarchyProvider.ProviderNamePrefix + local.HierarchyProvider.Name, StringComparison.OrdinalIgnoreCase)))
			{
				sPProviderHierarchyTree = local.HierarchyProvider.GetHierarchy(context, hierarchyNodeID, numberOfLevels);
			}
			else
			{
				using IEnumerator<SPClaimProvider> enumerator = local.GetClaimProvidersForContext(context, mode, new string[1] { providerName }).GetEnumerator();
				if (enumerator.MoveNext())
				{
					SPClaimProvider current = enumerator.Current;
					if (current.SupportsHierarchy)
					{
						sPProviderHierarchyTree = current.GetHierarchy(context, entityTypes, hierarchyNodeID, numberOfLevels);
					}
				}
			}
			if (sPProviderHierarchyTree == null)
			{
				sPProviderHierarchyTree = new SPProviderHierarchyTree(providerName);
			}
		}
		return sPProviderHierarchyTree;
	}

	public static SPProviderHierarchyTree[] Search(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, string searchPattern, int maxCount)
	{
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
		using (new SPMonitoredScope("SPClaimProviderOperations.SearchAll()"))
		{
			List<SPProviderHierarchyTree> list = new List<SPProviderHierarchyTree>();
			SPProviderHierarchyTree sPProviderHierarchyTree = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
			int num = maxCount;
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, providerNames))
			{
				sPProviderHierarchyTree = null;
				if (item.SupportsSearch)
				{
					if (flag && item.GetType() == typeof(SPFormsClaimProvider))
					{
						SPFormsClaimProvider sPFormsClaimProvider = item as SPFormsClaimProvider;
						sPProviderHierarchyTree = sPFormsClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, null, num);
					}
					else if (flag && item.GetType() == typeof(SPAllUserClaimProvider))
					{
						SPAllUserClaimProvider sPAllUserClaimProvider = item as SPAllUserClaimProvider;
						sPProviderHierarchyTree = sPAllUserClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, null, num);
					}
					else
					{
						sPProviderHierarchyTree = item.Search(context, entityTypes, searchPattern, null, num);
					}
				}
				if (sPProviderHierarchyTree != null)
				{
					list.Add(sPProviderHierarchyTree);
					sPProviderHierarchyTree.CalculateCount();
					num -= sPProviderHierarchyTree.Count;
					num = ((num >= 0) ? num : 0);
				}
			}
			if (SPClaimProviderOperationOptions.DisableHierarchyAugmentation != (mode & SPClaimProviderOperationOptions.DisableHierarchyAugmentation))
			{
				list = ListRedistributeHierarchy(list, context, local);
			}
			return list.ToArray();
		}
	}

	public static SPProviderHierarchyTree[] Search(Uri context, SPClaimProviderOperationOptions mode, SPProviderSearchArguments[] providerSearchArguments, string[] entityTypes, string searchPattern)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		if (providerSearchArguments == null)
		{
			throw new ArgumentNullException("providerSearchArguments");
		}
		if (searchPattern == null)
		{
			throw new ArgumentNullException("searchPattern");
		}
		using (new SPMonitoredScope("SPClaimProviderOperations.Search()"))
		{
			List<SPProviderHierarchyTree> list = new List<SPProviderHierarchyTree>();
			SPProviderHierarchyTree sPProviderHierarchyTree = null;
			SPProviderSearchArguments sPProviderSearchArguments = null;
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
			foreach (SPClaimProvider item in local.GetClaimProvidersForContext(context, mode, new SPProviderSearchArgumentNames(providerSearchArguments)))
			{
				sPProviderHierarchyTree = null;
				if (item.SupportsSearch && (sPProviderSearchArguments = ArgumentsForClaimProvider(providerSearchArguments, item.Name)) != null)
				{
					if (flag && item.GetType() == typeof(SPFormsClaimProvider))
					{
						SPFormsClaimProvider sPFormsClaimProvider = item as SPFormsClaimProvider;
						sPProviderHierarchyTree = sPFormsClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, sPProviderSearchArguments.HierarchyNodeID, sPProviderSearchArguments.MaxCount);
					}
					else if (flag && item.GetType() == typeof(SPAllUserClaimProvider))
					{
						SPAllUserClaimProvider sPAllUserClaimProvider = item as SPAllUserClaimProvider;
						sPProviderHierarchyTree = sPAllUserClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, sPProviderSearchArguments.HierarchyNodeID, sPProviderSearchArguments.MaxCount);
					}
					else
					{
						sPProviderHierarchyTree = item.Search(context, entityTypes, searchPattern, sPProviderSearchArguments.HierarchyNodeID, sPProviderSearchArguments.MaxCount);
					}
				}
				if (sPProviderHierarchyTree != null)
				{
					list.Add(sPProviderHierarchyTree);
				}
			}
			if (SPClaimProviderOperationOptions.DisableHierarchyAugmentation != (mode & SPClaimProviderOperationOptions.DisableHierarchyAugmentation))
			{
				list = ListRedistributeHierarchy(list, context, local);
			}
			return list.ToArray();
		}
	}

	public static PickerEntity[] Resolve(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, string resolveInput)
	{
		PickerEntity[] array = null;
		mode |= SPClaimProviderOperationOptions.OverrideVisibleConfiguration;
		return ResolveValue(context, mode, providerNames, entityTypes, resolveInput);
	}

	public static PickerEntity[] Resolve(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, SPClaim resolveInput)
	{
		PickerEntity[] array = null;
		mode |= SPClaimProviderOperationOptions.OverrideVisibleConfiguration;
		return ResolveValue(context, mode, providerNames, entityTypes, resolveInput);
	}
}
