using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Batch;
using System.Web.OData.Extensions;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataEntityReferenceLinkDeserializer : ODataDeserializer
{
	public ODataEntityReferenceLinkDeserializer()
		: base((ODataPayloadKind)3)
	{
	}

	public override object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		if (messageReader == null)
		{
			throw Error.ArgumentNull("messageReader");
		}
		if (readContext == null)
		{
			throw Error.ArgumentNull("readContext");
		}
		ODataEntityReferenceLink val = messageReader.ReadEntityReferenceLink();
		if (val != null)
		{
			return ResolveContentId(val.Url, readContext);
		}
		return null;
	}

	private static Uri ResolveContentId(Uri uri, ODataDeserializerContext readContext)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (uri != null)
		{
			IDictionary<string, string> oDataContentIdMapping = readContext.Request.GetODataContentIdMapping();
			if (oDataContentIdMapping != null)
			{
				UrlHelper urlHelper = (UrlHelper)(((object)HttpRequestMessageExtensions.GetUrlHelper(readContext.Request)) ?? ((object)new UrlHelper(readContext.Request)));
				Uri uri2 = new Uri(urlHelper.CreateODataLink());
				string url = (uri.IsAbsoluteUri ? uri2.MakeRelativeUri(uri).OriginalString : uri.OriginalString);
				string uriString = ContentIdHelpers.ResolveContentId(url, oDataContentIdMapping);
				Uri uri3 = new Uri(uriString, UriKind.RelativeOrAbsolute);
				if (!uri3.IsAbsoluteUri)
				{
					uri3 = new Uri(uri2, uri);
				}
				return uri3;
			}
		}
		return uri;
	}
}
