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
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003846 RID: 14406
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class DataClass : AccessControlledMetadataObject, IDataClass, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
	{
		// Token: 0x0602136E RID: 136046 RVA: 0x00B85B48 File Offset: 0x00B83D48
		internal DataClass(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x0602136F RID: 136047 RVA: 0x00B85B64 File Offset: 0x00B83D64
		internal static DataClass GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (DataClass)materializerFactory.CreateDataClassMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x1700A81E RID: 43038
		// (get) Token: 0x06021370 RID: 136048 RVA: 0x00B85B84 File Offset: 0x00B83D84
		public virtual string Namespace
		{
			get
			{
				return this.@namespace;
			}
		}

		// Token: 0x1700A81F RID: 43039
		// (get) Token: 0x06021371 RID: 136049 RVA: 0x00B85B8C File Offset: 0x00B83D8C
		public Version Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700A820 RID: 43040
		// (get) Token: 0x06021372 RID: 136050 RVA: 0x00B85B94 File Offset: 0x00B83D94
		internal bool Active
		{
			get
			{
				return this.active;
			}
		}

		// Token: 0x1700A821 RID: 43041
		// (get) Token: 0x06021373 RID: 136051 RVA: 0x00B85B9C File Offset: 0x00B83D9C
		public IMetadataCatalog Catalog
		{
			get
			{
				return base.MetadataCatalog;
			}
		}

		// Token: 0x06021374 RID: 136052 RVA: 0x00B85BA4 File Offset: 0x00B83DA4
		public ILobSystem GetLobSystem()
		{
			ILobSystemMaterializer lobSystemMaterializer = base.MaterializerFactory.CreateLobSystemMaterializer();
			if (this.lobSystemObjectCacheInvalidationStamp != lobSystemMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.lobSystemObjectCacheInvalidationStamp != lobSystemMaterializer.ObjectCacheInvalidationStamp)
					{
						this.lobSystem = (LobSystem)lobSystemMaterializer.GetById(Convert.ToUInt32(this.lobSystem.Id, CultureInfo.InvariantCulture));
						this.lobSystemObjectCacheInvalidationStamp = lobSystemMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.lobSystem;
		}

		// Token: 0x06021375 RID: 136053 RVA: 0x00B85C44 File Offset: 0x00B83E44
		public virtual object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance)
		{
			return DataClassRuntime.Instance.Execute(this, methodInstanceToExecute, lobSystemInstance);
		}

		// Token: 0x06021376 RID: 136054 RVA: 0x00B85C53 File Offset: 0x00B83E53
		public virtual object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance, ref object[] overrideArgs)
		{
			return DataClassRuntime.Instance.Execute(this, methodInstanceToExecute, lobSystemInstance, ref overrideArgs);
		}

		// Token: 0x06021377 RID: 136055 RVA: 0x00B85C64 File Offset: 0x00B83E64
		public INamedMethodDictionary GetMethods()
		{
			uint[] array = null;
			IMethodMaterializer methodMaterializer = base.MaterializerFactory.CreateMethodMaterializer();
			if (this.methods == null || this.methodRelationshipCacheInvalidationStamp != methodMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methods == null || this.methodRelationshipCacheInvalidationStamp != methodMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = methodMaterializer.GetMethodIdsForDataClass((uint)base.Id);
						this.methodRelationshipCacheInvalidationStamp = methodMaterializer.RelationshipCacheInvalidationStamp;
						this.methods = null;
					}
				}
			}
			if (this.methods == null || this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methods == null || this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = methodMaterializer.GetMethodIdsForDataClass((uint)base.Id);
						}
						this.methods = methodMaterializer.GetNamedMethodDictionary(array);
						this.methodObjectCacheInvalidationStamp = methodMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.methods;
		}

		// Token: 0x06021378 RID: 136056 RVA: 0x00B85D84 File Offset: 0x00B83F84
		public INamedMethodInstanceDictionary GetMethodInstances()
		{
			uint[] array = null;
			IMethodInstanceMaterializer methodInstanceMaterializer = base.MaterializerFactory.CreateMethodInstanceMaterializer();
			if (this.methodInstances == null || this.methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methodInstances == null || this.methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = methodInstanceMaterializer.GetMethodInstanceIdsForDataClass((uint)base.Id);
						this.methodInstanceRelationshipCacheInvalidationStamp = methodInstanceMaterializer.RelationshipCacheInvalidationStamp;
						this.methodInstances = null;
					}
				}
			}
			if (this.methodInstances == null || this.methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methodInstances == null || this.methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = methodInstanceMaterializer.GetMethodInstanceIdsForDataClass((uint)base.Id);
						}
						this.methodInstances = methodInstanceMaterializer.GetNamedMethodInstanceDictionary(array);
						this.methodInstanceObjectCacheInvalidationStamp = methodInstanceMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.methodInstances;
		}

		// Token: 0x06021379 RID: 136057 RVA: 0x00B85EA4 File Offset: 0x00B840A4
		public INamedMethodInstanceDictionary GetMethodInstances(MethodInstanceType methodInstanceType)
		{
			INamedMethodInstanceDictionary namedMethodInstanceDictionary = this.GetMethodInstances();
			NamedMethodInstanceDictionary namedMethodInstanceDictionary2 = new NamedMethodInstanceDictionary();
			foreach (IMethodInstance methodInstance in namedMethodInstanceDictionary.Values)
			{
				if (methodInstance.MethodInstanceType == methodInstanceType)
				{
					namedMethodInstanceDictionary2.Set(methodInstance.Name, methodInstance);
				}
			}
			return namedMethodInstanceDictionary2;
		}

		// Token: 0x0602137A RID: 136058 RVA: 0x00B85F10 File Offset: 0x00B84110
		public IMethodInstance GetMethodInstance(string methodInstanceName, MethodInstanceType methodInstanceType)
		{
			if (methodInstanceName == null)
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			INamedMethodInstanceDictionary namedMethodInstanceDictionary = this.GetMethodInstances();
			foreach (IMethodInstance methodInstance in namedMethodInstanceDictionary.Values)
			{
				if (methodInstance.MethodInstanceType == methodInstanceType && methodInstance.Name.Equals(methodInstanceName))
				{
					return methodInstance;
				}
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByName"), new object[]
			{
				methodInstanceName,
				base.Name,
				this.Namespace,
				methodInstanceType.ToString()
			}), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[] { methodInstanceName }), ExceptionHelper.Instance);
		}

		// Token: 0x0602137B RID: 136059 RVA: 0x00B86014 File Offset: 0x00B84214
		protected new void Initialize()
		{
			this.lobSystem = null;
			this.lobSystemObjectCacheInvalidationStamp = uint.MaxValue;
			this.version = null;
			this.active = false;
			this.@namespace = null;
			this.methods = null;
			this.methodRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.methodObjectCacheInvalidationStamp = uint.MaxValue;
			this.methodInstances = null;
			this.methodInstanceRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.methodInstanceObjectCacheInvalidationStamp = uint.MaxValue;
			this.actions = null;
			this.actionRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.actionObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0602137C RID: 136060 RVA: 0x00B86084 File Offset: 0x00B84284
		protected override MetadataObjectStruct CreateStruct()
		{
			return new DataClassStruct(Convert.ToUInt32(base.Id), base.Name, base.IsCached, 0, base.MetadataCatalog.PartitionId, this.Namespace, this.Version, this.Active, Convert.ToUInt32(this.lobSystem.Id), 0U);
		}

		// Token: 0x0602137D RID: 136061 RVA: 0x00B860DC File Offset: 0x00B842DC
		public INamedActionDictionary GetActions()
		{
			uint[] array = null;
			IActionMaterializer actionMaterializer = base.MaterializerFactory.CreateActionMaterializer();
			if (this.actions == null || this.actionRelationshipCacheInvalidationStamp != actionMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.actions == null || this.actionRelationshipCacheInvalidationStamp != actionMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = actionMaterializer.GetActionIdsForEntity((uint)base.Id);
						this.actionRelationshipCacheInvalidationStamp = actionMaterializer.RelationshipCacheInvalidationStamp;
						this.actions = null;
					}
				}
			}
			if (this.actions == null || this.actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.actions == null || this.actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = actionMaterializer.GetActionIdsForEntity((uint)base.Id);
						}
						this.actions = actionMaterializer.GetNamedActionDictionary(array);
						this.actionObjectCacheInvalidationStamp = actionMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.actions;
		}

		// Token: 0x0602137E RID: 136062 RVA: 0x00B861FC File Offset: 0x00B843FC
		public bool ContainsDefaultAction()
		{
			INamedPropertyDictionary properties = this.GetProperties();
			return properties.ContainsKey("DefaultAction") && properties["DefaultAction"] != null;
		}

		// Token: 0x0602137F RID: 136063 RVA: 0x00B86230 File Offset: 0x00B84430
		public IAction GetDefaultAction()
		{
			INamedPropertyDictionary properties = this.GetProperties();
			if (!properties.ContainsKey("DefaultAction"))
			{
				throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs1"));
			}
			string text;
			try
			{
				text = Convert.ToString(properties["DefaultAction"], CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException ex)
			{
				throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs2"), ex);
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			foreach (IAction action in this.GetActions().Values)
			{
				Action action2 = (Action)action;
				if (action2.Name == text)
				{
					return action2;
				}
			}
			throw new MetadataObjectNotFoundException(typeof(Action), "GetDefaultAction", ExceptionHelper.Instance);
		}

		// Token: 0x0401AEDC RID: 110300
		internal const string LobSystemFieldName = "lobSystem";

		// Token: 0x0401AEDD RID: 110301
		internal const string VersionFieldName = "version";

		// Token: 0x0401AEDE RID: 110302
		internal const string ActiveFieldName = "active";

		// Token: 0x0401AEDF RID: 110303
		internal const string NamespaceFieldName = "namespace";

		// Token: 0x0401AEE0 RID: 110304
		private object syncRoot1 = new object();

		// Token: 0x0401AEE1 RID: 110305
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Version version;

		// Token: 0x0401AEE2 RID: 110306
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string @namespace;

		// Token: 0x0401AEE3 RID: 110307
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private bool active;

		// Token: 0x0401AEE4 RID: 110308
		private LobSystem lobSystem;

		// Token: 0x0401AEE5 RID: 110309
		private uint lobSystemObjectCacheInvalidationStamp;

		// Token: 0x0401AEE6 RID: 110310
		private NamedActionDictionary actions;

		// Token: 0x0401AEE7 RID: 110311
		private uint actionRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEE8 RID: 110312
		private uint actionObjectCacheInvalidationStamp;

		// Token: 0x0401AEE9 RID: 110313
		private NamedMethodDictionary methods;

		// Token: 0x0401AEEA RID: 110314
		private uint methodRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEEB RID: 110315
		private uint methodObjectCacheInvalidationStamp;

		// Token: 0x0401AEEC RID: 110316
		private NamedMethodInstanceDictionary methodInstances;

		// Token: 0x0401AEED RID: 110317
		private uint methodInstanceRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEEE RID: 110318
		private uint methodInstanceObjectCacheInvalidationStamp;
	}
}
