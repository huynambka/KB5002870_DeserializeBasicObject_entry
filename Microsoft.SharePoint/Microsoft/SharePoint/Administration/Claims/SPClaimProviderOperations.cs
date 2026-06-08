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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B3D RID: 6973
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPClaimProviderOperations
	{
		// Token: 0x06011575 RID: 71029 RVA: 0x006BFA54 File Offset: 0x006BDC54
		private static SPProviderSearchArguments ArgumentsForClaimProvider(SPProviderSearchArguments[] searchArguments, string provider)
		{
			foreach (SPProviderSearchArguments spproviderSearchArguments in searchArguments)
			{
				if (string.Equals(spproviderSearchArguments.ProviderName, provider))
				{
					return spproviderSearchArguments;
				}
			}
			return null;
		}

		// Token: 0x06011576 RID: 71030 RVA: 0x006BFA8C File Offset: 0x006BDC8C
		private static List<SPProviderHierarchyTree> ListRedistributeHierarchy(List<SPProviderHierarchyTree> list, Uri context, SPClaimProviderManager manager)
		{
			if (manager.HierarchyProvider != null)
			{
				SPProviderHierarchyTree spproviderHierarchyTree = PeoplePickerDialog.CreateClaimHierarchyProviderTree(manager.HierarchyProvider);
				try
				{
					List<SPProviderHierarchyTree> list2 = new List<SPProviderHierarchyTree>(list);
					manager.HierarchyProvider.FillHierarchy(context, list2, spproviderHierarchyTree);
					manager.HierarchyProvider.FillMetadata(context, spproviderHierarchyTree);
					list = list2;
					list.Add(spproviderHierarchyTree);
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(1718759798U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", new object[] { "Claims call manager.HierarchyProvider.FillHierarchy failed", ex.Message, ex.StackTrace });
				}
			}
			return list;
		}

		// Token: 0x06011577 RID: 71031 RVA: 0x006BFB34 File Offset: 0x006BDD34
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
			ULS.SendTraceTag(4498132U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Checking a login string to see if it represents a dynamic claim. Context: {0}, Login: {1}", new object[] { context, login });
			if (!SPClaimEncodingManager.IsEncodedClaim(login))
			{
				ULS.SendTraceTag(4498134U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The supplied login string is not an encoded claim. Context: {0}, Login: {1}", new object[] { context, login });
				return false;
			}
			SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(login);
			if (spclaim == null)
			{
				ULS.SendTraceTag(4498135U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The supplied login string was an encoded claim, but SPClaimEncodingManager.DecodeClaim returned null. Context: {0}, Login: {1}", new object[] { context, login });
				return false;
			}
			return SPClaimProviderOperations.IsDynamicClaim(context, SPClaimProviderOperationOptions.None, spclaim);
		}

		// Token: 0x06011578 RID: 71032 RVA: 0x006BFBF4 File Offset: 0x006BDDF4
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
			ULS.SendTraceTag(4498136U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Checking a claim to see if it is issued dynamically. Context: {0}, Claim: {1}", new object[]
			{
				context,
				claim.ToString(true)
			});
			bool flag = false;
			List<string> list = new List<string>();
			using (new SPMonitoredScope("SPClaimProviderOperations.IsDynamicClaim()"))
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, options, null))
				{
					if (spclaimProvider.SupportsDynamicClaims && spclaimProvider.IsDynamicClaimInternal(context, claim))
					{
						ULS.SendTraceTag(4498138U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Claim provider said a claim was dynamic. Claim provider name: {0}, Claim: {1}", new object[]
						{
							spclaimProvider.Name,
							claim.ToString(true)
						});
						flag = true;
						list.Add(spclaimProvider.Name);
					}
				}
				if (list.Count > 1)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text in list)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(text);
					}
					ULS.SendTraceTag(4498139U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Multiple claim providers say a claim is dynamic! Claim provider names: '{0}', Claim: {1}", new object[]
					{
						stringBuilder.ToString(),
						claim.ToString(true)
					});
				}
			}
			return flag;
		}

		// Token: 0x06011579 RID: 71033 RVA: 0x006BFDE4 File Offset: 0x006BDFE4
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
			using (new SPMonitoredScope("SPClaimProviderOperations.GetDynamicClaimsForEntity()", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, options, null))
				{
					if (spclaimProvider.SupportsDynamicClaims)
					{
						BitArray dynamicClaimsForEntityInternal = spclaimProvider.GetDynamicClaimsForEntityInternal(context, claim, inputClaims);
						if (dynamicClaimsForEntityInternal == null)
						{
							return null;
						}
						if (dynamicClaimsForEntityInternal.Count != bitArray.Count)
						{
							ULS.SendTraceTag(4498141U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimProvider.GetDynamicClaimsForEntityInternal returned a bitmask of an unexpected length. We are ignoring this bitmask and continuing to process, but be aware this claim provider is not conforming to required behavior and needs developer attention. Claim provider name: {0} Expected length: {1}, Actual length: {2}", new object[] { spclaimProvider.Name, bitArray.Count, dynamicClaimsForEntityInternal.Count });
						}
						else
						{
							if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx))
							{
								ULS.SendTraceTag(4498142U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "SPClaimProvider.GetDynamicClaimsForEntityInternal returned a valid claims bitmask. Claim provider name: {0}, Current return bitmask: {1}, Provider bitmask: {2}", new object[]
								{
									spclaimProvider.Name,
									bitArray.ToBitString(),
									dynamicClaimsForEntityInternal.ToBitString(),
									bitArray.Or(dynamicClaimsForEntityInternal).ToBitString()
								});
							}
							bitArray = bitArray.Or(dynamicClaimsForEntityInternal);
						}
					}
				}
			}
			return bitArray;
		}

		// Token: 0x0601157A RID: 71034 RVA: 0x006BFFA8 File Offset: 0x006BE1A8
		internal static PickerEntity[] ResolveValue(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, string resolveInput)
		{
			SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(22389786U), ULSCat.msoulscat_WSS_Resolve, "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22389787U), ULSCat.msoulscat_WSS_Resolve, "resolveInput", resolveInput);
			PickerEntity[] array;
			using (new SPMonitoredScope("SPClaimProviderOperations.Resolve()"))
			{
				List<PickerEntity> list = new List<PickerEntity>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					if (spclaimProvider.SupportsResolve)
					{
						if (flag && spclaimProvider.GetType() == typeof(SPFormsClaimProvider))
						{
							SPFormsClaimProvider spformsClaimProvider = spclaimProvider as SPFormsClaimProvider;
							list.AddRange(spformsClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
						}
						else if (flag && spclaimProvider.GetType() == typeof(SPAllUserClaimProvider))
						{
							SPAllUserClaimProvider spallUserClaimProvider = spclaimProvider as SPAllUserClaimProvider;
							list.AddRange(spallUserClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
						}
						else
						{
							list.AddRange(spclaimProvider.Resolve(context, entityTypes, resolveInput));
						}
					}
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x0601157B RID: 71035 RVA: 0x006C00FC File Offset: 0x006BE2FC
		internal static PickerEntity[] ResolveValue(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, SPClaim resolveInput)
		{
			SPArgumentHelper.LogAndThrowOnRelative(TaggingUtilities.ReserveTag(22389788U), ULSCat.msoulscat_WSS_Resolve, "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22389789U), ULSCat.msoulscat_WSS_Resolve, "resolveInput", resolveInput);
			PickerEntity[] array;
			using (new SPMonitoredScope("SPClaimProviderOperations.ResolveClaim()"))
			{
				List<PickerEntity> list = new List<PickerEntity>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					if (spclaimProvider.SupportsResolve)
					{
						if (flag && spclaimProvider.GetType() == typeof(SPFormsClaimProvider))
						{
							SPFormsClaimProvider spformsClaimProvider = spclaimProvider as SPFormsClaimProvider;
							list.AddRange(spformsClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
						}
						else if (flag && spclaimProvider.GetType() == typeof(SPAllUserClaimProvider))
						{
							SPAllUserClaimProvider spallUserClaimProvider = spclaimProvider as SPAllUserClaimProvider;
							list.AddRange(spallUserClaimProvider.ResolveMultiZone(context, entityTypes, resolveInput));
						}
						else
						{
							list.AddRange(spclaimProvider.Resolve(context, entityTypes, resolveInput));
						}
					}
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x0601157C RID: 71036 RVA: 0x006C0250 File Offset: 0x006BE450
		public static bool IsClaimsMode(Uri context)
		{
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			bool flag = false;
			using (new SPMonitoredScope("SPClaimProviderOperations.IsClaimsMode()"))
			{
				SPWebApplication spwebApplication = SPWebApplication.Lookup(context, true);
				if (null != spwebApplication)
				{
					flag = spwebApplication.UseClaimsAuthentication;
				}
			}
			return flag;
		}

		// Token: 0x0601157D RID: 71037 RVA: 0x006C02B4 File Offset: 0x006BE4B4
		public static string[] ClaimTypes(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
		{
			string[] array2;
			using (new SPMonitoredScope("SPClaimProviderOperations.ClaimTypes()"))
			{
				HashSet<string> hashSet = new HashSet<string>(SPClaimProviderManager.BasicClaimTypes);
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					string[] array = spclaimProvider.ClaimTypes();
					if (array != null)
					{
						hashSet.UnionWith(array);
					}
				}
				array2 = new string[hashSet.Count];
				hashSet.CopyTo(array2);
			}
			return array2;
		}

		// Token: 0x0601157E RID: 71038 RVA: 0x006C0364 File Offset: 0x006BE564
		public static string[] ClaimValueTypes(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
		{
			string[] array2;
			using (new SPMonitoredScope("SPClaimProviderOperations.ClaimValueTypes()"))
			{
				HashSet<string> hashSet = new HashSet<string>(SPClaimProviderManager.BasicClaimValueTypes);
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					string[] array = spclaimProvider.ClaimValueTypes();
					if (array != null)
					{
						hashSet.UnionWith(array);
					}
				}
				array2 = new string[hashSet.Count];
				hashSet.CopyTo(array2);
			}
			return array2;
		}

		// Token: 0x0601157F RID: 71039 RVA: 0x006C0414 File Offset: 0x006BE614
		public static string[] EntityTypes(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
		{
			string[] array2;
			using (new SPMonitoredScope("SPClaimProviderOperations.EntityTypes()"))
			{
				HashSet<string> hashSet = new HashSet<string>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					string[] array = spclaimProvider.EntityTypes();
					if (array != null)
					{
						hashSet.UnionWith(array);
					}
				}
				array2 = new string[hashSet.Count];
				hashSet.CopyTo(array2);
			}
			return array2;
		}

		// Token: 0x06011580 RID: 71040 RVA: 0x006C04C0 File Offset: 0x006BE6C0
		public static SPProviderSchema[] ProviderSchemas(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames)
		{
			SPProviderSchema[] array;
			using (new SPMonitoredScope("SPClaimProviderOperations.ProviderSchemas()"))
			{
				List<SPProviderSchema> list = new List<SPProviderSchema>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					if (spclaimProvider.SupportsSearch || spclaimProvider.SupportsResolve)
					{
						SPProviderSchema schema = spclaimProvider.Schema;
						list.Add(schema);
					}
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06011581 RID: 71041 RVA: 0x006C056C File Offset: 0x006BE76C
		public static SPProviderSchema HierarchyProviderSchema()
		{
			SPProviderSchema spproviderSchema = null;
			using (new SPMonitoredScope("SPClaimProviderOperations.HierarchyProviderSchema()"))
			{
				if (SPClaimProviderManager.Local.HierarchyProvider != null)
				{
					spproviderSchema = SPClaimProviderManager.Local.HierarchyProvider.Schema;
				}
			}
			return spproviderSchema;
		}

		// Token: 0x06011582 RID: 71042 RVA: 0x006C05C0 File Offset: 0x006BE7C0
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
			SPClaim spclaim = null;
			using (new SPMonitoredScope("SPClaimProviderOperations.CreateClaim()"))
			{
				List<SPClaim> list = new List<SPClaim>();
				SPClaim spclaim2 = null;
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					spclaim2 = null;
					try
					{
						spclaim2 = spclaimProvider.CreateClaim(arguments);
					}
					catch (Exception)
					{
						spclaim2 = null;
					}
					if (spclaim2 != null)
					{
						list.Add(spclaim2);
					}
				}
				if (1 == list.Count)
				{
					spclaim = list[0];
				}
			}
			return spclaim;
		}

		// Token: 0x06011583 RID: 71043 RVA: 0x006C06A4 File Offset: 0x006BE8A4
		public static SPClaim[] ClaimsForEntity(Uri context, SPClaim entity, SPClaimProviderContext claimProviderContext)
		{
			return SPClaimProviderOperations.ClaimsForEntity(context, SPClaimProviderOperationOptions.None, null, entity, claimProviderContext);
		}

		// Token: 0x06011584 RID: 71044 RVA: 0x006C06B0 File Offset: 0x006BE8B0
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
			SPClaim[] array2;
			using (new SPMonitoredScope("SPClaimProviderOperations.ClaimsForEntity()"))
			{
				List<SPClaim> list = new List<SPClaim>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				IPrincipal principal = null;
				try
				{
					principal = Thread.CurrentPrincipal;
					Thread.CurrentPrincipal = null;
					foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
					{
						if (spclaimProvider.SupportsEntityInformation)
						{
							SPClaim[] array;
							if (claimProviderContext == null)
							{
								array = spclaimProvider.GetClaimsForEntity(context, entity);
							}
							else
							{
								array = spclaimProvider.GetClaimsForEntity(context, entity, claimProviderContext);
							}
							if (array != null)
							{
								list.AddRange(array);
							}
						}
					}
				}
				finally
				{
					Thread.CurrentPrincipal = principal;
				}
				array2 = list.ToArray();
			}
			return array2;
		}

		// Token: 0x06011585 RID: 71045 RVA: 0x006C07B4 File Offset: 0x006BE9B4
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
			SPClaim[] array;
			using (new SPMonitoredScope("SPClaimProviderOperations.ClaimsForEntity()"))
			{
				List<SPClaim> list = new List<SPClaim>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				IPrincipal principal = null;
				try
				{
					principal = Thread.CurrentPrincipal;
					Thread.CurrentPrincipal = null;
					foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
					{
						if (spclaimProvider.SupportsEntityInformation)
						{
							SPClaim[] claimsForEntity = spclaimProvider.GetClaimsForEntity(context, entity);
							if (claimsForEntity != null)
							{
								list.AddRange(claimsForEntity);
							}
						}
					}
				}
				finally
				{
					Thread.CurrentPrincipal = principal;
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06011586 RID: 71046 RVA: 0x006C08A4 File Offset: 0x006BEAA4
		public static SPClaim[] ClaimsForEntity(Uri context, SPClaim entity)
		{
			return SPClaimProviderOperations.ClaimsForEntity(context, SPClaimProviderOperationOptions.None, null, entity);
		}

		// Token: 0x06011587 RID: 71047 RVA: 0x006C08AF File Offset: 0x006BEAAF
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
			return SPClaimProviderOperations.GetHierarchy(context, mode, providerNames, entityTypes, numberOfLevels, false);
		}

		// Token: 0x06011588 RID: 71048 RVA: 0x006C08E4 File Offset: 0x006BEAE4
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
			SPProviderHierarchyTree[] array;
			using (new SPMonitoredScope("SPClaimProviderOperations.GetHierarchyRoots()"))
			{
				List<SPProviderHierarchyTree> list = new List<SPProviderHierarchyTree>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				if (local.HierarchyProvider != null)
				{
					SPProviderHierarchyTree spproviderHierarchyTree = PeoplePickerDialog.CreateClaimHierarchyProviderTree(local.HierarchyProvider);
					list.Add(spproviderHierarchyTree);
				}
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					if (spclaimProvider.SupportsHierarchy)
					{
						int num = ((restrictUserSpecificHierarchy && spclaimProvider.SupportsUserSpecificHierarchy) ? 1 : numberOfLevels);
						SPProviderHierarchyTree spproviderHierarchyTree = spclaimProvider.GetHierarchy(context, entityTypes, null, num);
						list.Add(spproviderHierarchyTree);
					}
					else
					{
						list.Add(new SPProviderHierarchyTree(spclaimProvider.Name)
						{
							Name = spclaimProvider.GetLocalizedDisplayName()
						});
					}
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06011589 RID: 71049 RVA: 0x006C0A04 File Offset: 0x006BEC04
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
			SPProviderHierarchyTree spproviderHierarchyTree = null;
			using (new SPMonitoredScope("SPClaimProviderOperations.GetHierarchyNode()"))
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				if (local.HierarchyProvider != null && (string.Equals(providerName, local.HierarchyProvider.Name, StringComparison.OrdinalIgnoreCase) || string.Equals(providerName, SPClaimHierarchyProvider.ProviderNamePrefix + local.HierarchyProvider.Name, StringComparison.OrdinalIgnoreCase)))
				{
					spproviderHierarchyTree = local.HierarchyProvider.GetHierarchy(context, hierarchyNodeID, numberOfLevels);
				}
				else
				{
					using (IEnumerator<SPClaimProvider> enumerator = local.GetClaimProvidersForContext(context, mode, new string[] { providerName }).GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							SPClaimProvider spclaimProvider = enumerator.Current;
							if (spclaimProvider.SupportsHierarchy)
							{
								spproviderHierarchyTree = spclaimProvider.GetHierarchy(context, entityTypes, hierarchyNodeID, numberOfLevels);
							}
						}
					}
				}
				if (spproviderHierarchyTree == null)
				{
					spproviderHierarchyTree = new SPProviderHierarchyTree(providerName);
				}
			}
			return spproviderHierarchyTree;
		}

		// Token: 0x0601158A RID: 71050 RVA: 0x006C0B2C File Offset: 0x006BED2C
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
			SPProviderHierarchyTree[] array;
			using (new SPMonitoredScope("SPClaimProviderOperations.SearchAll()"))
			{
				List<SPProviderHierarchyTree> list = new List<SPProviderHierarchyTree>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
				int num = maxCount;
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, providerNames))
				{
					SPProviderHierarchyTree spproviderHierarchyTree = null;
					if (spclaimProvider.SupportsSearch)
					{
						if (flag && spclaimProvider.GetType() == typeof(SPFormsClaimProvider))
						{
							SPFormsClaimProvider spformsClaimProvider = spclaimProvider as SPFormsClaimProvider;
							spproviderHierarchyTree = spformsClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, null, num);
						}
						else if (flag && spclaimProvider.GetType() == typeof(SPAllUserClaimProvider))
						{
							SPAllUserClaimProvider spallUserClaimProvider = spclaimProvider as SPAllUserClaimProvider;
							spproviderHierarchyTree = spallUserClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, null, num);
						}
						else
						{
							spproviderHierarchyTree = spclaimProvider.Search(context, entityTypes, searchPattern, null, num);
						}
					}
					if (spproviderHierarchyTree != null)
					{
						list.Add(spproviderHierarchyTree);
						spproviderHierarchyTree.CalculateCount();
						num -= spproviderHierarchyTree.Count;
						num = ((num < 0) ? 0 : num);
					}
				}
				if (SPClaimProviderOperationOptions.DisableHierarchyAugmentation != (mode & SPClaimProviderOperationOptions.DisableHierarchyAugmentation))
				{
					list = SPClaimProviderOperations.ListRedistributeHierarchy(list, context, local);
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x0601158B RID: 71051 RVA: 0x006C0CD4 File Offset: 0x006BEED4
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
			SPProviderHierarchyTree[] array;
			using (new SPMonitoredScope("SPClaimProviderOperations.Search()"))
			{
				List<SPProviderHierarchyTree> list = new List<SPProviderHierarchyTree>();
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				bool flag = SPClaimProviderOperationOptions.AllZones == (mode & SPClaimProviderOperationOptions.AllZones);
				foreach (SPClaimProvider spclaimProvider in local.GetClaimProvidersForContext(context, mode, new SPProviderSearchArgumentNames(providerSearchArguments)))
				{
					SPProviderHierarchyTree spproviderHierarchyTree = null;
					SPProviderSearchArguments spproviderSearchArguments;
					if (spclaimProvider.SupportsSearch && (spproviderSearchArguments = SPClaimProviderOperations.ArgumentsForClaimProvider(providerSearchArguments, spclaimProvider.Name)) != null)
					{
						if (flag && spclaimProvider.GetType() == typeof(SPFormsClaimProvider))
						{
							SPFormsClaimProvider spformsClaimProvider = spclaimProvider as SPFormsClaimProvider;
							spproviderHierarchyTree = spformsClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, spproviderSearchArguments.HierarchyNodeID, spproviderSearchArguments.MaxCount);
						}
						else if (flag && spclaimProvider.GetType() == typeof(SPAllUserClaimProvider))
						{
							SPAllUserClaimProvider spallUserClaimProvider = spclaimProvider as SPAllUserClaimProvider;
							spproviderHierarchyTree = spallUserClaimProvider.SearchMultiZone(context, entityTypes, searchPattern, spproviderSearchArguments.HierarchyNodeID, spproviderSearchArguments.MaxCount);
						}
						else
						{
							spproviderHierarchyTree = spclaimProvider.Search(context, entityTypes, searchPattern, spproviderSearchArguments.HierarchyNodeID, spproviderSearchArguments.MaxCount);
						}
					}
					if (spproviderHierarchyTree != null)
					{
						list.Add(spproviderHierarchyTree);
					}
				}
				if (SPClaimProviderOperationOptions.DisableHierarchyAugmentation != (mode & SPClaimProviderOperationOptions.DisableHierarchyAugmentation))
				{
					list = SPClaimProviderOperations.ListRedistributeHierarchy(list, context, local);
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x0601158C RID: 71052 RVA: 0x006C0E94 File Offset: 0x006BF094
		public static PickerEntity[] Resolve(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, string resolveInput)
		{
			mode |= SPClaimProviderOperationOptions.OverrideVisibleConfiguration;
			return SPClaimProviderOperations.ResolveValue(context, mode, providerNames, entityTypes, resolveInput);
		}

		// Token: 0x0601158D RID: 71053 RVA: 0x006C0EB8 File Offset: 0x006BF0B8
		public static PickerEntity[] Resolve(Uri context, SPClaimProviderOperationOptions mode, string[] providerNames, string[] entityTypes, SPClaim resolveInput)
		{
			mode |= SPClaimProviderOperationOptions.OverrideVisibleConfiguration;
			return SPClaimProviderOperations.ResolveValue(context, mode, providerNames, entityTypes, resolveInput);
		}
	}
}
