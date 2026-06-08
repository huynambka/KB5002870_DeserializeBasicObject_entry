using System.IO;
using System.Xml.Serialization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class CacheableEntityInstanceLink : EntityInstanceLink, ICacheableItemInfo, IItemInfo, IInfo
{
	internal CacheableEntityInstanceLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer, IEntityInstance parentEntityInstance, bool useChangeLog)
		: base(entityInstance, methodInstance, namingContainer, parentEntityInstance, useChangeLog)
	{
	}

	internal CacheableEntityInstanceLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer, IEntityInstance parentEntityInstance)
		: base(entityInstance, methodInstance, namingContainer, parentEntityInstance)
	{
	}

	public void SerializeItem(Stream output)
	{
		Util.EnsureNotNull("output", output);
		SerializedEntityInstance o = new SerializedEntityInstance(content);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializedEntityInstance));
		try
		{
			xmlSerializer.Serialize(output, o);
		}
		catch
		{
			ULS.SendTraceTag(1718446391u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Could not serialize entity instance with id : " + ((object)entityInstance.GetIdentity()).ToString());
		}
	}
}
