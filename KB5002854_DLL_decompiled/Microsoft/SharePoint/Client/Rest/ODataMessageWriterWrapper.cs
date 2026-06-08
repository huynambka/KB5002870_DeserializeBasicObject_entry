using System;
using System.Linq;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal class ODataMessageWriterWrapper : RESTfulODataMessageWriter
{
	private ODataMessageWriter m_writer;

	private ProxyContext m_proxyContext;

	public ODataMessageWriterWrapper(ODataMessageWriter writer, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		m_writer = writer;
		m_proxyContext = proxyContext;
	}

	internal override void WriteServiceDocument(RESTfulODataServiceDocument serviceDocument)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (serviceDocument == null)
		{
			throw new ArgumentNullException("serviceDocument");
		}
		ODataWorkspace val = new ODataWorkspace();
		if (serviceDocument.EntitySets != null)
		{
			val.Collections = serviceDocument.EntitySets.Select(delegate(RESTfulODataResourceInfo feed)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				ODataResourceCollectionInfo val2 = new ODataResourceCollectionInfo();
				val2.Name = feed.Name;
				val2.Url = feed.Url;
				return val2;
			});
		}
		m_writer.WriteServiceDocument(val);
	}
}
