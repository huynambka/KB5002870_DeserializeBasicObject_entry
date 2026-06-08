using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EB3 RID: 11955
	internal class PropertySheetProperty
	{
		// Token: 0x0601CE97 RID: 118423 RVA: 0x009E1B0C File Offset: 0x009DFD0C
		private static Hashtable BuildDirectlyAccessibleProps()
		{
			string[] array = new string[0];
			string[] array2 = new string[]
			{
				"Height", "Width", "AllowMinimize", "AllowZoneChange", "Description", "Title", "ID", "AllowConnect", "AllowEdit", "AllowHide",
				"HelpMode", "Direction", "Zone", "Hidden", "IsClosed", "AllowClose", "ChromeType", "ChromeState", "ZoneIndex", "ExportMode",
				"TitleUrl", "HelpUrl", "CatalogIconImageUrl", "TitleIconImageUrl", "ImportErrorMessage", "AuthorizationFilter"
			};
			Hashtable hashtable = new Hashtable();
			foreach (string text in array)
			{
				hashtable.Add(text, PropertySheetProperty.GetExtendedPropertyInfo(text, typeof(WebPart)));
			}
			foreach (string text2 in array2)
			{
				hashtable.Add(text2, PropertySheetProperty.GetExtendedPropertyInfo(text2, typeof(WebPart)));
			}
			return hashtable;
		}

		// Token: 0x0601CE98 RID: 118424 RVA: 0x009E1C98 File Offset: 0x009DFE98
		private static ExtendedPropertyInfo GetExtendedPropertyInfo(string propertyName, Type webPartType)
		{
			PropertyInfo propertyInfo = null;
			try
			{
				propertyInfo = webPartType.GetProperty(propertyName);
			}
			catch (AmbiguousMatchException)
			{
				BindingFlags bindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public;
				Type type = webPartType;
				while (null != type)
				{
					propertyInfo = type.GetProperty(propertyName, bindingFlags);
					if (null != propertyInfo)
					{
						break;
					}
					type = type.BaseType;
				}
			}
			return new ExtendedPropertyInfo(webPartType, propertyInfo);
		}

		// Token: 0x0601CE99 RID: 118425 RVA: 0x009E1CF4 File Offset: 0x009DFEF4
		private static bool GetIsDirectlyAccessible(PropertyInfo pi)
		{
			return PropertySheetProperty.DirectlyAccessibleProps.ContainsKey(pi.Name) && (pi.DeclaringType == typeof(WebPart) || pi.DeclaringType == typeof(WebPart));
		}

		// Token: 0x0601CE9A RID: 118426 RVA: 0x009E1D43 File Offset: 0x009DFF43
		private static void SetIsVisible(WebPart targetPart, bool value)
		{
			if (targetPart.IsStandalone && targetPart is WebPart)
			{
				((WebPart)targetPart).IsVisible = value;
				return;
			}
			targetPart.Hidden = !value;
		}

		// Token: 0x0601CE9B RID: 118427 RVA: 0x009E1D6C File Offset: 0x009DFF6C
		private static bool GetIsVisible(WebPart targetPart)
		{
			if (targetPart.IsStandalone && targetPart is WebPart)
			{
				return ((WebPart)targetPart).IsVisible;
			}
			return !targetPart.Hidden;
		}

		// Token: 0x0601CE9C RID: 118428 RVA: 0x009E1D94 File Offset: 0x009DFF94
		internal static ExtendedPropertyInfo GetExtendedPropertyInfo(Type type, PropertyInfo pi)
		{
			ExtendedPropertyInfo extendedPropertyInfo;
			if (PropertySheetProperty.GetIsDirectlyAccessible(pi))
			{
				extendedPropertyInfo = (ExtendedPropertyInfo)PropertySheetProperty.DirectlyAccessibleProps[pi.Name];
			}
			else
			{
				extendedPropertyInfo = new ExtendedPropertyInfo(type, pi);
			}
			return extendedPropertyInfo;
		}

		// Token: 0x0601CE9D RID: 118429 RVA: 0x009E1DCC File Offset: 0x009DFFCC
		internal static ExtendedPropertyInfo GetDirectlyAccessibleProperty(string name)
		{
			object obj = PropertySheetProperty.DirectlyAccessibleProps[name];
			if (obj != null)
			{
				return (ExtendedPropertyInfo)obj;
			}
			return null;
		}

		// Token: 0x0601CE9E RID: 118430 RVA: 0x009E1DF0 File Offset: 0x009DFFF0
		private static object GetDirectlyAccessiblePropertyValue(SPWebPartManager manager, WebPart targetPart, ExtendedPropertyInfo propInfo)
		{
			string name;
			switch (name = propInfo.Name)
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
				return !PropertySheetProperty.GetIsVisible(targetPart);
			case "IsVisible":
				return PropertySheetProperty.GetIsVisible(targetPart);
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
			}
			return "";
		}

		// Token: 0x0601CE9F RID: 118431 RVA: 0x009E2164 File Offset: 0x009E0364
		private static void SetDirectlyAccessiblePropertyValue(SPWebPartManager manager, WebPart targetPart, ExtendedPropertyInfo propInfo, object value)
		{
			string name;
			if ((name = propInfo.Name) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601c72d-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601c72d-1 = new Dictionary<string, int>(27)
					{
						{ "ChromeState", 0 },
						{ "Height", 1 },
						{ "Width", 2 },
						{ "ChromeType", 3 },
						{ "Direction", 4 },
						{ "Zone", 5 },
						{ "ZoneIndex", 6 },
						{ "IsClosed", 7 },
						{ "Hidden", 8 },
						{ "AllowMinimize", 9 },
						{ "AllowClose", 10 },
						{ "AllowZoneChange", 11 },
						{ "TitleUrl", 12 },
						{ "Description", 13 },
						{ "HelpUrl", 14 },
						{ "HelpLink", 15 },
						{ "CatalogIconImageUrl", 16 },
						{ "TitleIconImageUrl", 17 },
						{ "ImportErrorMessage", 18 },
						{ "Title", 19 },
						{ "AuthorizationFilter", 20 },
						{ "ExportMode", 21 },
						{ "ID", 22 },
						{ "AllowConnect", 23 },
						{ "AllowEdit", 24 },
						{ "AllowHide", 25 },
						{ "HelpMode", 26 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601c72d-1.TryGetValue(name, out num))
				{
					switch (num)
					{
					case 0:
						if (!targetPart.AllowMinimize && (PartChromeState)value == PartChromeState.Minimized)
						{
							return;
						}
						targetPart.ChromeState = (PartChromeState)value;
						return;
					case 1:
						targetPart.Height = WebPart.ConvertStringToUnit((string)value);
						return;
					case 2:
						targetPart.Width = WebPart.ConvertStringToUnit((string)value);
						return;
					case 3:
						targetPart.ChromeType = (PartChromeType)value;
						return;
					case 4:
						targetPart.Direction = (ContentDirection)value;
						return;
					case 5:
						WSSProps.SetZoneID(targetPart, (string)value, manager);
						return;
					case 6:
					{
						int num2 = (int)value;
						WebPartZone webPartZone = (WebPartZone)targetPart.Zone;
						if (webPartZone != null && num2 >= 0)
						{
							num2 = manager.MakeSpaceForWebPart(targetPart, num2, webPartZone.ID, true);
						}
						manager.SetZoneIndex(targetPart, num2);
						return;
					}
					case 7:
						WSSProps.SetIsIncluded(targetPart, !(bool)value, manager);
						return;
					case 8:
						PropertySheetProperty.SetIsVisible(targetPart, !(bool)value);
						return;
					case 9:
						if (!(bool)value && targetPart.ChromeState == PartChromeState.Minimized)
						{
							targetPart.ChromeState = PartChromeState.Normal;
						}
						targetPart.AllowMinimize = (bool)value;
						return;
					case 10:
						targetPart.AllowClose = (bool)value;
						return;
					case 11:
						targetPart.AllowZoneChange = (bool)value;
						return;
					case 12:
						targetPart.TitleUrl = (string)value;
						return;
					case 13:
						targetPart.Description = (string)value;
						return;
					case 14:
						targetPart.HelpUrl = (string)value;
						return;
					case 15:
						((WebPart)targetPart).HelpLink = (string)value;
						return;
					case 16:
						targetPart.CatalogIconImageUrl = (string)value;
						return;
					case 17:
						targetPart.TitleIconImageUrl = (string)value;
						return;
					case 18:
						if (targetPart is WebPart)
						{
							((WebPart)targetPart).MissingAssembly = (string)value;
							return;
						}
						targetPart.ImportErrorMessage = (string)value;
						return;
					case 19:
						targetPart.Title = (string)value;
						return;
					case 20:
						SPWebPartManager.SetIsIncludedFilter(targetPart, (string)value);
						return;
					case 21:
						try
						{
							targetPart.ExportMode = (WebPartExportMode)value;
							return;
						}
						catch
						{
							return;
						}
						break;
					case 22:
						break;
					case 23:
						targetPart.AllowConnect = (bool)value;
						return;
					case 24:
						targetPart.AllowEdit = (bool)value;
						return;
					case 25:
						targetPart.AllowHide = (bool)value;
						return;
					case 26:
						targetPart.HelpMode = (WebPartHelpMode)value;
						return;
					default:
						return;
					}
					targetPart.ID = (string)value;
					return;
				}
			}
		}

		// Token: 0x0601CEA0 RID: 118432 RVA: 0x009E2568 File Offset: 0x009E0768
		private static bool IsSimpleProperty(PropertyInfo propInfo)
		{
			return propInfo.PropertyType == typeof(string) || propInfo.PropertyType == typeof(bool) || ExtendedPropertyInfo.IsNumericType(propInfo.PropertyType) || propInfo.PropertyType.IsEnum || propInfo.PropertyType == typeof(DateTime) || propInfo.PropertyType == typeof(char);
		}

		// Token: 0x0601CEA1 RID: 118433 RVA: 0x009E25F0 File Offset: 0x009E07F0
		public static string GetPropertyCategory(WebPart targetPart, ExtendedPropertyInfo extendedPropertyInfo)
		{
			SPWebCategoryNameAttribute spwebCategoryNameAttribute = extendedPropertyInfo.SPWebCategoryNameAttribute;
			if (spwebCategoryNameAttribute != null)
			{
				return spwebCategoryNameAttribute.CategoryName;
			}
			if (extendedPropertyInfo.LocInfo.Category != "")
			{
				try
				{
					WebPart webPart = targetPart as WebPart;
					if (webPart != null)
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

		// Token: 0x0601CEA2 RID: 118434 RVA: 0x009E2660 File Offset: 0x009E0860
		internal static string GetPropertyDescription(WebPart targetWebPart, ExtendedPropertyInfo extendedPropertyInfo)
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
					WebPart webPart = targetWebPart as WebPart;
					if (webPart != null)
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
			return PropertySheetProperty.GetPropertyDisplayName(targetWebPart, extendedPropertyInfo);
		}

		// Token: 0x0601CEA3 RID: 118435 RVA: 0x009E26E8 File Offset: 0x009E08E8
		internal static string GetPropertyDisplayName(WebPart targetWebPart, ExtendedPropertyInfo extendedPropertyInfo)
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
					WebPart webPart = targetWebPart as WebPart;
					if (webPart != null)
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

		// Token: 0x0601CEA4 RID: 118436 RVA: 0x009E2758 File Offset: 0x009E0958
		internal static object GetPropertyValue(SPEditorPartProperty partProperty, SPWebPartManager manager, WebPart targetPart, ExtendedPropertyInfo propInfo)
		{
			object obj;
			if (PropertySheetProperty.GetIsDirectlyAccessible(propInfo))
			{
				obj = PropertySheetProperty.GetDirectlyAccessiblePropertyValue(manager, targetPart, propInfo);
			}
			else
			{
				obj = propInfo.GetValue(targetPart, null);
				if (!PropertySheetProperty.IsSimpleProperty(propInfo))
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
				SPEditorPartChoiceProperty speditorPartChoiceProperty = (SPEditorPartChoiceProperty)partProperty;
				int num = -1;
				if (obj != null && speditorPartChoiceProperty.SPEditorPartChoicePropertyItems != null)
				{
					string text = obj.ToString();
					for (int i = 0; i < speditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length; i++)
					{
						if (string.Compare(text, speditorPartChoiceProperty.SPEditorPartChoicePropertyItems[i].Value, StringComparison.Ordinal) == 0)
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

		// Token: 0x0601CEA5 RID: 118437 RVA: 0x009E2830 File Offset: 0x009E0A30
		internal static void SetPropertyValue(SPEditorPartProperty partProperty, SPWebPartManager manager, WebPart targetPart, ExtendedPropertyInfo propInfo, object value)
		{
			if (partProperty is SPEditorPartChoiceProperty)
			{
				int num = (int)value;
				SPEditorPartChoiceProperty speditorPartChoiceProperty = (SPEditorPartChoiceProperty)partProperty;
				if (0 > num || num >= speditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length)
				{
					return;
				}
				string value2 = speditorPartChoiceProperty.SPEditorPartChoicePropertyItems[num].Value;
				if (propInfo.PropertyType.IsEnum)
				{
					value = Enum.Parse(propInfo.PropertyType, value2);
				}
				else
				{
					value = value2;
				}
			}
			bool isDirectlyAccessible = PropertySheetProperty.GetIsDirectlyAccessible(propInfo);
			if (!isDirectlyAccessible && !propInfo.CanWrite)
			{
				return;
			}
			if (isDirectlyAccessible)
			{
				PropertySheetProperty.SetDirectlyAccessiblePropertyValue(manager, targetPart, propInfo, value);
				return;
			}
			Type type = ((value == null) ? null : value.GetType());
			string text = value as string;
			if (value == null || type == propInfo.PropertyType)
			{
				propInfo.SetValue(targetPart, value, null);
				return;
			}
			if (type == typeof(string) && propInfo.TypeConverterForStringValues != null)
			{
				propInfo.SetValue(targetPart, propInfo.TypeConverterForStringValues.ConvertFromString(text), null);
			}
		}

		// Token: 0x0601CEA6 RID: 118438 RVA: 0x009E2924 File Offset: 0x009E0B24
		internal static string GetBuilderUrl(WebPart targetPart, ExtendedPropertyInfo propInfo)
		{
			string text = null;
			if (propInfo.HtmlDesignerAttribute.BuilderUrl == "MSO_DynamicBuilder")
			{
				WebPart webPart = targetPart as WebPart;
				if (webPart != null)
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
			if (!text.StartsWith(ReplacementTokens.MakeTokenString("WPR")))
			{
				if (!text.StartsWith(ReplacementTokens.MakeTokenString("WPSRR")))
				{
					return text;
				}
			}
			try
			{
				Type type = targetPart.GetType();
				if (type != null)
				{
					string text2 = SPWebPartManager.WebRelativeClassResourcePathOfType(type, ((WebPart)targetPart).Web);
					text = Utility.ReplaceClassResourcePathTokensCore(text, text2, ((WebPart)targetPart).Web);
				}
			}
			catch (WebPartPageUserException)
			{
			}
			return text;
		}

		// Token: 0x0601CEA7 RID: 118439 RVA: 0x009E29E8 File Offset: 0x009E0BE8
		private static PropertySheetProperty.WSSToolPartKnownPropertyType CanParse(ExtendedPropertyInfo propInfo)
		{
			PropertySheetProperty.WSSToolPartKnownPropertyType wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.None;
			if (propInfo.PropertyType == typeof(bool))
			{
				wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartBoolProperty;
			}
			else if (propInfo.PropertyType.IsEnum)
			{
				wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartChoiceProperty;
			}
			else if (ExtendedPropertyInfo.IsNumericType(propInfo.PropertyType))
			{
				wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartNumericProperty;
			}
			else if (propInfo.PropertyType == typeof(DateTime))
			{
				wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartDateTimeProperty;
			}
			else if (propInfo.PropertyType == typeof(char))
			{
				wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartCharProperty;
			}
			else if (propInfo.PropertyType == typeof(string) || propInfo.PropertyType == typeof(Unit))
			{
				wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartStringProperty;
			}
			else if (PropertySheetProperty.GetIsDirectlyAccessible(propInfo))
			{
				string name;
				if ((name = propInfo.Name) != null && name == "Zone")
				{
					wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartChoiceProperty;
				}
			}
			else if (propInfo.TypeConverterForStringValues != null)
			{
				wsstoolPartKnownPropertyType = PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartStringProperty;
			}
			return wsstoolPartKnownPropertyType;
		}

		// Token: 0x0601CEA8 RID: 118440 RVA: 0x009E2AD8 File Offset: 0x009E0CD8
		internal static SPEditorPartProperty CreatePropertySheetProperty(WebPart targetWebPart, ExtendedPropertyInfo propInfo, bool useDefaultUI, string displayName, SPEditorPartChoicePropertyItem[] enumItems)
		{
			SPEditorPartProperty speditorPartProperty = null;
			PropertySheetProperty.WSSToolPartKnownPropertyType wsstoolPartKnownPropertyType = PropertySheetProperty.CanParse(propInfo);
			if (useDefaultUI)
			{
				displayName = PropertySheetProperty.GetPropertyDisplayName(targetWebPart, propInfo);
			}
			switch (wsstoolPartKnownPropertyType)
			{
			case PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartStringProperty:
				speditorPartProperty = new SPEditorPartStringProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
				break;
			case PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartBoolProperty:
				speditorPartProperty = new SPEditorPartBoolProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
				break;
			case PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartNumericProperty:
				speditorPartProperty = new SPEditorPartNumericProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission, propInfo.PropertyType);
				break;
			case PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartDateTimeProperty:
				speditorPartProperty = new SPEditorPartDateTimeProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
				break;
			case PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartCharProperty:
				speditorPartProperty = new SPEditorPartCharProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission);
				break;
			case PropertySheetProperty.WSSToolPartKnownPropertyType.SPEditorPartChoiceProperty:
				if (useDefaultUI)
				{
					enumItems = PropertySheetProperty.GetChoicePropertyItems(targetWebPart, propInfo);
				}
				speditorPartProperty = new SPEditorPartChoiceProperty(propInfo.Name, displayName, propInfo.RequiresDesignerPermission, enumItems);
				break;
			}
			if (speditorPartProperty != null && useDefaultUI)
			{
				speditorPartProperty.Category = PropertySheetProperty.GetPropertyCategory(targetWebPart, propInfo);
				speditorPartProperty.Description = PropertySheetProperty.GetPropertyDescription(targetWebPart, propInfo);
			}
			return speditorPartProperty;
		}

		// Token: 0x0601CEA9 RID: 118441 RVA: 0x009E2BD4 File Offset: 0x009E0DD4
		private static SPEditorPartChoicePropertyItem[] GetChoicePropertyItems(WebPart targetPart, ExtendedPropertyInfo propInfo)
		{
			List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
			foreach (FieldInfo fieldInfo in propInfo.PropertyType.GetFields())
			{
				bool flag = true;
				if (!(fieldInfo.FieldType != propInfo.PropertyType))
				{
					object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(BrowsableAttribute), true);
					foreach (BrowsableAttribute browsableAttribute in customAttributes)
					{
						if (!browsableAttribute.Browsable)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						string text = fieldInfo.Name;
						object[] customAttributes2 = fieldInfo.GetCustomAttributes(typeof(ResourcesAttribute), true);
						if (customAttributes2 != null && customAttributes2.Length > 0)
						{
							ResourcesAttribute resourcesAttribute = (ResourcesAttribute)customAttributes2[0];
							if (resourcesAttribute.Description != "")
							{
								try
								{
									WebPart webPart = targetPart as WebPart;
									if (webPart != null)
									{
										string text2 = webPart.LoadResource(resourcesAttribute.Description);
										if (text2.Length > 0)
										{
											text = text2;
										}
									}
								}
								catch (Exception)
								{
									ULS.SendTraceTag(963803441U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Enum doesn't appear to be localized correctly: {0}", new object[] { fieldInfo.Name });
								}
							}
						}
						list.Add(new SPEditorPartChoicePropertyItem(text, fieldInfo.Name));
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0601CEAA RID: 118442 RVA: 0x009E2D3C File Offset: 0x009E0F3C
		internal static Dictionary<string, ExtendedPropertyInfo> GetProperties(WebPart targetWebPart, bool inPersonalizationMode, IPropertySheetPropertiesFilter filter)
		{
			Type type = targetWebPart.GetType();
			Dictionary<string, ExtendedPropertyInfo> dictionary = new Dictionary<string, ExtendedPropertyInfo>(StringComparer.Ordinal);
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				bool flag = false;
				if ((filter == null || filter.ShouldAddProperty(propertyInfo)) && !ExtendedPropertyInfo.GetHasIndexParameters(propertyInfo))
				{
					ExtendedPropertyInfo extendedPropertyInfo = PropertySheetProperty.GetExtendedPropertyInfo(type, propertyInfo);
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
					if (flag && (filter == null || !filter.ShouldMakeExtraChecks() || (extendedPropertyInfo.PersonalizableAttribute != null && extendedPropertyInfo.PersonalizableAttribute.IsPersonalizable && PropertySheetProperty.CanParse(extendedPropertyInfo) != PropertySheetProperty.WSSToolPartKnownPropertyType.None && extendedPropertyInfo.CanBrowse)) && !dictionary.ContainsKey(extendedPropertyInfo.Name))
					{
						dictionary.Add(extendedPropertyInfo.Name, extendedPropertyInfo);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x04018123 RID: 98595
		internal static Hashtable DirectlyAccessibleProps = PropertySheetProperty.BuildDirectlyAccessibleProps();

		// Token: 0x02002EB4 RID: 11956
		internal enum WSSToolPartKnownPropertyType : byte
		{
			// Token: 0x04018125 RID: 98597
			None,
			// Token: 0x04018126 RID: 98598
			SPEditorPartStringProperty,
			// Token: 0x04018127 RID: 98599
			SPEditorPartBoolProperty,
			// Token: 0x04018128 RID: 98600
			SPEditorPartNumericProperty,
			// Token: 0x04018129 RID: 98601
			SPEditorPartDateTimeProperty,
			// Token: 0x0401812A RID: 98602
			SPEditorPartCharProperty,
			// Token: 0x0401812B RID: 98603
			SPEditorPartChoiceProperty
		}
	}
}
