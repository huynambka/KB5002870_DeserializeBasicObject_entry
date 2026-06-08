using System;
using System.Globalization;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class SsoTicketFilter : SystemFilter
{
	private TypeDescriptor ssoTicketTypeDescriptor;

	public SsoTicketFilter(FilterDescriptor fd)
		: base(fd)
	{
		if (base.FilterValueCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8804), new object[2]
			{
				base.FilterDescriptor.Id,
				base.FilterValueCount
			}), base.FilterDescriptor, "TypeDescriptors");
		}
		ssoTicketTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
		Type dotNetType = ssoTicketTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(ssoTicketTypeDescriptor);
		if (!dotNetType.Equals(typeof(string)))
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8805)), base.FilterDescriptor, "FilterType");
		}
	}

	public void SetValue(string ticketFromSso)
	{
		base[ssoTicketTypeDescriptor.Id] = ticketFromSso;
	}
}
