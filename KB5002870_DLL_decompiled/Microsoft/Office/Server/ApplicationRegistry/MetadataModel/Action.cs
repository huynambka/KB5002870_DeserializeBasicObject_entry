using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Action : MetadataObject
{
	internal const string EntityIdFieldName = "entityId";

	internal const string PositionFieldName = "position";

	internal const string IsOpenedInNewWindowFieldName = "isOpenedInNewWindow";

	internal const string UrlFieldName = "url";

	internal const string ImageUrlFieldName = "imageUrl";

	private static IActionMaterializer actionMaterializer = MaterializerFactory.CreateActionMaterializer();

	private static IActionParameterMaterializer actionParameterMaterializer = MaterializerFactory.CreateActionParameterMaterializer();

	private static IEntityMaterializer entityMaterializer = MaterializerFactory.CreateEntityMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint entityId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte position;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isOpenedInNewWindow;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string url;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string imageUrl;

	private uint[] actionParameterIds;

	private uint actionParameterCacheInvalidationStamp;

	public byte Position => position;

	public bool IsOpenedInNewWindow => isOpenedInNewWindow;

	public string Url => url;

	public string ImageUrl => imageUrl;

	internal Action()
	{
		Initialize();
	}

	public Entity GetEntity()
	{
		return (Entity)entityMaterializer.GetById(entityId);
	}

	public static Action GetById(uint metadataObjectId)
	{
		return (Action)actionMaterializer.GetById(metadataObjectId);
	}

	public NamedActionParameterDictionary GetActionParameters()
	{
		PortalLog.EnterFunctionTag(925986674u, ULSCat.msoulscat_SPS_BusinessData, "Action.NamedActionParameterDictionary");
		if (actionParameterIds == null || actionParameterCacheInvalidationStamp != actionParameterMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (actionParameterIds == null || actionParameterCacheInvalidationStamp != actionParameterMaterializer.CacheInvalidationStamp)
				{
					actionParameterIds = actionParameterMaterializer.GetActionParameterIdsForAction(base.Id);
					actionParameterCacheInvalidationStamp = actionParameterMaterializer.CacheInvalidationStamp;
				}
			}
		}
		NamedActionParameterDictionary namedActionParameterDictionary = actionParameterMaterializer.GetNamedActionParameterDictionary(actionParameterIds);
		PortalLog.LeaveFunctionTag(925986675u, ULSCat.msoulscat_SPS_BusinessData, "Action.NamedActionParameterDictionary");
		return namedActionParameterDictionary;
	}

	public string GetParameterizedUrl(object[] identifierValues)
	{
		NamedActionParameterDictionary actionParameters = GetActionParameters();
		if (actionParameters.Count > 0)
		{
			if (identifierValues == null)
			{
				throw new ArgumentNullException("identifierValues");
			}
			Entity entity = GetEntity();
			object[] array = new object[actionParameters.Count];
			View specificFinderView = entity.GetSpecificFinderView();
			foreach (Field field in specificFinderView.Fields)
			{
				TypeDescriptor typeDescriptor = field.TypeDescriptor;
				if (actionParameters.ContainsKey(typeDescriptor.Name) && typeDescriptor.IsIdentifierSet)
				{
					object obj = identifierValues[typeDescriptor.GetIdentifier().OrdinalNumber];
					if (obj != null)
					{
						array[actionParameters[typeDescriptor.Name].Index] = HttpUtility.UrlEncode(obj.ToString());
						actionParameters.Remove(typeDescriptor.Name);
					}
				}
				else
				{
					if (!typeDescriptor.ContainsIdentifier)
					{
						continue;
					}
					TypeDescriptorCollection typeDescriptorsWithIdentifiers = typeDescriptor.GetTypeDescriptorsWithIdentifiers();
					foreach (TypeDescriptor item in typeDescriptorsWithIdentifiers)
					{
						if (item.GetIdentifier().GetEntity().Id == entity.Id && actionParameters.ContainsKey(item.Name))
						{
							object obj2 = identifierValues[item.GetIdentifier().OrdinalNumber];
							if (obj2 != null)
							{
								array[actionParameters[item.Name].Index] = HttpUtility.UrlEncode(obj2.ToString());
								actionParameters.Remove(item.Name);
							}
						}
					}
				}
			}
			if (actionParameters.Count == 0)
			{
				return string.Format(CultureInfo.InvariantCulture, Url, array);
			}
			NamedLobSystemInstanceDictionary lobSystemInstances = entity.GetLobSystem().GetLobSystemInstances();
			LobSystemInstance lobSystemInstance = null;
			using (Dictionary<string, LobSystemInstance>.ValueCollection.Enumerator enumerator3 = lobSystemInstances.Values.GetEnumerator())
			{
				if (enumerator3.MoveNext())
				{
					LobSystemInstance current3 = enumerator3.Current;
					lobSystemInstance = current3;
				}
			}
			IEntityInstance entityInstance = entity.FindSpecific(identifierValues, lobSystemInstance);
			return entityInstance.GetActionUrl(this);
		}
		return Url;
	}

	protected new void Initialize()
	{
		entityId = 0u;
		position = 0;
		isOpenedInNewWindow = false;
		url = "";
		imageUrl = "";
		actionParameterIds = null;
		actionParameterCacheInvalidationStamp = uint.MaxValue;
	}
}
