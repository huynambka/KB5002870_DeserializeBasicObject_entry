using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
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

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Entity : IndividuallySecurableMetadataObject, IEntityReference
{
	private string description;

	private string @namespace;

	private Version entityVersion;

	private bool active;

	private uint estimatedInstanceCount;

	private CacheUsage cacheUsage;

	private uint lobSystemId;

	private ActionCollection actionCollection;

	private MethodInstanceCollection methodInstanceCollection;

	private MethodCollection methodCollection;

	private IdentifierCollection identifierCollection;

	private AssociationCollection sourceAssociationCollection;

	private AssociationCollection destinationAssociationCollection;

	private AssociationGroupCollection associationGroupCollection;

	public ActionCollection Actions => actionCollection;

	public MethodInstanceCollection MethodInstances => methodInstanceCollection;

	public MethodCollection Methods => methodCollection;

	public IdentifierCollection Identifiers => identifierCollection;

	public AssociationCollection AssociationsWithEntityAsSource => sourceAssociationCollection;

	public AssociationCollection AssociationsWithEntityAsDestination => destinationAssociationCollection;

	public string Namespace
	{
		get
		{
			return @namespace;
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
			@namespace = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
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
			description = value;
		}
	}

	public Version Version => entityVersion;

	public bool Active => active;

	public uint EstimatedInstanceCount
	{
		get
		{
			return estimatedInstanceCount;
		}
		set
		{
			estimatedInstanceCount = value;
		}
	}

	public CacheUsage CacheUsage
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return cacheUsage;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			cacheUsage = value;
		}
	}

	public AssociationGroupCollection AssociationGroups => associationGroupCollection;

	public LobSystem LobSystem
	{
		get
		{
			return LobSystem.GetById(lobSystemId, MetadataCatalog);
		}
		set
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (lobSystemId == value.Id)
			{
				return;
			}
			if (!value.GetAccessControlList().AccessCheck((BdcRights)2))
			{
				ULS.SendTraceTag(1731226224u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(value.GetAccessControlList(), (MemberInfo)value.GetType(), value.Name));
				throw new AccessDeniedException(value.GetType(), value.Name, ExceptionHelper.Instance);
			}
			using (IEnumerator<Association> enumerator = AssociationsWithEntityAsDestination.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Association current = enumerator.Current;
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_InterSystemAssociations"), base.Name, base.Id, current.Name, current.Id));
				}
			}
			using (IEnumerator<Association> enumerator2 = AssociationsWithEntityAsSource.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					Association current2 = enumerator2.Current;
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_InterSystemAssociations"), base.Name, base.Id, current2.Name, current2.Id));
				}
			}
			lobSystemId = value.Id;
		}
	}

	public Action DefaultAction
	{
		get
		{
			foreach (Property property in base.Properties)
			{
				if (!property.Name.Equals("DefaultAction"))
				{
					continue;
				}
				string text = property.Value as string;
				if (text == null)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_BadDefaultAction"), new object[3] { base.Name, base.Id, text }), property.Name, base.Name, GetType());
				}
				foreach (Action action in Actions)
				{
					if (action.Name.Equals(text))
					{
						return action;
					}
				}
				throw new MetadataObjectNotFoundException(typeof(Action), "Name=" + text);
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			MetadataCatalog.ServiceApplicationProxy.SetDefaultActionForEntity((EntityStruct)CreateStruct(), value.Name, MetadataCatalog.PartitionId);
		}
	}

	public ModelCollection Models => new ModelCollection(this);

	internal uint LobSystemId => lobSystemId;

	internal Entity(uint id, string name, string @namespace, bool isCached, string entityVersion, bool active, int version, string description, uint estimatedInstanceCount, CacheUsage cacheUsage, uint lobSystemId, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		this.estimatedInstanceCount = estimatedInstanceCount;
		this.cacheUsage = cacheUsage;
		Description = description;
		associationGroupCollection = new AssociationGroupCollection(this, metadataCatalog);
		if (entityVersion == null)
		{
			throw new ArgumentNullException("entityVersion");
		}
		Version version2 = null;
		try
		{
			version2 = new Version(entityVersion);
		}
		catch (FormatException innerException)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[2] { name, @namespace }), innerException);
		}
		catch (ArgumentException innerException2)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_VersionFormat"), new object[2] { name, @namespace }), innerException2);
		}
		this.entityVersion = version2;
		this.active = active;
		Namespace = @namespace;
		this.lobSystemId = lobSystemId;
		if (this.lobSystemId == 0)
		{
			throw new ArgumentOutOfRangeException("lobSystemId");
		}
		actionCollection = new ActionCollection(this, metadataCatalog);
		methodInstanceCollection = new MethodInstanceCollection(this, metadataCatalog);
		methodCollection = new MethodCollection(this, metadataCatalog);
		identifierCollection = new IdentifierCollection(this, metadataCatalog);
		sourceAssociationCollection = new AssociationCollection(this, 0, activeOnly: false, metadataCatalog);
		destinationAssociationCollection = new AssociationCollection(this, 1, activeOnly: false, metadataCatalog);
	}

	public MethodInstanceCollection GetMethodInstances(MethodInstanceType methodInstanceType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new MethodInstanceCollection(this, methodInstanceType, MetadataCatalog);
	}

	public bool HasSpecificFinder()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		foreach (MethodInstance item in new List<MethodInstance>(MethodInstances))
		{
			if ((int)item.MethodInstanceType == 2)
			{
				return true;
			}
		}
		return false;
	}

	public View GetDefaultSpecificFinderView()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		foreach (MethodInstance item in new List<MethodInstance>(MethodInstances))
		{
			if ((int)item.MethodInstanceType == 2 && item.IsDefault)
			{
				return new View(item);
			}
		}
		throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityRuntime_CannotFindDefaultMethodInstance"), new object[3]
		{
			(object)(MethodInstanceType)2,
			base.Name,
			Namespace
		}));
	}

	public static Entity GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		EntityStruct entityById = metadataCatalog.ServiceApplicationProxy.GetEntityById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(entityById, metadataCatalog);
	}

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

	public static Entity Create(string name, string @namespace, bool isCached, Version entityVersion, uint estimatedInstanceCount, CacheUsage cacheUsage, LobSystem lobSystem, Model model, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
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
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Entity" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Entity" }), "name");
		}
		if (string.IsNullOrEmpty(@namespace))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_BadNamespace"), new object[1] { "Entity" }), "namespace");
		}
		if (@namespace.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityAdmin_NamespaceTooLong"), new object[1] { "Entity" }), "namespace");
		}
		if (entityVersion == null)
		{
			throw new ArgumentNullException("entityVersion");
		}
		EntityStruct rawValues = new EntityStruct(0u, name, isCached, 0, metadataCatalog.PartitionId, @namespace, estimatedInstanceCount, cacheUsage, null, entityVersion, active: false, lobSystem.Id, model?.Id ?? 0);
		EntityStruct entityStruct = metadataCatalog.ServiceApplicationProxy.Create(rawValues, (LobSystemStruct)lobSystem.CreateStruct(), (model != null) ? ((ModelStruct)model.CreateStruct()) : null);
		if (entityStruct != null)
		{
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return CreateFrom(entityStruct, metadataCatalog);
		}
		return null;
	}

	public override void Read()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct entityById = MetadataCatalog.ServiceApplicationProxy.GetEntityById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(entityById);
		@namespace = entityById.Namespace;
		estimatedInstanceCount = entityById.EstimatedInstanceCount;
		cacheUsage = entityById.CacheUsage;
		entityVersion = entityById.Version;
		active = entityById.Active;
		lobSystemId = entityById.LobSystemId;
	}

	public void DeleteNoCascade()
	{
		MetadataCatalog.ServiceApplicationProxy.DeleteNoCascade(CreateStruct());
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public void Activate()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct rawValues = (EntityStruct)CreateStruct();
		rawValues = MetadataCatalog.ServiceApplicationProxy.Activate(rawValues);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		ReadCommon(rawValues);
		@namespace = rawValues.Namespace;
		estimatedInstanceCount = rawValues.EstimatedInstanceCount;
		cacheUsage = rawValues.CacheUsage;
		entityVersion = rawValues.Version;
		active = rawValues.Active;
		lobSystemId = rawValues.LobSystemId;
	}

	public void Deactivate()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct rawValues = (EntityStruct)CreateStruct();
		rawValues = MetadataCatalog.ServiceApplicationProxy.Deactivate(rawValues);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		ReadCommon(rawValues);
		@namespace = rawValues.Namespace;
		estimatedInstanceCount = rawValues.EstimatedInstanceCount;
		cacheUsage = rawValues.CacheUsage;
		entityVersion = rawValues.Version;
		active = rawValues.Active;
		lobSystemId = rawValues.LobSystemId;
	}

	public void SwitchActive()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct entityStruct = (EntityStruct)CreateStruct();
		EntityStruct[] rawValues = new EntityStruct[1] { entityStruct };
		ActivationErrorRecordStruct[] array = MetadataCatalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref rawValues, validate: false, null);
		if (array.Length > 0)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ActivationError_NonEntitySpecific"));
		}
		entityStruct = rawValues[0];
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		ReadCommon(entityStruct);
		@namespace = entityStruct.Namespace;
		estimatedInstanceCount = entityStruct.EstimatedInstanceCount;
		cacheUsage = entityStruct.CacheUsage;
		entityVersion = entityStruct.Version;
		active = entityStruct.Active;
		lobSystemId = entityStruct.LobSystemId;
	}

	public ActivationError[] Validate()
	{
		EntityStruct entityStruct = (EntityStruct)CreateStruct();
		EntityStruct[] rawValues = new EntityStruct[1] { entityStruct };
		ActivationErrorRecordStruct[] array = MetadataCatalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref rawValues, validate: true, null);
		ActivationError[] array2 = new ActivationError[array.Length];
		int num = 0;
		ActivationErrorRecordStruct[] array3 = array;
		foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array3)
		{
			array2[num] = ActivationError.CreateFrom(activationErrorRecordStruct);
			num++;
		}
		return array2;
	}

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
			EntityStruct item = (EntityStruct)entity.CreateStruct();
			list.Add(item);
		}
		EntityStruct[] rawValues = list.ToArray();
		ActivationErrorRecordStruct[] array = catalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref rawValues, validate: false, null);
		ActivationError[] array2 = new ActivationError[array.Length];
		int num = 0;
		ActivationErrorRecordStruct[] array3 = array;
		foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array3)
		{
			array2[num] = ActivationError.CreateFrom(activationErrorRecordStruct);
			num++;
		}
		catalog.ServiceApplicationProxy.InvalidateCacheNow();
		entities.Clear();
		EntityStruct[] array4 = rawValues;
		foreach (EntityStruct entityStruct in array4)
		{
			entities.Add(CreateFrom(entityStruct, catalog));
		}
		return array2;
	}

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
			EntityStruct item = (EntityStruct)entity.CreateStruct();
			list.Add(item);
		}
		EntityStruct[] rawValues = list.ToArray();
		ActivationErrorRecordStruct[] array = catalog.ServiceApplicationProxy.BulkSwitchActiveOrValidate(ref rawValues, validate: true, null);
		ActivationError[] array2 = new ActivationError[array.Length];
		int num = 0;
		ActivationErrorRecordStruct[] array3 = array;
		foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array3)
		{
			array2[num] = ActivationError.CreateFrom(activationErrorRecordStruct);
			num++;
		}
		return array2;
	}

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
		MetadataObjectStruct mergedStruct = new EntityStruct();
		lobSystem.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, lobSystem.CreateStruct(), ref mergedStruct, settingId);
		lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((EntityStruct)mergedStruct, lobSystem.MetadataCatalog);
	}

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
		MetadataObjectStruct readStruct = new EntityStruct();
		lobSystem.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, (LobSystemStruct)lobSystem.CreateStruct(), ref readStruct);
		if (readStruct != null)
		{
			lobSystem.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			Entity entity = CreateFrom((EntityStruct)readStruct, lobSystem.MetadataCatalog);
			model?.AddEntity(entity);
			return entity;
		}
		return null;
	}

	internal static Entity CreateFrom(EntityStruct entityStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		return new Entity(entityStruct.Id, entityStruct.Name, entityStruct.Namespace, entityStruct.IsCached, entityStruct.Version.ToString(), entityStruct.Active, entityStruct.ObjectVersion, "", entityStruct.EstimatedInstanceCount, entityStruct.CacheUsage, entityStruct.LobSystemId, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new EntityStruct(this);
	}

	public static void DeleteAllVersions(string @namespace, string name, AdministrationMetadataCatalog catalog)
	{
		string wildcardedNamespace = Util.EscapeWildcards(@namespace);
		string wildcardedName = Util.EscapeWildcards(name);
		EntityCollection entities = catalog.GetEntities(wildcardedNamespace, wildcardedName, activeOnly: false);
		Entity entity = null;
		foreach (Entity item in entities)
		{
			if (!item.Active)
			{
				item.Delete();
			}
			else
			{
				entity = item;
			}
		}
		entity?.Delete();
	}
}
