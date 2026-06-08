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

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003850 RID: 14416
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class DatabaseBackedMetadataCatalog : IMetadataCatalog, IDisposable
	{
		// Token: 0x06021437 RID: 136247 RVA: 0x00B88FFB File Offset: 0x00B871FB
		internal DatabaseBackedMetadataCatalog(Guid partitionId, BdcServiceApplicationProxy bdcServiceApplicationProxy)
		{
			this.materializerFactory = new MaterializerFactory(partitionId, this);
			this.bdcServiceApplicationProxy = bdcServiceApplicationProxy;
			this.partitionId = partitionId;
			this.loadController = bdcServiceApplicationProxy.GetLoadController();
		}

		// Token: 0x06021438 RID: 136248 RVA: 0x00B8902C File Offset: 0x00B8722C
		~DatabaseBackedMetadataCatalog()
		{
			this.Dispose(false);
		}

		// Token: 0x06021439 RID: 136249 RVA: 0x00B8905C File Offset: 0x00B8725C
		public INamedEntityDictionary GetEntities(string @namespace, string wildcardedName)
		{
			INamedEntityDictionary namedEntityDictionary = null;
			this.MaterializerFactory.CreateEntityMaterializer().GetNamespacedEntityDictionaryDictionary(@namespace, wildcardedName).TryGetValue(@namespace, out namedEntityDictionary);
			if (namedEntityDictionary == null)
			{
				namedEntityDictionary = new NamedEntityDictionary(0);
			}
			return namedEntityDictionary;
		}

		// Token: 0x0602143A RID: 136250 RVA: 0x00B89091 File Offset: 0x00B87291
		public INamespacedEntityDictionaryDictionary GetEntities(string wildcardedName)
		{
			return this.MaterializerFactory.CreateEntityMaterializer().GetNamespacedEntityDictionaryDictionary("*", wildcardedName);
		}

		// Token: 0x0602143B RID: 136251 RVA: 0x00B890A9 File Offset: 0x00B872A9
		public IEntity GetEntity(string @namespace, string name)
		{
			return this.MaterializerFactory.CreateEntityMaterializer().GetEntityByNameAndNamespace(@namespace, name);
		}

		// Token: 0x0602143C RID: 136252 RVA: 0x00B890BD File Offset: 0x00B872BD
		public ILobSystem GetLobSystem(string name)
		{
			return this.MaterializerFactory.CreateLobSystemMaterializer().GetNamedLobSystemDictionary(Util.EscapeWildcards(name))[name];
		}

		// Token: 0x0602143D RID: 136253 RVA: 0x00B890DB File Offset: 0x00B872DB
		public INamedLobSystemDictionary GetLobSystems(string wildcardedName)
		{
			return this.MaterializerFactory.CreateLobSystemMaterializer().GetNamedLobSystemDictionary(wildcardedName);
		}

		// Token: 0x1700A845 RID: 43077
		// (get) Token: 0x0602143E RID: 136254 RVA: 0x00B890EE File Offset: 0x00B872EE
		public IRuntimeHelper Helper
		{
			get
			{
				return RuntimeHelper.Instance;
			}
		}

		// Token: 0x0602143F RID: 136255 RVA: 0x00B890F5 File Offset: 0x00B872F5
		public IExecutionContext CreateExecutionContext()
		{
			return new ExecutionContext();
		}

		// Token: 0x1700A846 RID: 43078
		// (get) Token: 0x06021440 RID: 136256 RVA: 0x00B890FC File Offset: 0x00B872FC
		public IExecutionContext CurrentExecutionContext
		{
			get
			{
				return ExecutionContext.Current;
			}
		}

		// Token: 0x06021441 RID: 136257 RVA: 0x00B89103 File Offset: 0x00B87303
		public ILoadController GetLoadController()
		{
			return this.loadController;
		}

		// Token: 0x06021442 RID: 136258 RVA: 0x00B8910C File Offset: 0x00B8730C
		public IMetadataObject GetById(uint id, Type metadataObjectType)
		{
			if (metadataObjectType == null)
			{
				throw new ArgumentNullException("metadataObjectType");
			}
			if (metadataObjectType == typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity) || metadataObjectType == typeof(IEntity))
			{
				return Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.LobSystem) || metadataObjectType == typeof(ILobSystem))
			{
				return Microsoft.SharePoint.BusinessData.MetadataModel.Static.LobSystem.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Action) || metadataObjectType == typeof(IAction))
			{
				return Microsoft.SharePoint.BusinessData.MetadataModel.Static.Action.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(ActionParameter) || metadataObjectType == typeof(IActionParameter))
			{
				return ActionParameter.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Association) || metadataObjectType == typeof(IAssociation))
			{
				return Association.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(AssociationGroup) || metadataObjectType == typeof(IAssociationGroup))
			{
				return AssociationGroup.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(DataClass) || metadataObjectType == typeof(IDataClass))
			{
				return DataClass.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Identifier) || metadataObjectType == typeof(IIdentifier))
			{
				return Identifier.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(FilterDescriptor) || metadataObjectType == typeof(IFilterDescriptor))
			{
				return FilterDescriptor.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Method) || metadataObjectType == typeof(IMethod))
			{
				return Method.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(MethodInstance) || metadataObjectType == typeof(IMethodInstance))
			{
				return MethodInstance.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.LobSystemInstance) || metadataObjectType == typeof(ILobSystemInstance))
			{
				return Microsoft.SharePoint.BusinessData.MetadataModel.Static.LobSystemInstance.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Parameter) || metadataObjectType == typeof(IParameter))
			{
				return Parameter.GetById(id, this.materializerFactory);
			}
			if (metadataObjectType == typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor) || metadataObjectType == typeof(ITypeDescriptor))
			{
				return Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor.GetById(id, this.materializerFactory);
			}
			throw new MetadataObjectNotFoundException(metadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { id }), ExceptionHelper.Instance);
		}

		// Token: 0x1700A847 RID: 43079
		// (get) Token: 0x06021443 RID: 136259 RVA: 0x00B89410 File Offset: 0x00B87610
		internal MaterializerFactory MaterializerFactory
		{
			get
			{
				return this.materializerFactory;
			}
		}

		// Token: 0x1700A848 RID: 43080
		// (get) Token: 0x06021444 RID: 136260 RVA: 0x00B89418 File Offset: 0x00B87618
		internal BdcServiceApplicationProxy ServiceApplicationProxy
		{
			get
			{
				return this.bdcServiceApplicationProxy;
			}
		}

		// Token: 0x1700A849 RID: 43081
		// (get) Token: 0x06021445 RID: 136261 RVA: 0x00B89420 File Offset: 0x00B87620
		internal Guid ServiceApplicationId
		{
			get
			{
				return this.serviceApplicationId;
			}
		}

		// Token: 0x1700A84A RID: 43082
		// (get) Token: 0x06021446 RID: 136262 RVA: 0x00B89428 File Offset: 0x00B87628
		internal Guid PartitionId
		{
			get
			{
				return this.partitionId;
			}
		}

		// Token: 0x06021447 RID: 136263 RVA: 0x00B89430 File Offset: 0x00B87630
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06021448 RID: 136264 RVA: 0x00B8943F File Offset: 0x00B8763F
		private void Dispose(bool disposing)
		{
			if (!this.disposed && disposing && this.bdcServiceApplicationProxy != null)
			{
				this.bdcServiceApplicationProxy.Dispose();
			}
		}

		// Token: 0x0401AF77 RID: 110455
		private Guid partitionId;

		// Token: 0x0401AF78 RID: 110456
		private Guid serviceApplicationId;

		// Token: 0x0401AF79 RID: 110457
		private MaterializerFactory materializerFactory;

		// Token: 0x0401AF7A RID: 110458
		private BdcServiceApplicationProxy bdcServiceApplicationProxy;

		// Token: 0x0401AF7B RID: 110459
		private LoadController loadController;

		// Token: 0x0401AF7C RID: 110460
		private bool disposed;
	}
}
