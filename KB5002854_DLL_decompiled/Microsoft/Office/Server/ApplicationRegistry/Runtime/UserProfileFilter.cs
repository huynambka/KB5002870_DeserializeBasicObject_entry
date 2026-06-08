using System;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class UserProfileFilter : SystemFilter
{
	private static string BdcPropertyForUserProfilePropertyName = "UserProfilePropertyName";

	private UserProfile currentUserProfile;

	private string userProfilePropertyName;

	public UserProfileFilter(FilterDescriptor fd)
		: base(fd)
	{
		if (SPServiceContext.Current != (SPServiceContext)null)
		{
			currentUserProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		else
		{
			currentUserProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		NamedPropertyDictionary properties = fd.GetProperties();
		if (properties.ContainsKey(BdcPropertyForUserProfilePropertyName) && properties[BdcPropertyForUserProfilePropertyName] != null && properties[BdcPropertyForUserProfilePropertyName] is string)
		{
			userProfilePropertyName = (string)properties[BdcPropertyForUserProfilePropertyName];
			return;
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8811), new object[2] { fd.Name, fd.Id }), typeof(FilterDescriptor));
	}

	internal override void SetValue()
	{
		object value = currentUserProfile[userProfilePropertyName].Value;
		foreach (TypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
		{
			Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
			if (value == null || dotNetType.IsAssignableFrom(value.GetType()))
			{
				base[typeDescriptor.Id] = value;
				continue;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8766), new object[3]
			{
				value,
				(value != null) ? value.GetType().FullName : "<unknown>",
				dotNetType.FullName
			}));
		}
	}
}
