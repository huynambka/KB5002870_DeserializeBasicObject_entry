using System.Text;
using System.Web;

namespace Microsoft.SharePoint.FileSync;

internal abstract class ChunkedWhereBeginsWithQueryBase : SingleChunkQueryBase
{
	private string m_fieldRef;

	private string m_fieldType;

	private string m_value;

	protected abstract string OrderBy { get; }

	public override string Query => BuildWhereInListQuery();

	protected ChunkedWhereBeginsWithQueryBase(string fieldRef, string fieldType, string value)
	{
		m_fieldRef = fieldRef;
		m_fieldType = fieldType;
		m_value = value;
	}

	protected virtual string FormatValue(string value)
	{
		return HttpUtility.HtmlEncode(value);
	}

	private string BuildWhereInListQuery()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		stringBuilder.Append("<BeginsWith>");
		stringBuilder.AppendFormat("<FieldRef Name='{0}' />", m_fieldRef);
		stringBuilder.AppendFormat("<Value Type='{1}'>{0}</Value>", FormatValue(m_value), m_fieldType);
		stringBuilder.Append("</BeginsWith>");
		stringBuilder.Append("</Where>");
		stringBuilder.Append(OrderBy);
		return stringBuilder.ToString();
	}
}
