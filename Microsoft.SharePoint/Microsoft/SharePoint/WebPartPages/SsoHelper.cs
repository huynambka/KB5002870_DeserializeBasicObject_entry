using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DD3 RID: 11731
	internal class SsoHelper
	{
		// Token: 0x170093E8 RID: 37864
		// (get) Token: 0x0601C757 RID: 116567 RVA: 0x009B967C File Offset: 0x009B787C
		public Assembly SsoAssembly
		{
			get
			{
				if (this._bSsoAssemblyLoadFailed)
				{
					return null;
				}
				if (this._ssoAssembly == null)
				{
					this._ssoAssembly = Assembly.Load("Microsoft.SharePoint.Portal.SingleSignon, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
					if (this._ssoAssembly == null)
					{
						this._bSsoAssemblyLoadFailed = true;
					}
				}
				return this._ssoAssembly;
			}
		}

		// Token: 0x170093E9 RID: 37865
		// (get) Token: 0x0601C758 RID: 116568 RVA: 0x009B96CC File Offset: 0x009B78CC
		public Assembly SpscAssembly
		{
			get
			{
				if (this._bSpscAssemblyLoadFailed)
				{
					return null;
				}
				if (this._spscAssembly == null)
				{
					this._spscAssembly = Assembly.Load("Microsoft.SharePoint.Portal.WebControls, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
					if (this._spscAssembly == null)
					{
						this._bSpscAssemblyLoadFailed = true;
					}
				}
				return this._spscAssembly;
			}
		}

		// Token: 0x0601C759 RID: 116569 RVA: 0x009B971C File Offset: 0x009B791C
		public void SsoMaybeThrowNeedsCredentials(Exception e, string appID)
		{
			if (this.SsoAssembly != null)
			{
				Exception innerException = e.InnerException;
				if (innerException == null)
				{
					return;
				}
				Type type = this.SsoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SingleSignonException");
				Type type2 = this.SsoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SingleSignonCredsNotFoundException");
				if (type == innerException.GetType())
				{
					object obj = innerException;
					PropertyInfo property = type.GetProperty("LastErrorCode");
					MethodInfo getMethod = property.GetGetMethod();
					object obj2 = getMethod.Invoke(obj, null);
					int num = (int)obj2;
					if (num == -2140995583)
					{
						throw new NeedSsoCredentialsException(this.SsoGetCredsUrl(appID));
					}
				}
				else if (type2 == innerException.GetType())
				{
					throw new NeedSsoCredentialsException(this.SsoGetCredsUrl(appID));
				}
			}
		}

		// Token: 0x0601C75A RID: 116570 RVA: 0x009B97D4 File Offset: 0x009B79D4
		public string SsoGetTicket()
		{
			string text = "";
			try
			{
				Assembly ssoAssembly = this.SsoAssembly;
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
			catch (Exception ex)
			{
				this.SsoMaybeThrowNeedsCredentials(ex, "");
			}
			return text;
		}

		// Token: 0x0601C75B RID: 116571 RVA: 0x009B9884 File Offset: 0x009B7A84
		public bool InterfaceFilter(Type typeObj, object criteriaObj)
		{
			return typeObj.ToString() == criteriaObj.ToString();
		}

		// Token: 0x0601C75C RID: 116572 RVA: 0x009B9898 File Offset: 0x009B7A98
		public void SsoResolveFieldNamesToIndices(string appString, string[] fieldNames, ref int[] fieldIndices)
		{
			try
			{
				Assembly ssoAssembly = this.SsoAssembly;
				if (!(ssoAssembly == null))
				{
					Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.Application");
					Type nestedType = type.GetNestedType("ApplicationFieldCollection");
					Type nestedType2 = type.GetNestedType("ApplicationField");
					Type[] array = new Type[] { typeof(string) };
					ConstructorInfo constructor = nestedType.GetConstructor(array);
					object[] array2 = new object[] { appString };
					object obj = constructor.Invoke(array2);
					MethodInfo getMethod = nestedType2.GetProperty("Field").GetGetMethod();
					TypeFilter typeFilter = new TypeFilter(this.InterfaceFilter);
					string text = "System.Collections.IEnumerable";
					Type[] array3 = nestedType.FindInterfaces(typeFilter, text);
					MethodInfo method = array3[0].GetMethod("GetEnumerator");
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
						foreach (string text2 in fieldNames)
						{
							object obj4 = getMethod.Invoke(obj3, null);
							string text3 = (string)obj4;
							if (text3 == text2)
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
			}
			catch (Exception ex)
			{
				this.SsoMaybeThrowNeedsCredentials(ex, appString);
			}
		}

		// Token: 0x0601C75D RID: 116573 RVA: 0x009B9A34 File Offset: 0x009B7C34
		public void SsoResolveCredentials(string appString, ref string[] credentials)
		{
			if (appString == null || appString.Length == 0)
			{
				return;
			}
			try
			{
				Assembly ssoAssembly = this.SsoAssembly;
				if (!(ssoAssembly == null))
				{
					Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.Credentials");
					object obj = Activator.CreateInstance(type);
					MethodInfo method = type.GetMethod("GetCredentials");
					object[] array = new object[]
					{
						0U,
						appString,
						new string[30]
					};
					method.Invoke(obj, array);
					credentials = (string[])array[2];
				}
			}
			catch (Exception ex)
			{
				this.SsoMaybeThrowNeedsCredentials(ex, appString);
			}
		}

		// Token: 0x0601C75E RID: 116574 RVA: 0x009B9AD4 File Offset: 0x009B7CD4
		public bool GetSsoCredentials(string ssoAppId, out string userName, out string password)
		{
			userName = string.Empty;
			password = string.Empty;
			try
			{
				Assembly ssoAssembly = this.SsoAssembly;
				if (ssoAssembly == null)
				{
					return false;
				}
				Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SsoProviderFactory");
				object obj = type.InvokeMember("GetSsoProvider", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, null, CultureInfo.InvariantCulture);
				object obj2 = obj.GetType().InvokeMember("GetCredentials", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, obj, new object[] { ssoAppId }, CultureInfo.InvariantCulture);
				object obj3 = obj.GetType().InvokeMember("GetApplicationInfo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, obj, new object[] { ssoAppId }, CultureInfo.InvariantCulture);
				object obj4 = obj3.GetType().InvokeMember("FieldContents", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, obj3, null, CultureInfo.InvariantCulture);
				SsoHelper.SsoCredentialContents ssoCredentialContents = (SsoHelper.SsoCredentialContents)obj4;
				if ((ssoCredentialContents & SsoHelper.SsoCredentialContents.UserName) != (SsoHelper.SsoCredentialContents)0)
				{
					SecureString secureString = (SecureString)obj2.GetType().InvokeMember("UserName", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetField, null, obj2, null, CultureInfo.InvariantCulture);
					IntPtr intPtr = Marshal.SecureStringToCoTaskMemUnicode(secureString);
					userName = Marshal.PtrToStringUni(intPtr);
				}
				if ((ssoCredentialContents & SsoHelper.SsoCredentialContents.Password) != (SsoHelper.SsoCredentialContents)0)
				{
					SecureString secureString2 = (SecureString)obj2.GetType().InvokeMember("Password", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetField, null, obj2, null, CultureInfo.InvariantCulture);
					IntPtr intPtr2 = Marshal.SecureStringToCoTaskMemUnicode(secureString2);
					password = Marshal.PtrToStringUni(intPtr2);
				}
				return (ssoCredentialContents & SsoHelper.SsoCredentialContents.WindowsCredentials) != (SsoHelper.SsoCredentialContents)0;
			}
			catch (Exception ex)
			{
				this.SsoMaybeThrowNeedsCredentials(ex, ssoAppId);
			}
			return false;
		}

		// Token: 0x0601C75F RID: 116575 RVA: 0x009B9C64 File Offset: 0x009B7E64
		public string SsoGetCredsUrl(string ssoAppId)
		{
			try
			{
				Assembly ssoAssembly = this.SsoAssembly;
				if (ssoAssembly == null)
				{
					return "";
				}
				Type type = ssoAssembly.GetType("Microsoft.SharePoint.Portal.SingleSignon.SsoProviderFactory");
				object obj = type.InvokeMember("GetSsoProvider", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, null, CultureInfo.InvariantCulture);
				object obj2 = obj.GetType().InvokeMember("GetCredentialManagementURL", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, obj, new object[] { ssoAppId }, CultureInfo.InvariantCulture);
				Uri uri = (Uri)obj2;
				return uri.AbsoluteUri;
			}
			catch (Exception)
			{
			}
			return "";
		}

		// Token: 0x04017AA8 RID: 96936
		public const string SsoTypeSingleSignonException = "Microsoft.SharePoint.Portal.SingleSignon.SingleSignonException";

		// Token: 0x04017AA9 RID: 96937
		public const string SingleSignonCredsNotFoundException = "Microsoft.SharePoint.Portal.SingleSignon.SingleSignonCredsNotFoundException";

		// Token: 0x04017AAA RID: 96938
		public const string SsoTypeCredentials = "Microsoft.SharePoint.Portal.SingleSignon.Credentials";

		// Token: 0x04017AAB RID: 96939
		public const string SsoProviderFactory = "Microsoft.SharePoint.Portal.SingleSignon.SsoProviderFactory";

		// Token: 0x04017AAC RID: 96940
		public const string SsoTypeSingleSignonTicketType = "SingleSignonTicketType";

		// Token: 0x04017AAD RID: 96941
		public const string SsoTypeApplicationFieldCollection = "ApplicationFieldCollection";

		// Token: 0x04017AAE RID: 96942
		public const string SsoTypeApplicationField = "ApplicationField";

		// Token: 0x04017AAF RID: 96943
		public const string SsoTypeApplication = "Microsoft.SharePoint.Portal.SingleSignon.Application";

		// Token: 0x04017AB0 RID: 96944
		private Assembly _ssoAssembly;

		// Token: 0x04017AB1 RID: 96945
		private Assembly _spscAssembly;

		// Token: 0x04017AB2 RID: 96946
		private bool _bSsoAssemblyLoadFailed;

		// Token: 0x04017AB3 RID: 96947
		private bool _bSpscAssemblyLoadFailed;

		// Token: 0x02002DD4 RID: 11732
		internal enum SsoCredentialContents
		{
			// Token: 0x04017AB5 RID: 96949
			UserName = 1,
			// Token: 0x04017AB6 RID: 96950
			Password,
			// Token: 0x04017AB7 RID: 96951
			WindowsCredentials = 16
		}
	}
}
