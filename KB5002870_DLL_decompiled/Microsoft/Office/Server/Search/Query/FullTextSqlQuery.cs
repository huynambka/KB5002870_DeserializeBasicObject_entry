using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FullTextSqlQuery : Query
{
	internal FullTextSqlQueryProperties FullTextSqlQueryProperties => base.QueryProperties as FullTextSqlQueryProperties;

	public FullTextSqlQuery(SPSite site)
		: base(site)
	{
	}

	[Obsolete]
	public FullTextSqlQuery(string Application)
		: base(Application)
	{
	}

	public FullTextSqlQuery(ServerContext context)
		: base(context)
	{
	}

	public FullTextSqlQuery(SearchServiceApplicationProxy Proxy)
		: base(Proxy)
	{
	}

	internal FullTextSqlQuery(SearchServiceApplication Application)
		: base(Application)
	{
	}

	internal override void SerializeQuery(XmlTextWriter xmlWriter)
	{
		base.SerializeQuery(xmlWriter);
		xmlWriter.WriteAttributeString("KeywordType", bool.FalseString);
		xmlWriter.WriteAttributeString("QueryString", FullTextSqlQueryProperties.QueryText);
		xmlWriter.WriteEndElement();
	}

	internal override void DeserializeQuery(XmlTextReader xmlReader)
	{
		base.DeserializeQuery(xmlReader);
		FullTextSqlQueryProperties.QueryText = xmlReader.GetAttribute("QueryString");
		if (string.IsNullOrEmpty(FullTextSqlQueryProperties.QueryText))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "QueryString");
		}
	}

	internal override QueryProperties CreateQueryProperties()
	{
		return new FullTextSqlQueryProperties();
	}

	internal override ISearchQueryServiceApplication CreateQueryProxy(string Application)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return (ISearchQueryServiceApplication)new FullTextSqlQueryInternal(Application);
	}

	internal override void PreQueryExecute()
	{
		throw new NotSupportedException();
	}
}
