using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02000029 RID: 41
	internal class CoreResource
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x000048FA File Offset: 0x00002AFA
		private CoreResource()
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004904 File Offset: 0x00002B04
		internal static string GetString(ResourceGroup rg, string name, params object[] values)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				try
				{
					IRequiresCultureInfo requiresCultureInfo = httpContext.Handler as IRequiresCultureInfo;
					bool flag = requiresCultureInfo == null || requiresCultureInfo.RequiresCultureInfo;
					if (flag && httpContext.Items[Utility.IsThreadCultureSet] == null)
					{
						SPWeb spweb = null;
						HttpContext httpContext2 = HttpContext.Current;
						if (httpContext2 != null)
						{
							spweb = (SPWeb)httpContext2.Items["HttpHandlerSPWeb"];
						}
						if (spweb != null && spweb.PublicPropertiesInited)
						{
							Utility.SetThreadCulture(spweb);
						}
						else
						{
							Utility.SetThreadCulture(SPGlobal.ServerCulture, SPGlobal.ServerCulture);
						}
					}
				}
				catch (Exception ex)
				{
					if (httpContext.Items["HttpHandlerException"] != null)
					{
						try
						{
							ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error setting Culture. %s", new object[] { ex.Message });
							Utility.SetThreadCulture(SPGlobal.ServerCulture, SPGlobal.ServerCulture);
							goto IL_00D3;
						}
						catch
						{
							goto IL_00D3;
						}
						goto IL_00D1;
						IL_00D3:
						goto IL_00D5;
					}
					IL_00D1:
					throw;
				}
			}
			IL_00D5:
			return CoreResource.GetString(Thread.CurrentThread.CurrentUICulture, rg, name, values);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004A14 File Offset: 0x00002C14
		internal static string GetString(CultureInfo culture, ResourceGroup rg, string name, params object[] values)
		{
			string text = null;
			switch (rg)
			{
			case ResourceGroup.SharePoint:
				text = CoreResource._SPRM.GetString(name, culture);
				break;
			case ResourceGroup.WebPartPage:
				text = CoreResource._WebPartPageRM.GetString(name, culture);
				break;
			case ResourceGroup.BusinessData:
				text = CoreResource._BusinessDataRM.GetString(name, culture);
				break;
			}
			if (text == null)
			{
				return null;
			}
			if (values == null || values.Length == 0)
			{
				return text;
			}
			int num = text.Length;
			for (int i = 0; i < values.Length; i++)
			{
				string text2 = values[i] as string;
				if (text2 != null)
				{
					num += text2.Length;
				}
			}
			StringBuilder stringBuilder = new StringBuilder(num);
			int j = 0;
			while (j < text.Length)
			{
				if (text[j] != '|' || j + 1 >= text.Length || !char.IsDigit(text[j + 1]))
				{
					goto IL_00E6;
				}
				int num2 = (int)char.GetNumericValue(text[j + 1]);
				if (num2 < 0 || num2 >= values.Length)
				{
					goto IL_00E6;
				}
				stringBuilder.Append(values[num2]);
				j++;
				IL_00F6:
				j++;
				continue;
				IL_00E6:
				stringBuilder.Append(text[j]);
				goto IL_00F6;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000052 RID: 82
		private static Assembly _aIntl = Assembly.Load("Microsoft.SharePoint.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

		// Token: 0x04000053 RID: 83
		internal static SPResourceManager _SPRM = new SPResourceManager("Microsoft.SharePoint", CoreResource._aIntl);

		// Token: 0x04000054 RID: 84
		private static SPResourceManager _WebPartPageRM = new SPResourceManager("Microsoft.SharePoint.WebPartPages.strings", CoreResource._aIntl);

		// Token: 0x04000055 RID: 85
		internal static SPResourceManager _BusinessDataRM = new SPResourceManager("Microsoft.BusinessData.strings", CoreResource._aIntl);
	}
}
