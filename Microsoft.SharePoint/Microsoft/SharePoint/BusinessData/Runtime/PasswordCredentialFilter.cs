using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003718 RID: 14104
	internal class PasswordCredentialFilter : SystemFilter
	{
		// Token: 0x060209F3 RID: 133619 RVA: 0x00B545E8 File Offset: 0x00B527E8
		public PasswordCredentialFilter(IFilterDescriptor fd)
			: base(fd)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PasswordCredentialFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			this.passwordCredentialTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			Type dotNetType = this.passwordCredentialTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(this.passwordCredentialTypeDescriptor);
			if (!dotNetType.Equals(typeof(string)))
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_PasswordCredentialFilter_cs1"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x060209F4 RID: 133620 RVA: 0x00B546C7 File Offset: 0x00B528C7
		public void SetValue(string passwordFromSso)
		{
			base[this.passwordCredentialTypeDescriptor] = passwordFromSso;
		}

		// Token: 0x0401A9E6 RID: 109030
		private ITypeDescriptor passwordCredentialTypeDescriptor;
	}
}
