using System.IO;
using System.Xml.Serialization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class CacheableEntityInstanceChangeLink : EntityInstanceChangeLink, ICacheableItemChangeInfo, IItemChangeInfo, IInfo
{
	internal CacheableEntityInstanceChangeLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer, bool IsDeleted)
		: base(entityInstance, methodInstance, namingContainer, IsDeleted)
	{
	}

	internal CacheableEntityInstanceChangeLink(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer)
		: base(entityInstance, methodInstance, namingContainer)
	{
	}

	public void SerializeItem(Stream output)
	{
		Util.EnsureNotNull("output", output);
		EntityInstanceContent content = new EntityInstanceContent(entityInstance, methodInstance, namingContainer);
		SerializedEntityInstance o = new SerializedEntityInstance(content);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializedEntityInstance));
		try
		{
			xmlSerializer.Serialize(output, o);
		}
		catch
		{
			ULS.SendTraceTag(1718446390u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Could not serialize changed entity instance with id : " + ((object)entityInstance.GetIdentity()).ToString());
		}
	}
}
