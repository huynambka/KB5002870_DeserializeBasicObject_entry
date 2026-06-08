using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003836 RID: 14390
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class MaterializerFactory
	{
		// Token: 0x060212DA RID: 135898 RVA: 0x00B82697 File Offset: 0x00B80897
		private MaterializerFactory()
		{
		}

		// Token: 0x060212DB RID: 135899 RVA: 0x00B8269F File Offset: 0x00B8089F
		internal MaterializerFactory(Guid siteGroupId, DatabaseBackedMetadataCatalog metadataCatalog)
		{
			this.metadataCatalog = metadataCatalog;
			this.siteGroupId = siteGroupId;
		}

		// Token: 0x1700A7FD RID: 43005
		internal ICachedMaterializer this[long cacheLine]
		{
			get
			{
				if (this.cacheLineToMaterializerMap == null)
				{
					this.cacheLineToMaterializerMap = new ICachedMaterializer[64];
					this.cacheLineToMaterializerMap[(int)Math.Log(1.0, 2.0)] = this.CreateLobSystemMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(2.0, 2.0)] = this.CreateLobSystemInstanceMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(4.0, 2.0)] = this.CreateDataClassMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(8.0, 2.0)] = this.CreateEntityMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(16.0, 2.0)] = this.CreateIdentifierMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(32.0, 2.0)] = this.CreateMethodMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(64.0, 2.0)] = this.CreateMethodInstanceMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(128.0, 2.0)] = this.CreateFilterDescriptorMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(256.0, 2.0)] = this.CreateParameterMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(512.0, 2.0)] = this.CreateTypeDescriptorMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(1024.0, 2.0)] = this.CreateActionMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(2048.0, 2.0)] = this.CreateActionParameterMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(4096.0, 2.0)] = this.CreateAssociationMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(32768.0, 2.0)] = this.CreateAssociationGroupMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(1048576.0, 2.0)] = this.CreateLobSystemMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(2097152.0, 2.0)] = this.CreateLobSystemInstanceMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(4194304.0, 2.0)] = this.CreateDataClassMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(8388608.0, 2.0)] = this.CreateEntityMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(16777216.0, 2.0)] = this.CreateIdentifierMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(33554432.0, 2.0)] = this.CreateMethodMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(67108864.0, 2.0)] = this.CreateMethodInstanceMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(134217728.0, 2.0)] = this.CreateFilterDescriptorMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(268435456.0, 2.0)] = this.CreateParameterMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(536870912.0, 2.0)] = this.CreateTypeDescriptorMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(1073741824.0, 2.0)] = this.CreateActionMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(2147483648.0, 2.0)] = this.CreateActionParameterMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(4294967296.0, 2.0)] = this.CreateAssociationMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(8589934592.0, 2.0)] = this.CreateAssociationGroupMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(17179869184.0, 2.0)] = this.CreatePropertyMaterializer();
					this.cacheLineToMaterializerMap[(int)Math.Log(34359738368.0, 2.0)] = this.CreateAccessControlListMaterializer();
				}
				return this.cacheLineToMaterializerMap[(int)Math.Log((double)cacheLine, 2.0)];
			}
		}

		// Token: 0x1700A7FE RID: 43006
		// (get) Token: 0x060212DD RID: 135901 RVA: 0x00B82B4D File Offset: 0x00B80D4D
		internal Guid SiteGroupId
		{
			get
			{
				return this.siteGroupId;
			}
		}

		// Token: 0x060212DE RID: 135902 RVA: 0x00B82B55 File Offset: 0x00B80D55
		internal IPropertyMaterializer CreatePropertyMaterializer()
		{
			if (this.propertyMaterializer == null)
			{
				this.propertyMaterializer = new PropertyMaterializer(this);
			}
			return this.propertyMaterializer;
		}

		// Token: 0x060212DF RID: 135903 RVA: 0x00B82B71 File Offset: 0x00B80D71
		internal ILobSystemInstanceMaterializer CreateLobSystemInstanceMaterializer()
		{
			if (this.lobSystemInstanceMaterializer == null)
			{
				this.lobSystemInstanceMaterializer = new LobSystemInstanceMaterializer(this);
			}
			return this.lobSystemInstanceMaterializer;
		}

		// Token: 0x060212E0 RID: 135904 RVA: 0x00B82B8D File Offset: 0x00B80D8D
		internal ILobSystemMaterializer CreateLobSystemMaterializer()
		{
			if (this.lobSystemMaterializer == null)
			{
				this.lobSystemMaterializer = new LobSystemMaterializer(this);
			}
			return this.lobSystemMaterializer;
		}

		// Token: 0x060212E1 RID: 135905 RVA: 0x00B82BA9 File Offset: 0x00B80DA9
		internal IDataClassMaterializer CreateDataClassMaterializer()
		{
			if (this.dataClassMaterializer == null)
			{
				this.dataClassMaterializer = new DataClassMaterializer(this);
			}
			return this.dataClassMaterializer;
		}

		// Token: 0x060212E2 RID: 135906 RVA: 0x00B82BC5 File Offset: 0x00B80DC5
		internal IEntityMaterializer CreateEntityMaterializer()
		{
			if (this.entityMaterializer == null)
			{
				this.CreateDataClassMaterializer();
				this.entityMaterializer = new EntityMaterializer((DataClassMaterializer)this.dataClassMaterializer);
			}
			return this.entityMaterializer;
		}

		// Token: 0x060212E3 RID: 135907 RVA: 0x00B82BF2 File Offset: 0x00B80DF2
		internal IActionMaterializer CreateActionMaterializer()
		{
			if (this.actionMaterializer == null)
			{
				this.actionMaterializer = new ActionMaterializer(this);
			}
			return this.actionMaterializer;
		}

		// Token: 0x060212E4 RID: 135908 RVA: 0x00B82C0E File Offset: 0x00B80E0E
		internal IActionParameterMaterializer CreateActionParameterMaterializer()
		{
			if (this.actionParameterMaterializer == null)
			{
				this.actionParameterMaterializer = new ActionParameterMaterializer(this);
			}
			return this.actionParameterMaterializer;
		}

		// Token: 0x060212E5 RID: 135909 RVA: 0x00B82C2A File Offset: 0x00B80E2A
		internal IMethodMaterializer CreateMethodMaterializer()
		{
			if (this.methodMaterializer == null)
			{
				this.methodMaterializer = new MethodMaterializer(this);
			}
			return this.methodMaterializer;
		}

		// Token: 0x060212E6 RID: 135910 RVA: 0x00B82C46 File Offset: 0x00B80E46
		internal IMethodInstanceMaterializer CreateMethodInstanceMaterializer()
		{
			if (this.methodInstanceMaterializer == null)
			{
				this.methodInstanceMaterializer = new MethodInstanceMaterializer(this);
			}
			return this.methodInstanceMaterializer;
		}

		// Token: 0x060212E7 RID: 135911 RVA: 0x00B82C62 File Offset: 0x00B80E62
		internal IParameterMaterializer CreateParameterMaterializer()
		{
			if (this.parameterMaterializer == null)
			{
				this.parameterMaterializer = new ParameterMaterializer(this);
			}
			return this.parameterMaterializer;
		}

		// Token: 0x060212E8 RID: 135912 RVA: 0x00B82C7E File Offset: 0x00B80E7E
		internal ITypeDescriptorMaterializer CreateTypeDescriptorMaterializer()
		{
			if (this.typeDescriptorMaterializer == null)
			{
				this.typeDescriptorMaterializer = new TypeDescriptorMaterializer(this);
			}
			return this.typeDescriptorMaterializer;
		}

		// Token: 0x060212E9 RID: 135913 RVA: 0x00B82C9A File Offset: 0x00B80E9A
		internal IIdentifierMaterializer CreateIdentifierMaterializer()
		{
			if (this.identifierMaterializer == null)
			{
				this.identifierMaterializer = new IdentifierMaterializer(this);
			}
			return this.identifierMaterializer;
		}

		// Token: 0x060212EA RID: 135914 RVA: 0x00B82CB6 File Offset: 0x00B80EB6
		internal IFilterDescriptorMaterializer CreateFilterDescriptorMaterializer()
		{
			if (this.filterDescriptorMaterializer == null)
			{
				this.filterDescriptorMaterializer = new FilterDescriptorMaterializer(this);
			}
			return this.filterDescriptorMaterializer;
		}

		// Token: 0x060212EB RID: 135915 RVA: 0x00B82CD2 File Offset: 0x00B80ED2
		internal IDefaultValueMaterializer CreateDefaultValueMaterializer()
		{
			if (this.defaultValueMaterializer == null)
			{
				this.defaultValueMaterializer = new DefaultValueMaterializer(this);
			}
			return this.defaultValueMaterializer;
		}

		// Token: 0x060212EC RID: 135916 RVA: 0x00B82CEE File Offset: 0x00B80EEE
		internal ILocalizedNameMaterializer CreateLocalizedNameMaterializer()
		{
			if (this.locNameMaterializer == null)
			{
				this.locNameMaterializer = new LocalizedNameMaterializer(this);
			}
			return this.locNameMaterializer;
		}

		// Token: 0x060212ED RID: 135917 RVA: 0x00B82D0A File Offset: 0x00B80F0A
		internal IAccessControlListMaterializer CreateAccessControlListMaterializer()
		{
			if (this.aclMaterializer == null)
			{
				this.aclMaterializer = new AccessControlListMaterializer(this);
			}
			return this.aclMaterializer;
		}

		// Token: 0x060212EE RID: 135918 RVA: 0x00B82D26 File Offset: 0x00B80F26
		internal IAssociationMaterializer CreateAssociationMaterializer()
		{
			if (this.associationMaterializer == null)
			{
				this.CreateMethodInstanceMaterializer();
				this.associationMaterializer = new AssociationMaterializer((MethodInstanceMaterializer)this.methodInstanceMaterializer);
			}
			return this.associationMaterializer;
		}

		// Token: 0x060212EF RID: 135919 RVA: 0x00B82D53 File Offset: 0x00B80F53
		internal IAssociationGroupMaterializer CreateAssociationGroupMaterializer()
		{
			if (this.associationGroupMaterializer == null)
			{
				this.associationGroupMaterializer = new AssociationGroupMaterializer(this);
			}
			return this.associationGroupMaterializer;
		}

		// Token: 0x1700A7FF RID: 43007
		// (get) Token: 0x060212F0 RID: 135920 RVA: 0x00B82D6F File Offset: 0x00B80F6F
		internal DatabaseBackedMetadataCatalog MetadataCatalog
		{
			get
			{
				return this.metadataCatalog;
			}
		}

		// Token: 0x0401AE67 RID: 110183
		private DatabaseBackedMetadataCatalog metadataCatalog;

		// Token: 0x0401AE68 RID: 110184
		private Guid siteGroupId;

		// Token: 0x0401AE69 RID: 110185
		private IActionMaterializer actionMaterializer;

		// Token: 0x0401AE6A RID: 110186
		private IActionParameterMaterializer actionParameterMaterializer;

		// Token: 0x0401AE6B RID: 110187
		private IAssociationMaterializer associationMaterializer;

		// Token: 0x0401AE6C RID: 110188
		private IAssociationGroupMaterializer associationGroupMaterializer;

		// Token: 0x0401AE6D RID: 110189
		private IDataClassMaterializer dataClassMaterializer;

		// Token: 0x0401AE6E RID: 110190
		private IEntityMaterializer entityMaterializer;

		// Token: 0x0401AE6F RID: 110191
		private IFilterDescriptorMaterializer filterDescriptorMaterializer;

		// Token: 0x0401AE70 RID: 110192
		private IIdentifierMaterializer identifierMaterializer;

		// Token: 0x0401AE71 RID: 110193
		private ILobSystemMaterializer lobSystemMaterializer;

		// Token: 0x0401AE72 RID: 110194
		private ILobSystemInstanceMaterializer lobSystemInstanceMaterializer;

		// Token: 0x0401AE73 RID: 110195
		private IMethodMaterializer methodMaterializer;

		// Token: 0x0401AE74 RID: 110196
		private IMethodInstanceMaterializer methodInstanceMaterializer;

		// Token: 0x0401AE75 RID: 110197
		private IParameterMaterializer parameterMaterializer;

		// Token: 0x0401AE76 RID: 110198
		private ITypeDescriptorMaterializer typeDescriptorMaterializer;

		// Token: 0x0401AE77 RID: 110199
		private IPropertyMaterializer propertyMaterializer;

		// Token: 0x0401AE78 RID: 110200
		private ILocalizedNameMaterializer locNameMaterializer;

		// Token: 0x0401AE79 RID: 110201
		private IDefaultValueMaterializer defaultValueMaterializer;

		// Token: 0x0401AE7A RID: 110202
		private IAccessControlListMaterializer aclMaterializer;

		// Token: 0x0401AE7B RID: 110203
		private ICachedMaterializer[] cacheLineToMaterializerMap;
	}
}
