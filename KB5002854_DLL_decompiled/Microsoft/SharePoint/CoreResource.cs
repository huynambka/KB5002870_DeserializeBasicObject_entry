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

namespace Microsoft.SharePoint;

internal class CoreResource
{
	private static Assembly _aIntl = Assembly.Load("Microsoft.SharePoint.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");

	internal static SPResourceManager _SPRM = new SPResourceManager("Microsoft.SharePoint", _aIntl);

	private static SPResourceManager _WebPartPageRM = new SPResourceManager("Microsoft.SharePoint.WebPartPages.strings", _aIntl);

	internal static SPResourceManager _BusinessDataRM = new SPResourceManager("Microsoft.BusinessData.strings", _aIntl);

	private CoreResource()
	{
	}

	internal static string GetString(ResourceGroup rg, string name, params object[] values)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			try
			{
				if (!(current.Handler is IRequiresCultureInfo { RequiresCultureInfo: false }) && current.Items[Utility.IsThreadCultureSet] == null)
				{
					SPWeb sPWeb = null;
					HttpContext current2 = HttpContext.Current;
					if (current2 != null)
					{
						sPWeb = (SPWeb)current2.Items["HttpHandlerSPWeb"];
					}
					if (sPWeb != null && sPWeb.PublicPropertiesInited)
					{
						Utility.SetThreadCulture(sPWeb);
					}
					else
					{
						Utility.SetThreadCulture(SPGlobal.ServerCulture, SPGlobal.ServerCulture);
					}
				}
			}
			catch (Exception ex)
			{
				if (current.Items["HttpHandlerException"] == null)
				{
					throw;
				}
				try
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Error setting Culture. %s", ex.Message);
					Utility.SetThreadCulture(SPGlobal.ServerCulture, SPGlobal.ServerCulture);
				}
				catch
				{
				}
			}
		}
		return GetString(Thread.CurrentThread.CurrentUICulture, rg, name, values);
	}

	internal static string GetString(CultureInfo culture, ResourceGroup rg, string name, params object[] values)
	{
		string text = null;
		switch (rg)
		{
		case ResourceGroup.SharePoint:
			text = _SPRM.GetString(name, culture);
			break;
		case ResourceGroup.WebPartPage:
			text = _WebPartPageRM.GetString(name, culture);
			break;
		case ResourceGroup.BusinessData:
			text = _BusinessDataRM.GetString(name, culture);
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
			if (values[i] is string text2)
			{
				num += text2.Length;
			}
		}
		StringBuilder stringBuilder = new StringBuilder(num);
		for (int j = 0; j < text.Length; j++)
		{
			if (text[j] == '|' && j + 1 < text.Length && char.IsDigit(text[j + 1]))
			{
				int num2 = (int)char.GetNumericValue(text[j + 1]);
				if (num2 >= 0 && num2 < values.Length)
				{
					stringBuilder.Append(values[num2]);
					j++;
					continue;
				}
			}
			stringBuilder.Append(text[j]);
		}
		return stringBuilder.ToString();
	}
}
