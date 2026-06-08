using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class UserProfileFilter : SystemFilter
{
	private IProfileProvider currentUserProfile;

	private string userProfilePropertyName;

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public UserProfileFilter(IFilterDescriptor fd)
		: base(fd)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		INamedPropertyDictionary properties = ((IMetadataObject)fd).GetProperties();
		string text = null;
		object obj = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("UserProfileProvider", ref obj))
		{
			text = obj as string;
		}
		if (string.IsNullOrEmpty(text))
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_MissingProfileProvider"), new object[2]
			{
				((IMetadataStruct)fd).Name,
				((IMetadataStruct)fd).Id
			}), typeof(IFilterDescriptor), ExceptionHelper.Instance);
		}
		Exception ex = null;
		try
		{
			currentUserProfile = (IProfileProvider)Activator.CreateInstance(Type.GetType(text, throwOnError: true));
		}
		catch (TypeLoadException ex2)
		{
			ex = ex2;
		}
		catch (TypeInitializationException ex3)
		{
			ex = ex3;
		}
		catch (InvalidCastException ex4)
		{
			ex = ex4;
		}
		catch (BadImageFormatException ex5)
		{
			ex = ex5;
		}
		catch (FileNotFoundException ex6)
		{
			ex = ex6;
		}
		catch (FileLoadException ex7)
		{
			ex = ex7;
		}
		catch (ArgumentException ex8)
		{
			ex = ex8;
		}
		if (currentUserProfile == null)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_CannotLoadProfileProvider"), new object[2]
			{
				((IMetadataStruct)fd).Name,
				((IMetadataStruct)fd).Id
			}), ex, "UserProfileProvider", ((IMetadataStruct)base.FilterDescriptor).Name, typeof(IFilterDescriptor), ExceptionHelper.Instance);
		}
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("UserProfilePropertyName", ref obj))
		{
			userProfilePropertyName = obj as string;
			return;
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_MissingProfilePropertyName"), new object[2]
		{
			((IMetadataStruct)fd).Name,
			((IMetadataStruct)fd).Id
		}), typeof(IFilterDescriptor), ExceptionHelper.Instance);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal override void SetValue()
	{
		using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.Runtime.UserProfileFilter.SetValue:  CurrentUserProfile Type : " + ((object)currentUserProfile).GetType()))
		{
			object obj = currentUserProfile.GetProfileValue(userProfilePropertyName);
			foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)base.FilterDescriptor.GetTypeDescriptors())
			{
				Type dotNetType = item.GetParameter().TypeReflector.GetDotNetType(item);
				if (obj == null || dotNetType.IsAssignableFrom(obj.GetType()))
				{
					DateTime? dateTime = obj as DateTime?;
					if (dateTime.HasValue && dateTime.Value.Kind == DateTimeKind.Unspecified)
					{
						ULS.SendTraceTag(1731211639u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "The value for User Profile Property '{0}' was a DateTime with unspecified Kind. Assuming UTC.", userProfilePropertyName);
						obj = DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc);
					}
					base[item] = obj;
					continue;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_BadType"), new object[3]
				{
					obj,
					(obj != null) ? obj.GetType().FullName : "<unknown>",
					dotNetType.FullName
				}));
			}
		}
	}
}
