using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003721 RID: 14113
	internal class SsoTicketFilter : SystemFilter
	{
		// Token: 0x06020A84 RID: 133764 RVA: 0x00B57910 File Offset: 0x00B55B10
		public SsoTicketFilter(IFilterDescriptor fd)
			: base(fd)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SsoTicketFilter_WrongNumberOfTypeDescriptors"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			this.ssoTicketTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			Type dotNetType = this.ssoTicketTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(this.ssoTicketTypeDescriptor);
			if (!dotNetType.Equals(typeof(string)))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_SsoTicketFilter_WrongTypeDescriptorType"), new object[0]), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020A85 RID: 133765 RVA: 0x00B579FF File Offset: 0x00B55BFF
		public void SetValue(string ticketFromSso)
		{
			base[this.ssoTicketTypeDescriptor] = ticketFromSso;
		}

		// Token: 0x0401AA05 RID: 109061
		private ITypeDescriptor ssoTicketTypeDescriptor;
	}
}
