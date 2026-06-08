using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class WildcardFilter : ComparisonFilter
{
	private string systemWildcard;

	private string systemWildcardEscapeFormat;

	private string systemIndependentValue;

	public string SystemIndependentValue
	{
		get
		{
			if (systemIndependentValue == null)
			{
				systemIndependentValue = ReverseFixupWildcardedString((string)Value);
			}
			return systemIndependentValue;
		}
		set
		{
			systemIndependentValue = value;
			string value2 = ((value == null) ? null : FixupWildcardedString(value));
			Value = value2;
		}
	}

	public override object Value
	{
		get
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			ITypeDescriptor typeDescriptor = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
			object obj = base[typeDescriptor];
			string text = obj as string;
			if (text != null || obj == null)
			{
				return text;
			}
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WildcardFilter_cs1"), (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
		}
		set
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && !(value is string))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_WildcardFilter_NonStringValue"), "value");
			}
			ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)base.FilterDescriptor.GetTypeDescriptors())[0];
			Type dotNetType = val.GetParameter().TypeReflector.GetDotNetType(val);
			if (dotNetType.Equals(typeof(string)))
			{
				base[val] = value;
				return;
			}
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WildcardFilter_cs2"), (IMetadataObject)(object)base.FilterDescriptor, "FilterType", ExceptionHelper.Instance);
		}
	}

	public WildcardFilter(IFilterDescriptor fd, IMethodInstance mi)
		: base(fd, mi)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (base.FilterValuesTDCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WildcardFilter_cs0"), new object[2]
			{
				((IMetadataStruct)base.FilterDescriptor).Id,
				base.FilterValuesTDCount
			}), (IMetadataObject)(object)base.FilterDescriptor, "TypeDescriptors", ExceptionHelper.Instance);
		}
		if (fd == null)
		{
			throw new ArgumentNullException("fd");
		}
		if (mi == null)
		{
			throw new ArgumentNullException("mi");
		}
		IFilterDescriptorInternal filterDescriptorInternal = fd as IFilterDescriptorInternal;
		systemWildcard = filterDescriptorInternal.GetSystemWildcardCharacter();
		systemWildcardEscapeFormat = filterDescriptorInternal.GetSystemWildcardCharacterEscapeFormat();
	}

	public static string Escape(string str)
	{
		if (str == null)
		{
			throw new ArgumentNullException("str");
		}
		StringBuilder stringBuilder = new StringBuilder(str.Length + str.Length / 32);
		foreach (char c in str)
		{
			if (c == '\\' || c == '*')
			{
				stringBuilder.Append('\\');
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	private string FixupWildcardedString(string clientString)
	{
		return Util.FixupWildcardedString(clientString, systemWildcard, systemWildcardEscapeFormat);
	}

	private string ReverseFixupWildcardedString(string clientString)
	{
		return Util.ReverseFixupWildcardedString(clientString, systemWildcard, systemWildcardEscapeFormat);
	}
}
