using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.MobileControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class MobileProfileProperty
{
	internal const int MaxPropertyLength = 256;

	private MobileProfileProperty()
	{
	}

	internal static string GetImageProperty(Page page, string strPropName)
	{
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(page);
		ProfileBase profileBase = null;
		if (profilePropertyLoader == null)
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			profileBase = profileLoader.GetUserProfile();
		}
		else if (!profilePropertyLoader.IsError)
		{
			profileBase = profilePropertyLoader.LoadedProfile;
		}
		if (profileBase == null)
		{
			ULS.SendTraceTag(1731294582u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Unable to get image url property data");
			return string.Empty;
		}
		string result = null;
		if (!string.IsNullOrEmpty(strPropName))
		{
			result = (string)profileBase.GetProfileValueCollection(strPropName).Value;
		}
		return result;
	}

	private static bool FormatPersonData(ProfileManagerBase objManager, ref string strProp)
	{
		string text = strProp;
		bool flag = false;
		if (strProp != null && strProp.Length > 0)
		{
			flag = true;
			UserProfileManager userProfileManager = (UserProfileManager)objManager;
			try
			{
				UserProfile userProfile = userProfileManager.GetUserProfile(strProp);
				text = (string)userProfile["PreferredName"].Value;
			}
			catch (UserNotFoundException)
			{
				flag = false;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = strProp;
			}
		}
		if (flag)
		{
			string userProfileURL = UserProfileGlobal.GetUserProfileURL("?accountname=", strProp);
			if (!string.IsNullOrEmpty(userProfileURL))
			{
				userProfileURL = SPMobileUtility.AppendMobileQueryString(userProfileURL, true);
				StringBuilder stringBuilder = new StringBuilder("<a href=\"");
				stringBuilder.Append(userProfileURL);
				stringBuilder.Append("\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
				stringBuilder.Append("</a>");
				strProp = stringBuilder.ToString();
				return true;
			}
			return false;
		}
		return false;
	}

	private static string Format(ProfileManagerBase objManager, Property prop, object[] propValue, bool format)
	{
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		if (propValue == null || prop == null || (!prop.IsMultivalued && propValue.Length != 1))
		{
			return string.Empty;
		}
		if (prop.IsAuxiliary)
		{
			return string.Empty;
		}
		PropertyDataType propertyDataType = objManager.PropertyDataTypes[prop.Type];
		string value = string.Empty;
		if (prop.IsTaxonomic)
		{
			value = Property.GetOutputSeparator(prop.Separator);
			if (propertyDataType.IsHTML)
			{
				return string.Empty;
			}
		}
		if (propertyDataType == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < propValue.Length; i = checked(i + 1))
		{
			if (!(propValue[i] is string text))
			{
				continue;
			}
			string strProp = text.Trim();
			if (format)
			{
				if (propertyDataType.IsEmail)
				{
					strProp = "<a href=\"mailto:" + SPHttpUtility.HtmlUrlAttributeEncode(strProp) + "\">" + SPHttpUtility.HtmlEncode(strProp) + "</a>";
				}
				else if (propertyDataType.IsURL)
				{
					strProp = "<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(strProp) + "\">" + SPHttpUtility.HtmlEncode(strProp) + "</a>";
				}
				else if (propertyDataType.IsPerson)
				{
					if (!FormatPersonData(objManager, ref strProp))
					{
						continue;
					}
				}
				else if (propertyDataType.Name == "timezone")
				{
					foreach (SPTimeZone item in (SPBaseCollection)SPRegionalSettings.GlobalTimeZones)
					{
						SPTimeZone val = item;
						if (string.Equals(val.ID.ToString(CultureInfo.InvariantCulture), strProp, StringComparison.Ordinal))
						{
							strProp = val.Description;
							break;
						}
					}
				}
				else if (!propertyDataType.IsHTML)
				{
					strProp = SPHttpUtility.HtmlEncode(strProp);
				}
			}
			if (prop.IsTaxonomic && i > 0)
			{
				stringBuilder.Append(value);
			}
			stringBuilder.Append(strProp);
		}
		return stringBuilder.ToString();
	}

	internal static string GetValueProperty(Page page, string strPropName)
	{
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(page);
		ProfileValueCollectionBase profileValueCollectionBase = null;
		if (profilePropertyLoader == null)
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			profileValueCollectionBase = profileLoader.GetUserProfile()[strPropName];
		}
		else if (!profilePropertyLoader.IsError)
		{
			profileValueCollectionBase = profilePropertyLoader.GetProfileValueCollection(strPropName);
		}
		if (profileValueCollectionBase == null)
		{
			ULS.SendTraceTag(1731294584u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Unable to get general property data of {0}.", strPropName);
			return string.Empty;
		}
		if (profileValueCollectionBase.ProfileSubtypeProperty.CoreProperty.IsTaxonomic)
		{
			profilePropertyLoader?.AddTaxonomyTermsToFetch(profileValueCollectionBase);
		}
		if (!profileValueCollectionBase.PrivacyCheck(Privacy.Private))
		{
			return string.Empty;
		}
		try
		{
			ProfileSubtypeProperty profileSubtypeProperty = profileValueCollectionBase.ProfileSubtypeProperty;
			object[] array = null;
			array = ((!profileValueCollectionBase.ProfileSubtypeProperty.CoreProperty.IsTaxonomic || profilePropertyLoader == null) ? ProfilePropertyLoader.GetValueCollectionStringRepresentation(profileValueCollectionBase) : profilePropertyLoader.GetTaxonomyTermValues(profileValueCollectionBase));
			if (profileValueCollectionBase.Count == 0)
			{
				return string.Empty;
			}
			Property prop = new Property(profileSubtypeProperty);
			return Format(profilePropertyLoader.LoadedProfileManager, prop, array, format: false);
		}
		catch (PropertyIsPrivateException)
		{
			return StringResourceManager.GetString((LocStringId)2033);
		}
		catch
		{
			return string.Empty;
		}
	}

	private static bool IsVisible(ProfilePropertyLoader loader, Property property)
	{
		if (!property.IsVisibleOnViewer)
		{
			return false;
		}
		if (loader.LoadedProfile.GetProfileValueCollection(property.Name) == null)
		{
			return false;
		}
		return loader.LoadedProfile.GetProfileValueCollection(property.Name).PrivacyCheck(Privacy.Private);
	}

	internal static void PrepareDetailProperties(Page page)
	{
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(page);
		if (profilePropertyLoader == null || profilePropertyLoader.LoadedProfile == null)
		{
			return;
		}
		foreach (ProfileSubtypeProperty property2 in profilePropertyLoader.LoadedProfile.Properties)
		{
			Property property = new Property(property2);
			if (!property.IsSection && property2.CoreProperty.IsTaxonomic && IsVisible(profilePropertyLoader, property))
			{
				profilePropertyLoader.AddTaxonomyTermsToFetch(profilePropertyLoader.GetProfileValueCollection(property2.Name));
			}
		}
	}

	internal static StringCollection GetDetailProperties(Page page)
	{
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(page);
		if (profilePropertyLoader == null || profilePropertyLoader.LoadedProfile == null)
		{
			return null;
		}
		Property property = null;
		StringCollection stringCollection = new StringCollection();
		foreach (ProfileSubtypeProperty property3 in profilePropertyLoader.LoadedProfile.Properties)
		{
			Property property2 = new Property(property3);
			if (property2.IsSection)
			{
				property = property2;
			}
			else
			{
				if (!IsVisible(profilePropertyLoader, property2))
				{
					continue;
				}
				object[] array = null;
				if (property2.IsTaxonomic)
				{
					ProfileValueCollectionBase profileValueCollection = profilePropertyLoader.GetProfileValueCollection(property2.Name);
					array = profilePropertyLoader.GetTaxonomyTermValues(profileValueCollection);
				}
				else
				{
					array = profilePropertyLoader.ValueEx(property2.Name);
				}
				if (array.Length == 0)
				{
					continue;
				}
				string text = Format(profilePropertyLoader.ProfileManager, property2, array, format: true);
				if (!string.IsNullOrEmpty(text))
				{
					if (profilePropertyLoader.HighlightedProfileProperties.ContainsKey(property2.Name))
					{
						text = "<B>" + text + "</B>";
					}
					if (property != null)
					{
						stringCollection.Add(SPHttpUtility.HtmlEncode(property.DisplayName));
						property = null;
					}
					stringCollection.Add(property2.DisplayName + " " + StringResourceManager.GetString((LocStringId)1745) + " " + text);
				}
			}
		}
		return stringCollection;
	}
}
