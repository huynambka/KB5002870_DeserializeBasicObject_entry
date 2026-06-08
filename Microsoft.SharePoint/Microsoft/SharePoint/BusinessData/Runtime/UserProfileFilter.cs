using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003733 RID: 14131
	internal class UserProfileFilter : SystemFilter
	{
		// Token: 0x06020ACA RID: 133834 RVA: 0x00B58DBC File Offset: 0x00B56FBC
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public UserProfileFilter(IFilterDescriptor fd)
			: base(fd)
		{
			INamedPropertyDictionary properties = fd.GetProperties();
			string text = null;
			object obj;
			if (properties.TryGetValue("UserProfileProvider", out obj))
			{
				text = obj as string;
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_MissingProfileProvider"), new object[] { fd.Name, fd.Id }), typeof(IFilterDescriptor), ExceptionHelper.Instance);
			}
			Exception ex = null;
			try
			{
				this.currentUserProfile = (IProfileProvider)Activator.CreateInstance(Type.GetType(text, true));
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
			if (this.currentUserProfile == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_CannotLoadProfileProvider"), new object[] { fd.Name, fd.Id }), ex, "UserProfileProvider", base.FilterDescriptor.Name, typeof(IFilterDescriptor), ExceptionHelper.Instance);
			}
			if (properties.TryGetValue("UserProfilePropertyName", out obj))
			{
				this.userProfilePropertyName = obj as string;
				return;
			}
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_MissingProfilePropertyName"), new object[] { fd.Name, fd.Id }), typeof(IFilterDescriptor), ExceptionHelper.Instance);
		}

		// Token: 0x06020ACB RID: 133835 RVA: 0x00B58FC4 File Offset: 0x00B571C4
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		internal override void SetValue()
		{
			using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.Runtime.UserProfileFilter.SetValue:  CurrentUserProfile Type : " + this.currentUserProfile.GetType()))
			{
				object obj = this.currentUserProfile.GetProfileValue(this.userProfilePropertyName);
				foreach (ITypeDescriptor typeDescriptor in base.FilterDescriptor.GetTypeDescriptors())
				{
					Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
					if (obj != null && !dotNetType.IsAssignableFrom(obj.GetType()))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UserProfileFilter_BadType"), new object[]
						{
							obj,
							(obj != null) ? obj.GetType().FullName : "<unknown>",
							dotNetType.FullName
						}));
					}
					DateTime? dateTime = obj as DateTime?;
					if (dateTime != null && dateTime.Value.Kind == DateTimeKind.Unspecified)
					{
						ULS.SendTraceTag(1731211639U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "The value for User Profile Property '{0}' was a DateTime with unspecified Kind. Assuming UTC.", new object[] { this.userProfilePropertyName });
						obj = DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc);
					}
					base[typeDescriptor] = obj;
				}
			}
		}

		// Token: 0x0401AA29 RID: 109097
		private IProfileProvider currentUserProfile;

		// Token: 0x0401AA2A RID: 109098
		private string userProfilePropertyName;
	}
}
