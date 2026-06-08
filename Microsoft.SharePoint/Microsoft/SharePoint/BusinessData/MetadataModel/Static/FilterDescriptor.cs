using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003849 RID: 14409
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class FilterDescriptor : MetadataObject, IFilterDescriptor, IMetadataObject, IMetadataStruct, IFilterDescriptorInternal
	{
		// Token: 0x060213CE RID: 136142 RVA: 0x00B86D54 File Offset: 0x00B84F54
		internal FilterDescriptor(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x1700A823 RID: 43043
		// (get) Token: 0x060213CF RID: 136143 RVA: 0x00B86D6E File Offset: 0x00B84F6E
		public Type FilterType
		{
			get
			{
				return this.filterImplType;
			}
		}

		// Token: 0x1700A824 RID: 43044
		// (get) Token: 0x060213D0 RID: 136144 RVA: 0x00B86D76 File Offset: 0x00B84F76
		public FilterType Type
		{
			get
			{
				return this.filterType;
			}
		}

		// Token: 0x1700A825 RID: 43045
		// (get) Token: 0x060213D1 RID: 136145 RVA: 0x00B86D7E File Offset: 0x00B84F7E
		public string FilterField
		{
			get
			{
				return this.filterField;
			}
		}

		// Token: 0x060213D2 RID: 136146 RVA: 0x00B86D88 File Offset: 0x00B84F88
		internal static FilterDescriptor GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (FilterDescriptor)materializerFactory.CreateFilterDescriptorMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x060213D3 RID: 136147 RVA: 0x00B86DA8 File Offset: 0x00B84FA8
		public IMethod GetMethod()
		{
			IMethodMaterializer methodMaterializer = base.MaterializerFactory.CreateMethodMaterializer();
			if (this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
					{
						this.method = (Method)methodMaterializer.GetById(Convert.ToUInt32(this.method.Id));
						this.methodObjectCacheInvalidationStamp = methodMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.method;
		}

		// Token: 0x060213D4 RID: 136148 RVA: 0x00B86E40 File Offset: 0x00B85040
		public ITypeDescriptorCollection GetTypeDescriptors()
		{
			uint[] array = null;
			ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
			if (this.typeDescriptors == null || this.typeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.typeDescriptors == null || this.typeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = typeDescriptorMaterializer.GetTypeDescriptorIdsForFilterDescriptor((uint)base.Id);
						this.typeDescriptorRelationshipCacheInvalidationStamp = typeDescriptorMaterializer.RelationshipCacheInvalidationStamp;
						this.typeDescriptors = null;
					}
				}
			}
			if (this.typeDescriptors == null || this.typeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.typeDescriptors == null || this.typeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = typeDescriptorMaterializer.GetTypeDescriptorIdsForFilterDescriptor((uint)base.Id);
						}
						this.typeDescriptors = typeDescriptorMaterializer.GetTypeDescriptorCollection(array);
						this.typeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.typeDescriptors;
		}

		// Token: 0x060213D5 RID: 136149 RVA: 0x00B86F60 File Offset: 0x00B85160
		internal string GetSystemWildcardCharacter()
		{
			IPropertyMaterializer propertyMaterializer = base.MaterializerFactory.CreatePropertyMaterializer();
			if (this.systemWildcardCharacter == null || this.propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.systemWildcardCharacter == null || this.propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
					{
						this.systemWildcardCharacter = "*";
						this.systemWildcardCharacterEscapeFormat = "\\{0}";
						INamedPropertyDictionary properties = this.GetMethod().GetDataClass().GetLobSystem()
							.GetProperties();
						if (properties.ContainsKey("WildcardCharacter"))
						{
							this.systemWildcardCharacter = properties["WildcardCharacter"] as string;
							this.systemWildcardCharacter = this.systemWildcardCharacter.Trim();
						}
						if (properties.ContainsKey("WildcardCharacterEscapeFormat"))
						{
							this.systemWildcardCharacterEscapeFormat = properties["WildcardCharacterEscapeFormat"] as string;
							this.systemWildcardCharacterEscapeFormat = this.systemWildcardCharacterEscapeFormat.Trim();
						}
						if (string.IsNullOrEmpty(this.systemWildcardCharacter) || string.IsNullOrEmpty(this.systemWildcardCharacterEscapeFormat))
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_SystemWildcardPropertyError"), new object[0]), this.GetMethod().GetDataClass().GetLobSystem(), "Properties", ExceptionHelper.Instance);
						}
						this.propertyCacheInvalidationStamp = propertyMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			return this.systemWildcardCharacter;
		}

		// Token: 0x060213D6 RID: 136150 RVA: 0x00B870E4 File Offset: 0x00B852E4
		internal string GetSystemWildcardCharacterEscapeFormat()
		{
			IPropertyMaterializer propertyMaterializer = base.MaterializerFactory.CreatePropertyMaterializer();
			if (this.systemWildcardCharacterEscapeFormat == null || this.propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.systemWildcardCharacterEscapeFormat == null || this.propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
					{
						this.systemWildcardCharacter = "*";
						this.systemWildcardCharacterEscapeFormat = "\\{0}";
						INamedPropertyDictionary properties = this.GetMethod().GetDataClass().GetLobSystem()
							.GetProperties();
						if (properties.ContainsKey("WildcardCharacterEscapeFormat"))
						{
							this.systemWildcardCharacterEscapeFormat = properties["WildcardCharacterEscapeFormat"] as string;
							this.systemWildcardCharacterEscapeFormat = this.systemWildcardCharacterEscapeFormat.Trim();
						}
						if (properties.ContainsKey("WildcardCharacter"))
						{
							this.systemWildcardCharacter = properties["WildcardCharacter"] as string;
							this.systemWildcardCharacter = this.systemWildcardCharacter.Trim();
						}
						if (string.IsNullOrEmpty(this.systemWildcardCharacter) || string.IsNullOrEmpty(this.systemWildcardCharacterEscapeFormat))
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_SystemWildcardPropertyError"), new object[0]), this.GetMethod().GetDataClass().GetLobSystem(), "Properties", ExceptionHelper.Instance);
						}
						this.propertyCacheInvalidationStamp = propertyMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			return this.systemWildcardCharacterEscapeFormat;
		}

		// Token: 0x060213D7 RID: 136151 RVA: 0x00B87268 File Offset: 0x00B85468
		protected new void Initialize()
		{
			this.filterImplType = null;
			this.filterType = (FilterType)0;
			this.filterField = null;
			this.method = null;
			this.methodObjectCacheInvalidationStamp = uint.MaxValue;
			this.typeDescriptors = null;
			this.typeDescriptorRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.typeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x060213D8 RID: 136152 RVA: 0x00B872A4 File Offset: 0x00B854A4
		string IFilterDescriptorInternal.GetSystemWildcardCharacter()
		{
			string text = "*";
			INamedPropertyDictionary properties = this.GetMethod().GetDataClass().GetLobSystem()
				.GetProperties();
			if (properties.ContainsKey("WildcardCharacter"))
			{
				text = properties["WildcardCharacter"] as string;
			}
			return text;
		}

		// Token: 0x060213D9 RID: 136153 RVA: 0x00B872EC File Offset: 0x00B854EC
		string IFilterDescriptorInternal.GetSystemWildcardCharacterEscapeFormat()
		{
			string text = "\\{0}";
			INamedPropertyDictionary properties = this.GetMethod().GetDataClass().GetLobSystem()
				.GetProperties();
			if (properties.ContainsKey("WildcardCharacterEscapeFormat"))
			{
				text = properties["WildcardCharacterEscapeFormat"] as string;
			}
			return text;
		}

		// Token: 0x0401AEFE RID: 110334
		internal const string MethodFieldName = "method";

		// Token: 0x0401AEFF RID: 110335
		internal const string FilterImplTypeFieldName = "filterImplType";

		// Token: 0x0401AF00 RID: 110336
		internal const string FilterTypeFieldName = "filterType";

		// Token: 0x0401AF01 RID: 110337
		internal const string FilterFieldFieldName = "filterField";

		// Token: 0x0401AF02 RID: 110338
		private object syncRoot1 = new object();

		// Token: 0x0401AF03 RID: 110339
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Type filterImplType;

		// Token: 0x0401AF04 RID: 110340
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private FilterType filterType;

		// Token: 0x0401AF05 RID: 110341
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string filterField;

		// Token: 0x0401AF06 RID: 110342
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Method method;

		// Token: 0x0401AF07 RID: 110343
		private uint methodObjectCacheInvalidationStamp;

		// Token: 0x0401AF08 RID: 110344
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection typeDescriptors;

		// Token: 0x0401AF09 RID: 110345
		private uint typeDescriptorRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF0A RID: 110346
		private uint typeDescriptorObjectCacheInvalidationStamp;

		// Token: 0x0401AF0B RID: 110347
		private string systemWildcardCharacter;

		// Token: 0x0401AF0C RID: 110348
		private string systemWildcardCharacterEscapeFormat;

		// Token: 0x0401AF0D RID: 110349
		private uint propertyCacheInvalidationStamp;
	}
}
