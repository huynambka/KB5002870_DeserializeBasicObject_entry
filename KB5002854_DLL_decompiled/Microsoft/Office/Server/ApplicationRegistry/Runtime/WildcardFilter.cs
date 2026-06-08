using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WildcardFilter : ComparisonFilter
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
				systemIndependentValue = (string)Value;
			}
			return systemIndependentValue;
		}
		set
		{
			systemIndependentValue = value;
			Value = FixupWildcardedString(value);
		}
	}

	public override object Value
	{
		get
		{
			TypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			object obj = base[typeDescriptor.Id];
			string text = obj as string;
			if (text != null || obj == null)
			{
				return text;
			}
			throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8903), base.FilterDescriptor, "FilterType");
		}
		set
		{
			if (!(value is string))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8814), "value");
			}
			TypeDescriptor typeDescriptor = base.FilterDescriptor.GetTypeDescriptors()[0];
			Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
			if (dotNetType.Equals(typeof(string)))
			{
				base[typeDescriptor.Id] = value;
				return;
			}
			throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8904), base.FilterDescriptor, "FilterType");
		}
	}

	public WildcardFilter(FilterDescriptor fd, MethodInstance mi)
		: base(fd, mi)
	{
		if (base.FilterValueCount != 1)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8902), new object[2]
			{
				base.FilterDescriptor.Id,
				base.FilterValueCount
			}), base.FilterDescriptor, "TypeDescriptors");
		}
		if (fd == null)
		{
			throw new ArgumentNullException("fd");
		}
		if (mi == null)
		{
			throw new ArgumentNullException("mi");
		}
		systemWildcard = fd.GetSystemWildcardCharacter();
		systemWildcardEscapeFormat = fd.GetSystemWildcardCharacterEscapeFormat();
	}

	public static string Escape(string str)
	{
		if (str == null)
		{
			throw new ArgumentNullException("str");
		}
		checked
		{
			StringBuilder stringBuilder = new StringBuilder(str.Length + unchecked(str.Length / 32));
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
	}

	private string FixupWildcardedString(string clientString)
	{
		StringBuilder stringBuilder = new StringBuilder(clientString.Length);
		checked
		{
			for (int i = 0; i < clientString.Length; i++)
			{
				if (clientString[i] == '\\')
				{
					if (i + 1 >= clientString.Length)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8813), new object[1] { base.Name }), "clientString");
					}
					if (clientString[i + 1] == '\\')
					{
						stringBuilder.Append('\\');
						i++;
						continue;
					}
					if (clientString[i + 1] != '*')
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8815), new object[1] { base.Name }), "clientString");
					}
					if (systemWildcard.Equals("*"))
					{
						stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, systemWildcardEscapeFormat, new object[1] { systemWildcard }));
					}
					else
					{
						stringBuilder.Append('*');
					}
					i++;
				}
				else if (!systemWildcard.Equals("*") && i + systemWildcard.Length - 1 < clientString.Length && clientString.Substring(i, systemWildcard.Length).Equals(systemWildcard))
				{
					stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, systemWildcardEscapeFormat, new object[1] { systemWildcard }));
					i += systemWildcard.Length - 1;
				}
				else if (clientString[i] == '*')
				{
					stringBuilder.Append(systemWildcard);
				}
				else
				{
					stringBuilder.Append(clientString[i]);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
