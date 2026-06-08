using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DatabaseBackedMetadataCatalog : IMetadataCatalog, IDisposable
{
	private Guid partitionId;

	private Guid serviceApplicationId;

	private MaterializerFactory materializerFactory;

	private BdcServiceApplicationProxy bdcServiceApplicationProxy;

	private LoadController loadController;

	private bool disposed;

	public IRuntimeHelper Helper => (IRuntimeHelper)(object)RuntimeHelper.Instance;

	public IExecutionContext CurrentExecutionContext => (IExecutionContext)(object)ExecutionContext.Current;

	internal MaterializerFactory MaterializerFactory => materializerFactory;

	internal BdcServiceApplicationProxy ServiceApplicationProxy => bdcServiceApplicationProxy;

	internal Guid ServiceApplicationId => serviceApplicationId;

	internal Guid PartitionId => partitionId;

	internal DatabaseBackedMetadataCatalog(Guid partitionId, BdcServiceApplicationProxy bdcServiceApplicationProxy)
	{
		materializerFactory = new MaterializerFactory(partitionId, this);
		this.bdcServiceApplicationProxy = bdcServiceApplicationProxy;
		this.partitionId = partitionId;
		loadController = bdcServiceApplicationProxy.GetLoadController();
	}

	~DatabaseBackedMetadataCatalog()
	{
		Dispose(disposing: false);
	}

	public INamedEntityDictionary GetEntities(string @namespace, string wildcardedName)
	{
		INamedEntityDictionary value = null;
		MaterializerFactory.CreateEntityMaterializer().GetNamespacedEntityDictionaryDictionary(@namespace, wildcardedName).TryGetValue(@namespace, out value);
		if (value == null)
		{
			value = (INamedEntityDictionary)(object)new NamedEntityDictionary(0);
		}
		return value;
	}

	public INamespacedEntityDictionaryDictionary GetEntities(string wildcardedName)
	{
		return (INamespacedEntityDictionaryDictionary)(object)MaterializerFactory.CreateEntityMaterializer().GetNamespacedEntityDictionaryDictionary("*", wildcardedName);
	}

	public IEntity GetEntity(string @namespace, string name)
	{
		return (IEntity)(object)MaterializerFactory.CreateEntityMaterializer().GetEntityByNameAndNamespace(@namespace, name);
	}

	public ILobSystem GetLobSystem(string name)
	{
		return MaterializerFactory.CreateLobSystemMaterializer().GetNamedLobSystemDictionary(Util.EscapeWildcards(name))[name];
	}

	public INamedLobSystemDictionary GetLobSystems(string wildcardedName)
	{
		return (INamedLobSystemDictionary)(object)MaterializerFactory.CreateLobSystemMaterializer().GetNamedLobSystemDictionary(wildcardedName);
	}

	public IExecutionContext CreateExecutionContext()
	{
		return (IExecutionContext)(object)new ExecutionContext();
	}

	public ILoadController GetLoadController()
	{
		return (ILoadController)(object)loadController;
	}

	public IMetadataObject GetById(uint id, Type metadataObjectType)
	{
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectType == null)
		{
			throw new ArgumentNullException("metadataObjectType");
		}
		if (metadataObjectType == typeof(Entity) || metadataObjectType == typeof(IEntity))
		{
			return (IMetadataObject)(object)Entity.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(LobSystem) || metadataObjectType == typeof(ILobSystem))
		{
			return (IMetadataObject)(object)LobSystem.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Action) || metadataObjectType == typeof(IAction))
		{
			return (IMetadataObject)(object)Microsoft.SharePoint.BusinessData.MetadataModel.Static.Action.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(ActionParameter) || metadataObjectType == typeof(IActionParameter))
		{
			return (IMetadataObject)(object)ActionParameter.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(Association) || metadataObjectType == typeof(IAssociation))
		{
			return (IMetadataObject)(object)Association.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(AssociationGroup) || metadataObjectType == typeof(IAssociationGroup))
		{
			return (IMetadataObject)(object)AssociationGroup.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(DataClass) || metadataObjectType == typeof(IDataClass))
		{
			return (IMetadataObject)(object)DataClass.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(Identifier) || metadataObjectType == typeof(IIdentifier))
		{
			return (IMetadataObject)(object)Identifier.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(FilterDescriptor) || metadataObjectType == typeof(IFilterDescriptor))
		{
			return (IMetadataObject)(object)FilterDescriptor.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(Method) || metadataObjectType == typeof(IMethod))
		{
			return (IMetadataObject)(object)Method.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(MethodInstance) || metadataObjectType == typeof(IMethodInstance))
		{
			return (IMetadataObject)(object)MethodInstance.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(LobSystemInstance) || metadataObjectType == typeof(ILobSystemInstance))
		{
			return (IMetadataObject)(object)LobSystemInstance.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(Parameter) || metadataObjectType == typeof(IParameter))
		{
			return (IMetadataObject)(object)Parameter.GetById(id, materializerFactory);
		}
		if (metadataObjectType == typeof(TypeDescriptor) || metadataObjectType == typeof(ITypeDescriptor))
		{
			return (IMetadataObject)(object)TypeDescriptor.GetById(id, materializerFactory);
		}
		throw new MetadataObjectNotFoundException(metadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { id }), ExceptionHelper.Instance);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed && disposing && bdcServiceApplicationProxy != null)
		{
			bdcServiceApplicationProxy.Dispose();
		}
	}
}
