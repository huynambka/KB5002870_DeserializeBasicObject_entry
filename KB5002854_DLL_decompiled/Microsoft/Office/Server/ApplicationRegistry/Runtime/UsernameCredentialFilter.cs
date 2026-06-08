using System;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class UsernameCredentialFilter : SystemFilter
{
	private TypeDescriptor usernameCredentialTypeDescriptor;

	public UsernameCredentialFilter(FilterDescriptor fd)
		: base(fd)
	{
		if (base.FilterValueCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8900), new object[2]
			{
				base.FilterDescriptor.Id,
				base.FilterValueCount
			}), base.FilterDescriptor, "TypeDescriptors");
		}
		usernameCredentialTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
		Type dotNetType = usernameCredentialTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(usernameCredentialTypeDescriptor);
		if (!dotNetType.Equals(typeof(string)))
		{
			throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8901), base.FilterDescriptor, "FilterType");
		}
	}

	public void SetValue(string usernameFromSso)
	{
		base[usernameCredentialTypeDescriptor.Id] = usernameFromSso;
	}
}
