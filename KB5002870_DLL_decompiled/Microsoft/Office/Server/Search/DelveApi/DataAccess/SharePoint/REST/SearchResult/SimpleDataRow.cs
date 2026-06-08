using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal sealed class SimpleDataRow
{
	[DataMember(Name = "Cells")]
	private JsonArrayWrapper<KeyValue> FieldsWrapper { get; set; }

	public KeyValue[] Fields => FieldsWrapper.Array;

	public override string ToString()
	{
		if (FieldsWrapper == null)
		{
			return "SimpleDataRow: Null FieldsWrapper";
		}
		KeyValue[] array = FieldsWrapper.Array;
		if (array == null)
		{
			return "SimpleDataRow: Null Array";
		}
		int num = array.Length;
		return string.Format(CultureInfo.InvariantCulture, "SimpleDataRow: {0} field{1}", new object[2]
		{
			num,
			(num == 1) ? string.Empty : "s"
		});
	}
}
