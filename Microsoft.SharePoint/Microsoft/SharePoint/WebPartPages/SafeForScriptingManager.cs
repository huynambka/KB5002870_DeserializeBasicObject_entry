using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003014 RID: 12308
	internal class SafeForScriptingManager
	{
		// Token: 0x1700992A RID: 39210
		// (get) Token: 0x0601DCBA RID: 122042 RVA: 0x00A4B9BE File Offset: 0x00A49BBE
		// (set) Token: 0x0601DCBB RID: 122043 RVA: 0x00A4B9C6 File Offset: 0x00A49BC6
		internal SPWebPartManager CurrentWebPartManager
		{
			get
			{
				return this._currentWebPartManager;
			}
			set
			{
				this._currentWebPartManager = value;
			}
		}

		// Token: 0x1700992B RID: 39211
		// (get) Token: 0x0601DCBC RID: 122044 RVA: 0x00A4B9CF File Offset: 0x00A49BCF
		internal SPWebPartManager RawWebPartManager
		{
			get
			{
				return this.CurrentWebPartManager.RawWebPartManager;
			}
		}

		// Token: 0x1700992C RID: 39212
		// (get) Token: 0x0601DCBD RID: 122045 RVA: 0x00A4B9DC File Offset: 0x00A49BDC
		internal static SortedList<string, bool> WebPartsPropertiesLookUp
		{
			get
			{
				if (SafeForScriptingManager._webPartsPropertiesLookUp == null)
				{
					SafeForScriptingManager._webPartsPropertiesLookUp = new SortedList<string, bool>();
					SafeForScriptingManager._webPartsPropertiesLookUp.Add("Title", true);
					SafeForScriptingManager._webPartsPropertiesLookUp.Add("ZoneID", true);
				}
				return SafeForScriptingManager._webPartsPropertiesLookUp;
			}
		}

		// Token: 0x1700992D RID: 39213
		// (get) Token: 0x0601DCBE RID: 122046 RVA: 0x00A4BA14 File Offset: 0x00A49C14
		private Dictionary<Type, WebPart> DefaultControls
		{
			get
			{
				if (this._defaultControls == null)
				{
					this._defaultControls = new Dictionary<Type, WebPart>();
				}
				return this._defaultControls;
			}
		}

		// Token: 0x0601DCBF RID: 122047 RVA: 0x00A4BA2F File Offset: 0x00A49C2F
		public SafeForScriptingManager(SPWebPartManager currentWebPartmanager)
		{
			this._currentWebPartManager = currentWebPartmanager;
		}

		// Token: 0x0601DCC0 RID: 122048 RVA: 0x00A4BA4C File Offset: 0x00A49C4C
		internal bool ProcessAllowContributorScriptPropertiesRollback(WebPart webPart)
		{
			WebPart webPart2 = this.FindRawWebPart(webPart);
			if (webPart2 == null)
			{
				webPart2 = this.GetDefaultControl(webPart.GetType());
			}
			bool flag = false;
			return flag | this.RollbackReflectedProperties(webPart, webPart2);
		}

		// Token: 0x0601DCC1 RID: 122049 RVA: 0x00A4BA80 File Offset: 0x00A49C80
		private WebPart GetDefaultControl(Type webPartType)
		{
			WebPart webPart;
			if (!this.DefaultControls.TryGetValue(webPartType, out webPart))
			{
				webPart = (this.DefaultControls[webPartType] = SPWebPartReflectionHelper.GetDefaultControl(webPartType));
			}
			return webPart;
		}

		// Token: 0x0601DCC2 RID: 122050 RVA: 0x00A4BAB4 File Offset: 0x00A49CB4
		private bool RollbackReflectedProperties(WebPart webPart, WebPart rawWebPart)
		{
			bool flag = false;
			KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>> unsafeProperties = this.GetUnsafeProperties(webPart);
			foreach (PropertyInfo propertyInfo in unsafeProperties.Value)
			{
				if (null != propertyInfo.GetGetMethod() && null != propertyInfo.GetSetMethod())
				{
					object obj = propertyInfo.GetGetMethod().Invoke(webPart, null);
					object obj2 = propertyInfo.GetGetMethod().Invoke(rawWebPart, null);
					if ((obj2 != null && obj != null && !obj2.Equals(obj)) || (obj2 == null && obj != null) || (obj2 != null && obj == null))
					{
						flag = true;
						propertyInfo.GetSetMethod().Invoke(webPart, new object[] { obj2 });
					}
				}
			}
			foreach (SPPersonalizablePropertyEntry sppersonalizablePropertyEntry in unsafeProperties.Key)
			{
				object value = sppersonalizablePropertyEntry.GetValue(webPart);
				object value2 = sppersonalizablePropertyEntry.GetValue(rawWebPart);
				if ((value2 != null && value != null && !value2.Equals(value)) || (value2 == null && value != null) || (value2 != null && value == null))
				{
					flag = true;
					sppersonalizablePropertyEntry.SetValue(webPart, value2);
				}
			}
			SPUserCodeWebPart spuserCodeWebPart = webPart as SPUserCodeWebPart;
			if (spuserCodeWebPart != null)
			{
				flag |= this.RollbackReflectedPropertiesPTCWebPart(spuserCodeWebPart, rawWebPart as SPUserCodeWebPart);
			}
			return flag;
		}

		// Token: 0x0601DCC3 RID: 122051 RVA: 0x00A4BC24 File Offset: 0x00A49E24
		private bool RollbackReflectedPropertiesPTCWebPart(SPUserCodeWebPart webPart, SPUserCodeWebPart rawWebPart)
		{
			ReadOnlyCollection<SPUserCodeProperty> ptcreflectedUnsafeProperties = this.GetPTCReflectedUnsafeProperties(webPart);
			bool flag = false;
			foreach (SPUserCodeProperty spuserCodeProperty in ptcreflectedUnsafeProperties)
			{
				SPUserCodeProperty spuserCodeProperty2 = rawWebPart.Properties[spuserCodeProperty.Name];
				if ((spuserCodeProperty.Value != null && spuserCodeProperty2 != null && spuserCodeProperty2.Value != null && !spuserCodeProperty.Value.Equals(spuserCodeProperty2.Value)) || (spuserCodeProperty.Value == null && spuserCodeProperty2.Value != null) || (spuserCodeProperty.Value != null && spuserCodeProperty2.Value == null))
				{
					spuserCodeProperty.Value = spuserCodeProperty2.Value;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0601DCC4 RID: 122052 RVA: 0x00A4BCDC File Offset: 0x00A49EDC
		private ReadOnlyCollection<SPUserCodeProperty> GetPTCReflectedUnsafeProperties(SPUserCodeWebPart webPart)
		{
			List<SPUserCodeProperty> list = new List<SPUserCodeProperty>();
			bool flag = false;
			bool? safeAgainstScriptAttachedProperty = this.CurrentWebPartManager.GetSafeAgainstScriptAttachedProperty(webPart);
			if (safeAgainstScriptAttachedProperty != null && !safeAgainstScriptAttachedProperty.Value)
			{
				flag = true;
			}
			bool flag2 = false;
			if (flag)
			{
				using (IEnumerator enumerator = webPart.Properties.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPUserCodeProperty spuserCodeProperty = (SPUserCodeProperty)obj;
						list.Add(spuserCodeProperty);
					}
					goto IL_00F7;
				}
			}
			foreach (object obj2 in webPart.Properties)
			{
				SPUserCodeProperty spuserCodeProperty2 = (SPUserCodeProperty)obj2;
				if ((spuserCodeProperty2.RequiresDesignerPermissionAttribute != null && !spuserCodeProperty2.RequiresDesignerPermissionAttribute.Value) || (SafeForScriptingManager.WebPartsPropertiesLookUp.TryGetValue(spuserCodeProperty2.Name, out flag2) && !flag2))
				{
					list.Add(spuserCodeProperty2);
				}
			}
			IL_00F7:
			return list.AsReadOnly();
		}

		// Token: 0x0601DCC5 RID: 122053 RVA: 0x00A4BE04 File Offset: 0x00A4A004
		private WebPart FindRawWebPart(WebPart webPart)
		{
			WebPart webPart2 = null;
			foreach (object obj in this.RawWebPartManager.LimitedWebPartManager.WebParts)
			{
				WebPart webPart3 = (WebPart)obj;
				if (webPart3.ID == webPart.ID)
				{
					webPart2 = webPart3;
					break;
				}
			}
			return webPart2;
		}

		// Token: 0x0601DCC6 RID: 122054 RVA: 0x00A4BE7C File Offset: 0x00A4A07C
		private KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>> GetUnsafeProperties(WebPart webPart)
		{
			KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>> keyValuePair;
			if (this._cachedUnsafeProperties.TryGetValue(webPart, out keyValuePair))
			{
				return keyValuePair;
			}
			bool flag = false;
			string text = "";
			bool? safeAgainstScriptAttachedProperty = this.CurrentWebPartManager.GetSafeAgainstScriptAttachedProperty(webPart);
			if (!this.CurrentWebPartManager.Web.SafeControls.SafeAgainstScript(webPart.GetType(), out text) || (safeAgainstScriptAttachedProperty != null && !safeAgainstScriptAttachedProperty.Value))
			{
				flag = true;
			}
			Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(webPart.GetType());
			Dictionary<string, PropertyInfo> nonPersonalizableProperties = SPWebPartReflectionHelper.GetNonPersonalizableProperties(webPart.GetType());
			List<SPPersonalizablePropertyEntry> list = new List<SPPersonalizablePropertyEntry>();
			List<PropertyInfo> list2 = new List<PropertyInfo>();
			bool flag2 = false;
			if (flag)
			{
				foreach (PropertyInfo propertyInfo in nonPersonalizableProperties.Values)
				{
					if (!SafeForScriptingManager.WebPartsPropertiesLookUp.TryGetValue(propertyInfo.Name, out flag2) || !flag2)
					{
						list2.Add(propertyInfo);
					}
				}
				using (Dictionary<string, SPPersonalizablePropertyEntry>.ValueCollection.Enumerator enumerator2 = personalizableProperties.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						SPPersonalizablePropertyEntry sppersonalizablePropertyEntry = enumerator2.Current;
						if (!SafeForScriptingManager.WebPartsPropertiesLookUp.TryGetValue(sppersonalizablePropertyEntry.Name, out flag2) || !flag2)
						{
							list.Add(sppersonalizablePropertyEntry);
						}
					}
					goto IL_0239;
				}
			}
			foreach (PropertyInfo propertyInfo2 in nonPersonalizableProperties.Values)
			{
				object[] customAttributes = propertyInfo2.GetCustomAttributes(typeof(RequiresDesignerPermissionAttribute), true);
				if (customAttributes != null && customAttributes.Length > 0 && (customAttributes[0] as RequiresDesignerPermissionAttribute).RequiresDesignerPermission)
				{
					list2.Add(propertyInfo2);
				}
				else if (SafeForScriptingManager.WebPartsPropertiesLookUp.TryGetValue(propertyInfo2.Name, out flag2) && !flag2)
				{
					list2.Add(propertyInfo2);
				}
			}
			foreach (SPPersonalizablePropertyEntry sppersonalizablePropertyEntry2 in personalizableProperties.Values)
			{
				RequiresDesignerPermissionAttribute requiresDesignerPermissionAttribute = sppersonalizablePropertyEntry2.GetRequiresDesignerPermissionAttribute();
				if (requiresDesignerPermissionAttribute != null && requiresDesignerPermissionAttribute.RequiresDesignerPermission)
				{
					list.Add(sppersonalizablePropertyEntry2);
				}
				else if (SafeForScriptingManager.WebPartsPropertiesLookUp.TryGetValue(sppersonalizablePropertyEntry2.Name, out flag2) && !flag2)
				{
					list.Add(sppersonalizablePropertyEntry2);
				}
			}
			IL_0239:
			return this._cachedUnsafeProperties[webPart] = new KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>>(list.AsReadOnly(), list2.AsReadOnly());
		}

		// Token: 0x04018F45 RID: 102213
		private static SortedList<string, bool> _webPartsPropertiesLookUp;

		// Token: 0x04018F46 RID: 102214
		private SPWebPartManager _currentWebPartManager;

		// Token: 0x04018F47 RID: 102215
		private Dictionary<WebPart, KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>>> _cachedUnsafeProperties = new Dictionary<WebPart, KeyValuePair<ReadOnlyCollection<SPPersonalizablePropertyEntry>, ReadOnlyCollection<PropertyInfo>>>();

		// Token: 0x04018F48 RID: 102216
		private Dictionary<Type, WebPart> _defaultControls;
	}
}
