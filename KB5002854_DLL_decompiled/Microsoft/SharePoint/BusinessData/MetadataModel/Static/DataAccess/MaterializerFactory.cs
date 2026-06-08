using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class MaterializerFactory
{
	private DatabaseBackedMetadataCatalog metadataCatalog;

	private Guid siteGroupId;

	private IActionMaterializer actionMaterializer;

	private IActionParameterMaterializer actionParameterMaterializer;

	private IAssociationMaterializer associationMaterializer;

	private IAssociationGroupMaterializer associationGroupMaterializer;

	private IDataClassMaterializer dataClassMaterializer;

	private IEntityMaterializer entityMaterializer;

	private IFilterDescriptorMaterializer filterDescriptorMaterializer;

	private IIdentifierMaterializer identifierMaterializer;

	private ILobSystemMaterializer lobSystemMaterializer;

	private ILobSystemInstanceMaterializer lobSystemInstanceMaterializer;

	private IMethodMaterializer methodMaterializer;

	private IMethodInstanceMaterializer methodInstanceMaterializer;

	private IParameterMaterializer parameterMaterializer;

	private ITypeDescriptorMaterializer typeDescriptorMaterializer;

	private IPropertyMaterializer propertyMaterializer;

	private ILocalizedNameMaterializer locNameMaterializer;

	private IDefaultValueMaterializer defaultValueMaterializer;

	private IAccessControlListMaterializer aclMaterializer;

	private ICachedMaterializer[] cacheLineToMaterializerMap;

	internal ICachedMaterializer this[long cacheLine]
	{
		get
		{
			if (cacheLineToMaterializerMap == null)
			{
				cacheLineToMaterializerMap = new ICachedMaterializer[64];
				cacheLineToMaterializerMap[(int)Math.Log(1.0, 2.0)] = CreateLobSystemMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(2.0, 2.0)] = CreateLobSystemInstanceMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(4.0, 2.0)] = CreateDataClassMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(8.0, 2.0)] = CreateEntityMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(16.0, 2.0)] = CreateIdentifierMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(32.0, 2.0)] = CreateMethodMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(64.0, 2.0)] = CreateMethodInstanceMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(128.0, 2.0)] = CreateFilterDescriptorMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(256.0, 2.0)] = CreateParameterMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(512.0, 2.0)] = CreateTypeDescriptorMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(1024.0, 2.0)] = CreateActionMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(2048.0, 2.0)] = CreateActionParameterMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(4096.0, 2.0)] = CreateAssociationMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(32768.0, 2.0)] = CreateAssociationGroupMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(1048576.0, 2.0)] = CreateLobSystemMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(2097152.0, 2.0)] = CreateLobSystemInstanceMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(4194304.0, 2.0)] = CreateDataClassMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(8388608.0, 2.0)] = CreateEntityMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(16777216.0, 2.0)] = CreateIdentifierMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(33554432.0, 2.0)] = CreateMethodMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(67108864.0, 2.0)] = CreateMethodInstanceMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(134217728.0, 2.0)] = CreateFilterDescriptorMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(268435456.0, 2.0)] = CreateParameterMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(536870912.0, 2.0)] = CreateTypeDescriptorMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(1073741824.0, 2.0)] = CreateActionMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(2147483648.0, 2.0)] = CreateActionParameterMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(4294967296.0, 2.0)] = CreateAssociationMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(8589934592.0, 2.0)] = CreateAssociationGroupMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(17179869184.0, 2.0)] = CreatePropertyMaterializer();
				cacheLineToMaterializerMap[(int)Math.Log(34359738368.0, 2.0)] = CreateAccessControlListMaterializer();
			}
			return cacheLineToMaterializerMap[(int)Math.Log(cacheLine, 2.0)];
		}
	}

	internal Guid SiteGroupId => siteGroupId;

	internal DatabaseBackedMetadataCatalog MetadataCatalog => metadataCatalog;

	private MaterializerFactory()
	{
	}

	internal MaterializerFactory(Guid siteGroupId, DatabaseBackedMetadataCatalog metadataCatalog)
	{
		this.metadataCatalog = metadataCatalog;
		this.siteGroupId = siteGroupId;
	}

	internal IPropertyMaterializer CreatePropertyMaterializer()
	{
		if (propertyMaterializer == null)
		{
			propertyMaterializer = new PropertyMaterializer(this);
		}
		return propertyMaterializer;
	}

	internal ILobSystemInstanceMaterializer CreateLobSystemInstanceMaterializer()
	{
		if (lobSystemInstanceMaterializer == null)
		{
			lobSystemInstanceMaterializer = new LobSystemInstanceMaterializer(this);
		}
		return lobSystemInstanceMaterializer;
	}

	internal ILobSystemMaterializer CreateLobSystemMaterializer()
	{
		if (lobSystemMaterializer == null)
		{
			lobSystemMaterializer = new LobSystemMaterializer(this);
		}
		return lobSystemMaterializer;
	}

	internal IDataClassMaterializer CreateDataClassMaterializer()
	{
		if (dataClassMaterializer == null)
		{
			dataClassMaterializer = new DataClassMaterializer(this);
		}
		return dataClassMaterializer;
	}

	internal IEntityMaterializer CreateEntityMaterializer()
	{
		if (entityMaterializer == null)
		{
			CreateDataClassMaterializer();
			entityMaterializer = new EntityMaterializer((DataClassMaterializer)dataClassMaterializer);
		}
		return entityMaterializer;
	}

	internal IActionMaterializer CreateActionMaterializer()
	{
		if (actionMaterializer == null)
		{
			actionMaterializer = new ActionMaterializer(this);
		}
		return actionMaterializer;
	}

	internal IActionParameterMaterializer CreateActionParameterMaterializer()
	{
		if (actionParameterMaterializer == null)
		{
			actionParameterMaterializer = new ActionParameterMaterializer(this);
		}
		return actionParameterMaterializer;
	}

	internal IMethodMaterializer CreateMethodMaterializer()
	{
		if (methodMaterializer == null)
		{
			methodMaterializer = new MethodMaterializer(this);
		}
		return methodMaterializer;
	}

	internal IMethodInstanceMaterializer CreateMethodInstanceMaterializer()
	{
		if (methodInstanceMaterializer == null)
		{
			methodInstanceMaterializer = new MethodInstanceMaterializer(this);
		}
		return methodInstanceMaterializer;
	}

	internal IParameterMaterializer CreateParameterMaterializer()
	{
		if (parameterMaterializer == null)
		{
			parameterMaterializer = new ParameterMaterializer(this);
		}
		return parameterMaterializer;
	}

	internal ITypeDescriptorMaterializer CreateTypeDescriptorMaterializer()
	{
		if (typeDescriptorMaterializer == null)
		{
			typeDescriptorMaterializer = new TypeDescriptorMaterializer(this);
		}
		return typeDescriptorMaterializer;
	}

	internal IIdentifierMaterializer CreateIdentifierMaterializer()
	{
		if (identifierMaterializer == null)
		{
			identifierMaterializer = new IdentifierMaterializer(this);
		}
		return identifierMaterializer;
	}

	internal IFilterDescriptorMaterializer CreateFilterDescriptorMaterializer()
	{
		if (filterDescriptorMaterializer == null)
		{
			filterDescriptorMaterializer = new FilterDescriptorMaterializer(this);
		}
		return filterDescriptorMaterializer;
	}

	internal IDefaultValueMaterializer CreateDefaultValueMaterializer()
	{
		if (defaultValueMaterializer == null)
		{
			defaultValueMaterializer = new DefaultValueMaterializer(this);
		}
		return defaultValueMaterializer;
	}

	internal ILocalizedNameMaterializer CreateLocalizedNameMaterializer()
	{
		if (locNameMaterializer == null)
		{
			locNameMaterializer = new LocalizedNameMaterializer(this);
		}
		return locNameMaterializer;
	}

	internal IAccessControlListMaterializer CreateAccessControlListMaterializer()
	{
		if (aclMaterializer == null)
		{
			aclMaterializer = new AccessControlListMaterializer(this);
		}
		return aclMaterializer;
	}

	internal IAssociationMaterializer CreateAssociationMaterializer()
	{
		if (associationMaterializer == null)
		{
			CreateMethodInstanceMaterializer();
			associationMaterializer = new AssociationMaterializer((MethodInstanceMaterializer)methodInstanceMaterializer);
		}
		return associationMaterializer;
	}

	internal IAssociationGroupMaterializer CreateAssociationGroupMaterializer()
	{
		if (associationGroupMaterializer == null)
		{
			associationGroupMaterializer = new AssociationGroupMaterializer(this);
		}
		return associationGroupMaterializer;
	}
}
