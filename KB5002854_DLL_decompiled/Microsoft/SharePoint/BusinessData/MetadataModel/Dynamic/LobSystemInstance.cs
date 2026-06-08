using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class LobSystemInstance : MetadataObject, ILobSystemInstance, IMetadataObject, IMetadataStruct, IParseContextLobSystemInstance, IParseContextMetadataObject
{
	private LobSystem lobSystem;

	private IMetadataCatalog metadataCatalog;

	private IDictionary<Thread, object> threadConnectionDictionary = new Dictionary<Thread, object>();

	public object CurrentConnection => LobSystemInstanceRuntime.Instance.GetCurrentConnection((ILobSystemInstance)(object)this, threadConnectionDictionary);

	internal IMetadataCatalog MetadataCatalog => metadataCatalog;

	internal LobSystemInstance(string name, IDynamicMetadataProvider provider, LobSystem lobSystem)
		: base(name, provider)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		this.lobSystem = lobSystem;
	}

	public ILobSystem GetLobSystem()
	{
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

	internal static LobSystemInstance ReadXml(XmlReader xmlReader, ParseContext parseContext, LobSystem lobSystem, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		LobSystemInstance lobSystemInstance = LobSystemInstanceParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
		{
			LobSystemInstance lobSystemInstance2 = new LobSystemInstance(name, null, lobSystem);
			lobSystemInstance2.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return lobSystemInstance2;
		}, delegate(LobSystemInstance lobSystemInstance2)
		{
			lobSystemInstance2.ReadResources(xmlReader, parseContext, packageContents);
		});
		lobSystemInstance.metadataCatalog = metadataCatalog;
		return lobSystemInstance;
	}

	internal static LobSystemInstance MergeXml(XmlReader xmlReader, ParseContext parseContext, LobSystem lobSystem, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		LobSystemInstance lobSystemInstance = LobSystemInstanceParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			ILobSystemInstance val = null;
			((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystem.GetLobSystemInstances()).TryGetValue(name, ref val);
			return (LobSystemInstance)(object)val;
		}, delegate(LobSystemInstance lobSystemInstance2)
		{
			lobSystemInstance2.ReadResources(xmlReader, parseContext, packageContents);
		});
		lobSystemInstance.metadataCatalog = metadataCatalog;
		return lobSystemInstance;
	}
}
