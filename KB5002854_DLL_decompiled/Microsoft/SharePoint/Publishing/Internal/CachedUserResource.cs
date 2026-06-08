using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedUserResource
{
	private Dictionary<int, string> strings = new Dictionary<int, string>();

	public string Resource
	{
		get
		{
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			if (strings.ContainsKey(currentUICulture.LCID))
			{
				return strings[currentUICulture.LCID];
			}
			return strings[0];
		}
	}

	public long EstimatedSize
	{
		get
		{
			checked
			{
				long num = 50 + strings.Count * 34;
				foreach (KeyValuePair<int, string> @string in strings)
				{
					if (@string.Value != null)
					{
						num += CachedObjectUtils.EstimateSize(@string.Value);
					}
				}
				return num;
			}
		}
	}

	public CachedUserResource(SPUserResource userResource, CultureInfo defaultCulture, string defaultValue)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (userResource == null)
		{
			strings[0] = defaultValue;
			return;
		}
		strings[0] = GetValueForUICulture(userResource, defaultCulture, defaultValue);
		object parent = userResource.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			val = ((SPList)userResource.Parent).ParentWeb;
		}
		foreach (CultureInfo supportedUICulture in val.SupportedUICultures)
		{
			strings[supportedUICulture.LCID] = GetValueForUICulture(userResource, supportedUICulture, defaultValue);
		}
	}

	public string GetValueForUICulture(CultureInfo culture)
	{
		if (culture != null && strings.ContainsKey(culture.LCID))
		{
			return strings[culture.LCID];
		}
		return strings[0];
	}

	private static string GetValueForUICulture(SPUserResource userResource, CultureInfo defaultCulture, string defaultValue)
	{
		string text = null;
		try
		{
			text = userResource.GetValueForUICulture(defaultCulture);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6369763u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "SPUserResource failed to get value for UI culture for defaultCulture : {0}, defaultValue {1}, SPUserResourceName {2}, Message {3}", defaultCulture, defaultValue, userResource.Name, ex.Message);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = defaultValue;
		}
		return text;
	}
}
