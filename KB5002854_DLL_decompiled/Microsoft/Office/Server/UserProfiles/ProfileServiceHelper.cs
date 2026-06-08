using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileServiceHelper
{
	private static IEnumerable<Guid> GetTermGuids(ProfileValueCollectionBase valueCollection)
	{
		foreach (Guid? guid in valueCollection.GetTaxonomyTermIds())
		{
			Guid? guid2 = guid;
			if (guid2.HasValue)
			{
				Guid? guid3 = guid;
				if (guid3.HasValue)
				{
					Guid? guid4 = guid;
					yield return guid4.Value;
				}
			}
		}
	}

	internal static PropertyData[] LoadPropertiesDataForProfile(ProfileSubtypePropertyManager propManager, bool bCanGetPrivacy, ProfileBase profile)
	{
		if (profile == null)
		{
			throw new ArgumentException("Parameter is null", "profile");
		}
		List<PropertyData> list = new List<PropertyData>(propManager.Count);
		List<Guid> list2 = new List<Guid>();
		foreach (ProfileSubtypeProperty item2 in propManager)
		{
			ProfileValueCollectionBase profileValueCollection = profile.GetProfileValueCollection(item2.Name);
			if (item2.CoreProperty.IsAvailableByWebService && item2.CoreProperty.IsTaxonomic && profileValueCollection.PrivacyCheck())
			{
				list2.AddRange(GetTermGuids(profileValueCollection));
			}
		}
		UserProfileApplicationProxy userProfileApplicationProxy = profile.UserProfileManager.UserProfileApplicationProxy;
		TaxonomySession taxonomySession = userProfileApplicationProxy.GetTaxonomySession(profile.UserProfileManager.PartitionID);
		TermCollection terms = taxonomySession.GetTerms(list2.ToArray());
		foreach (ProfileSubtypeProperty item3 in propManager)
		{
			ProfileValueCollectionBase profileValueCollection2 = profile.GetProfileValueCollection(item3.Name);
			if (!item3.CoreProperty.IsAvailableByWebService || !profileValueCollection2.PrivacyCheck())
			{
				continue;
			}
			PropertyData propertyData = new PropertyData();
			propertyData.Name = item3.Name;
			if (bCanGetPrivacy)
			{
				propertyData.Privacy = profileValueCollection2.Privacy;
			}
			if (item3.CoreProperty.IsTaxonomic)
			{
				List<ValueData> list3 = new List<ValueData>();
				foreach (Guid termGuid in GetTermGuids(profileValueCollection2))
				{
					Term item = terms.GetItem(termGuid);
					if (item != null)
					{
						ValueData valueData = new ValueData();
						valueData.Value = item.Name;
						list3.Add(valueData);
					}
				}
				propertyData.Values = list3.ToArray();
			}
			else if (profileValueCollection2.Value == null)
			{
				propertyData.Values = new ValueData[0];
			}
			else if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos && item3.Name == "PictureURL" && profile.ProfileType == ProfileType.User && string.IsNullOrEmpty(((UserProfile)profile).ValidatedPictureUrlWithParameters))
			{
				propertyData.Values = new ValueData[0];
			}
			else
			{
				List<ValueData> list4 = new List<ValueData>(profileValueCollection2.Count);
				for (int i = 0; i < profileValueCollection2.Count; i = checked(i + 1))
				{
					ValueData valueData2 = new ValueData();
					valueData2.Value = profileValueCollection2[i];
					list4.Add(valueData2);
				}
				propertyData.Values = list4.ToArray();
			}
			list.Add(propertyData);
		}
		return list.ToArray();
	}
}
