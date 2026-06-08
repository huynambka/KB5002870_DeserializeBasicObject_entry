using System;
using System.Linq;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal class ODataWriterWrapper : RESTfulODataWriter
{
	private ODataWriter m_writer;

	private ProxyContext m_proxyContext;

	internal override object UnderlyingODataWriter => m_writer;

	public ODataWriterWrapper(ODataWriter writer, ProxyContext proxyContext)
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

	internal override void Flush()
	{
		m_writer.Flush();
	}

	internal override void WriteEnd()
	{
		m_writer.WriteEnd();
	}

	internal override void WriteStart(RESTfulODataEntry entry)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		ODataEntry val = new ODataEntry();
		if (entry.Id != null)
		{
			val.Id = entry.Id.OriginalString;
		}
		val.ETag = entry.ETag;
		val.EditLink = entry.EditLink;
		val.TypeName = entry.TypeName;
		if (ODataMetadataHelper.ShouldAddTypeNameAnnotation(m_proxyContext.MetadataLevel))
		{
			SerializationTypeNameAnnotation val2 = new SerializationTypeNameAnnotation();
			val2.TypeName = entry.TypeName;
			((ODataAnnotatable)val).SetAnnotation<SerializationTypeNameAnnotation>(val2);
		}
		if (entry.Properties != null)
		{
			val.Properties = entry.Properties.Select(delegate(RESTfulODataProperty p)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected O, but got Unknown
				ODataProperty val4 = new ODataProperty();
				val4.Name = p.Name;
				val4.Value = ODataSerializeUtility.ToODataValue(p.Value, m_proxyContext);
				return val4;
			});
		}
		if (entry.SerializationInfo != null)
		{
			ODataFeedAndEntrySerializationInfo val3 = new ODataFeedAndEntrySerializationInfo();
			val3.EntitySetElementTypeName = entry.SerializationInfo.NavigationSourceEntityTypeName;
			val3.EntitySetName = entry.SerializationInfo.NavigationSourceName;
			val3.ExpectedTypeName = entry.SerializationInfo.ExpectedTypeName;
			ODataObjectModelExtensions.SetSerializationInfo(val, val3);
		}
		m_writer.WriteStart(val);
	}

	internal override void WriteStart(RESTfulODataFeed feed)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		ODataFeed val = new ODataFeed();
		if (feed.Id != null)
		{
			val.Id = feed.Id.OriginalString;
		}
		if (feed.NextPageLink != null)
		{
			val.NextPageLink = feed.NextPageLink;
		}
		val.Count = feed.Count;
		if (feed.SerializationInfo != null)
		{
			ODataFeedAndEntrySerializationInfo val2 = new ODataFeedAndEntrySerializationInfo();
			val2.EntitySetElementTypeName = feed.SerializationInfo.NavigationSourceEntityTypeName;
			val2.EntitySetName = feed.SerializationInfo.NavigationSourceName;
			val2.ExpectedTypeName = feed.SerializationInfo.ExpectedTypeName;
			ODataObjectModelExtensions.SetSerializationInfo(val, val2);
		}
		m_writer.WriteStart(val);
	}

	internal override void WriteStart(RESTfulODataNavigationLink navigationLink)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ODataNavigationLink val = new ODataNavigationLink();
		val.Name = navigationLink.Name;
		val.IsCollection = navigationLink.IsCollection;
		val.Url = navigationLink.Url;
		if (ODataMetadataHelper.IsJsonLight(m_proxyContext.MetadataLevel))
		{
			val.AssociationLinkUrl = null;
		}
		m_writer.WriteStart(val);
	}
}
