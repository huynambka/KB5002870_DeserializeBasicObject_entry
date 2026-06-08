using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType(typeof(FullTextSqlQueryProperties))]
[KnownType(typeof(KeywordQueryProperties))]
internal sealed class QueryPropertiesTemplate
{
	[DataMember(Name = "WhiteList")]
	private List<string> whitelist;

	[DataMember(Name = "QueryProperties")]
	private QueryProperties queryProperties;

	public List<string> Whitelist => whitelist;

	public QueryProperties QueryProperties => queryProperties;

	internal QueryPropertiesTemplate()
	{
	}

	public QueryPropertiesTemplate(IEnumerable<string> whitelist, QueryProperties properties)
	{
		this.whitelist = new List<string>(whitelist);
		queryProperties = properties;
	}

	public override string ToString()
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(QueryPropertiesTemplate));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, this);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}
}
