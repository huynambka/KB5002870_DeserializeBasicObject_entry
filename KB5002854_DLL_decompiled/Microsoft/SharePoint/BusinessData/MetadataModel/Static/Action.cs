using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class Action : MetadataObject, IAction, IMetadataObject, IMetadataStruct
{
	internal const string EntityFieldName = "entity";

	internal const string PositionFieldName = "position";

	internal const string IsOpenedInNewWindowFieldName = "isOpenedInNewWindow";

	internal const string UrlFieldName = "url";

	internal const string ImageUrlFieldName = "imageUrl";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Entity entity;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte position;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isOpenedInNewWindow;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string url;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string imageUrl;

	private NamedActionParameterDictionary actionParameters;

	private uint actionParameterRelationshipCacheInvalidationStamp;

	private uint actionParameterObjectCacheInvalidationStamp;

	private uint entityObjectCacheInvalidationStamp;

	public byte Position => position;

	public bool IsOpenedInNewWindow => isOpenedInNewWindow;

	public string Url => url;

	public string ImageUrl => imageUrl;

	internal Action(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	public IDataClass GetDataClass()
	{
		IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
		if (entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
				{
					entity = (Entity)entityMaterializer.GetById(Convert.ToUInt32(entity.Id, CultureInfo.InvariantCulture));
					entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IDataClass)(object)entity;
	}

	internal static Action GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (Action)materializerFactory.CreateActionMaterializer().GetById(metadataObjectId);
	}

	public INamedActionParameterDictionary GetActionParameters()
	{
		uint[] array = null;
		IActionParameterMaterializer actionParameterMaterializer = base.MaterializerFactory.CreateActionParameterMaterializer();
		if (actionParameters == null || actionParameterRelationshipCacheInvalidationStamp != actionParameterMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (actionParameters == null || actionParameterRelationshipCacheInvalidationStamp != actionParameterMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = actionParameterMaterializer.GetActionParameterIdsForAction((uint)base.Id);
					actionParameterRelationshipCacheInvalidationStamp = actionParameterMaterializer.RelationshipCacheInvalidationStamp;
					actionParameters = null;
				}
			}
		}
		if (actionParameters == null || actionParameterObjectCacheInvalidationStamp != actionParameterMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (actionParameters == null || actionParameterObjectCacheInvalidationStamp != actionParameterMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = actionParameterMaterializer.GetActionParameterIdsForAction((uint)base.Id);
					}
					actionParameters = actionParameterMaterializer.GetNamedActionParameterDictionary(array);
					actionParameterObjectCacheInvalidationStamp = actionParameterMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedActionParameterDictionary)(object)actionParameters;
	}

	public string GetParameterizedUrl(IInstance instance)
	{
		INamedActionParameterDictionary val = GetActionParameters();
		if (((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)val).Count > 0)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return instance.GetActionUrl((IAction)(object)this);
		}
		return Url;
	}

	protected new void Initialize()
	{
		entity = null;
		position = 0;
		isOpenedInNewWindow = false;
		url = "";
		imageUrl = "";
		actionParameters = null;
		actionParameterRelationshipCacheInvalidationStamp = uint.MaxValue;
		actionParameterObjectCacheInvalidationStamp = uint.MaxValue;
		entityObjectCacheInvalidationStamp = uint.MaxValue;
	}

	private static void RemoveFromReadOnlyDictionary(ref INamedActionParameterDictionary actionParameters, string name)
	{
		NamedActionParameterDictionary namedActionParameterDictionary = new NamedActionParameterDictionary(((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count);
		foreach (KeyValuePair<string, IActionParameter> item in (IEnumerable<KeyValuePair<string, IActionParameter>>)actionParameters)
		{
			if (!item.Key.Equals(name))
			{
				namedActionParameterDictionary.Set(item.Key, item.Value);
			}
		}
		actionParameters = (INamedActionParameterDictionary)(object)namedActionParameterDictionary;
	}

	public bool DoesWorkWith(IView view)
	{
		return DataClassRuntime.Instance.DoesActionWorkWithView((IAction)(object)this, view);
	}
}
