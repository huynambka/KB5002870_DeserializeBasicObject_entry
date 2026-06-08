using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class FullTextSqlQueryProperties : QueryProperties
{
	internal override int QueryTextMaxLength => 4096;

	internal override PropertyBag BuildBag()
	{
		return new PropertyBag<FullTextSqlQueryProperties>(this);
	}

	public override object Clone()
	{
		FullTextSqlQueryProperties fullTextSqlQueryProperties = new FullTextSqlQueryProperties();
		InternalClone(fullTextSqlQueryProperties);
		return fullTextSqlQueryProperties;
	}
}
