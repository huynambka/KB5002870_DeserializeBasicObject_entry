using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003731 RID: 14129
	internal class UsernameCredentialFilter : SystemFilter
	{
		// Token: 0x06020AC0 RID: 133824 RVA: 0x00B58B9C File Offset: 0x00B56D9C
		public UsernameCredentialFilter(IFilterDescriptor fd)
			: base(fd)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UsernameCredentialFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			this.usernameCredentialTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			Type dotNetType = this.usernameCredentialTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(this.usernameCredentialTypeDescriptor);
			if (!dotNetType.Equals(typeof(string)))
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UsernameCredentialFilter_cs1"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020AC1 RID: 133825 RVA: 0x00B58C7B File Offset: 0x00B56E7B
		public void SetValue(string usernameFromSso)
		{
			base[this.usernameCredentialTypeDescriptor] = usernameFromSso;
		}

		// Token: 0x0401AA25 RID: 109093
		private ITypeDescriptor usernameCredentialTypeDescriptor;
	}
}
