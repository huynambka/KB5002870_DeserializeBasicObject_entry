using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class SafeForScriptingManager
{
	private static SortedList<string, bool> _webPartsPropertiesLookUp;

	private SPWebPartManager _currentWebPartManager;

	private Dictionary<System.Web.UI.WebControls.WebParts.WebPart, KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>>> _cachedUnsafeProperties = new Dictionary<System.Web.UI.WebControls.WebParts.WebPart, KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>>>();

	private Dictionary<Type, System.Web.UI.WebControls.WebParts.WebPart> _defaultControls;

	internal SPWebPartManager CurrentWebPartManager
	{
		get
		{
			return _currentWebPartManager;
		}
		set
		{
			_currentWebPartManager = value;
		}
	}

	internal SPWebPartManager RawWebPartManager => CurrentWebPartManager.RawWebPartManager;

	internal static SortedList<string, bool> WebPartsPropertiesLookUp
	{
		get
		{
			if (_webPartsPropertiesLookUp == null)
			{
				_webPartsPropertiesLookUp = new SortedList<string, bool>();
				_webPartsPropertiesLookUp.Add("Title", value: true);
				_webPartsPropertiesLookUp.Add("ZoneID", value: true);
			}
			return _webPartsPropertiesLookUp;
		}
	}

	private Dictionary<Type, System.Web.UI.WebControls.WebParts.WebPart> DefaultControls
	{
		get
		{
			if (_defaultControls == null)
			{
				_defaultControls = new Dictionary<Type, System.Web.UI.WebControls.WebParts.WebPart>();
			}
			return _defaultControls;
		}
	}

	public SafeForScriptingManager(SPWebPartManager currentWebPartmanager)
	{
		_currentWebPartManager = currentWebPartmanager;
	}

	internal bool ProcessAllowContributorScriptPropertiesRollback(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = FindRawWebPart(webPart);
		if (webPart2 == null)
		{
			webPart2 = GetDefaultControl(webPart.GetType());
		}
		bool flag = false;
		return flag | RollbackReflectedProperties(webPart, webPart2);
	}

	private System.Web.UI.WebControls.WebParts.WebPart GetDefaultControl(Type webPartType)
	{
		if (!DefaultControls.TryGetValue(webPartType, out var value))
		{
			return DefaultControls[webPartType] = SPWebPartReflectionHelper.GetDefaultControl(webPartType);
		}
		return value;
	}

	private bool RollbackReflectedProperties(System.Web.UI.WebControls.WebParts.WebPart webPart, System.Web.UI.WebControls.WebParts.WebPart rawWebPart)
	{
		bool flag = false;
		KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>> unsafeProperties = GetUnsafeProperties(webPart);
		foreach (PropertyInfo item in unsafeProperties.Value)
		{
			if (null != item.GetGetMethod() && null != item.GetSetMethod())
			{
				object obj = item.GetGetMethod().Invoke(webPart, null);
				object obj2 = item.GetGetMethod().Invoke(rawWebPart, null);
				if ((obj2 != null && obj != null && !obj2.Equals(obj)) || (obj2 == null && obj != null) || (obj2 != null && obj == null))
				{
					flag = true;
					item.GetSetMethod().Invoke(webPart, new object[1] { obj2 });
				}
			}
		}
		foreach (SPPersonalizablePropertyEntry item2 in unsafeProperties.Key)
		{
			object value = item2.GetValue(webPart);
			object value2 = item2.GetValue(rawWebPart);
			if ((value2 != null && value != null && !value2.Equals(value)) || (value2 == null && value != null) || (value2 != null && value == null))
			{
				flag = true;
				item2.SetValue(webPart, value2);
			}
		}
		if (webPart is SPUserCodeWebPart webPart2)
		{
			flag |= RollbackReflectedPropertiesPTCWebPart(webPart2, rawWebPart as SPUserCodeWebPart);
		}
		return flag;
	}

	private bool RollbackReflectedPropertiesPTCWebPart(SPUserCodeWebPart webPart, SPUserCodeWebPart rawWebPart)
	{
		ReadOnlyCollection<SPUserCodeProperty> pTCReflectedUnsafeProperties = GetPTCReflectedUnsafeProperties(webPart);
		bool result = false;
		foreach (SPUserCodeProperty item in pTCReflectedUnsafeProperties)
		{
			SPUserCodeProperty sPUserCodeProperty = rawWebPart.Properties[item.Name];
			if ((item.Value != null && sPUserCodeProperty != null && sPUserCodeProperty.Value != null && !item.Value.Equals(sPUserCodeProperty.Value)) || (item.Value == null && sPUserCodeProperty.Value != null) || (item.Value != null && sPUserCodeProperty.Value == null))
			{
				item.Value = sPUserCodeProperty.Value;
				result = true;
			}
		}
		return result;
	}

	private ReadOnlyCollection<SPUserCodeProperty> GetPTCReflectedUnsafeProperties(SPUserCodeWebPart webPart)
	{
		List<SPUserCodeProperty> list = new List<SPUserCodeProperty>();
		bool flag = false;
		bool? safeAgainstScriptAttachedProperty = CurrentWebPartManager.GetSafeAgainstScriptAttachedProperty(webPart);
		if (safeAgainstScriptAttachedProperty.HasValue && !safeAgainstScriptAttachedProperty.Value)
		{
			flag = true;
		}
		bool value = false;
		if (flag)
		{
			foreach (SPUserCodeProperty property in webPart.Properties)
			{
				list.Add(property);
			}
		}
		else
		{
			foreach (SPUserCodeProperty property2 in webPart.Properties)
			{
				if ((property2.RequiresDesignerPermissionAttribute.HasValue && !property2.RequiresDesignerPermissionAttribute.Value) || (WebPartsPropertiesLookUp.TryGetValue(property2.Name, out value) && !value))
				{
					list.Add(property2);
				}
			}
		}
		return list.AsReadOnly();
	}

	private System.Web.UI.WebControls.WebParts.WebPart FindRawWebPart(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		System.Web.UI.WebControls.WebParts.WebPart result = null;
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart2 in RawWebPartManager.LimitedWebPartManager.WebParts)
		{
			if (webPart2.ID == webPart.ID)
			{
				result = webPart2;
				break;
			}
		}
		return result;
	}

	private KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>> GetUnsafeProperties(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (_cachedUnsafeProperties.TryGetValue(webPart, out var value))
		{
			return value;
		}
		bool flag = false;
		string unsafeErrorMessage = "";
		bool? safeAgainstScriptAttachedProperty = CurrentWebPartManager.GetSafeAgainstScriptAttachedProperty(webPart);
		if (!CurrentWebPartManager.Web.SafeControls.SafeAgainstScript(webPart.GetType(), out unsafeErrorMessage) || (safeAgainstScriptAttachedProperty.HasValue && !safeAgainstScriptAttachedProperty.Value))
		{
			flag = true;
		}
		Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(webPart.GetType());
		Dictionary<string, PropertyInfo> nonPersonalizableProperties = SPWebPartReflectionHelper.GetNonPersonalizableProperties(webPart.GetType());
		List<SPPersonalizablePropertyEntry> list = new List<SPPersonalizablePropertyEntry>();
		List<PropertyInfo> list2 = new List<PropertyInfo>();
		bool value2 = false;
		if (flag)
		{
			foreach (PropertyInfo value3 in nonPersonalizableProperties.Values)
			{
				if (!WebPartsPropertiesLookUp.TryGetValue(value3.Name, out value2) || !value2)
				{
					list2.Add(value3);
				}
			}
			foreach (SPPersonalizablePropertyEntry value4 in personalizableProperties.Values)
			{
				if (!WebPartsPropertiesLookUp.TryGetValue(value4.Name, out value2) || !value2)
				{
					list.Add(value4);
				}
			}
		}
		else
		{
			foreach (PropertyInfo value5 in nonPersonalizableProperties.Values)
			{
				object[] customAttributes = value5.GetCustomAttributes(typeof(RequiresDesignerPermissionAttribute), inherit: true);
				if (customAttributes != null && customAttributes.Length > 0 && (customAttributes[0] as RequiresDesignerPermissionAttribute).RequiresDesignerPermission)
				{
					list2.Add(value5);
				}
				else if (WebPartsPropertiesLookUp.TryGetValue(value5.Name, out value2) && !value2)
				{
					list2.Add(value5);
				}
			}
			foreach (SPPersonalizablePropertyEntry value6 in personalizableProperties.Values)
			{
				RequiresDesignerPermissionAttribute requiresDesignerPermissionAttribute = value6.GetRequiresDesignerPermissionAttribute();
				if (requiresDesignerPermissionAttribute != null && requiresDesignerPermissionAttribute.RequiresDesignerPermission)
				{
					list.Add(value6);
				}
				else if (WebPartsPropertiesLookUp.TryGetValue(value6.Name, out value2) && !value2)
				{
					list.Add(value6);
				}
			}
		}
		return _cachedUnsafeProperties[webPart] = new KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>>(list.AsReadOnly(), list2.AsReadOnly());
	}
}
