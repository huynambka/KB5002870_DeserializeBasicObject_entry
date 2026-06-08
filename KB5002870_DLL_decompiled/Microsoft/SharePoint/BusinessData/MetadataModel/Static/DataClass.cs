using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class DataClass : AccessControlledMetadataObject, IDataClass, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
{
	internal const string LobSystemFieldName = "lobSystem";

	internal const string VersionFieldName = "version";

	internal const string ActiveFieldName = "active";

	internal const string NamespaceFieldName = "namespace";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Version version;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string @namespace;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool active;

	private LobSystem lobSystem;

	private uint lobSystemObjectCacheInvalidationStamp;

	private NamedActionDictionary actions;

	private uint actionRelationshipCacheInvalidationStamp;

	private uint actionObjectCacheInvalidationStamp;

	private NamedMethodDictionary methods;

	private uint methodRelationshipCacheInvalidationStamp;

	private uint methodObjectCacheInvalidationStamp;

	private NamedMethodInstanceDictionary methodInstances;

	private uint methodInstanceRelationshipCacheInvalidationStamp;

	private uint methodInstanceObjectCacheInvalidationStamp;

	public virtual string Namespace => @namespace;

	public Version Version => version;

	internal bool Active => active;

	public IMetadataCatalog Catalog => (IMetadataCatalog)(object)base.MetadataCatalog;

	internal DataClass(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal static DataClass GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (DataClass)materializerFactory.CreateDataClassMaterializer().GetById(metadataObjectId);
	}

	public ILobSystem GetLobSystem()
	{
		ILobSystemMaterializer lobSystemMaterializer = base.MaterializerFactory.CreateLobSystemMaterializer();
		if (lobSystemObjectCacheInvalidationStamp != lobSystemMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (lobSystemObjectCacheInvalidationStamp != lobSystemMaterializer.ObjectCacheInvalidationStamp)
				{
					lobSystem = (LobSystem)lobSystemMaterializer.GetById(Convert.ToUInt32(lobSystem.Id, CultureInfo.InvariantCulture));
					lobSystemObjectCacheInvalidationStamp = lobSystemMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (ILobSystem)(object)lobSystem;
	}

	public virtual object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance)
	{
		return DataClassRuntime.Instance.Execute((IDataClass)(object)this, methodInstanceToExecute, lobSystemInstance);
	}

	public virtual object Execute(IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance, ref object[] overrideArgs)
	{
		return DataClassRuntime.Instance.Execute((IDataClass)(object)this, methodInstanceToExecute, lobSystemInstance, ref overrideArgs);
	}

	public INamedMethodDictionary GetMethods()
	{
		uint[] array = null;
		IMethodMaterializer methodMaterializer = base.MaterializerFactory.CreateMethodMaterializer();
		if (methods == null || methodRelationshipCacheInvalidationStamp != methodMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methods == null || methodRelationshipCacheInvalidationStamp != methodMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = methodMaterializer.GetMethodIdsForDataClass((uint)base.Id);
					methodRelationshipCacheInvalidationStamp = methodMaterializer.RelationshipCacheInvalidationStamp;
					methods = null;
				}
			}
		}
		if (methods == null || methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methods == null || methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = methodMaterializer.GetMethodIdsForDataClass((uint)base.Id);
					}
					methods = methodMaterializer.GetNamedMethodDictionary(array);
					methodObjectCacheInvalidationStamp = methodMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedMethodDictionary)(object)methods;
	}

	public INamedMethodInstanceDictionary GetMethodInstances()
	{
		uint[] array = null;
		IMethodInstanceMaterializer methodInstanceMaterializer = base.MaterializerFactory.CreateMethodInstanceMaterializer();
		if (methodInstances == null || methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodInstances == null || methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = methodInstanceMaterializer.GetMethodInstanceIdsForDataClass((uint)base.Id);
					methodInstanceRelationshipCacheInvalidationStamp = methodInstanceMaterializer.RelationshipCacheInvalidationStamp;
					methodInstances = null;
				}
			}
		}
		if (methodInstances == null || methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodInstances == null || methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = methodInstanceMaterializer.GetMethodInstanceIdsForDataClass((uint)base.Id);
					}
					methodInstances = methodInstanceMaterializer.GetNamedMethodInstanceDictionary(array);
					methodInstanceObjectCacheInvalidationStamp = methodInstanceMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedMethodInstanceDictionary)(object)methodInstances;
	}

	public INamedMethodInstanceDictionary GetMethodInstances(MethodInstanceType methodInstanceType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		INamedMethodInstanceDictionary val = GetMethodInstances();
		NamedMethodInstanceDictionary namedMethodInstanceDictionary = new NamedMethodInstanceDictionary();
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)val).Values)
		{
			if (value.MethodInstanceType == methodInstanceType)
			{
				namedMethodInstanceDictionary.Set(((IMetadataStruct)value).Name, value);
			}
		}
		return (INamedMethodInstanceDictionary)(object)namedMethodInstanceDictionary;
	}

	public IMethodInstance GetMethodInstance(string methodInstanceName, MethodInstanceType methodInstanceType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (methodInstanceName == null)
		{
			throw new ArgumentNullException("methodInstanceName");
		}
		INamedMethodInstanceDictionary val = GetMethodInstances();
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)val).Values)
		{
			if (value.MethodInstanceType == methodInstanceType && ((IMetadataStruct)value).Name.Equals(methodInstanceName))
			{
				return value;
			}
		}
		throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_StereotypeNotFoundByName"), methodInstanceName, base.Name, Namespace, ((object)methodInstanceType).ToString()), typeof(IMethodInstance), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByName"), new object[1] { methodInstanceName }), ExceptionHelper.Instance);
	}

	protected new void Initialize()
	{
		lobSystem = null;
		lobSystemObjectCacheInvalidationStamp = uint.MaxValue;
		version = null;
		active = false;
		@namespace = null;
		methods = null;
		methodRelationshipCacheInvalidationStamp = uint.MaxValue;
		methodObjectCacheInvalidationStamp = uint.MaxValue;
		methodInstances = null;
		methodInstanceRelationshipCacheInvalidationStamp = uint.MaxValue;
		methodInstanceObjectCacheInvalidationStamp = uint.MaxValue;
		actions = null;
		actionRelationshipCacheInvalidationStamp = uint.MaxValue;
		actionObjectCacheInvalidationStamp = uint.MaxValue;
	}

	protected override MetadataObjectStruct CreateStruct()
	{
		return new DataClassStruct(Convert.ToUInt32(base.Id), base.Name, base.IsCached, 0, base.MetadataCatalog.PartitionId, Namespace, Version, Active, Convert.ToUInt32(lobSystem.Id), 0u);
	}

	public INamedActionDictionary GetActions()
	{
		uint[] array = null;
		IActionMaterializer actionMaterializer = base.MaterializerFactory.CreateActionMaterializer();
		if (actions == null || actionRelationshipCacheInvalidationStamp != actionMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (actions == null || actionRelationshipCacheInvalidationStamp != actionMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = actionMaterializer.GetActionIdsForEntity((uint)base.Id);
					actionRelationshipCacheInvalidationStamp = actionMaterializer.RelationshipCacheInvalidationStamp;
					actions = null;
				}
			}
		}
		if (actions == null || actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (actions == null || actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = actionMaterializer.GetActionIdsForEntity((uint)base.Id);
					}
					actions = actionMaterializer.GetNamedActionDictionary(array);
					actionObjectCacheInvalidationStamp = actionMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedActionDictionary)(object)actions;
	}

	public bool ContainsDefaultAction()
	{
		INamedPropertyDictionary val = GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("DefaultAction"))
		{
			return ((IReadOnlyDictionary<string, object>)(object)val)["DefaultAction"] != null;
		}
		return false;
	}

	public IAction GetDefaultAction()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		INamedPropertyDictionary val = GetProperties();
		if (!((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("DefaultAction"))
		{
			throw new MissingMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs1"));
		}
		string text;
		try
		{
			text = Convert.ToString(((IReadOnlyDictionary<string, object>)(object)val)["DefaultAction"], CultureInfo.InvariantCulture);
		}
		catch (InvalidCastException ex)
		{
			throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs2"), (Exception)ex);
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim();
		}
		foreach (Action value in ((IReadOnlyDictionary<string, IAction>)(object)GetActions()).Values)
		{
			if (value.Name == text)
			{
				return (IAction)(object)value;
			}
		}
		throw new MetadataObjectNotFoundException(typeof(Action), "GetDefaultAction", ExceptionHelper.Instance);
	}
}
