using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003843 RID: 14403
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class MethodInstance : AccessControlledMetadataObject, IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
	{
		// Token: 0x06021343 RID: 136003 RVA: 0x00B84AAF File Offset: 0x00B82CAF
		internal MethodInstance(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x06021344 RID: 136004 RVA: 0x00B84ACC File Offset: 0x00B82CCC
		internal static MethodInstance GetById(uint methodInstanceId, MaterializerFactory materializerFactory)
		{
			return (MethodInstance)materializerFactory.CreateMethodInstanceMaterializer().GetById(methodInstanceId);
		}

		// Token: 0x1700A813 RID: 43027
		// (get) Token: 0x06021345 RID: 136005 RVA: 0x00B84AEC File Offset: 0x00B82CEC
		public MethodInstanceType MethodInstanceType
		{
			get
			{
				return this.methodInstanceType;
			}
		}

		// Token: 0x1700A814 RID: 43028
		// (get) Token: 0x06021346 RID: 136006 RVA: 0x00B84AF4 File Offset: 0x00B82CF4
		public bool HasReturnTypeDescriptor
		{
			get
			{
				return this.returnTypeDescriptorId != 0U;
			}
		}

		// Token: 0x1700A815 RID: 43029
		// (get) Token: 0x06021347 RID: 136007 RVA: 0x00B84B02 File Offset: 0x00B82D02
		public bool IsDefault
		{
			get
			{
				return this.isDefault;
			}
		}

		// Token: 0x06021348 RID: 136008 RVA: 0x00B84B0C File Offset: 0x00B82D0C
		public IMethod GetMethod()
		{
			IMethodMaterializer methodMaterializer = base.MaterializerFactory.CreateMethodMaterializer();
			if (this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
					{
						this.method = (Method)methodMaterializer.GetById(Convert.ToUInt32(this.method.Id, CultureInfo.InvariantCulture));
						this.methodObjectCacheInvalidationStamp = methodMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.method;
		}

		// Token: 0x06021349 RID: 136009 RVA: 0x00B84BAC File Offset: 0x00B82DAC
		public IFilterCollection GetFilters()
		{
			return this.GetMethod().GetFilters(this);
		}

		// Token: 0x0602134A RID: 136010 RVA: 0x00B84BBC File Offset: 0x00B82DBC
		public ITypeDescriptor GetReturnTypeDescriptor()
		{
			if (this.returnTypeDescriptorId != 0U)
			{
				ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
				if (this.typeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
				{
					lock (this.syncRoot1)
					{
						if (this.typeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
						{
							this.returnTypeDescriptor = (TypeDescriptor)typeDescriptorMaterializer.GetById(this.returnTypeDescriptorId);
							this.typeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
						}
					}
				}
				return this.returnTypeDescriptor;
			}
			return null;
		}

		// Token: 0x0602134B RID: 136011 RVA: 0x00B84C54 File Offset: 0x00B82E54
		protected new void Initialize()
		{
			this.method = null;
			this.methodObjectCacheInvalidationStamp = uint.MaxValue;
			this.returnTypeDescriptorId = 0U;
			this.returnTypeDescriptor = null;
			this.typeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
			this.methodInstanceType = MethodInstanceType.GenericInvoker;
			this.isDefault = false;
		}

		// Token: 0x0602134C RID: 136012 RVA: 0x00B84C88 File Offset: 0x00B82E88
		protected override MetadataObjectStruct CreateStruct()
		{
			return new MethodInstanceStruct(Convert.ToUInt32(base.Id), base.Name, base.IsCached, 0, this.MethodInstanceType, this.IsDefault, Convert.ToUInt32(this.method.Id, CultureInfo.InvariantCulture), this.returnTypeDescriptorId, base.MetadataCatalog.PartitionId);
		}

		// Token: 0x0401AEB6 RID: 110262
		internal const string MethodFieldName = "method";

		// Token: 0x0401AEB7 RID: 110263
		internal const string ReturnTypeDescriptorIdFieldName = "returnTypeDescriptorId";

		// Token: 0x0401AEB8 RID: 110264
		internal const string MethodInstanceTypeFieldName = "methodInstanceType";

		// Token: 0x0401AEB9 RID: 110265
		internal const string IsDefaultFieldName = "isDefault";

		// Token: 0x0401AEBA RID: 110266
		private object syncRoot1 = new object();

		// Token: 0x0401AEBB RID: 110267
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private MethodInstanceType methodInstanceType;

		// Token: 0x0401AEBC RID: 110268
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private bool isDefault;

		// Token: 0x0401AEBD RID: 110269
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private uint returnTypeDescriptorId;

		// Token: 0x0401AEBE RID: 110270
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Method method;

		// Token: 0x0401AEBF RID: 110271
		private uint methodObjectCacheInvalidationStamp;

		// Token: 0x0401AEC0 RID: 110272
		private TypeDescriptor returnTypeDescriptor;

		// Token: 0x0401AEC1 RID: 110273
		private uint typeDescriptorObjectCacheInvalidationStamp;
	}
}
