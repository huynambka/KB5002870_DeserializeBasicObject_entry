using System;
using System.ComponentModel;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020BD RID: 8381
	public static class SPRequestParameterUtility
	{
		// Token: 0x06014927 RID: 84263 RVA: 0x007F5E3C File Offset: 0x007F403C
		public static T GetValue<T>(HttpRequest request, string name)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, true, SPRequestParameterSource.QueryString, 0);
		}

		// Token: 0x06014928 RID: 84264 RVA: 0x007F5E4D File Offset: 0x007F404D
		public static T GetValue<T>(HttpRequest request, string name, SPRequestParameterSource source)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, true, source, 0);
		}

		// Token: 0x06014929 RID: 84265 RVA: 0x007F5E5E File Offset: 0x007F405E
		public static T GetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, true, source, index);
		}

		// Token: 0x0601492A RID: 84266 RVA: 0x007F5E6F File Offset: 0x007F406F
		public static T GetValue<T>(HttpRequest request, string name, IFormatProvider format, SPRequestParameterSource source, int index)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, format, true, source, index);
		}

		// Token: 0x0601492B RID: 84267 RVA: 0x007F5E7D File Offset: 0x007F407D
		public static T GetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, format, true, source, index);
		}

		// Token: 0x0601492C RID: 84268 RVA: 0x007F5E8B File Offset: 0x007F408B
		public static T TryGetValue<T>(HttpRequest request, string name)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, false, SPRequestParameterSource.QueryString, 0);
		}

		// Token: 0x0601492D RID: 84269 RVA: 0x007F5E9C File Offset: 0x007F409C
		public static T TryGetValue<T>(HttpRequest request, string name, SPRequestParameterSource source)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, false, source, 0);
		}

		// Token: 0x0601492E RID: 84270 RVA: 0x007F5EAD File Offset: 0x007F40AD
		public static T TryGetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, CultureInfo.InvariantCulture, false, source, index);
		}

		// Token: 0x0601492F RID: 84271 RVA: 0x007F5EBE File Offset: 0x007F40BE
		public static T TryGetValue<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format)
		{
			return SPRequestParameterUtility.GetValueInternal<T>(request, name, format, false, source, index);
		}

		// Token: 0x06014930 RID: 84272 RVA: 0x007F5ECC File Offset: 0x007F40CC
		public static string GetValueCheckType<T>(HttpRequest request, string name) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, true, SPRequestParameterSource.QueryString, 0);
		}

		// Token: 0x06014931 RID: 84273 RVA: 0x007F5EDD File Offset: 0x007F40DD
		public static string GetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, true, source, 0);
		}

		// Token: 0x06014932 RID: 84274 RVA: 0x007F5EEE File Offset: 0x007F40EE
		public static string GetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, true, source, index);
		}

		// Token: 0x06014933 RID: 84275 RVA: 0x007F5EFF File Offset: 0x007F40FF
		public static string GetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, format, true, source, index);
		}

		// Token: 0x06014934 RID: 84276 RVA: 0x007F5F0D File Offset: 0x007F410D
		public static string TryGetValueCheckType<T>(HttpRequest request, string name) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, false, SPRequestParameterSource.QueryString, 0);
		}

		// Token: 0x06014935 RID: 84277 RVA: 0x007F5F1E File Offset: 0x007F411E
		public static string TryGetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, false, source, 0);
		}

		// Token: 0x06014936 RID: 84278 RVA: 0x007F5F2F File Offset: 0x007F412F
		public static string TryGetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, CultureInfo.InvariantCulture, false, source, index);
		}

		// Token: 0x06014937 RID: 84279 RVA: 0x007F5F40 File Offset: 0x007F4140
		public static string TryGetValueCheckType<T>(HttpRequest request, string name, SPRequestParameterSource source, int index, IFormatProvider format) where T : struct
		{
			return SPRequestParameterUtility.GetValueCheckTypeInternal<T>(request, name, format, false, source, index);
		}

		// Token: 0x06014938 RID: 84280 RVA: 0x007F5F4E File Offset: 0x007F414E
		public static bool HasParameter(HttpRequest request, string name)
		{
			return SPRequestParameterUtility.HasParameterInternal(request, name, SPRequestParameterSource.QueryString);
		}

		// Token: 0x06014939 RID: 84281 RVA: 0x007F5F58 File Offset: 0x007F4158
		public static bool HasParameter(HttpRequest request, string name, SPRequestParameterSource source)
		{
			return SPRequestParameterUtility.HasParameterInternal(request, name, source);
		}

		// Token: 0x0601493A RID: 84282 RVA: 0x007F5F62 File Offset: 0x007F4162
		public static bool IsNotNull(HttpRequest request)
		{
			return SPRequestParameterUtility.IsNotNullInternal(request, SPRequestParameterSource.QueryString);
		}

		// Token: 0x0601493B RID: 84283 RVA: 0x007F5F6B File Offset: 0x007F416B
		public static bool IsNotNull(HttpRequest request, SPRequestParameterSource source)
		{
			return SPRequestParameterUtility.IsNotNullInternal(request, source);
		}

		// Token: 0x0601493C RID: 84284 RVA: 0x007F5F74 File Offset: 0x007F4174
		public static string GetValue(HttpRequest request, string name, string[] allowedValues, StringComparison comparison)
		{
			return SPRequestParameterUtility.AllowedValueInternal(request, name, allowedValues, comparison, SPRequestParameterSource.QueryString);
		}

		// Token: 0x0601493D RID: 84285 RVA: 0x007F5F80 File Offset: 0x007F4180
		public static string GetValue(HttpRequest request, string name, string[] allowedValues, StringComparison comparison, SPRequestParameterSource source)
		{
			return SPRequestParameterUtility.AllowedValueInternal(request, name, allowedValues, comparison, source);
		}

		// Token: 0x0601493E RID: 84286 RVA: 0x007F5F8D File Offset: 0x007F418D
		public static bool QueryStringEquals(HttpRequest request, string name, string value, StringComparison comparison)
		{
			return SPRequestParameterUtility.QueryStringEqualsInternal(request, name, value, comparison);
		}

		// Token: 0x0601493F RID: 84287 RVA: 0x007F5F98 File Offset: 0x007F4198
		private static T GetValueInternal<T>(HttpRequest request, string name, IFormatProvider format, bool throwException = true, SPRequestParameterSource source = SPRequestParameterSource.QueryString, int index = 0)
		{
			string parameterValue = SPRequestParameterUtility.GetParameterValue(request, name, source, index);
			return SPRequestParameterUtility.CheckType<T>(parameterValue, format, throwException);
		}

		// Token: 0x06014940 RID: 84288 RVA: 0x007F5FBC File Offset: 0x007F41BC
		private static string GetParameterValue(HttpRequest request, string name, SPRequestParameterSource source = SPRequestParameterSource.QueryString, int index = 0)
		{
			string text = null;
			if (request != null)
			{
				ULS.ShipAssertTag(18692039U, ULSCat.msoulscat_WSS_General, source != SPRequestParameterSource.Form || !SPRequestParameterUtility.FormBodyProtected, "SPRequestParameterUtility should not read form values in an ISAPI context (name = {0}, index = {1}); ", new object[] { name, index });
				if (source.Equals(SPRequestParameterSource.QueryString) && request.QueryString != null && index == 0)
				{
					text = request.QueryString[name];
				}
				else if (source.Equals(SPRequestParameterSource.Form) && request.Form != null && index == 0)
				{
					text = request.Form[name];
				}
				else if (source.Equals(SPRequestParameterSource.QueryStringValues) && request.QueryString != null)
				{
					string[] values = request.QueryString.GetValues(name);
					if (values != null && values.Length > index)
					{
						text = values[index];
					}
				}
				else if (source.Equals(SPRequestParameterSource.FormValues) && request.Form != null)
				{
					string[] values2 = request.Form.GetValues(name);
					if (values2 != null && values2.Length > index)
					{
						text = values2[index];
					}
				}
			}
			return text;
		}

		// Token: 0x06014941 RID: 84289 RVA: 0x007F60D4 File Offset: 0x007F42D4
		private static T CheckType<T>(string value, IFormatProvider format, bool throwException = true)
		{
			T t = default(T);
			Type type = typeof(T);
			type = Nullable.GetUnderlyingType(type) ?? type;
			if (type == typeof(string))
			{
				t = (T)((object)value);
			}
			else if (!string.IsNullOrEmpty(value))
			{
				try
				{
					if (type.IsEnum)
					{
						t = (T)((object)Enum.Parse(type, value, true));
					}
					else if (typeof(IConvertible).IsAssignableFrom(type))
					{
						t = (T)((object)Convert.ChangeType(value, type, format));
					}
					else if (type == typeof(Guid))
					{
						t = (T)((object)TypeDescriptor.GetConverter(typeof(T)).ConvertFromInvariantString(value));
					}
					else
					{
						ULS.SendTraceTag(3282445U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPRequestParameterUtility API does not support type: {0}", new object[] { type.ToString() });
						if (throwException)
						{
							throw new NotSupportedException();
						}
					}
				}
				catch (ArgumentNullException)
				{
					ULS.SendTraceTag(3282446U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ArgumentNullException while doing the type conversion for value: {0} and type: {1}", new object[]
					{
						value,
						type.ToString()
					});
					if (throwException)
					{
						throw;
					}
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(3282447U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FormatException while doing the type conversion for value: {0} and type: {1}", new object[]
					{
						value,
						type.ToString()
					});
					if (throwException)
					{
						throw;
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(3282448U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ArgumentException while doing the type conversion for value: {0} and type: {1}", new object[]
					{
						value,
						type.ToString()
					});
					if (throwException)
					{
						throw;
					}
				}
			}
			return t;
		}

		// Token: 0x06014942 RID: 84290 RVA: 0x007F6294 File Offset: 0x007F4494
		private static string GetValueCheckTypeInternal<T>(HttpRequest request, string name, IFormatProvider format, bool throwException = true, SPRequestParameterSource source = SPRequestParameterSource.QueryString, int index = 0) where T : struct
		{
			string parameterValue = SPRequestParameterUtility.GetParameterValue(request, name, source, index);
			if (!string.IsNullOrEmpty(parameterValue))
			{
				string text = parameterValue;
				T t = default(T);
				if (!string.Equals(text, t.ToString()))
				{
					T t2 = SPRequestParameterUtility.CheckType<T>(parameterValue, format, throwException);
					if (!throwException && object.Equals(t2, default(T)))
					{
						ULS.SendTraceTag(3282449U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Returning null since type conversion failed for parameter name: {0}", new object[] { name });
						return null;
					}
				}
			}
			return parameterValue;
		}

		// Token: 0x06014943 RID: 84291 RVA: 0x007F6324 File Offset: 0x007F4524
		private static bool HasParameterInternal(HttpRequest request, string name, SPRequestParameterSource source)
		{
			string parameterValue = SPRequestParameterUtility.GetParameterValue(request, name, source, 0);
			return parameterValue != null;
		}

		// Token: 0x06014944 RID: 84292 RVA: 0x007F6344 File Offset: 0x007F4544
		private static bool HasNonEmptyParameterInternal(HttpRequest request, string name, SPRequestParameterSource source)
		{
			string parameterValue = SPRequestParameterUtility.GetParameterValue(request, name, source, 0);
			return !string.IsNullOrWhiteSpace(parameterValue);
		}

		// Token: 0x06014945 RID: 84293 RVA: 0x007F6364 File Offset: 0x007F4564
		private static bool IsNotNullInternal(HttpRequest request, SPRequestParameterSource source)
		{
			bool flag;
			if (source.Equals(SPRequestParameterSource.QueryString))
			{
				flag = request != null && request.QueryString != null;
			}
			else
			{
				if (!source.Equals(SPRequestParameterSource.Form))
				{
					throw new ArgumentException("Invalid source option specified.", "source");
				}
				flag = request != null && request.Form != null;
			}
			return flag;
		}

		// Token: 0x06014946 RID: 84294 RVA: 0x007F63D4 File Offset: 0x007F45D4
		private static bool IsNotEmptyInternal(HttpRequest request, SPRequestParameterSource source)
		{
			bool flag;
			if (source.Equals(SPRequestParameterSource.QueryString))
			{
				flag = request != null && request.QueryString != null && request.QueryString.Count != 0;
			}
			else
			{
				if (!source.Equals(SPRequestParameterSource.Form))
				{
					throw new ArgumentException("Invalid source option specified.", "source");
				}
				flag = request != null && request.Form != null && request.Form.Count != 0;
			}
			return flag;
		}

		// Token: 0x06014947 RID: 84295 RVA: 0x007F6484 File Offset: 0x007F4684
		private static string AllowedValueInternal(HttpRequest request, string name, string[] allowedValues, StringComparison comparison, SPRequestParameterSource source)
		{
			if (Array.Exists<string>(allowedValues, (string s) => string.IsNullOrEmpty(s)))
			{
				throw new ArgumentException("The allowedValues array cannot contain null or empty string", "allowedValues");
			}
			string value = SPRequestParameterUtility.GetParameterValue(request, name, source, 0);
			if (!string.IsNullOrEmpty(value) && Array.Exists<string>(allowedValues, (string s) => s.Equals(value, comparison)))
			{
				return value;
			}
			return null;
		}

		// Token: 0x06014948 RID: 84296 RVA: 0x007F650C File Offset: 0x007F470C
		private static bool QueryStringEqualsInternal(HttpRequest request, string name, string value, StringComparison comparison)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException("The value to be compared cannot be null or empty", "value");
			}
			bool flag = false;
			if (request != null)
			{
				string text = request.QueryString[name];
				flag = !string.IsNullOrEmpty(text) && text.Equals(value, comparison);
			}
			return flag;
		}

		// Token: 0x17006280 RID: 25216
		// (get) Token: 0x06014949 RID: 84297 RVA: 0x007F6558 File Offset: 0x007F4758
		internal static bool FormBodyProtected
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					ULS.SendTraceTag(18692040U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HttpContext.Current null in get_FormBodyProtected");
					return false;
				}
				string text = httpContext.Items["VTI_SHOULD_PROTECT_FORM"] as string;
				return text != null && text == "1";
			}
		}

		// Token: 0x0601494A RID: 84298 RVA: 0x007F65AC File Offset: 0x007F47AC
		internal static void MarkFormBodyProtected()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				ULS.SendTraceTag(18692041U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "HttpContext.Current null in MarkFormBodyProtected()");
				return;
			}
			httpContext.Items["VTI_SHOULD_PROTECT_FORM"] = "1";
		}

		// Token: 0x0400D6F1 RID: 55025
		private const string SHOULD_PROTECT_FORM = "VTI_SHOULD_PROTECT_FORM";
	}
}
