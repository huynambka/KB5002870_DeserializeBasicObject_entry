using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class PasswordCredentialFilter : SystemFilter
{
	private ITypeDescriptor passwordCredentialTypeDescriptor;

	public PasswordCredentialFilter(IFilterDescriptor fd)
		: base(fd)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (base.FilterValuesTDCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PasswordCredentialFilter_cs0"), new object[2]
			{
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		passwordCredentialTypeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
		Type dotNetType = passwordCredentialTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(passwordCredentialTypeDescriptor);
		if (!dotNetType.Equals(typeof(string)))
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PasswordCredentialFilter_cs1"), (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
		}
	}

	public void SetValue(string passwordFromSso)
	{
		base[passwordCredentialTypeDescriptor] = passwordFromSso;
	}
}
