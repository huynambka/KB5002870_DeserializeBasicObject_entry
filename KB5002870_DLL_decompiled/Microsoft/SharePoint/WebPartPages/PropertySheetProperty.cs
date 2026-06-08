using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class PropertySheetProperty
{
	internal enum WSSToolPartKnownPropertyType : byte
	{
		None,
		SPEditorPartStringProperty,
		SPEditorPartBoolProperty,
		SPEditorPartNumericProperty,
		SPEditorPartDateTimeProperty,
		SPEditorPartCharProperty,
		SPEditorPartChoiceProperty
	}

	internal static Hashtable DirectlyAccessibleProps;

	static PropertySheetProperty()
	{
		DirectlyAccessibleProps = BuildDirectlyAccessibleProps();
	}

	private static Hashtable BuildDirectlyAccessibleProps()
	{
		string[] array = new string[0];
		string[] array2 = new string[26]
		{
			"Height", "Width", "AllowMinimize", "AllowZoneChange", "Description", "Title", "ID", "AllowConnect", "AllowEdit", "AllowHide",
			"HelpMode", "Direction", "Zone", "Hidden", "IsClosed", "AllowClose", "ChromeType", "ChromeState", "ZoneIndex", "ExportMode",
			"TitleUrl", "HelpUrl", "CatalogIconImageUrl", "TitleIconImageUrl", "ImportErrorMessage", "AuthorizationFilter"
		};
		Hashtable hashtable = new Hashtable();
		string[] array3 = array;
		foreach (string text in array3)
		{
			hashtable.Add(text, GetExtendedPropertyInfo(text, typeof(WebPart)));
		}
		string[] array4 = array2;
		foreach (string text2 in array4)
		{
			hashtable.Add(text2, GetExtendedPropertyInfo(text2, typeof(System.Web.UI.WebControls.WebParts.WebPart)));
		}
		return hashtable;
	}

	private static ExtendedPropertyInfo GetExtendedPropertyInfo(string propertyName, Type webPartType)
	{
		PropertyInfo propertyInfo = null;
		try
		{
			propertyInfo = webPartType.GetProperty(propertyName);
		}
		catch (AmbiguousMatchException)
		{
			BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public;
			Type type = webPartType;
			while (null != type)
			{
				propertyInfo = type.GetProperty(propertyName, bindingAttr);
				if (!(null != propertyInfo))
				{
					type = type.BaseType;
					continue;
				}
				break;
			}
		}
		return new ExtendedPropertyInfo(webPartType, propertyInfo);
	}

	private static bool GetIsDirectlyAccessible(PropertyInfo pi)
	{
		if (DirectlyAccessibleProps.ContainsKey(pi.Name))
		{
			if (!(pi.DeclaringType == typeof(WebPart)))
			{
				return pi.DeclaringType == typeof(System.Web.UI.WebControls.WebParts.WebPart);
			}
			return true;
		}
		return false;
	}

	private static void SetIsVisible(System.Web.UI.WebControls.WebParts.WebPart targetPart, bool value)
	{
		if (targetPart.IsStandalone && targetPart is WebPart)
		{
			((WebPart)targetPart).IsVisible = value;
		}
		else
		{
			targetPart.Hidden = !value;
		}
	}

	private static bool GetIsVisible(System.Web.UI.WebControls.WebParts.WebPart targetPart)
	{
		if (targetPart.IsStandalone && targetPart is WebPart)
		{
			return ((WebPart)targetPart).IsVisible;
		}
		return !targetPart.Hidden;
	}

	internal static ExtendedPropertyInfo GetExtendedPropertyInfo(Type type, PropertyInfo pi)
	{
		ExtendedPropertyInfo extendedPropertyInfo = null;
		if (GetIsDirectlyAccessible(pi))
		{
			return (ExtendedPropertyInfo)DirectlyAccessibleProps[pi.Name];
		}
		return new ExtendedPropertyInfo(type, pi);
	}

	internal static ExtendedPropertyInfo GetDirectlyAccessibleProperty(string name)
	{
		object obj = DirectlyAccessibleProps[name];
		if (obj != null)
		{
			return (ExtendedPropertyInfo)obj;
		}
		return null;
	}

	private static object GetDirectlyAccessiblePropertyValue(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo)
	{
		switch (propInfo.Name)
		{
		case "ChromeState":
			return targetPart.ChromeState;
		case "Height":
			return targetPart.Height.ToString();
		case "Width":
			return targetPart.Width.ToString();
		case "ChromeType":
			return targetPart.ChromeType;
		case "Direction":
			return targetPart.Direction;
		case "Zone":
			return manager.GetZoneID(targetPart);
		case "ZoneIndex":
			return targetPart.ZoneIndex;
		case "IsClosed":
			if (targetPart is WebPart)
			{
				return !((WebPart)targetPart).IsIncluded;
			}
			return targetPart.IsClosed;
		case "Hidden":
			return !GetIsVisible(targetPart);
		case "IsVisible":
			return GetIsVisible(targetPart);
		case "AllowMinimize":
			return targetPart.AllowMinimize;
		case "AllowClose":
			return targetPart.AllowClose;
		case "AllowZoneChange":
			return targetPart.AllowZoneChange;
		case "TitleUrl":
			return targetPart.TitleUrl;
		case "Description":
			return targetPart.Description;
		case "HelpUrl":
			return targetPart.HelpUrl;
		case "CatalogIconImageUrl":
			return targetPart.CatalogIconImageUrl;
		case "TitleIconImageUrl":
			return targetPart.TitleIconImageUrl;
		case "ImportErrorMessage":
			if (targetPart is WebPart)
			{
				return ((WebPart)targetPart).MissingAssembly;
			}
			return targetPart.ImportErrorMessage;
		case "Title":
			return targetPart.Title;
		case "AuthorizationFilter":
			return targetPart.AuthorizationFilter;
		case "ExportMode":
			return targetPart.ExportMode;
		case "ID":
			return targetPart.ID;
		case "AllowConnect":
			return targetPart.AllowConnect;
		case "AllowEdit":
			return targetPart.AllowEdit;
		case "AllowHide":
			return targetPart.AllowHide;
		case "HelpMode":
			return targetPart.HelpMode;
		default:
			return "";
		}
	}

	private static void SetDirectlyAccessiblePropertyValue(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo, object value)
	{
		switch (propInfo.Name)
		{
		case "ChromeState":
			if (targetPart.AllowMinimize || (PartChromeState)value != PartChromeState.Minimized)
			{
				targetPart.ChromeState = (PartChromeState)value;
			}
			break;
		case "Height":
			targetPart.Height = WebPart.ConvertStringToUnit((string)value);
			break;
		case "Width":
			targetPart.Width = WebPart.ConvertStringToUnit((string)value);
			break;
		case "ChromeType":
			targetPart.ChromeType = (PartChromeType)value;
			break;
		case "Direction":
			targetPart.Direction = (ContentDirection)value;
			break;
		case "Zone":
			WSSProps.SetZoneID(targetPart, (string)value, manager);
			break;
		case "ZoneIndex":
		{
			int num = (int)value;
			WebPartZone webPartZone = (WebPartZone)targetPart.Zone;
			if (webPartZone != null && num >= 0)
			{
				num = manager.MakeSpaceForWebPart(targetPart, num, webPartZone.ID, storeInPendingChangesList: true);
			}
			manager.SetZoneIndex(targetPart, num);
			break;
		}
		case "IsClosed":
			WSSProps.SetIsIncluded(targetPart, !(bool)value, manager);
			break;
		case "Hidden":
			SetIsVisible(targetPart, !(bool)value);
			break;
		case "AllowMinimize":
			if (!(bool)value && targetPart.ChromeState == PartChromeState.Minimized)
			{
				targetPart.ChromeState = PartChromeState.Normal;
			}
			targetPart.AllowMinimize = (bool)value;
			break;
		case "AllowClose":
			targetPart.AllowClose = (bool)value;
			break;
		case "AllowZoneChange":
			targetPart.AllowZoneChange = (bool)value;
			break;
		case "TitleUrl":
			targetPart.TitleUrl = (string)value;
			break;
		case "Description":
			targetPart.Description = (string)value;
			break;
		case "HelpUrl":
			targetPart.HelpUrl = (string)value;
			break;
		case "HelpLink":
			((WebPart)targetPart).HelpLink = (string)value;
			break;
		case "CatalogIconImageUrl":
			targetPart.CatalogIconImageUrl = (string)value;
			break;
		case "TitleIconImageUrl":
			targetPart.TitleIconImageUrl = (string)value;
			break;
		case "ImportErrorMessage":
			if (targetPart is WebPart)
			{
				((WebPart)targetPart).MissingAssembly = (string)value;
			}
			else
			{
				targetPart.ImportErrorMessage = (string)value;
			}
			break;
		case "Title":
			targetPart.Title = (string)value;
			break;
		case "AuthorizationFilter":
			SPWebPartManager.SetIsIncludedFilter(targetPart, (string)value);
			break;
		case "ExportMode":
			try
			{
				targetPart.ExportMode = (WebPartExportMode)value;
				break;
			}
			catch
			{
				break;
			}
		case "ID":
			targetPart.ID = (string)value;
			break;
		case "AllowConnect":
			targetPart.AllowConnect = (bool)value;
			break;
		case "AllowEdit":
			targetPart.AllowEdit = (bool)value;
			break;
		case "AllowHide":
			targetPart.AllowHide = (bool)value;
			break;
		case "HelpMode":
			targetPart.HelpMode = (WebPartHelpMode)value;
			break;
		}
	}

	private static bool IsSimpleProperty(PropertyInfo propInfo)
	{
		if (!(propInfo.PropertyType == typeof(string)))
		{
			if (!(propInfo.PropertyType == typeof(bool)) && !ExtendedPropertyInfo.IsNumericType(propInfo.PropertyType) && !propInfo.PropertyType.IsEnum && !(propInfo.PropertyType == typeof(DateTime)))
			{
				return propInfo.PropertyType == typeof(char);
			}
			return true;
		}
		return true;
	}

	public static string GetPropertyCategory(System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo extendedPropertyInfo)
	{
		SPWebCategoryNameAttribute sPWebCategoryNameAttribute = extendedPropertyInfo.SPWebCategoryNameAttribute;
		if (sPWebCategoryNameAttribute != null)
		{
			return sPWebCategoryNameAttribute.CategoryName;
		}
		if (extendedPropertyInfo.LocInfo.Category != "")
		{
			try
			{
				if (targetPart is WebPart webPart)
				{
					return webPart.LoadResource(extendedPropertyInfo.LocInfo.Category);
				}
			}
			catch (Exception)
			{
			}
		}
		return extendedPropertyInfo.Category;
	}

	internal static string GetPropertyDescription(System.Web.UI.WebControls.WebParts.WebPart targetWebPart, ExtendedPropertyInfo extendedPropertyInfo)
	{
		WebDescriptionAttribute webDescriptionAttribute = extendedPropertyInfo.WebDescriptionAttribute;
		if (webDescriptionAttribute != null)
		{
			return webDescriptionAttribute.Description;
		}
		if (extendedPropertyInfo.LocInfo.Description != "")
		{
			try
			{
				if (targetWebPart is WebPart webPart)
				{
					return webPart.LoadResource(extendedPropertyInfo.LocInfo.Description);
				}
			}
			catch (Exception)
			{
			}
		}
		if (extendedPropertyInfo.Description.Length > 0)
		{
			return extendedPropertyInfo.Description;
		}
		return GetPropertyDisplayName(targetWebPart, extendedPropertyInfo);
	}

	internal static string GetPropertyDisplayName(System.Web.UI.WebControls.WebParts.WebPart targetWebPart, ExtendedPropertyInfo extendedPropertyInfo)
	{
		WebDisplayNameAttribute webDisplayNameAttribute = extendedPropertyInfo.WebDisplayNameAttribute;
		if (webDisplayNameAttribute != null)
		{
			return webDisplayNameAttribute.DisplayName;
		}
		if (extendedPropertyInfo.LocInfo.Name != "")
		{
			try
			{
				if (targetWebPart is WebPart webPart)
				{
					return webPart.LoadResource(extendedPropertyInfo.LocInfo.Name);
				}
			}
			catch (Exception)
			{
			}
		}
		return extendedPropertyInfo.FriendlyName;
	}

	internal static object GetPropertyValue(SPEditorPartProperty partProperty, SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo)
	{
		object obj = null;
		if (GetIsDirectlyAccessible(propInfo))
		{
			obj = GetDirectlyAccessiblePropertyValue(manager, targetPart, propInfo);
		}
		else
		{
			obj = propInfo.GetValue(targetPart, null);
			if (!IsSimpleProperty(propInfo))
			{
				if (propInfo.PropertyType == typeof(Unit))
				{
					if (obj != null)
					{
						obj = obj.ToString();
					}
				}
				else if (propInfo.TypeConverterForStringValues != null && obj != null)
				{
					obj = propInfo.TypeConverterForStringValues.ConvertToString(obj);
				}
			}
		}
		if (partProperty is SPEditorPartChoiceProperty)
		{
			SPEditorPartChoiceProperty sPEditorPartChoiceProperty = (SPEditorPartChoiceProperty)partProperty;
			int num = -1;
			if (obj != null && sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems != null)
			{
				string strA = obj.ToString();
				for (int i = 0; i < sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length; i++)
				{
					if (string.Compare(strA, sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems[i].Value, StringComparison.Ordinal) == 0)
					{
						num = i;
						break;
					}
				}
			}
			obj = num;
		}
		return obj;
	}

	internal static void SetPropertyValue(SPEditorPartProperty partProperty, SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo, object value)
	{
		if (partProperty is SPEditorPartChoiceProperty)
		{
			int num = (int)value;
			SPEditorPartChoiceProperty sPEditorPartChoiceProperty = (SPEditorPartChoiceProperty)partProperty;
			if (0 > num || num >= sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length)
			{
				return;
			}
			string value2 = sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems[num].Value;
			value = ((!propInfo.PropertyType.IsEnum) ? value2 : Enum.Parse(propInfo.PropertyType, value2));
		}
		bool isDirectlyAccessible = GetIsDirectlyAccessible(propInfo);
		if (!isDirectlyAccessible && !propInfo.CanWrite)
		{
			return;
		}
		if (isDirectlyAccessible)
		{
			SetDirectlyAccessiblePropertyValue(manager, targetPart, propInfo, value);
			return;
		}
		Type type = value?.GetType();
		string text = value as string;
		if (value == null || type == propInfo.PropertyType)
		{
			propInfo.SetValue(targetPart, value, null);
		}
		else if (type == typeof(string) && propInfo.TypeConverterForStringValues != null)
		{
			propInfo.SetValue(targetPart, propInfo.TypeConverterForStringValues.ConvertFromString(text), null);
		}
	}

	internal static string GetBuilderUrl(System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo)
	{
		string text = null;
		if (propInfo.HtmlDesignerAttribute.BuilderUrl == "MSO_DynamicBuilder")
		{
			if (targetPart is WebPart webPart)
			{
				webPart.GetBuilder(propInfo.Name);
			}
		}
		else
		{
			text = propInfo.HtmlDesignerAttribute.BuilderUrl;
		}
		if (text == null)
		{
			text = string.Empty;
		}
		if (text.StartsWith(ReplacementTokens.MakeTokenString("WPR")) || text.StartsWith(ReplacementTokens.MakeTokenString("WPSRR")))
		{
			try
			{
				Type type = targetPart.GetType();
				if (type != null)
				{
					string webRelativeClassResourcePath = SPWebPartManager.WebRelativeClassResourcePathOfType(type, ((WebPart)targetPart).Web);
					text = Utility.ReplaceClassResourcePathTokensCore(text, webRelativeClassResourcePath, ((WebPart)targetPart).Web);
				}
			}
			catch (WebPartPageUserException)
			{
			}
		}
		return text;
	}

	private static WSSToolPartKnownPropertyType CanParse(ExtendedPropertyInfo propInfo)
	{
		WSSToolPartKnownPropertyType result = WSSToolPartKnownPropertyType.None;
		if (propInfo.PropertyType == typeof(bool))
		{
			result = WSSToolPartKnownPropertyType.SPEditorPartBoolProperty;
		}
		else if (propInfo.PropertyType.IsEnum)
		{
			result = WSSToolPartKnownPropertyType.SPEditorPartChoiceProperty;
		}
		else if (ExtendedPropertyInfo.IsNumericType(propInfo.PropertyType))
		{
			result = WSSToolPartKnownPropertyType.SPEditorPartNumericProperty;
		}
		else if (propInfo.PropertyType == typeof(DateTime))
		{
			result = WSSToolPartKnownPropertyType.SPEditorPartDateTimeProperty;
		}
		else if (propInfo.PropertyType == typeof(char))
		{
			result = WSSToolPartKnownPropertyType.SPEditorPartCharProperty;
		}
		else if (propInfo.PropertyType == typeof(string) || propInfo.PropertyType == typeof(Unit))
		{
			result = WSSToolPartKnownPropertyType.SPEditorPartStringProperty;
		}
		else if (GetIsDirectlyAccessible(propInfo))
		{
			string name;
			if ((name = propInfo.Name) != null && name == "Zone")
			{
				result = WSSToolPartKnownPropertyType.SPEditorPartChoiceProperty;
			}
		}
		else if (propInfo.TypeConverterForStringValues != null)
		{
			result = WSSToolPartKnownPropertyType.SPEditorPartStringProperty;
		}
		return result;
	}

	internal static SPEditorPartProperty CreatePropertySheetProperty(System.Web.UI.WebControls.WebParts.WebPart targetWebPart, ExtendedPropertyInfo propInfo, bool useDefaultUI, string displayName, SPEditorPartChoicePropertyItem[] enumItems)
	{
		SPEditorPartProperty sPEditorPartProperty = null;
		WSSToolPartKnownPropertyType wSSToolPartKnownPropertyType = CanParse(propInfo);
		if (useDefaultUI)
		{
			displayName = GetPropertyDisplayName(targetWebPart, propInfo);
		}
		switch (wSSToolPartKnownPropertyType)
		{
		case WSSToolPartKnownPropertyType.SPEditorPartStringProperty:
			sPEditorPartProperty = new SPEditorPartStringProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
			break;
		case WSSToolPartKnownPropertyType.SPEditorPartBoolProperty:
			sPEditorPartProperty = new SPEditorPartBoolProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
			break;
		case WSSToolPartKnownPropertyType.SPEditorPartNumericProperty:
			sPEditorPartProperty = new SPEditorPartNumericProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission, propInfo.PropertyType);
			break;
		case WSSToolPartKnownPropertyType.SPEditorPartDateTimeProperty:
			sPEditorPartProperty = new SPEditorPartDateTimeProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
			break;
		case WSSToolPartKnownPropertyType.SPEditorPartCharProperty:
			sPEditorPartProperty = new SPEditorPartCharProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
			break;
		case WSSToolPartKnownPropertyType.SPEditorPartChoiceProperty:
			if (useDefaultUI)
			{
				enumItems = GetChoicePropertyItems(targetWebPart, propInfo);
			}
			sPEditorPartProperty = new SPEditorPartChoiceProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission, enumItems);
			break;
		}
		if (sPEditorPartProperty != null && useDefaultUI)
		{
			sPEditorPartProperty.Category = GetPropertyCategory(targetWebPart, propInfo);
			sPEditorPartProperty.Description = GetPropertyDescription(targetWebPart, propInfo);
		}
		return sPEditorPartProperty;
	}

	private static SPEditorPartChoicePropertyItem[] GetChoicePropertyItems(System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo)
	{
		List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
		FieldInfo[] fields = propInfo.PropertyType.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			bool flag = true;
			if (fieldInfo.FieldType != propInfo.PropertyType)
			{
				continue;
			}
			object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(BrowsableAttribute), inherit: true);
			object[] array = customAttributes;
			for (int j = 0; j < array.Length; j++)
			{
				BrowsableAttribute browsableAttribute = (BrowsableAttribute)array[j];
				if (!browsableAttribute.Browsable)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			string displayName = fieldInfo.Name;
			object[] customAttributes2 = fieldInfo.GetCustomAttributes(typeof(ResourcesAttribute), inherit: true);
			ResourcesAttribute resourcesAttribute = null;
			if (customAttributes2 != null && customAttributes2.Length > 0)
			{
				resourcesAttribute = (ResourcesAttribute)customAttributes2[0];
				if (resourcesAttribute.Description != "")
				{
					try
					{
						if (targetPart is WebPart webPart)
						{
							string text = webPart.LoadResource(resourcesAttribute.Description);
							if (text.Length > 0)
							{
								displayName = text;
							}
						}
					}
					catch (Exception)
					{
						ULS.SendTraceTag(963803441u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Enum doesn't appear to be localized correctly: {0}", fieldInfo.Name);
					}
				}
			}
			list.Add(new SPEditorPartChoicePropertyItem(displayName, fieldInfo.Name));
		}
		return list.ToArray();
	}

	internal static Dictionary<string, ExtendedPropertyInfo> GetProperties(System.Web.UI.WebControls.WebParts.WebPart targetWebPart, bool inPersonalizationMode, IPropertySheetPropertiesFilter filter)
	{
		Type type = targetWebPart.GetType();
		Dictionary<string, ExtendedPropertyInfo> dictionary = new Dictionary<string, ExtendedPropertyInfo>(StringComparer.Ordinal);
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
		PropertyInfo[] array = properties;
		foreach (PropertyInfo pi in array)
		{
			bool flag = false;
			if ((filter != null && !filter.ShouldAddProperty(pi)) || ExtendedPropertyInfo.GetHasIndexParameters(pi))
			{
				continue;
			}
			ExtendedPropertyInfo extendedPropertyInfo = GetExtendedPropertyInfo(type, pi);
			if (inPersonalizationMode)
			{
				if (extendedPropertyInfo.PersonalizableAttribute == null || !extendedPropertyInfo.PersonalizableAttribute.IsPersonalizable || extendedPropertyInfo.PersonalizableAttribute.Scope != PersonalizationScope.Shared)
				{
					flag = true;
				}
				else if (!targetWebPart.IsShared)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag && (filter == null || !filter.ShouldMakeExtraChecks() || (extendedPropertyInfo.PersonalizableAttribute != null && extendedPropertyInfo.PersonalizableAttribute.IsPersonalizable && CanParse(extendedPropertyInfo) != WSSToolPartKnownPropertyType.None && extendedPropertyInfo.CanBrowse)) && !dictionary.ContainsKey(extendedPropertyInfo.Name))
			{
				dictionary.Add(extendedPropertyInfo.Name, extendedPropertyInfo);
			}
		}
		return dictionary;
	}
}
