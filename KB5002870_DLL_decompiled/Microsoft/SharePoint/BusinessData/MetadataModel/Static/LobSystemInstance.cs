using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class LobSystemInstance : MetadataObject, ILobSystemInstance, IMetadataObject, IMetadataStruct
{
	internal const string LobSystemFieldName = "lobSystem";

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private LobSystem lobSystem;

	private uint lobSystemObjectCacheInvalidationStamp;

	private IDictionary<Thread, object> threadConnectionDictionary = new Dictionary<Thread, object>();

	public object CurrentConnection => LobSystemInstanceRuntime.Instance.GetCurrentConnection((ILobSystemInstance)(object)this, threadConnectionDictionary);

	internal static LobSystemInstance GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (LobSystemInstance)materializerFactory.CreateLobSystemInstanceMaterializer().GetById(metadataObjectId);
	}

	internal LobSystemInstance(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	public ILobSystem GetLobSystem()
	{
		ILobSystemMaterializer lobSystemMaterializer = base.MaterializerFactory.CreateLobSystemMaterializer();
		if (lobSystemObjectCacheInvalidationStamp != lobSystemMaterializer.ObjectCacheInvalidationStamp)
		{
			lobSystem = (LobSystem)lobSystemMaterializer.GetById(Convert.ToUInt32(lobSystem.Id, CultureInfo.InvariantCulture));
			lobSystemObjectCacheInvalidationStamp = lobSystemMaterializer.ObjectCacheInvalidationStamp;
		}
		return (ILobSystem)(object)lobSystem;
	}

	public INamespacedDataClassDictionaryDictionary GetDataClasses()
	{
		return GetLobSystem().GetDataClasses();
	}

	public INamespacedEntityDictionaryDictionary GetEntities()
	{
		return GetLobSystem().GetEntities();
	}

	public void OpenConnection()
	{
		LobSystemInstanceRuntime.Instance.OpenConnection((ILobSystemInstance)(object)this, threadConnectionDictionary);
	}

	public void AssociateConnection(object connection)
	{
		LobSystemInstanceRuntime.Instance.AssociateConnection((ILobSystemInstance)(object)this, threadConnectionDictionary, connection);
	}

	public void DisassociateConnection()
	{
		LobSystemInstanceRuntime.Instance.DisassociateConnection((ILobSystemInstance)(object)this, threadConnectionDictionary);
	}

	public void CloseConnection()
	{
		LobSystemInstanceRuntime.Instance.CloseConnection((ILobSystemInstance)(object)this, threadConnectionDictionary);
	}

	public void FlushConnections()
	{
		LobSystemInstanceRuntime.Instance.FlushConnections((ILobSystemInstance)(object)this, threadConnectionDictionary);
	}

	protected new void Initialize()
	{
		lobSystem = null;
		lobSystemObjectCacheInvalidationStamp = uint.MaxValue;
	}
}
