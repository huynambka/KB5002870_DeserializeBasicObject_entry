using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.ClaimProviders;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OrganizationClaimHierarchyProvider : SPClaimHierarchyProvider
{
	public override string Name => StringResourceManager.GetString((LocStringId)7943);

	private static bool IsUserProfileApplicationProxyAvailableForContext(SPServiceContext serviceContext)
	{
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(serviceContext);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)proxy)
		{
			return true;
		}
		return false;
	}

	private static bool IsKnownUserClaimType(string claimType)
	{
		if (claimType.Equals(SPClaimTypes.UserIdentifier) || claimType.Equals(SPClaimTypes.UserLogonName))
		{
			return true;
		}
		return false;
	}

	private static bool IsKnownOrganizationClaimType(string claimType)
	{
		if (claimType.Equals(ClaimProvider.OrganizationClaimType))
		{
			return true;
		}
		return false;
	}

	private static string GetNormalizedHierarchyIdentifier(object identifier)
	{
		string text = identifier as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.ToLowerInvariant();
		}
		return text;
	}

	internal static SPProviderHierarchyNode AddOrganizationToNode(SPProviderHierarchyElement node, OrganizationProfile organization)
	{
		SPProviderHierarchyNode val = CreateHierarchyNode(node, organization);
		node.AddChild(val);
		return val;
	}

	internal static void AddEntityToTree(ProfileMasterCache cacheTree, SPProviderHierarchyTree providerTree, PickerEntity entity, OrganizationProfile hierarchyOrganization)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		if (cacheTree == null)
		{
			throw new ArgumentNullException("cacheTree");
		}
		if (providerTree == null)
		{
			throw new ArgumentNullException("providerTree");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (hierarchyOrganization == null)
		{
			throw new ArgumentNullException("hierarchyOrganization");
		}
		if (hierarchyOrganization != null)
		{
			ProfileTreeNodeOrganization profileTreeNodeOrganization = cacheTree.GetProfileTreeNodeForOrganization(hierarchyOrganization.RecordId);
			Stack<ProfileTreeNodeOrganization> stack = new Stack<ProfileTreeNodeOrganization>();
			while (profileTreeNodeOrganization != null && ProfileType.Organization == profileTreeNodeOrganization.ParentType && !stack.Contains(profileTreeNodeOrganization))
			{
				stack.Push(profileTreeNodeOrganization);
				profileTreeNodeOrganization = (ProfileTreeNodeOrganization)profileTreeNodeOrganization.GetParent();
			}
			SPProviderHierarchyElement val = (SPProviderHierarchyElement)(object)providerTree;
			if (stack.Count > 0)
			{
				profileTreeNodeOrganization = stack.Pop();
			}
			while (profileTreeNodeOrganization != null && val.HasChild(profileTreeNodeOrganization.ProfileId))
			{
				val = (SPProviderHierarchyElement)(object)val.GetChild(profileTreeNodeOrganization.ProfileId);
				profileTreeNodeOrganization = null;
				if (stack.Count > 0)
				{
					profileTreeNodeOrganization = stack.Pop();
				}
			}
			SPProviderHierarchyNode val2 = null;
			while (profileTreeNodeOrganization != null)
			{
				val2 = new SPProviderHierarchyNode(((SPProviderHierarchyElement)providerTree).ProviderName, profileTreeNodeOrganization.DisplayName, profileTreeNodeOrganization.ProfileId, !profileTreeNodeOrganization.HasChildren);
				val.AddChild(val2);
				ULS.SendTraceTag(1701148213u, ULSCat.msoulscat_SPS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Adding child node '{0}' to tree node '{1}'.", new object[2]
				{
					((SPProviderHierarchyElement)val2).HierarchyNodeID,
					val.HierarchyNodeID
				}));
				val = (SPProviderHierarchyElement)(object)val2;
				profileTreeNodeOrganization = null;
				if (stack.Count > 0)
				{
					profileTreeNodeOrganization = stack.Pop();
				}
			}
			val.AddEntity(entity);
			ULS.SendTraceTag(1701148214u, ULSCat.msoulscat_SPS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Adding entity '{0}' to tree node '{1}'.", new object[2] { entity.Key, val.HierarchyNodeID }));
		}
		else
		{
			((SPProviderHierarchyElement)providerTree).AddEntity(entity);
			ULS.SendTraceTag(1701148215u, ULSCat.msoulscat_SPS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "Adding entity '{0}' to root of tree.", new object[1] { entity.Key }));
		}
	}

	internal static void FillProfileEntitiesFromHierarchyElement(SPProviderHierarchyElement hierarchy, List<PickerEntity> entities, List<string> users)
	{
		FillProfileEntitiesFromHierarchyElement(hierarchy, entities, users, null);
	}

	internal static void FillProfileEntitiesFromHierarchyElement(SPProviderHierarchyElement hierarchy, List<PickerEntity> entities, List<string> users, Dictionary<SPProviderHierarchyElement, List<PickerEntity>> removalDictionary)
	{
		List<PickerEntity> list = new List<PickerEntity>();
		foreach (PickerEntity entityDatum in hierarchy.EntityData)
		{
			if (!IsKnownUserClaimType(entityDatum.Claim.ClaimType) && !IsKnownOrganizationClaimType(entityDatum.Claim.ClaimType))
			{
				continue;
			}
			if (IsKnownUserClaimType(entityDatum.Claim.ClaimType))
			{
				string text = entityDatum.HierarchyIdentifier as string;
				if (!string.IsNullOrEmpty(text))
				{
					users.Add(text);
				}
			}
			entities.Add(entityDatum);
			list.Add(entityDatum);
		}
		removalDictionary?.Add(hierarchy, list);
		if (hierarchy.Children.Length > 0)
		{
			SPProviderHierarchyNode[] children = hierarchy.Children;
			for (int i = 0; i < children.Length; i++)
			{
				SPProviderHierarchyElement hierarchy2 = (SPProviderHierarchyElement)(object)children[i];
				FillProfileEntitiesFromHierarchyElement(hierarchy2, entities, users, removalDictionary);
			}
		}
		hierarchy.Count = -1;
	}

	internal static SPProviderHierarchyNode CreateHierarchyNode(SPProviderHierarchyElement providerNode, OrganizationProfile organization)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (organization == null)
		{
			throw new ArgumentNullException("organization");
		}
		return new SPProviderHierarchyNode(providerNode.ProviderName, organization.DisplayName, organization.RecordId.ToString(CultureInfo.InvariantCulture), !organization.HasChildren);
	}

	internal static ProfileBase GetProfileFromPickerEntity(UserProfileManager userManager, OrganizationProfileManager orgManager, PickerEntity pe)
	{
		ProfileBase result = null;
		if (pe.HierarchyIdentifier != null)
		{
			if (IsKnownUserClaimType(pe.Claim.ClaimType))
			{
				try
				{
					result = userManager.GetUserProfile((string)pe.HierarchyIdentifier);
				}
				catch (UserNotFoundException)
				{
					ULS.SendTraceTag(1701148216u, ULSCat.msoulscat_SPS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "No UserProfile exists for entity {0}.", new object[1] { pe.Key }));
				}
			}
			else if (SPClaimEntityTypes.Equals(ClaimProvider.OrganizationEntityType, pe.EntityType))
			{
				try
				{
					result = orgManager.GetOrganizationProfile((Guid)pe.HierarchyIdentifier);
				}
				catch (OrganizationNotFoundException)
				{
					ULS.SendTraceTag(1701148217u, ULSCat.msoulscat_SPS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "No OrganizationProfile exists for entity {0}.", new object[1] { pe.Key }));
				}
			}
		}
		return result;
	}

	internal static Hashtable GetUserProfilesFromAccountNames(UserProfileManager userManager, List<string> users)
	{
		if (userManager == null)
		{
			throw new ArgumentException("Parameter is null", "userManager");
		}
		if (users == null || users.Count == 0)
		{
			return null;
		}
		long lFailedCount = 0L;
		List<string> accountList = new List<string>(users.Distinct());
		List<UserProfile> bulkUserProfilesByAccount = UserProfileCache.GetBulkUserProfilesByAccount(userManager, accountList, includeNullsForUnresolvableUsers: true, ref lFailedCount);
		Hashtable hashtable = new Hashtable();
		foreach (UserProfile item in bulkUserProfilesByAccount)
		{
			if (item != null)
			{
				string normalizedHierarchyIdentifier = GetNormalizedHierarchyIdentifier(item["AccountName"].Value);
				if (!string.IsNullOrEmpty(normalizedHierarchyIdentifier))
				{
					hashtable.Add(normalizedHierarchyIdentifier, item);
				}
			}
		}
		return hashtable;
	}

	internal static void FillHierarchy(SPServiceContext serviceContext, List<SPProviderHierarchyTree> inHierarchies, SPProviderHierarchyTree result)
	{
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(serviceContext);
		Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(serviceContext);
		Guid partitionID = rawPartitionID;
		FillHierarchy(proxy, partitionID, inHierarchies, result);
	}

	internal static void FillHierarchy(UserProfileApplicationProxy proxy, Guid partitionID, List<SPProviderHierarchyTree> inHierarchies, SPProviderHierarchyTree result)
	{
		ProfileMasterCache profileMasterCache = ProfileMasterCache.GetProfileMasterCache(proxy, partitionID);
		UserProfileManager userManager = new UserProfileManager(proxy, partitionID);
		OrganizationProfileManager organizationProfileManager = new OrganizationProfileManager(proxy, partitionID);
		List<PickerEntity> list = new List<PickerEntity>();
		List<string> users = new List<string>();
		Dictionary<SPProviderHierarchyElement, List<PickerEntity>> dictionary = new Dictionary<SPProviderHierarchyElement, List<PickerEntity>>();
		foreach (SPProviderHierarchyTree inHierarchy in inHierarchies)
		{
			FillProfileEntitiesFromHierarchyElement((SPProviderHierarchyElement)(object)inHierarchy, list, users, dictionary);
		}
		Hashtable userProfilesFromAccountNames = GetUserProfilesFromAccountNames(userManager, users);
		List<long> list2 = new List<long>();
		foreach (PickerEntity item2 in list)
		{
			string normalizedHierarchyIdentifier = GetNormalizedHierarchyIdentifier(item2.HierarchyIdentifier);
			if (!string.IsNullOrEmpty(normalizedHierarchyIdentifier) && IsKnownUserClaimType(item2.Claim.ClaimType))
			{
				ProfileBase profileBase = (ProfileBase)userProfilesFromAccountNames[normalizedHierarchyIdentifier];
				if (profileBase != null)
				{
					list2.Add(profileBase.RecordId);
				}
			}
		}
		Dictionary<object, List<Guid>> userOrgMapping;
		Dictionary<Guid, OrganizationProfile> bulkOrganizationProfileByUserID = organizationProfileManager.GetBulkOrganizationProfileByUserID(list2, out userOrgMapping);
		foreach (PickerEntity item3 in list)
		{
			ProfileBase profileBase2 = null;
			List<OrganizationProfile> list3 = null;
			string normalizedHierarchyIdentifier2 = GetNormalizedHierarchyIdentifier(item3.HierarchyIdentifier);
			if (!string.IsNullOrEmpty(normalizedHierarchyIdentifier2))
			{
				if (IsKnownUserClaimType(item3.Claim.ClaimType))
				{
					profileBase2 = (ProfileBase)userProfilesFromAccountNames[normalizedHierarchyIdentifier2];
					if (profileBase2 != null)
					{
						userOrgMapping.TryGetValue(profileBase2.RecordId, out var value);
						if (value != null)
						{
							list3 = new List<OrganizationProfile>();
							foreach (Guid item4 in value)
							{
								OrganizationProfile value2 = null;
								bulkOrganizationProfileByUserID.TryGetValue(item4, out value2);
								if (value2 != null && !list3.Contains(value2))
								{
									list3.Add(value2);
								}
							}
						}
					}
				}
				else
				{
					profileBase2 = GetProfileFromPickerEntity(userManager, organizationProfileManager, item3);
					if (profileBase2 is OrganizationProfile item)
					{
						List<OrganizationProfile> list4 = new List<OrganizationProfile>();
						list4.Add(item);
						list3 = list4;
					}
				}
			}
			if (list3 != null)
			{
				foreach (OrganizationProfile item5 in list3)
				{
					AddEntityToTree(profileMasterCache, result, item3, item5);
				}
			}
			else
			{
				((SPProviderHierarchyElement)result).AddEntity(item3);
			}
		}
		foreach (KeyValuePair<SPProviderHierarchyElement, List<PickerEntity>> item6 in dictionary)
		{
			foreach (PickerEntity item7 in item6.Value)
			{
				item6.Key.EntityData.Remove(item7);
			}
		}
	}

	public override void FillSchema(SPProviderSchema schema)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		if (schema == null)
		{
			throw new ArgumentNullException("schema");
		}
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Email, SPResource.GetString("ClaimProvider_SchemaElementNames_Email", new object[0]), (SPSchemaElementType)1));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.JobTitle, SPResource.GetString("ClaimProvider_SchemaElementNames_JobTitle", new object[0]), (SPSchemaElementType)3));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Department, SPResource.GetString("ClaimProvider_SchemaElementNames_Department", new object[0]), (SPSchemaElementType)3));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.SIPAddress, SPResource.GetString("ClaimProvider_SchemaElementNames_SIPAddress", new object[0]), (SPSchemaElementType)1));
		schema.AddSchemaElement(new SPSchemaElement(PeopleEditorEntityDataKeys.Location, SPResource.GetString("ClaimProvider_SchemaElementNames_Location", new object[0]), (SPSchemaElementType)1));
		schema.AddSchemaElement(new SPSchemaElement(EntityDataKeys.Picture, StringResourceManager.GetString((LocStringId)7940), (SPSchemaElementType)2));
	}

	public override void FillHierarchy(Uri context, List<SPProviderHierarchyTree> inHierarchies, SPProviderHierarchyTree result)
	{
		if (inHierarchies == null)
		{
			throw new ArgumentNullException("inHierarchies");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (inHierarchies.Count != 0)
		{
			SPServiceContext serviceContextFromUri = ClaimProvider.GetServiceContextFromUri(context);
			if (!(serviceContextFromUri == (SPServiceContext)null) && IsUserProfileApplicationProxyAvailableForContext(serviceContextFromUri))
			{
				FillHierarchy(serviceContextFromUri, inHierarchies, result);
			}
		}
	}

	public override void FillMetadata(Uri context, SPProviderHierarchyTree hierarchy)
	{
		if (hierarchy == null)
		{
			throw new ArgumentNullException("hierarchy");
		}
		SPServiceContext serviceContextFromUri = ClaimProvider.GetServiceContextFromUri(context);
		if (serviceContextFromUri == (SPServiceContext)null || !IsUserProfileApplicationProxyAvailableForContext(serviceContextFromUri))
		{
			return;
		}
		List<PickerEntity> list = new List<PickerEntity>();
		List<string> users = new List<string>();
		FillProfileEntitiesFromHierarchyElement((SPProviderHierarchyElement)(object)hierarchy, list, users);
		if (list == null || list.Count == 0)
		{
			return;
		}
		UserProfileManager userManager = new UserProfileManager(serviceContextFromUri);
		OrganizationProfileManager orgManager = new OrganizationProfileManager(serviceContextFromUri);
		Hashtable userProfilesFromAccountNames = GetUserProfilesFromAccountNames(userManager, users);
		foreach (PickerEntity item in list)
		{
			ProfileBase profileBase = null;
			string normalizedHierarchyIdentifier = GetNormalizedHierarchyIdentifier(item.HierarchyIdentifier);
			if (!string.IsNullOrEmpty(normalizedHierarchyIdentifier))
			{
				if (IsKnownUserClaimType(item.Claim.ClaimType))
				{
					profileBase = (ProfileBase)userProfilesFromAccountNames[normalizedHierarchyIdentifier];
				}
				if (profileBase == null)
				{
					profileBase = GetProfileFromPickerEntity(userManager, orgManager, item);
				}
			}
			if (profileBase != null)
			{
				item.EntityData[PeopleEditorEntityDataKeys.JobTitle] = ClaimProvider.GetProfileValue(profileBase, "Title");
				item.EntityData[PeopleEditorEntityDataKeys.Email] = ClaimProvider.GetProfileValue(profileBase, "WorkEmail");
				item.EntityData[PeopleEditorEntityDataKeys.SIPAddress] = ClaimProvider.GetProfileValue(profileBase, "SPS-SipAddress");
				item.EntityData[EntityDataKeys.Location] = ClaimProvider.GetProfileValue(profileBase, "SPS-Location");
				item.EntityData[EntityDataKeys.Picture] = ClaimProvider.GetProfileValue(profileBase, "PictureURL");
			}
		}
	}

	public override SPProviderHierarchyTree GetHierarchy(Uri context, string hierarchyNodeID, int numberOfLevels)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPServiceContext serviceContextFromUri = ClaimProvider.GetServiceContextFromUri(context);
		SPProviderHierarchyTree val = new SPProviderHierarchyTree(((SPClaimHierarchyProvider)this).Name);
		checked
		{
			if (serviceContextFromUri != (SPServiceContext)null && IsUserProfileApplicationProxyAvailableForContext(serviceContextFromUri))
			{
				OrganizationProfileManager organizationProfileManager = new OrganizationProfileManager(serviceContextFromUri);
				SPProviderHierarchyNode val2 = null;
				OrganizationProfile[] array = null;
				if (!string.IsNullOrEmpty(hierarchyNodeID))
				{
					OrganizationProfile organizationProfile = organizationProfileManager.GetOrganizationProfile(Convert.ToInt64(hierarchyNodeID, CultureInfo.InvariantCulture));
					OrganizationProfileValueCollection organizationProfileValueCollection = organizationProfile["PreferredName"];
					((SPProviderHierarchyElement)val).Name = ((organizationProfileValueCollection == null || organizationProfileValueCollection.Value == null) ? string.Empty : (organizationProfileValueCollection.Value as string));
					((SPProviderHierarchyElement)val).IsLeaf = !organizationProfile.HasChildren;
					((SPProviderHierarchyElement)val).HierarchyNodeID = Convert.ToString(organizationProfile.RecordId, CultureInfo.InvariantCulture);
					array = organizationProfile.GetChildren();
				}
				else
				{
					((SPProviderHierarchyElement)val).Name = ((SPClaimHierarchyProvider)this).Name;
					array = organizationProfileManager.GetRootOrganizations(includeUserRooted: true);
				}
				Dictionary<string, OrganizationProfile> dictionary = new Dictionary<string, OrganizationProfile>();
				OrganizationProfile[] array2 = array;
				foreach (OrganizationProfile organizationProfile2 in array2)
				{
					val2 = AddOrganizationToNode((SPProviderHierarchyElement)(object)val, organizationProfile2);
					dictionary.Add(((SPProviderHierarchyElement)val2).HierarchyNodeID, organizationProfile2);
				}
				int num = 1;
				if (num < numberOfLevels)
				{
					IEnumerator enumerator = ((SPProviderHierarchyElement)val).Children.GetEnumerator();
					Stack<IEnumerator> stack = new Stack<IEnumerator>();
					enumerator.Reset();
					SPProviderHierarchyElement val3 = null;
					if (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						val3 = (SPProviderHierarchyElement)((current is SPProviderHierarchyElement) ? current : null);
						while (true)
						{
							if (val3 != null)
							{
								OrganizationProfile organizationProfile3 = dictionary[val3.HierarchyNodeID];
								OrganizationProfile[] children = organizationProfile3.GetChildren();
								foreach (OrganizationProfile organizationProfile4 in children)
								{
									val2 = AddOrganizationToNode(val3, organizationProfile4);
									dictionary.Add(((SPProviderHierarchyElement)val2).HierarchyNodeID, organizationProfile4);
								}
								if (num + 1 < numberOfLevels && val3.HasChildren)
								{
									stack.Push(enumerator);
									enumerator = val3.Children.GetEnumerator();
									enumerator.Reset();
									num++;
								}
							}
							if (enumerator.MoveNext())
							{
								object current2 = enumerator.Current;
								val3 = (SPProviderHierarchyElement)((current2 is SPProviderHierarchyElement) ? current2 : null);
								continue;
							}
							if (stack.Count <= 0)
							{
								break;
							}
							enumerator = stack.Pop();
							num--;
							val3 = null;
						}
					}
				}
			}
			return val;
		}
	}
}
