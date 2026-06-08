using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Data;

internal class SPSqlCommand : IDisposable
{
	public const int ParameterLimit = 2000;

	private bool m_bRpcSyntax;

	private SqlCommand m_command;

	private SPChunkedStringBuffer m_sbQuery;

	private SqlParameter m_paramReturn;

	private bool m_Disposed;

	private static char[] s_HexDigits = new char[16]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'A', 'B', 'C', 'D', 'E', 'F'
	};

	public string CommandText
	{
		get
		{
			return m_command.CommandText;
		}
		set
		{
			m_command.CommandText = value;
		}
	}

	public SqlParameterCollection Parameters => m_command.Parameters;

	public int CommandTimeout
	{
		get
		{
			return m_command.CommandTimeout;
		}
		set
		{
			m_command.CommandTimeout = value;
		}
	}

	public int ReturnValue
	{
		get
		{
			if (m_bRpcSyntax)
			{
				if (m_paramReturn == null)
				{
					StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
					ULS.SendTraceTag(1832349031u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlCommand.ReturnValue: m_paramReturn is null. Stack trace: {0}", stackTrace.ToString());
				}
				return (int)m_paramReturn.Value;
			}
			return 0;
		}
	}

	public SqlParameter ReturnValueParam
	{
		get
		{
			if (m_bRpcSyntax)
			{
				return m_paramReturn;
			}
			return null;
		}
	}

	private SqlCommand SqlCommand
	{
		get
		{
			string commandText = m_sbQuery.ToString();
			m_command.CommandText = commandText;
			return m_command;
		}
	}

	public SPSqlCommand()
	{
		m_command = new SqlCommand();
		m_sbQuery = new SPChunkedStringBuffer(256);
	}

	public void Dispose()
	{
		if (!m_Disposed)
		{
			if (m_command != null)
			{
				m_command.Dispose();
				m_command = null;
			}
			if (m_sbQuery != null)
			{
				m_sbQuery.Dispose();
				m_sbQuery = null;
			}
			m_Disposed = true;
		}
	}

	public bool IsEmpty()
	{
		return m_sbQuery.Length == 0;
	}

	public void SetStoredProcedure(string strProc)
	{
		m_sbQuery.Clear();
		m_sbQuery.Append(strProc);
		m_command.CommandType = CommandType.StoredProcedure;
		if (m_paramReturn == null)
		{
			m_paramReturn = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
			m_paramReturn.Direction = ParameterDirection.ReturnValue;
			m_command.Parameters.Add(m_paramReturn);
		}
		m_bRpcSyntax = true;
	}

	internal string GetQuery()
	{
		if (m_sbQuery != null)
		{
			return m_sbQuery.ToString();
		}
		return string.Empty;
	}

	public void SetQuery(string strQuery)
	{
		m_sbQuery.Clear();
		m_sbQuery.Append(strQuery);
		m_command.CommandType = CommandType.Text;
		m_bRpcSyntax = false;
	}

	public void AppendQuery(string strQuery)
	{
		m_sbQuery.Append(strQuery);
	}

	public void AppendNULL()
	{
		AppendNULL(bAddComma: false);
	}

	public void AppendNULL(bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			m_sbQuery.Append("NULL");
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendBinary(byte[] ptr)
	{
		AppendBinary(ptr, bAddComma: false);
	}

	public void AppendBinary(byte[] bytes, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			m_sbQuery.Append("0x");
			for (int i = 0; i < bytes.Length; i = checked(i + 1))
			{
				m_sbQuery.Append(s_HexDigits[bytes[i] / 16]);
				m_sbQuery.Append(s_HexDigits[bytes[i] & 0xF]);
			}
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendDouble(double d)
	{
		AppendDouble(d, bAddComma: false);
	}

	public void AppendDouble(double d, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			m_sbQuery.Append(d.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendGuid(Guid guid)
	{
		AppendGuid(guid, bAddComma: false);
	}

	public void AppendGuid(Guid guid, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			m_sbQuery.Append('\'');
			m_sbQuery.Append(guid.ToString("D"));
			m_sbQuery.Append('\'');
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendGuid(Guid guid, bool bAddComma, bool bAddNULLIfEmpty)
	{
		if (bAddNULLIfEmpty && guid == Guid.Empty)
		{
			AppendNULL(bAddComma);
		}
		else
		{
			AppendGuid(guid, bAddComma);
		}
	}

	public void AppendInt(int i)
	{
		AppendInt(i, bAddComma: false);
	}

	public void AppendInt(int i, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			m_sbQuery.Append(i.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendInt(int i, bool bAddComma, bool bAddNULLIfZero, bool bAddNULLIfNegative)
	{
		if ((bAddNULLIfZero && i == 0) || (bAddNULLIfNegative && i < 0))
		{
			AppendNULL(bAddComma);
		}
		else
		{
			AppendInt(i, bAddComma);
		}
	}

	public void AppendInt64(long i)
	{
		AppendInt64(i, bAddComma: false);
	}

	public void AppendInt64(long i, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			m_sbQuery.Append(i.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendByte(byte b, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			m_sbQuery.Append(b.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendBoolean(bool b)
	{
		AppendBoolean(b, bAddComma: false);
	}

	public void AppendBoolean(bool b, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			if (b)
			{
				m_sbQuery.Append('1');
			}
			else
			{
				m_sbQuery.Append('0');
			}
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendLiteral(string str)
	{
		AppendLiteral(str, bAddComma: false);
	}

	public void AppendLiteral(string str, bool bAddComma)
	{
		if (!m_bRpcSyntax)
		{
			if (str == null)
			{
				AppendNULL();
			}
			else
			{
				m_sbQuery.Append("N'");
				AppendSqlEscaped(m_sbQuery, str);
				m_sbQuery.Append('\'');
			}
			if (bAddComma)
			{
				m_sbQuery.Append(',');
			}
		}
	}

	public void AppendLiteral(string str, bool bAddComma, bool bAddNULLIfEmpty)
	{
		if (bAddNULLIfEmpty && string.IsNullOrEmpty(str))
		{
			AppendNULL(bAddComma);
		}
		else
		{
			AppendLiteral(str, bAddComma);
		}
	}

	internal void AppendQuotedIdentifier(string str)
	{
		AppendSqlEscaped(m_sbQuery, SqlSession.QuoteIdentifier(str));
	}

	public void AppendLiteralForLike(string str, bool bAddStartQuote, bool bAddEndQuote)
	{
		if (!m_bRpcSyntax && str != null)
		{
			if (bAddStartQuote)
			{
				m_sbQuery.Append("N'");
			}
			AppendSqlEscapedForLike(m_sbQuery, str);
			if (bAddEndQuote)
			{
				m_sbQuery.Append('\'');
			}
		}
	}

	public void AppendExecCommand(string procName, params object[] args)
	{
		m_sbQuery.Append(" EXEC ");
		m_sbQuery.Append(procName);
		m_sbQuery.Append(" ");
		int num = args.Length;
		checked
		{
			for (int i = 0; i < num; i++)
			{
				object obj = args[i];
				bool bAddComma = ((i + 1 < num) ? true : false);
				if (obj is string)
				{
					AppendLiteral((string)obj, bAddComma);
				}
				else if (obj is Guid)
				{
					AppendGuid((Guid)obj, bAddComma);
				}
				else if (obj is byte[])
				{
					AppendBinary((byte[])obj, bAddComma);
				}
				else if (obj is bool)
				{
					AppendBoolean((bool)obj, bAddComma);
				}
				else if (obj is byte)
				{
					AppendByte((byte)obj, bAddComma);
				}
				else if (obj is int)
				{
					AppendInt((int)obj, bAddComma);
				}
				else if (obj is long)
				{
					AppendInt64((long)obj, bAddComma);
				}
				else if (obj is double)
				{
					AppendDouble((double)obj, bAddComma);
				}
			}
			m_sbQuery.Append(" ");
		}
	}

	public static void AppendSqlEscaped(SPChunkedStringBuffer sb, string wz)
	{
		for (int i = 0; i < wz.Length; i = checked(i + 1))
		{
			if ('\'' == wz[i])
			{
				sb.Append("''");
			}
			else
			{
				sb.Append(wz[i]);
			}
		}
	}

	public static void AppendSqlEscapedForLike(SPChunkedStringBuffer sb, string wz)
	{
		foreach (char c in wz)
		{
			switch (c)
			{
			case '%':
			case '[':
			case '_':
				sb.Append('[');
				sb.Append(c);
				sb.Append(']');
				break;
			case '\'':
				sb.Append("''");
				break;
			default:
				sb.Append(c);
				break;
			}
		}
	}

	public static implicit operator SqlCommand(SPSqlCommand cmd)
	{
		return cmd.SqlCommand;
	}
}
