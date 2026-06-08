using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.SharePoint.FileSync;

internal abstract class ChunkedWhereInQueryBase : IChunkableQuery
{
	private string m_fieldRef;

	private string m_fieldType;

	private List<object> m_values;

	public int ChunkSize { get; set; }

	protected abstract string OrderBy { get; }

	public abstract SPQuery.SPQueryOpt QueryOpt { get; }

	public IEnumerable<string> ChunkedQuery => GetQueryChunks();

	public string Query => BuildWhereInListQuery(m_values);

	public SPFolder Folder => null;

	protected ChunkedWhereInQueryBase(string fieldRef, string fieldType, IEnumerable values)
	{
		m_fieldRef = fieldRef;
		m_fieldType = fieldType;
		m_values = new List<object>(values.Cast<object>());
		ChunkSize = 15;
	}

	protected virtual string FormatValue(object value)
	{
		return value.ToString();
	}

	private IEnumerable<string> GetQueryChunks()
	{
		for (int cursor = 0; cursor < m_values.Count(); cursor += ChunkSize)
		{
			IList<object> values = m_values.Skip(cursor).Take(ChunkSize).ToList();
			yield return BuildWhereInListQuery(values);
		}
	}

	private string BuildWhereInListQuery(IList<object> values)
	{
		if (values.Count == 0)
		{
			throw new ClientSyncInternalServerErrorException("BuildWhereInListQuery must have at least one item.");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		stringBuilder.Append("<In>");
		stringBuilder.AppendFormat("<FieldRef Name='{0}' />", m_fieldRef);
		stringBuilder.Append("<Values>");
		foreach (object value in values)
		{
			stringBuilder.AppendFormat("<Value Type='{1}'>{0}</Value>", FormatValue(value), m_fieldType);
		}
		stringBuilder.Append("</Values>");
		stringBuilder.Append("</In>");
		stringBuilder.Append("</Where>");
		stringBuilder.Append(OrderBy);
		return stringBuilder.ToString();
	}
}
