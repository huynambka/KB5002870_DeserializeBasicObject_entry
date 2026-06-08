using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C9 RID: 13769
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class Entity : IndividuallySecurableMetadataObject, IEntityReference
	{
		// Token: 0x0602002B RID: 131115 RVA: 0x00B16D60 File Offset: 0x00B14F60
		internal Entity(uint id, string name, string @namespace, bool isCached, string entityVersion, bool active, int version, string description, uint estimatedInstanceCount, CacheUsage cacheUsage, uint lobSystemId, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.estimatedInstanceCount = estimatedInstanceCount;
			this.cacheUsage = cacheUsage;
			this.Description = description;
			this.associationGroupCollection = new AssociationGroupCollection(this, metadataCatalog);
			if (entityVersion == null)
			{
				throw new ArgumentNullException("entityVersion");
			}
			Version version2 = null;
			try
			{
				version2 = new Version(entityVersion);
			}
			catch (FormatException ex)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[] { name, @namespace }), ex);
			}
			catch (ArgumentException ex2)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[] { name, @namespace }), ex2);
			}
			this.entityVersion = version2;
			this.active = active;
			this.Namespace = @namespace;
			this.lobSystemId = lobSystemId;
			if (this.lobSystemId == 0U)
			{
				throw new ArgumentOutOfRangeException("lobSystemId");
			}
			this.actionCollection = new ActionCollection(this, metadataCatalog);
			this.methodInstanceCollection = new MethodInstanceCollection(this, metadataCatalog);
			this.methodCollection = new MethodCollection(this, metadataCatalog);
			this.identifierCollection = new IdentifierCollection(this, metadataCatalog);
			this.sourceAssociationCollection = new AssociationCollection(this, 0, false, metadataCatalog);
			this.destinationAssociationCollection = new AssociationCollection(this, 1, false, metadataCatalog);
		}

		// Token: 0x1700A450 RID: 42064
		// (get) Token: 0x0602002C RID: 131116 RVA: 0x00B16EC8 File Offset: 0x00B150C8
		public ActionCollection Actions
		{
			get
			{
				return this.actionCollection;
			}
		}

		// Token: 0x1700A451 RID: 42065
		// (get) Token: 0x0602002D RID: 131117 RVA: 0x00B16ED0 File Offset: 0x00B150D0
		public MethodInstanceCollection MethodInstances
		{
			get
			{
				return this.methodInstanceCollection;
			}
		}

		// Token: 0x1700A452 RID: 42066
		// (get) Token: 0x0602002E RID: 131118 RVA: 0x00B16ED8 File Offset: 0x00B150D8
		public MethodCollection Methods
		{
			get
			{
				return this.methodCollection;
			}
		}

		// Token: 0x1700A453 RID: 42067
		// (get) Token: 0x0602002F RID: 131119 RVA: 0x00B16EE0 File Offset: 0x00B150E0
		public IdentifierCollection Identifiers
		{
			get
			{
				return this.identifierCollection;
			}
		}

		// Token: 0x1700A454 RID: 42068
		// (get) Token: 0x06020030 RID: 131120 RVA: 0x00B16EE8 File Offset: 0x00B150E8
		public AssociationCollection AssociationsWithEntityAsSource
		{
			get
			{
				return this.sourceAssociationCollection;
			}
		}

		// Token: 0x1700A455 RID: 42069
		// (get) Token: 0x06020031 RID: 131121 RVA: 0x00B16EF0 File Offset: 0x00B150F0
		public AssociationCollection AssociationsWithEntityAsDestination
		{
			get
			{
				return this.destinationAssociationCollection;
			}
		}

		// Token: 0x1700A456 RID: 42070
		// (get) Token: 0x06020032 RID: 131122 RVA: 0x00B16EF8 File Offset: 0x00B150F8
		// (set) Token: 0x06020033 RID: 131123 RVA: 0x00B16F00 File Offset: 0x00B15100
		public string Namespace
		{
			get
			{
				return this.@namespace;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_NamespaceTooLong"), "value");
				}
				this.@namespace = value;
			}
		}

		// Token: 0x1700A457 RID: 42071
		// (get) Token: 0x06020034 RID: 131124 RVA: 0x00B16F3E File Offset: 0x00B1513E
		// (set) Token: 0x06020035 RID: 131125 RVA: 0x00B16F46 File Offset: 0x00B15146
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length > 255)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_DescriptionTooLong"), "value");
				}
				this.description = value;
			}
		}

		// Token: 0x1700A458 RID: 42072
		// (get) Token: 0x06020036 RID: 131126 RVA: 0x00B16F84 File Offset: 0x00B15184
		public Version Version
		{
			get
			{
				return this.entityVersion;
			}
		}

		// Token: 0x1700A459 RID: 42073
		// (get) Token: 0x06020037 RID: 131127 RVA: 0x00B16F8C File Offset: 0x00B1518C
		public bool Active
		{
			get
			{
				return this.active;
			}
		}

		// Token: 0x1700A45A RID: 42074
		// (get) Token: 0x06020038 RID: 131128 RVA: 0x00B16F94 File Offset: 0x00B15194
		// (set) Token: 0x06020039 RID: 131129 RVA: 0x00B16F9C File Offset: 0x00B1519C
		public uint EstimatedInstanceCount
		{
			get
			{
				return this.estimatedInstanceCount;
			}
			set
			{
				this.estimatedInstanceCount = value;
			}
		}

		// Token: 0x1700A45B RID: 42075
		// (get) Token: 0x0602003A RID: 131130 RVA: 0x00B16FA5 File Offset: 0x00B151A5
		// (set) Token: 0x0602003B RID: 131131 RVA: 0x00B16FAD File Offset: 0x00B151AD
		public CacheUsage CacheUsage
		{
			get
			{
				return this.cacheUsage;
			}
			set
			{
				this.cacheUsage = value;
			}
		}

		// Token: 0x1700A45C RID: 42076
		// (get) Token: 0x0602003C RID: 131132 RVA: 0x00B16FB6 File Offset: 0x00B151B6
		public AssociationGroupCollection AssociationGroups
		{
			get
			{
				return this.associationGroupCollection;
			}
		}

		// Token: 0x0602003D RID: 131133 RVA: 0x00B16FBE File Offset: 0x00B151BE
		public MethodInstanceCollection GetMethodInstances(MethodInstanceType methodInstanceType)
		{
			return new MethodInstanceCollection(this, methodInstanceType, this.MetadataCatalog);
		}

		// Token: 0x1700A45D RID: 42077
		// (get) Token: 0x0602003E RID: 131134 RVA: 0x00B16FCD File Offset: 0x00B151CD
		// (set) Token: 0x0602003F RID: 131135 RVA: 0x00B16FE0 File Offset: 0x00B151E0
		public LobSystem LobSystem
		{
			get
			{
				return LobSystem.GetById(this.lobSystemId, this.MetadataCatalog);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.lobSystemId == value.Id)
				{
					return;
				}
				if (!value.GetAccessControlList().AccessCheck(BdcRights.Edit))
				{
					ULS.SendTraceTag(1731226224U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(value.GetAccessControlList(), value.GetType(), value.Name));
					throw new AccessDeniedException(value.GetType(), value.Name, ExceptionHelper.Instance);
				}
				using (IEnumerator<Association> enumerator = this.AssociationsWithEntityAsDestination.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						Association association = enumerator.Current;
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_InterSystemAssociations"), new object[] { base.Name, base.Id, association.Name, association.Id }));
					}
				}
				using (IEnumerator<Association> enumerator2 = this.AssociationsWithEntityAsSource.GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						Association association2 = enumerator2.Current;
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_InterSystemAssociations"), new object[] { base.Name, base.Id, association2.Name, association2.Id }));
					}
				}
				this.lobSystemId = value.Id;
			}
		}

		// Token: 0x1700A45E RID: 42078
		// (get) Token: 0x06020040 RID: 131136 RVA: 0x00B17188 File Offset: 0x00B15388
		// (set) Token: 0x06020041 RID: 131137 RVA: 0x00B172C0 File Offset: 0x00B154C0
		public Action DefaultAction
		{
			get
			{
				foreach (Property property in base.Properties)
				{
					if (property.Name.Equals("DefaultAction"))
					{
						string text = property.Value as string;
						if (text == null)
						{
							throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_BadDefaultAction"), new object[] { base.Name, base.Id, text }), property.Name, base.Name, base.GetType());
						}
						foreach (Action action in this.Actions)
						{
							if (action.Name.Equals(text))
							{
								return action;
							}
						}
						throw new MetadataObjectNotFoundException(typeof(Action), "Name=" + text);
					}
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.MetadataCatalog.ServiceApplicationProxy.SetDefaultActionForEntity((EntityStruct)this.CreateStruct(), value.Name, this.MetadataCatalog.PartitionId);
			}
		}

		// Token: 0x06020042 RID: 131138 RVA: 0x00B172FC File Offset: 0x00B154FC
		public bool HasSpecificFinder()
		{
			foreach (MethodInstance methodInstance in new List<MethodInstance>(this.MethodInstances))
			{
				if (methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06020043 RID: 131139 RVA: 0x00B17360 File Offset: 0x00B15560
		public View GetDefaultSpecificFinderView()
		{
			foreach (MethodInstance methodInstance in new List<MethodInstance>(this.MethodInstances))
			{
				if (methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder && methodInstance.IsDefault)
				{
					return new View(methodInstance);
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CannotFindDefaultMethodInstance"), new object[]
			{
				MethodInstanceType.SpecificFinder,
				base.Name,
				this.Namespace
			}));
		}

		// Token: 0x1700A45F RID: 42079
		// (get) Token: 0x06020044 RID: 131140 RVA: 0x00B17410 File Offset: 0x00B15610
		public ModelCollection Models
		{
			get
			{
				return new ModelCollection(this);
			}
		}

		// Token: 0x06020045 RID: 131141 RVA: 0x00B17418 File Offset: 0x00B15618
		public static Entity GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			EntityStruct entityById = metadataCatalog.ServiceApplicationProxy.GetEntityById(id, true, metadataCatalog.PartitionId);
			return Entity.CreateFrom(entityById, metadataCatalog);
		}

		// Token: 0x06020046 RID: 131142 RVA: 0x00B17450 File Offset: 0x00B15650
		public bool ContainsDefaultAction()
		{
			foreach (Property property in base.Properties)
			{
				if (property.Name.Equals("DefaultAction", StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06020047 RID: 131143 RVA: 0x00B174B0 File Offset: 0x00B156B0
		public static Entity Create(string name, string @namespace, bool isCached, Version entityVersion, uint estimatedInstanceCount, CacheUsage cacheUsage, LobSystem lobSystem, Model model, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Entity" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Entity" }), "name");
			}
			if (string.IsNullOrEmpty(@namespace))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_BadNamespace"), new object[] { "Entity" }), "namespace");
			}
			if (@namespace.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_NamespaceTooLong"), new object[] { "Entity" }), "namespace");
			}
			if (entityVersion == null)
			{
				throw new ArgumentNullException("entityVersion");
			}
			EntityStruct entityStruct = new EntityStruct(0U, name, isCached, 0, metadataCatalog.PartitionId, @namespace, estimatedInstanceCount, cacheUsage, null, entityVersion, false, lobSystem.Id, (model != null) ? model.Id : 0U);
			EntityStruct entityStruct2 = metadataCatalog.ServiceApplicationProxy.Create(entityStruct, (LobSystemStruct)lobSystem.CreateStruct(), (model != null) ? ((ModelStruct)model.CreateStruct()) : null);
			if (entityStruct2 != null)
			{
				metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
				return Entity.CreateFrom(entityStruct2, metadataCatalog);
			}
			return null;
		}

		// Token: 0x06020048 RID: 131144 RVA: 0x00B17664 File Offset: 0x00B15864
		public override void Read()
		{
			EntityStruct entityById = this.MetadataCatalog.ServiceApplicationProxy.GetEntityById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(entityById);
			this.@namespace = entityById.Namespace;
			this.estimatedInstanceCount = entityById.EstimatedInstanceCount;
			this.cacheUsage = entityById.CacheUsage;
			this.entityVersion = entityById.Version;
			this.active = entityById.Active;
			this.lobSystemId = entityById.LobSystemId;
		}

		// Token: 0x06020049 RID: 131145 RVA: 0x00B176E3 File Offset: 0x00B158E3
		public void DeleteNoCascade()
		{
			this.MetadataCatalog.ServiceApplicationProxy.DeleteNoCascade(this.CreateStruct());
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		}

		// Token: 0x0602004A RID: 131146 RVA: 0x00B1770C File Offset: 0x00B1590C
		public void Activate()
		{
			EntityStruct entityStruct = (EntityStruct)this.CreateStruct();
			entityStruct = this.MetadataCatalog.ServiceApplicationProxy.Activate(entityStruct);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			this.ReadCommon(entityStruct);
			this.@namespace = entityStruct.Namespace;
			this.estimatedInstanceCount = entityStruct.EstimatedInstanceCount;
			this.cacheUsage = entityStruct.CacheUsage;
			this.entityVersion = entityStruct.Version;
			this.active = entityStruct.Active;
			this.lobSystemId = entityStruct.LobSystemId;
		}

		// Token: 0x0602004B RID: 131147 RVA: 0x00B17798 File Offset: 0x00B15998
		public void Deactivate()
		{
			EntityStruct entityStruct = (EntityStruct)this.CreateStruct();
			entityStruct = this.MetadataCatalog.ServiceApplicationProxy.Deactivate(entityStruct);
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			this.ReadCommon(entityStruct);
			this.@namespace = entityStruct.Namespace;
			this.estimatedInstanceCount = entityStruct.EstimatedInstanceCount;
			this.cacheUsage = entityStruct.CacheUsage;
			this.entityVersion = entityStruct.Version;
			this.active = entityStruct.Active;
			this.lobSystemId = entityStruct.LobSystemId;
		}

		// Token: 0x0602004C RID: 131148 RVA: 0x00B17824 File Offset: 0x00B15A24
		public void SwitchActive()
		{
			EntityStruct entityStruct = (EntityStruct)this.CreateStruct();
			EntityStruct[] array = new EntityStruct[] { entityStruct };
			ActivationErrorRecordStruct[] array2 = this.MetadataCatalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref array, false, null);
			if (array2.Length > 0)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_NonEntitySpecific"));
			}
			entityStruct = array[0];
			this.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			this.ReadCommon(entityStruct);
			this.@namespace = entityStruct.Namespace;
			this.estimatedInstanceCount = entityStruct.EstimatedInstanceCount;
			this.cacheUsage = entityStruct.CacheUsage;
			this.entityVersion = entityStruct.Version;
			this.active = entityStruct.Active;
			this.lobSystemId = entityStruct.LobSystemId;
		}

		// Token: 0x0602004D RID: 131149 RVA: 0x00B178E0 File Offset: 0x00B15AE0
		public ActivationError[] Validate()
		{
			EntityStruct entityStruct = (EntityStruct)this.CreateStruct();
			EntityStruct[] array = new EntityStruct[] { entityStruct };
			ActivationErrorRecordStruct[] array2 = this.MetadataCatalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref array, true, null);
			ActivationError[] array3 = new ActivationError[array2.Length];
			int num = 0;
			foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array2)
			{
				array3[num] = ActivationError.CreateFrom(activationErrorRecordStruct);
				num++;
			}
			return array3;
		}

		// Token: 0x0602004E RID: 131150 RVA: 0x00B1795C File Offset: 0x00B15B5C
		public static ActivationError[] SwitchActive(IList<Entity> entities, AdministrationMetadataCatalog catalog)
		{
			if (entities == null)
			{
				throw new ArgumentNullException("entities");
			}
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			List<EntityStruct> list = new List<EntityStruct>(5);
			foreach (Entity entity in entities)
			{
				EntityStruct entityStruct = (EntityStruct)entity.CreateStruct();
				list.Add(entityStruct);
			}
			EntityStruct[] array = list.ToArray();
			ActivationErrorRecordStruct[] array2 = catalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref array, false, null);
			ActivationError[] array3 = new ActivationError[array2.Length];
			int num = 0;
			foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array2)
			{
				array3[num] = ActivationError.CreateFrom(activationErrorRecordStruct);
				num++;
			}
			catalog.ServiceApplicationProxy.InvalidateCacheNow();
			entities.Clear();
			foreach (EntityStruct entityStruct2 in array)
			{
				entities.Add(Entity.CreateFrom(entityStruct2, catalog));
			}
			return array3;
		}

		// Token: 0x0602004F RID: 131151 RVA: 0x00B17A6C File Offset: 0x00B15C6C
		public static ActivationError[] Validate(IList<Entity> entities, AdministrationMetadataCatalog catalog)
		{
			if (entities == null)
			{
				throw new ArgumentNullException("entities");
			}
			if (catalog == null)
			{
				throw new ArgumentNullException("catalog");
			}
			List<EntityStruct> list = new List<EntityStruct>(5);
			foreach (Entity entity in entities)
			{
				EntityStruct entityStruct = (EntityStruct)entity.CreateStruct();
				list.Add(entityStruct);
			}
			EntityStruct[] array = list.ToArray();
			ActivationErrorRecordStruct[] array2 = catalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref array, true, null);
			ActivationError[] array3 = new ActivationError[array2.Length];
			int num = 0;
			foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array2)
			{
				array3[num] = ActivationError.CreateFrom(activationErrorRecordStruct);
				num++;
			}
			return array3;
		}

		// Token: 0x06020050 RID: 131152 RVA: 0x00B17B40 File Offset: 0x00B15D40
		public static Entity MergeXml(string xml, out string[] errors, PackageContents packageContents, LobSystem lobSystem, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new EntityStruct();
			lobSystem.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, lobSystem.CreateStruct(), ref metadataObjectStruct, settingId);
			lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Entity.CreateFrom((EntityStruct)metadataObjectStruct, lobSystem.MetadataCatalog);
		}

		// Token: 0x06020051 RID: 131153 RVA: 0x00B17BD0 File Offset: 0x00B15DD0
		public static Entity ReadXml(string xml, out string[] errors, PackageContents packageContents, LobSystem lobSystem, Model model)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new EntityStruct();
			lobSystem.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, (LobSystemStruct)lobSystem.CreateStruct(), ref metadataObjectStruct);
			if (metadataObjectStruct != null)
			{
				lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
				Entity entity = Entity.CreateFrom((EntityStruct)metadataObjectStruct, lobSystem.MetadataCatalog);
				if (model != null)
				{
					model.AddEntity(entity);
				}
				return entity;
			}
			return null;
		}

		// Token: 0x06020052 RID: 131154 RVA: 0x00B17C74 File Offset: 0x00B15E74
		internal static Entity CreateFrom(EntityStruct entityStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new Entity(entityStruct.Id, entityStruct.Name, entityStruct.Namespace, entityStruct.IsCached, entityStruct.Version.ToString(), entityStruct.Active, entityStruct.ObjectVersion, "", entityStruct.EstimatedInstanceCount, entityStruct.CacheUsage, entityStruct.LobSystemId, metadataCatalog);
		}

		// Token: 0x06020053 RID: 131155 RVA: 0x00B17CCD File Offset: 0x00B15ECD
		internal override MetadataObjectStruct CreateStruct()
		{
			return new EntityStruct(this);
		}

		// Token: 0x06020054 RID: 131156 RVA: 0x00B17CD8 File Offset: 0x00B15ED8
		public static void DeleteAllVersions(string @namespace, string name, AdministrationMetadataCatalog catalog)
		{
			string text = Microsoft.SharePoint.BusinessData.Infrastructure.Util.EscapeWildcards(@namespace);
			string text2 = Microsoft.SharePoint.BusinessData.Infrastructure.Util.EscapeWildcards(name);
			EntityCollection entities = catalog.GetEntities(text, text2, false);
			Entity entity = null;
			foreach (Entity entity2 in entities)
			{
				if (!entity2.Active)
				{
					entity2.Delete();
				}
				else
				{
					entity = entity2;
				}
			}
			if (entity != null)
			{
				entity.Delete();
			}
		}

		// Token: 0x1700A460 RID: 42080
		// (get) Token: 0x06020055 RID: 131157 RVA: 0x00B17D58 File Offset: 0x00B15F58
		internal uint LobSystemId
		{
			get
			{
				return this.lobSystemId;
			}
		}

		// Token: 0x0401A3E0 RID: 107488
		private string description;

		// Token: 0x0401A3E1 RID: 107489
		private string @namespace;

		// Token: 0x0401A3E2 RID: 107490
		private Version entityVersion;

		// Token: 0x0401A3E3 RID: 107491
		private bool active;

		// Token: 0x0401A3E4 RID: 107492
		private uint estimatedInstanceCount;

		// Token: 0x0401A3E5 RID: 107493
		private CacheUsage cacheUsage;

		// Token: 0x0401A3E6 RID: 107494
		private uint lobSystemId;

		// Token: 0x0401A3E7 RID: 107495
		private ActionCollection actionCollection;

		// Token: 0x0401A3E8 RID: 107496
		private MethodInstanceCollection methodInstanceCollection;

		// Token: 0x0401A3E9 RID: 107497
		private MethodCollection methodCollection;

		// Token: 0x0401A3EA RID: 107498
		private IdentifierCollection identifierCollection;

		// Token: 0x0401A3EB RID: 107499
		private AssociationCollection sourceAssociationCollection;

		// Token: 0x0401A3EC RID: 107500
		private AssociationCollection destinationAssociationCollection;

		// Token: 0x0401A3ED RID: 107501
		private AssociationGroupCollection associationGroupCollection;
	}
}
