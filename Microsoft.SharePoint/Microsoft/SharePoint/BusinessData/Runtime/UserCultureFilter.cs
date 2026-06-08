using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200372F RID: 14127
	internal class UserCultureFilter : SystemFilter
	{
		// Token: 0x06020ABD RID: 133821 RVA: 0x00B589B4 File Offset: 0x00B56BB4
		public UserCultureFilter(IFilterDescriptor fd)
			: base(fd)
		{
			if (base.FilterValuesTDCount != 1)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UserCultureFilter_cs0"), new object[]
				{
					base.FilterDescriptor.Id,
					base.FilterValuesTDCount
				}), base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
			}
			this.format = UserCultureFilter.CultureFormat.RFC1766;
			INamedPropertyDictionary properties = fd.GetProperties();
			object obj;
			if (properties.TryGetValue("Format", out obj))
			{
				try
				{
					this.format = (UserCultureFilter.CultureFormat)Enum.Parse(typeof(UserCultureFilter.CultureFormat), obj.ToString());
				}
				catch (ArgumentException)
				{
				}
			}
			this.userCultureTypeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			Type dotNetType = this.userCultureTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(this.userCultureTypeDescriptor);
			if (!dotNetType.Equals((this.format == UserCultureFilter.CultureFormat.LCID) ? typeof(int) : typeof(string)))
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UserCultureFilter_cs1"), base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
			}
		}

		// Token: 0x06020ABE RID: 133822 RVA: 0x00B58AFC File Offset: 0x00B56CFC
		internal override void SetValue()
		{
			object locale = UserCultureFilter.GetLocale(this.format);
			base[this.userCultureTypeDescriptor] = locale;
		}

		// Token: 0x06020ABF RID: 133823 RVA: 0x00B58B24 File Offset: 0x00B56D24
		internal static object GetLocale(UserCultureFilter.CultureFormat format)
		{
			object obj;
			switch (format)
			{
			case UserCultureFilter.CultureFormat.RFC1766:
				obj = CultureInfo.CurrentCulture.Name;
				break;
			case UserCultureFilter.CultureFormat.TwoLetterISO:
				obj = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
				break;
			case UserCultureFilter.CultureFormat.ThreeLetterISO:
				obj = CultureInfo.CurrentCulture.ThreeLetterISOLanguageName;
				break;
			case UserCultureFilter.CultureFormat.ThreeLetterWindows:
				obj = CultureInfo.CurrentCulture.ThreeLetterWindowsLanguageName;
				break;
			case UserCultureFilter.CultureFormat.LCID:
				obj = CultureInfo.CurrentCulture.LCID;
				break;
			default:
				throw new InvalidProgramException();
			}
			return obj;
		}

		// Token: 0x0401AA1D RID: 109085
		private ITypeDescriptor userCultureTypeDescriptor;

		// Token: 0x0401AA1E RID: 109086
		private UserCultureFilter.CultureFormat format;

		// Token: 0x02003730 RID: 14128
		internal enum CultureFormat
		{
			// Token: 0x0401AA20 RID: 109088
			RFC1766,
			// Token: 0x0401AA21 RID: 109089
			TwoLetterISO,
			// Token: 0x0401AA22 RID: 109090
			ThreeLetterISO,
			// Token: 0x0401AA23 RID: 109091
			ThreeLetterWindows,
			// Token: 0x0401AA24 RID: 109092
			LCID
		}
	}
}
