using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DEA RID: 11754
	internal class ExtendedPropertyInfo
	{
		// Token: 0x0601C7D5 RID: 116693 RVA: 0x009BB8B8 File Offset: 0x009B9AB8
		private static bool IsABaseProperty(PropertyInfo pi, Type baseTypeToCheckAgainst)
		{
			Type type = pi.DeclaringType;
			while (!baseTypeToCheckAgainst.Equals(type) && !baseTypeToCheckAgainst.IsSubclassOf(type))
			{
				PropertyInfo property = type.BaseType.GetProperty(pi.Name);
				if (property == null)
				{
					return false;
				}
				type = property.DeclaringType;
			}
			return true;
		}

		// Token: 0x0601C7D6 RID: 116694 RVA: 0x009BB908 File Offset: 0x009B9B08
		public static bool GetIsAdvanced(PropertyInfo pi, Type ownerType)
		{
			Type type = (ownerType.IsSubclassOf(typeof(WebPart)) ? typeof(WebPart) : typeof(WebPart));
			return ExtendedPropertyInfo.IsABaseProperty(pi, type);
		}

		// Token: 0x0601C7D7 RID: 116695 RVA: 0x009BB945 File Offset: 0x009B9B45
		public static bool GetIsCustom(PropertyInfo pi, Type ownerType)
		{
			return !ExtendedPropertyInfo.GetIsAdvanced(pi, ownerType);
		}

		// Token: 0x0601C7D8 RID: 116696 RVA: 0x009BB951 File Offset: 0x009B9B51
		public static bool GetHasIndexParameters(PropertyInfo pi)
		{
			return pi.GetIndexParameters().GetLength(0) > 0;
		}

		// Token: 0x0601C7D9 RID: 116697 RVA: 0x009BB962 File Offset: 0x009B9B62
		public static implicit operator PropertyInfo(ExtendedPropertyInfo epi)
		{
			return epi.propInfo;
		}

		// Token: 0x0601C7DA RID: 116698 RVA: 0x009BB96A File Offset: 0x009B9B6A
		public ExtendedPropertyInfo(Type ownerType, PropertyInfo pi)
		{
			this._ownerType = ownerType;
			this.propInfo = pi;
		}

		// Token: 0x17009407 RID: 37895
		// (get) Token: 0x0601C7DB RID: 116699 RVA: 0x009BB980 File Offset: 0x009B9B80
		public bool HasIndexParameters
		{
			get
			{
				return ExtendedPropertyInfo.GetHasIndexParameters(this.propInfo);
			}
		}

		// Token: 0x0601C7DC RID: 116700 RVA: 0x009BB98D File Offset: 0x009B9B8D
		public void SetValue(object target, object value, object[] indexValues)
		{
			this.propInfo.SetValue(target, value, BindingFlags.Default, null, indexValues, CultureInfo.CurrentCulture);
		}

		// Token: 0x0601C7DD RID: 116701 RVA: 0x009BB9A4 File Offset: 0x009B9BA4
		public object GetValue(object target, object[] indexValues)
		{
			return this.propInfo.GetValue(target, BindingFlags.Default, null, indexValues, CultureInfo.CurrentCulture);
		}

		// Token: 0x17009408 RID: 37896
		// (get) Token: 0x0601C7DE RID: 116702 RVA: 0x009BB9BC File Offset: 0x009B9BBC
		public string Category
		{
			get
			{
				if (this.categoryName == null)
				{
					object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(CategoryAttribute), true);
					if (customAttributes.Length > 0)
					{
						CategoryAttribute categoryAttribute = (CategoryAttribute)customAttributes[0];
						this.categoryName = categoryAttribute.Category;
					}
					else
					{
						this.categoryName = "";
					}
				}
				return this.categoryName;
			}
		}

		// Token: 0x17009409 RID: 37897
		// (get) Token: 0x0601C7DF RID: 116703 RVA: 0x009BBA16 File Offset: 0x009B9C16
		public bool IsAdvanced
		{
			get
			{
				return ExtendedPropertyInfo.GetIsAdvanced(this.propInfo, this._ownerType);
			}
		}

		// Token: 0x1700940A RID: 37898
		// (get) Token: 0x0601C7E0 RID: 116704 RVA: 0x009BBA29 File Offset: 0x009B9C29
		public bool IsCustom
		{
			get
			{
				return ExtendedPropertyInfo.GetIsCustom(this.propInfo, this._ownerType);
			}
		}

		// Token: 0x1700940B RID: 37899
		// (get) Token: 0x0601C7E1 RID: 116705 RVA: 0x009BBA3C File Offset: 0x009B9C3C
		public string Description
		{
			get
			{
				if (this.description == null)
				{
					object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(DescriptionAttribute), true);
					if (customAttributes.Length > 0)
					{
						DescriptionAttribute descriptionAttribute = (DescriptionAttribute)customAttributes[0];
						this.description = descriptionAttribute.Description;
					}
					else
					{
						this.description = "";
					}
				}
				return this.description;
			}
		}

		// Token: 0x1700940C RID: 37900
		// (get) Token: 0x0601C7E2 RID: 116706 RVA: 0x009BBA96 File Offset: 0x009B9C96
		public WebDisplayNameAttribute WebDisplayNameAttribute
		{
			get
			{
				if (!this.isWebDisplayNameAttributeSet)
				{
					this.isWebDisplayNameAttributeSet = true;
					this.webDisplayNameAttribute = (WebDisplayNameAttribute)this.GetCustomAttributeHelper(this.propInfo, ExtendedPropertyInfo.s_WebDisplayNameAttributeType);
				}
				return this.webDisplayNameAttribute;
			}
		}

		// Token: 0x1700940D RID: 37901
		// (get) Token: 0x0601C7E3 RID: 116707 RVA: 0x009BBAC9 File Offset: 0x009B9CC9
		public WebDescriptionAttribute WebDescriptionAttribute
		{
			get
			{
				if (!this.isWebDescriptionAttributeSet)
				{
					this.isWebDescriptionAttributeSet = true;
					this.webDescriptionAttribute = (WebDescriptionAttribute)this.GetCustomAttributeHelper(this.propInfo, ExtendedPropertyInfo.s_WebDescriptionAttributeType);
				}
				return this.webDescriptionAttribute;
			}
		}

		// Token: 0x1700940E RID: 37902
		// (get) Token: 0x0601C7E4 RID: 116708 RVA: 0x009BBAFC File Offset: 0x009B9CFC
		public SPWebCategoryNameAttribute SPWebCategoryNameAttribute
		{
			get
			{
				if (!this.isSPWebCategoryNameAttributeSet)
				{
					this.isSPWebCategoryNameAttributeSet = true;
					this.spWebCategoryNameAttribute = (SPWebCategoryNameAttribute)this.GetCustomAttributeHelper(this.propInfo, ExtendedPropertyInfo.s_SPWebCategoryNameAttributeType);
				}
				return this.spWebCategoryNameAttribute;
			}
		}

		// Token: 0x1700940F RID: 37903
		// (get) Token: 0x0601C7E5 RID: 116709 RVA: 0x009BBB2F File Offset: 0x009B9D2F
		public TypeConverterAttribute TypeConverterAttribute
		{
			get
			{
				if (!this.isTypeConverterAtributeSet)
				{
					this.isTypeConverterAtributeSet = true;
					this.typeConverterAttribute = (TypeConverterAttribute)this.GetCustomAttributeHelper(this.propInfo, ExtendedPropertyInfo.s_TypeConverterAttribute);
				}
				return this.typeConverterAttribute;
			}
		}

		// Token: 0x0601C7E6 RID: 116710 RVA: 0x009BBB64 File Offset: 0x009B9D64
		private Attribute GetCustomAttributeHelper(PropertyInfo propInfo, Type type)
		{
			object[] customAttributes = propInfo.GetCustomAttributes(type, true);
			Attribute attribute;
			if (customAttributes.Length > 0)
			{
				attribute = (Attribute)customAttributes[0];
			}
			else
			{
				attribute = null;
			}
			return attribute;
		}

		// Token: 0x17009410 RID: 37904
		// (get) Token: 0x0601C7E7 RID: 116711 RVA: 0x009BBB90 File Offset: 0x009B9D90
		public ResourcesAttribute LocInfo
		{
			get
			{
				if (this.locInfo == null)
				{
					object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(ResourcesAttribute), true);
					if (customAttributes.Length > 0)
					{
						this.locInfo = (ResourcesAttribute)customAttributes[0];
					}
					else
					{
						this.locInfo = new ResourcesAttribute();
					}
				}
				return this.locInfo;
			}
		}

		// Token: 0x17009411 RID: 37905
		// (get) Token: 0x0601C7E8 RID: 116712 RVA: 0x009BBBE4 File Offset: 0x009B9DE4
		public string FriendlyName
		{
			get
			{
				if (this.friendlyName == null)
				{
					object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(FriendlyNameAttribute), true);
					if (customAttributes.Length > 0)
					{
						FriendlyNameAttribute friendlyNameAttribute = (FriendlyNameAttribute)customAttributes[0];
						this.friendlyName = friendlyNameAttribute.FriendlyName;
					}
					else
					{
						this.friendlyName = this.Name;
					}
				}
				return this.friendlyName;
			}
		}

		// Token: 0x17009412 RID: 37906
		// (get) Token: 0x0601C7E9 RID: 116713 RVA: 0x009BBC3F File Offset: 0x009B9E3F
		public Type PropertyType
		{
			get
			{
				return this.propInfo.PropertyType;
			}
		}

		// Token: 0x17009413 RID: 37907
		// (get) Token: 0x0601C7EA RID: 116714 RVA: 0x009BBC4C File Offset: 0x009B9E4C
		public string Name
		{
			get
			{
				return this.propInfo.Name;
			}
		}

		// Token: 0x17009414 RID: 37908
		// (get) Token: 0x0601C7EB RID: 116715 RVA: 0x009BBC59 File Offset: 0x009B9E59
		public bool CanBrowse
		{
			get
			{
				if (!this.haveSetCanBrowse)
				{
					this.canBrowse = ExtendedPropertyInfo.GetIsBrowsable(this._ownerType, this.propInfo);
					this.haveSetCanBrowse = true;
				}
				return this.canBrowse;
			}
		}

		// Token: 0x17009415 RID: 37909
		// (get) Token: 0x0601C7EC RID: 116716 RVA: 0x009BBC88 File Offset: 0x009B9E88
		public bool CanWrite
		{
			get
			{
				if (!this.haveSetCanWrite)
				{
					object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(ReadOnlyAttribute), true);
					foreach (ReadOnlyAttribute readOnlyAttribute in customAttributes)
					{
						if (readOnlyAttribute.IsReadOnly)
						{
							this.haveSetCanWrite = true;
							this.canWrite = false;
							break;
						}
					}
					if (!this.haveSetCanWrite)
					{
						this.canWrite = this.propInfo.CanWrite;
						this.haveSetCanWrite = true;
					}
				}
				return this.canWrite;
			}
		}

		// Token: 0x17009416 RID: 37910
		// (get) Token: 0x0601C7ED RID: 116717 RVA: 0x009BBD0C File Offset: 0x009B9F0C
		public HtmlDesignerAttribute HtmlDesignerAttribute
		{
			get
			{
				if (this.builderAttribute == null)
				{
					object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(HtmlDesignerAttribute), true);
					if (customAttributes.Length > 0)
					{
						HtmlDesignerAttribute htmlDesignerAttribute = (HtmlDesignerAttribute)customAttributes[0];
						this.builderAttribute = htmlDesignerAttribute;
					}
					else
					{
						this.builderAttribute = new HtmlDesignerAttribute("");
					}
				}
				return this.builderAttribute;
			}
		}

		// Token: 0x17009417 RID: 37911
		// (get) Token: 0x0601C7EE RID: 116718 RVA: 0x009BBD68 File Offset: 0x009B9F68
		internal PersonalizableAttribute PersonalizableAttribute
		{
			get
			{
				if (!this.m_haveSetPersonalizableAttribute)
				{
					if (this._ownerType.IsSubclassOf(typeof(WebPart)) && SPWebPartManager.GetEffectiveWebPartType(this._ownerType, SerializationTarget.Export) == EffectiveWebPartType.SharePoint)
					{
						WebPartStorageAttribute webPartStorageAttributeForXmlDeserialization = WebPartStorageAttribute.GetWebPartStorageAttributeForXmlDeserialization(this._ownerType, this.propInfo);
						if (webPartStorageAttributeForXmlDeserialization != null && webPartStorageAttributeForXmlDeserialization.Storage != Storage.None)
						{
							this.m_personalizableAttribute = new PersonalizableAttribute((webPartStorageAttributeForXmlDeserialization.Storage == Storage.Personal) ? PersonalizationScope.User : PersonalizationScope.Shared, webPartStorageAttributeForXmlDeserialization.ControlledExport);
						}
					}
					else
					{
						object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(PersonalizableAttribute), true);
						if (customAttributes.Length != 0)
						{
							this.m_personalizableAttribute = (PersonalizableAttribute)customAttributes[0];
						}
					}
					this.m_haveSetPersonalizableAttribute = true;
				}
				return this.m_personalizableAttribute;
			}
		}

		// Token: 0x17009418 RID: 37912
		// (get) Token: 0x0601C7EF RID: 116719 RVA: 0x009BBE1C File Offset: 0x009BA01C
		internal bool RequiresDesignerPermission
		{
			get
			{
				if (!this.m_setRequiresDesignerPermission)
				{
					object[] customAttributes = this.propInfo.GetCustomAttributes(typeof(RequiresDesignerPermissionAttribute), true);
					bool flag;
					if (customAttributes.Length != 0)
					{
						this.m_requiresDesignerPermission = (customAttributes[0] as RequiresDesignerPermissionAttribute).RequiresDesignerPermission;
					}
					else if (SafeForScriptingManager.WebPartsPropertiesLookUp.TryGetValue(this.propInfo.Name, out flag) && !flag)
					{
						flag = true;
					}
					else
					{
						this.m_setRequiresDesignerPermission = false;
					}
				}
				return this.m_requiresDesignerPermission;
			}
		}

		// Token: 0x0601C7F0 RID: 116720 RVA: 0x009BBE90 File Offset: 0x009BA090
		internal static bool IsNumericType(Type propertyType)
		{
			return propertyType == typeof(int) || propertyType == typeof(byte) || propertyType == typeof(sbyte) || propertyType == typeof(short) || propertyType == typeof(ushort) || propertyType == typeof(uint) || propertyType == typeof(long) || propertyType == typeof(ulong) || propertyType == typeof(double) || propertyType == typeof(float) || propertyType == typeof(decimal);
		}

		// Token: 0x0601C7F1 RID: 116721 RVA: 0x009BBF6C File Offset: 0x009BA16C
		private static bool GetIsBrowsable(Type ownerType, PropertyInfo pi)
		{
			bool flag;
			if (ownerType.IsSubclassOf(typeof(WebPart)) && SPWebPartManager.GetEffectiveWebPartType(ownerType, SerializationTarget.Export) == EffectiveWebPartType.SharePoint)
			{
				flag = true;
				object[] customAttributes = pi.GetCustomAttributes(typeof(BrowsableAttribute), true);
				foreach (BrowsableAttribute browsableAttribute in customAttributes)
				{
					if (!browsableAttribute.Browsable)
					{
						flag = false;
						break;
					}
				}
			}
			else
			{
				flag = false;
				object[] customAttributes2 = pi.GetCustomAttributes(typeof(WebBrowsableAttribute), true);
				foreach (WebBrowsableAttribute webBrowsableAttribute in customAttributes2)
				{
					if (webBrowsableAttribute.Browsable)
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x17009419 RID: 37913
		// (get) Token: 0x0601C7F2 RID: 116722 RVA: 0x009BC01C File Offset: 0x009BA21C
		internal TypeConverter TypeConverterForStringValues
		{
			get
			{
				if (!this.m_converterSet)
				{
					TypeConverter typeConverter = null;
					if (this.TypeConverterAttribute != null && !string.IsNullOrEmpty(this.TypeConverterAttribute.ConverterTypeName))
					{
						Type type = Type.GetType(this.TypeConverterAttribute.ConverterTypeName);
						if (type != null && typeof(TypeConverter).IsAssignableFrom(type))
						{
							typeConverter = (TypeConverter)this.CreateInstance(type);
							if (typeConverter != null && !ExtendedPropertyInfo.CanConvertToFrom(typeConverter, typeof(string)))
							{
								typeConverter = null;
							}
						}
					}
					if (typeConverter == null)
					{
						typeConverter = TypeDescriptor.GetConverter(this.PropertyType);
						if (!ExtendedPropertyInfo.CanConvertToFrom(typeConverter, typeof(string)))
						{
							typeConverter = null;
						}
					}
					this.m_converter = typeConverter;
					this.m_converterSet = true;
				}
				return this.m_converter;
			}
		}

		// Token: 0x0601C7F3 RID: 116723 RVA: 0x009BC0D8 File Offset: 0x009BA2D8
		private object CreateInstance(Type type)
		{
			Type[] array = new Type[] { typeof(Type) };
			ConstructorInfo constructor = type.GetConstructor(array);
			if (constructor != null)
			{
				return TypeDescriptor.CreateInstance(null, type, array, new object[] { this.PropertyType });
			}
			return TypeDescriptor.CreateInstance(null, type, null, null);
		}

		// Token: 0x0601C7F4 RID: 116724 RVA: 0x009BC12F File Offset: 0x009BA32F
		internal static bool CanConvertToFrom(TypeConverter converter, Type type)
		{
			return converter != null && converter.CanConvertTo(type) && converter.CanConvertFrom(type) && !(converter is ReferenceConverter);
		}

		// Token: 0x1700941A RID: 37914
		// (get) Token: 0x0601C7F5 RID: 116725 RVA: 0x009BC154 File Offset: 0x009BA354
		internal string BuilderType
		{
			get
			{
				if (string.IsNullOrEmpty(this.HtmlDesignerAttribute.HtmlEditorBuilderType))
				{
					return "string";
				}
				return this.HtmlDesignerAttribute.HtmlEditorBuilderType;
			}
		}

		// Token: 0x1700941B RID: 37915
		// (get) Token: 0x0601C7F6 RID: 116726 RVA: 0x009BC179 File Offset: 0x009BA379
		internal string BuilderArguments
		{
			get
			{
				if (string.IsNullOrEmpty(this.HtmlDesignerAttribute.BuilderUrl))
				{
					return string.Empty;
				}
				if (string.IsNullOrEmpty(this.HtmlDesignerAttribute.BuilderArguments))
				{
					return string.Empty;
				}
				return this.HtmlDesignerAttribute.BuilderArguments;
			}
		}

		// Token: 0x1700941C RID: 37916
		// (get) Token: 0x0601C7F7 RID: 116727 RVA: 0x009BC1B6 File Offset: 0x009BA3B6
		internal string DialogFeatures
		{
			get
			{
				return this.HtmlDesignerAttribute.DialogFeatures;
			}
		}

		// Token: 0x0601C7F8 RID: 116728 RVA: 0x009BC1C4 File Offset: 0x009BA3C4
		internal static bool IsRequiresDesignerPermissions(PropertyInfo pi)
		{
			object[] customAttributes = pi.GetCustomAttributes(typeof(RequiresDesignerPermissionAttribute), true);
			return customAttributes != null && customAttributes.Length > 0 && (customAttributes[0] as RequiresDesignerPermissionAttribute).RequiresDesignerPermission;
		}

		// Token: 0x04017C0B RID: 97291
		private Type _ownerType;

		// Token: 0x04017C0C RID: 97292
		private PropertyInfo propInfo;

		// Token: 0x04017C0D RID: 97293
		private string categoryName;

		// Token: 0x04017C0E RID: 97294
		private string description;

		// Token: 0x04017C0F RID: 97295
		private ResourcesAttribute locInfo;

		// Token: 0x04017C10 RID: 97296
		private string friendlyName;

		// Token: 0x04017C11 RID: 97297
		private HtmlDesignerAttribute builderAttribute;

		// Token: 0x04017C12 RID: 97298
		private bool canBrowse;

		// Token: 0x04017C13 RID: 97299
		private bool haveSetCanBrowse;

		// Token: 0x04017C14 RID: 97300
		private bool canWrite;

		// Token: 0x04017C15 RID: 97301
		private bool haveSetCanWrite;

		// Token: 0x04017C16 RID: 97302
		private PersonalizableAttribute m_personalizableAttribute;

		// Token: 0x04017C17 RID: 97303
		private bool m_haveSetPersonalizableAttribute;

		// Token: 0x04017C18 RID: 97304
		private bool m_requiresDesignerPermission;

		// Token: 0x04017C19 RID: 97305
		private bool m_setRequiresDesignerPermission;

		// Token: 0x04017C1A RID: 97306
		private TypeConverter m_converter;

		// Token: 0x04017C1B RID: 97307
		private bool m_converterSet;

		// Token: 0x04017C1C RID: 97308
		internal static Type s_WebDisplayNameAttributeType = typeof(WebDisplayNameAttribute);

		// Token: 0x04017C1D RID: 97309
		internal static Type s_WebDescriptionAttributeType = typeof(WebDescriptionAttribute);

		// Token: 0x04017C1E RID: 97310
		internal static Type s_SPWebCategoryNameAttributeType = typeof(SPWebCategoryNameAttribute);

		// Token: 0x04017C1F RID: 97311
		internal static Type s_TypeConverterAttribute = typeof(TypeConverterAttribute);

		// Token: 0x04017C20 RID: 97312
		private WebDisplayNameAttribute webDisplayNameAttribute;

		// Token: 0x04017C21 RID: 97313
		private WebDescriptionAttribute webDescriptionAttribute;

		// Token: 0x04017C22 RID: 97314
		private SPWebCategoryNameAttribute spWebCategoryNameAttribute;

		// Token: 0x04017C23 RID: 97315
		private TypeConverterAttribute typeConverterAttribute;

		// Token: 0x04017C24 RID: 97316
		private bool isWebDisplayNameAttributeSet;

		// Token: 0x04017C25 RID: 97317
		private bool isWebDescriptionAttributeSet;

		// Token: 0x04017C26 RID: 97318
		private bool isSPWebCategoryNameAttributeSet;

		// Token: 0x04017C27 RID: 97319
		private bool isTypeConverterAtributeSet;
	}
}
