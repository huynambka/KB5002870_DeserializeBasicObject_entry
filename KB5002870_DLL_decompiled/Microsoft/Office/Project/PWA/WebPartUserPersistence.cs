using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebPartUserPersistence
{
	private WebPart _part;

	public WebPartUserPersistence(WebPart part)
	{
		_part = part;
	}

	public void ProcessUserProperties()
	{
		if (!(HttpContext.Current.Request.HttpMethod == "POST") || !(HttpContext.Current.Request.Headers["persist_pwa_properties"] == "1"))
		{
			return;
		}
		foreach (string item in HttpContext.Current.Request.Form)
		{
			if (item.StartsWith("PWAWPProp_", StringComparison.Ordinal))
			{
				SetProperty(item, HttpUtility.UrlDecode(HttpContext.Current.Request.Form[item]));
			}
		}
	}

	public void SetProperty(string key, string sValue)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		string text = null;
		string[] array = key.Split('_');
		if (array.Length != 3 || array[1] != ((object)_part).GetType().Name)
		{
			return;
		}
		text = array[2];
		Type type = ((object)_part).GetType();
		PropertyInfo property = type.GetProperty(text);
		object[] customAttributes = property.GetCustomAttributes(typeof(PWAClientPersistableAttribute), inherit: false);
		if (customAttributes.Length > 0)
		{
			object obj = null;
			if (property.PropertyType == typeof(string))
			{
				obj = sValue;
			}
			else if (property.PropertyType == typeof(bool))
			{
				obj = Convert.ToBoolean(sValue, CultureInfo.InvariantCulture);
			}
			else if (property.PropertyType == typeof(byte))
			{
				obj = Convert.ToByte(sValue, CultureInfo.InvariantCulture);
			}
			else if (property.PropertyType == typeof(short))
			{
				obj = Convert.ToInt16(sValue, CultureInfo.InvariantCulture);
			}
			else if (property.PropertyType == typeof(int))
			{
				obj = Convert.ToInt32(sValue, CultureInfo.InvariantCulture);
			}
			else if (property.PropertyType == typeof(double))
			{
				obj = Convert.ToDouble(sValue, CultureInfo.InvariantCulture);
			}
			else if (property.PropertyType == typeof(decimal))
			{
				obj = Convert.ToDecimal(sValue, CultureInfo.InvariantCulture);
			}
			else if (property.PropertyType == typeof(DateTime))
			{
				obj = Convert.ToDateTime(sValue, CultureInfo.InvariantCulture);
			}
			else if (property.PropertyType.BaseType == typeof(Enum))
			{
				obj = Convert.ToInt32(sValue, CultureInfo.InvariantCulture);
			}
			if (obj != null)
			{
				property.SetValue(_part, obj, null);
			}
		}
	}
}
