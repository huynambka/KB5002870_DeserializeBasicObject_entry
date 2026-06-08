using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.WebPartPages;

internal class SsoHelper
{
	internal enum SsoCredentialContents
	{
		UserName = 1,
		Password = 2,
		WindowsCredentials = 0x10
	}

	public const string SsoTypeSingleSignonException = "Microsoft.SharePoint.Portal.SingleSignon.SingleSignonException";

	public const string SingleSignonCredsNotFoundException = "Microsoft.SharePoint.Portal.SingleSignon.SingleSignonCredsNotFoundException";

	public const string SsoTypeCredentials = "Microsoft.SharePoint.Portal.SingleSignon.Credentials";

	public const string SsoProviderFactory = "Microsoft.SharePoint.Portal.SingleSignon.SsoProviderFactory";

	public const string SsoTypeSingleSignonTicketType = "SingleSignonTicketType";

	public const string SsoTypeApplicationFieldCollection = "ApplicationFieldCollection";

	public const string SsoTypeApplicationField = "ApplicationField";

	public const string SsoTypeApplication = "Microsoft.SharePoint.Portal.SingleSignon.Application";

	private Assembly _ssoAssembly;

	private Assembly _spscAssembly;

	private bool _bSsoAssemblyLoadFailed;

	private bool _bSpscAssemblyLoadFailed;

