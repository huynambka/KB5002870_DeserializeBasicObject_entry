using System.Text;
using System.Web;

namespace Microsoft.SharePoint.FileSync;

internal class ChunkedFileAndOrDirRefQuery : SingleChunkQueryBase
{
	private string m_fileDirRefEq;

	private string m_fileRefEq;

	private string m_camlQuery;

	private bool m_foldersOnly;

	public string FileDirRefEquals
	{
		get
		{
			return m_fileDirRefEq;
		}
		set
		{
			m_camlQuery = null;
			m_fileDirRefEq = value;
		}
	}

	public string FileRefEquals
	{
		get
		{
			return m_fileRefEq;
		}
		set
		{
			m_camlQuery = null;
			m_fileRefEq = value;
		}
	}

	public override string Query
	{
		get
		{
			if (string.IsNullOrEmpty(m_camlQuery))
			{
				m_camlQuery = BuildQuery();
			}
			return m_camlQuery;
		}
	}

	public override SPQuery.SPQueryOpt QueryOpt => SPQuery.SPQueryOpt.FileRef;

	public ChunkedFileAndOrDirRefQuery(string fileDirRef, string fileRef, bool foldersOnly)
	{
		m_fileDirRefEq = fileDirRef;
		m_fileRefEq = fileRef;
		m_foldersOnly = foldersOnly;
	}

	protected string FormatValue(string value)
	{
		string s = value.TrimStart('/');
		return HttpUtility.HtmlEncode(s);
	}

	private string BuildQuery()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		bool flag = !string.IsNullOrEmpty(m_fileRefEq) && !string.IsNullOrEmpty(m_fileDirRefEq);
		if (m_foldersOnly)
		{
			stringBuilder.Append("<And>");
		}
		if (flag)
		{
			stringBuilder.Append("<Or>");
		}
		if (!string.IsNullOrEmpty(m_fileRefEq))
		{
			stringBuilder.AppendFormat("<{0}><FieldRef Name='{1}' /><Value Type='Text'>{2}</Value></{0}>", "Eq", "FileRef", "/" + FormatValue(m_fileRefEq));
		}
		if (!string.IsNullOrEmpty(m_fileDirRefEq))
		{
			stringBuilder.AppendFormat("<{0}><FieldRef Name='{1}' /><Value Type='Text'>{2}</Value></{0}>", "Eq", "FileDirRef", FormatValue(m_fileDirRefEq));
		}
		if (flag)
		{
			stringBuilder.Append("</Or>");
		}
		if (m_foldersOnly)
		{
			stringBuilder.Append("<Eq><FieldRef Name='FSObjType' /><Value Type='int'>1</Value></Eq>");
			stringBuilder.Append("</And>");
		}
		stringBuilder.Append("</Where>");
		stringBuilder.Append("<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>");
		return stringBuilder.ToString();
	}
}
