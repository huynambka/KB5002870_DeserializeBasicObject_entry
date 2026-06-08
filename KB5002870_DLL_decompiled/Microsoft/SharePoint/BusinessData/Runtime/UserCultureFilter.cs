using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class UserCultureFilter : SystemFilter
{
	internal enum CultureFormat
	{
		RFC1766,
		TwoLetterISO,
		ThreeLetterISO,
		ThreeLetterWindows,
		LCID
	}

	private ITypeDescriptor userCultureTypeDescriptor;

	private CultureFormat format;

	public UserCultureFilter(IFilterDescriptor fd)
		: base(fd)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (base.FilterValuesTDCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UserCultureFilter_cs0"), new object[2]
			{
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		format = CultureFormat.RFC1766;
		INamedPropertyDictionary properties = ((IMetadataObject)fd).GetProperties();
		object obj = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("Format", ref obj))
		{
			try
			{
				format = (CultureFormat)Enum.Parse(typeof(CultureFormat), obj.ToString());
			}
			catch (ArgumentException)
			{
			}
		}
		userCultureTypeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
		Type dotNetType = userCultureTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(userCultureTypeDescriptor);
		if (!dotNetType.Equals((format == CultureFormat.LCID) ? typeof(int) : typeof(string)))
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_UserCultureFilter_cs1"), (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
		}
	}

	internal override void SetValue()
	{
		object locale = GetLocale(format);
		base[userCultureTypeDescriptor] = locale;
	}

	internal static object GetLocale(CultureFormat format)
	{
		return format switch
		{
			CultureFormat.RFC1766 => CultureInfo.CurrentCulture.Name, 
			CultureFormat.TwoLetterISO => CultureInfo.CurrentCulture.TwoLetterISOLanguageName, 
			CultureFormat.ThreeLetterISO => CultureInfo.CurrentCulture.ThreeLetterISOLanguageName, 
			CultureFormat.ThreeLetterWindows => CultureInfo.CurrentCulture.ThreeLetterWindowsLanguageName, 
			CultureFormat.LCID => CultureInfo.CurrentCulture.LCID, 
			_ => throw new InvalidProgramException(), 
		};
	}
}
