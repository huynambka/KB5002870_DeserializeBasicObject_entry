using System;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class PasswordCredentialFilter : SystemFilter
{
	private TypeDescriptor passwordCredentialTypeDescriptor;

	public PasswordCredentialFilter(FilterDescriptor fd)
		: base(fd)
	{
		if (base.FilterValueCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8887), new object[2]
			{
				base.FilterDescriptor.Id,
				base.FilterValueCount
			}), base.FilterDescriptor, "TypeDescriptors");
		}
		passwordCredentialTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
		Type dotNetType = passwordCredentialTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(passwordCredentialTypeDescriptor);
		if (!dotNetType.Equals(typeof(string)))
		{
			throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8888), base.FilterDescriptor, "FilterType");
		}
	}

	public void SetValue(string passwordFromSso)
	{
		base[passwordCredentialTypeDescriptor.Id] = passwordFromSso;
	}
}