	public Assembly SsoAssembly
	{
		get
		{
			if (_bSsoAssemblyLoadFailed)
			{
				return null;
			}
			if (_ssoAssembly == null)
			{
				_ssoAssembly = Assembly.Load("Microsoft.SharePoint.Portal.SingleSignon, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				if (_ssoAssembly == null)
				{
					_bSsoAssemblyLoadFailed = true;
				}
			}
			return _ssoAssembly;
		}
	}

	public Assembly SpscAssembly
	{
		get
		{
			if (_bSpscAssemblyLoadFailed)
			{
				return null;
			}
			if (_spscAssembly == null)
			{
				_spscAssembly = Assembly.Load("Microsoft.SharePoint.Portal.WebControls, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				if (_spscAssembly == null)
				{
					_bSpscAssemblyLoadFailed = true;
				}
			}
			return _spscAssembly;
		}
	}

	public void SsoMaybeThrowNeedsCredentials(Exception e, string appID)
	{
		if (!(SsoAssembly != null))
		{
			return;
		}
		Exception innerException = e.InnerException;
		if (innerException == null)
		{
			return;
		}
		Type type = SsoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SingleSignonException");
		Type type2 = SsoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SingleSignonCredsNotFoundException");
		if (type == innerException.GetType())
		{
			object obj = innerException;
			PropertyInfo property = type.GetProperty("LastErrorCode");
			MethodInfo getMethod = property.GetGetMethod();
			object obj2 = getMethod.Invoke(obj, null);
			int num = (int)obj2;
			if (num == -2140995583)
			{
				throw new NeedSsoCredentialsException(SsoGetCredsUrl(appID));
			}
		}
		else if (type2 == innerException.GetType())
		{
			throw new NeedSsoCredentialsException(SsoGetCredsUrl(appID));
		}
	}

	public string SsoGetTicket()
	{
		string text = "";
		try
		{
			Assembly ssoAssembly = SsoAssembly;
			if (ssoAssembly == null)
			{
				return text;
			}
			Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.Credentials");
			object obj = Activator.CreateInstance(type);
			object[] array = new object[2];
			Type nestedType = type.GetNestedType("SingleSignonTicketType");
			array[0] = Enum.Parse(nestedType, "Default");
			array[1] = text;
			MethodInfo method = type.GetMethod("ReserveCredentialTicket");
			method.Invoke(obj, array);
			text = (string)array[1];
		}
		catch (Exception e)
		{
			SsoMaybeThrowNeedsCredentials(e, "");
		}
		return text;
	}

	public bool InterfaceFilter(Type typeObj, object criteriaObj)
	{
		return typeObj.ToString() == criteriaObj.ToString();
	}

	public void SsoResolveFieldNamesToIndices(string appString, string[] fieldNames, ref int[] fieldIndices)
	{
		try
		{
			Assembly ssoAssembly = SsoAssembly;
			if (ssoAssembly == null)
			{
				return;
			}
			Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.Application");
			Type nestedType = type.GetNestedType("ApplicationFieldCollection");
			Type nestedType2 = type.GetNestedType("ApplicationField");
			Type[] types = new Type[1] { typeof(string) };
			ConstructorInfo constructor = nestedType.GetConstructor(types);
			object[] parameters = new object[1] { appString };
			object obj = constructor.Invoke(parameters);
			MethodInfo getMethod = nestedType2.GetProperty("Field").GetGetMethod();
			TypeFilter filter = InterfaceFilter;
			string filterCriteria = "System.Collections.IEnumerable";
			Type[] array = nestedType.FindInterfaces(filter, filterCriteria);
			MethodInfo method = array[0].GetMethod("GetEnumerator");
			object obj2 = method.Invoke(obj, null);
			IEnumerator enumerator = (IEnumerator)obj2;
			int num = 0;
			object obj3 = null;
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				try
				{
					obj3 = enumerator.Current;
				}
				catch (Exception)
				{
					break;
				}
				int num2 = 0;
				foreach (string text in fieldNames)
				{
					object obj4 = getMethod.Invoke(obj3, null);
					string text2 = (string)obj4;
					if (text2 == text)
					{
						fieldIndices[num2] = num;
					}
					num2++;
				}
				num++;
				if (obj3 == null)
				{
					break;
				}
			}
		}
		catch (Exception e)
		{
			SsoMaybeThrowNeedsCredentials(e, appString);
		}
	}

	public void SsoResolveCredentials(string appString, ref string[] credentials)
	{
		if (appString == null || appString.Length == 0)
		{
			return;
		}
		try
		{
			Assembly ssoAssembly = SsoAssembly;
			if (!(ssoAssembly == null))
			{
				Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.Credentials");
				object obj = Activator.CreateInstance(type);
				MethodInfo method = type.GetMethod("GetCredentials");
				object[] array = new object[3]
				{
					0u,
					appString,
					new string[30]
				};
				method.Invoke(obj, array);
				credentials = (string[])array[2];
			}
		}
		catch (Exception e)
		{
			SsoMaybeThrowNeedsCredentials(e, appString);
		}
	}

	public bool GetSsoCredentials(string ssoAppId, out string userName, out string password)
	{
		userName = string.Empty;
		password = string.Empty;
		try
		{
			Assembly ssoAssembly = SsoAssembly;
			if (ssoAssembly == null)
			{
				return false;
			}
			Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SsoProviderFactory");
			object obj = type.InvokeMember("GetSsoProvider", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, null, CultureInfo.InvariantCulture);
			object obj2 = obj.GetType().InvokeMember("GetCredentials", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, obj, new object[1] { ssoAppId }, CultureInfo.InvariantCulture);
			object obj3 = obj.GetType().InvokeMember("GetApplicationInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, obj, new object[1] { ssoAppId }, CultureInfo.InvariantCulture);
			object obj4 = obj3.GetType().InvokeMember("FieldContents", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, obj3, null, CultureInfo.InvariantCulture);
			SsoCredentialContents ssoCredentialContents = (SsoCredentialContents)obj4;
			if ((ssoCredentialContents & SsoCredentialContents.UserName) != 0)
			{
				SecureString s = (SecureString)obj2.GetType().InvokeMember("UserName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetField, null, obj2, null, CultureInfo.InvariantCulture);
				IntPtr ptr = Marshal.SecureStringToCoTaskMemUnicode(s);
				userName = Marshal.PtrToStringUni(ptr);
			}
			if ((ssoCredentialContents & SsoCredentialContents.Password) != 0)
			{
				SecureString s2 = (SecureString)obj2.GetType().InvokeMember("Password", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetField, null, obj2, null, CultureInfo.InvariantCulture);
				IntPtr ptr2 = Marshal.SecureStringToCoTaskMemUnicode(s2);
				password = Marshal.PtrToStringUni(ptr2);
			}
			return (ssoCredentialContents & SsoCredentialContents.WindowsCredentials) != 0;
		}
		catch (Exception e)
		{
			SsoMaybeThrowNeedsCredentials(e, ssoAppId);
		}
		return false;
	}

	public string SsoGetCredsUrl(string ssoAppId)
	{
		try
		{
			Assembly ssoAssembly = SsoAssembly;
			if (ssoAssembly == null)
			{
				return "";
			}
			Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SsoProviderFactory");
			object obj = type.InvokeMember("GetSsoProvider", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, null, CultureInfo.InvariantCulture);
			object obj2 = obj.GetType().InvokeMember("GetCredentialManagementURL", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, obj, new object[1] { ssoAppId }, CultureInfo.InvariantCulture);
			Uri uri = (Uri)obj2;
			return uri.AbsoluteUri;
		}
		catch (Exception)
		{
		}
		return "";
	}
}
