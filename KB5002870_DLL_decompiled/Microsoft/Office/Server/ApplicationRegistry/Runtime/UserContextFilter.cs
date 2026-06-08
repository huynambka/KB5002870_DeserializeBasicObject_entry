using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class UserContextFilter : SystemFilter
{
	private static SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlPrincipal);

	private TypeDescriptor userContextTypeDescriptor;

	public UserContextFilter(FilterDescriptor fd)
		: base(fd)
	{
		if (base.FilterValueCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8898), new object[2]
			{
				base.FilterDescriptor.Id,
				base.FilterValueCount
			}), base.FilterDescriptor, "TypeDescriptors");
		}
		userContextTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
		Type dotNetType = userContextTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(userContextTypeDescriptor);
		if (!dotNetType.Equals(typeof(string)))
		{
			throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8899), base.FilterDescriptor, "FilterType");
		}
	}

	internal override void SetValue()
	{
		string value = null;
		if (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null)
		{
			value = HttpContext.Current.User.Identity.Name;
		}
		else
		{
			securityPermission.Assert();
			try
			{
				value = WindowsIdentity.GetCurrent().Name;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		base[userContextTypeDescriptor.Id] = value;
	}
}
