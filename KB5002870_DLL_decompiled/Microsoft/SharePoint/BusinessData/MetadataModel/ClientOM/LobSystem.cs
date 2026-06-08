using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "84EFF1C0-D351-441f-A57F-F73A0785CCEC")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class LobSystem : ILobSystem, IMetadataObject, ILobSystemStruct, IMetadataStruct
{
	private ILobSystem m_lobSystem;

	[ClientCallable]
	internal string Name => ((IMetadataStruct)m_lobSystem).Name;

	IMetadataCatalog ILobSystem.Catalog => m_lobSystem.Catalog;

	long IMetadataStruct.Id => ((IMetadataStruct)m_lobSystem).Id;

	bool IMetadataStruct.IsCached => ((IMetadataStruct)m_lobSystem).IsCached;

	string IMetadataStruct.Name => ((IMetadataStruct)m_lobSystem).Name;

	Type ILobSystemStruct.ConnectionManagerType => ((ILobSystemStruct)m_lobSystem).ConnectionManagerType;

	SystemType ILobSystemStruct.SystemType => ((ILobSystemStruct)m_lobSystem).SystemType;

	Type ILobSystemStruct.SystemUtilityType => ((ILobSystemStruct)m_lobSystem).SystemUtilityType;

	internal LobSystem(ILobSystem lobSystem)
	{
		m_lobSystem = lobSystem;
	}

	[ClientCallable]
	internal LobSystemInstanceCollection GetLobSystemInstances()
	{
		INamedLobSystemInstanceDictionary lobSystemInstances = m_lobSystem.GetLobSystemInstances();
		LobSystemInstanceCollection lobSystemInstanceCollection = new LobSystemInstanceCollection(((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)lobSystemInstances).Count);
		foreach (string key in ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances).Keys)
		{
			lobSystemInstanceCollection.Add((ILobSystemInstance)(object)new LobSystemInstance(((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances)[key]));
		}
		return lobSystemInstanceCollection;
	}

	INamespacedDataClassDictionaryDictionary ILobSystem.GetDataClasses()
	{
		return m_lobSystem.GetDataClasses();
	}

	INamespacedEntityDictionaryDictionary ILobSystem.GetEntities()
	{
		return m_lobSystem.GetEntities();
	}

	INamedLobSystemInstanceDictionary ILobSystem.GetLobSystemInstances()
	{
		return m_lobSystem.GetLobSystemInstances();
	}

	bool IMetadataObject.ContainsLocalizedDisplayName()
	{
		return ((IMetadataObject)m_lobSystem).ContainsLocalizedDisplayName();
	}

	string IMetadataObject.GetDefaultDisplayName()
	{
		return ((IMetadataObject)m_lobSystem).GetDefaultDisplayName();
	}

	string IMetadataObject.GetLocalizedDisplayName()
	{
		return ((IMetadataObject)m_lobSystem).GetLocalizedDisplayName();
	}

	ILocalizedNameDictionary IMetadataObject.GetLocalizedNames()
	{
		return ((IMetadataObject)m_lobSystem).GetLocalizedNames();
	}

	INamedPropertyDictionary IMetadataObject.GetProperties()
	{
		return ((IMetadataObject)m_lobSystem).GetProperties();
	}
}
