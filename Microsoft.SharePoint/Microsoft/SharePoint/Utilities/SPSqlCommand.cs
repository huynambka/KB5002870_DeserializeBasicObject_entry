using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002703 RID: 9987
	internal class SPSqlCommand : IDisposable
	{
		// Token: 0x060180EE RID: 98542 RVA: 0x0091954C File Offset: 0x0091774C
		public SPSqlCommand()
		{
			this.m_command = new SqlCommand();
			this.m_sbQuery = new SPChunkedStringBuffer(256);
		}

		// Token: 0x17007418 RID: 29720
		// (get) Token: 0x060180EF RID: 98543 RVA: 0x0091956F File Offset: 0x0091776F
		// (set) Token: 0x060180F0 RID: 98544 RVA: 0x0091957C File Offset: 0x0091777C
		public string CommandText
		{
			get
			{
				return this.m_command.CommandText;
			}
			set
			{
				this.m_command.CommandText = value;
			}
		}

		// Token: 0x17007419 RID: 29721
		// (get) Token: 0x060180F1 RID: 98545 RVA: 0x0091958A File Offset: 0x0091778A
		public SqlParameterCollection Parameters
		{
			get
			{
				return this.m_command.Parameters;
			}
		}

		// Token: 0x060180F2 RID: 98546 RVA: 0x00919598 File Offset: 0x00917798
		public void Dispose()
		{
			if (this.m_Disposed)
			{
				return;
			}
			if (this.m_command != null)
			{
				this.m_command.Dispose();
				this.m_command = null;
			}
			if (this.m_sbQuery != null)
			{
				this.m_sbQuery.Dispose();
				this.m_sbQuery = null;
			}
			this.m_Disposed = true;
		}

		// Token: 0x060180F3 RID: 98547 RVA: 0x009195E9 File Offset: 0x009177E9
		public bool IsEmpty()
		{
			return this.m_sbQuery.Length == 0;
		}

		// Token: 0x1700741A RID: 29722
		// (get) Token: 0x060180F4 RID: 98548 RVA: 0x009195F9 File Offset: 0x009177F9
		// (set) Token: 0x060180F5 RID: 98549 RVA: 0x00919606 File Offset: 0x00917806
		public int CommandTimeout
		{
			get
			{
				return this.m_command.CommandTimeout;
			}
			set
			{
				this.m_command.CommandTimeout = value;
			}
		}

		// Token: 0x060180F6 RID: 98550 RVA: 0x00919614 File Offset: 0x00917814
		public void SetStoredProcedure(string strProc)
		{
			this.m_sbQuery.Clear();
			this.m_sbQuery.Append(strProc);
			this.m_command.CommandType = CommandType.StoredProcedure;
			if (this.m_paramReturn == null)
			{
				this.m_paramReturn = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
				this.m_paramReturn.Direction = ParameterDirection.ReturnValue;
				this.m_command.Parameters.Add(this.m_paramReturn);
			}
			this.m_bRpcSyntax = true;
		}

		// Token: 0x060180F7 RID: 98551 RVA: 0x00919687 File Offset: 0x00917887
		internal string GetQuery()
		{
			if (this.m_sbQuery != null)
			{
				return this.m_sbQuery.ToString();
			}
			return string.Empty;
		}

		// Token: 0x060180F8 RID: 98552 RVA: 0x009196A2 File Offset: 0x009178A2
		public void SetQuery(string strQuery)
		{
			this.m_sbQuery.Clear();
			this.m_sbQuery.Append(strQuery);
			this.m_command.CommandType = CommandType.Text;
			this.m_bRpcSyntax = false;
		}

		// Token: 0x060180F9 RID: 98553 RVA: 0x009196CE File Offset: 0x009178CE
		public void AppendQuery(string strQuery)
		{
			this.m_sbQuery.Append(strQuery);
		}

		// Token: 0x060180FA RID: 98554 RVA: 0x009196DC File Offset: 0x009178DC
		public void AppendNULL()
		{
			this.AppendNULL(false);
		}

		// Token: 0x060180FB RID: 98555 RVA: 0x009196E5 File Offset: 0x009178E5
		public void AppendNULL(bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			this.m_sbQuery.Append("NULL");
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x060180FC RID: 98556 RVA: 0x00919710 File Offset: 0x00917910
		public void AppendBinary(byte[] ptr)
		{
			this.AppendBinary(ptr, false);
		}

		// Token: 0x060180FD RID: 98557 RVA: 0x0091971C File Offset: 0x0091791C
		public void AppendBinary(byte[] bytes, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			this.m_sbQuery.Append("0x");
			for (int i = 0; i < bytes.Length; i++)
			{
				this.m_sbQuery.Append(SPSqlCommand.s_HexDigits[(int)(bytes[i] / 16)]);
				this.m_sbQuery.Append(SPSqlCommand.s_HexDigits[(int)(bytes[i] & 15)]);
			}
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x060180FE RID: 98558 RVA: 0x0091978E File Offset: 0x0091798E
		public void AppendDouble(double d)
		{
			this.AppendDouble(d, false);
		}

		// Token: 0x060180FF RID: 98559 RVA: 0x00919798 File Offset: 0x00917998
		public void AppendDouble(double d, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			this.m_sbQuery.Append(d.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x06018100 RID: 98560 RVA: 0x009197CA File Offset: 0x009179CA
		public void AppendGuid(Guid guid)
		{
			this.AppendGuid(guid, false);
		}

		// Token: 0x06018101 RID: 98561 RVA: 0x009197D4 File Offset: 0x009179D4
		public void AppendGuid(Guid guid, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			this.m_sbQuery.Append('\'');
			this.m_sbQuery.Append(guid.ToString("D"));
			this.m_sbQuery.Append('\'');
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x06018102 RID: 98562 RVA: 0x0091982B File Offset: 0x00917A2B
		public void AppendGuid(Guid guid, bool bAddComma, bool bAddNULLIfEmpty)
		{
			if (bAddNULLIfEmpty && guid == Guid.Empty)
			{
				this.AppendNULL(bAddComma);
				return;
			}
			this.AppendGuid(guid, bAddComma);
		}

		// Token: 0x06018103 RID: 98563 RVA: 0x0091984D File Offset: 0x00917A4D
		public void AppendInt(int i)
		{
			this.AppendInt(i, false);
		}

		// Token: 0x06018104 RID: 98564 RVA: 0x00919857 File Offset: 0x00917A57
		public void AppendInt(int i, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			this.m_sbQuery.Append(i.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x06018105 RID: 98565 RVA: 0x00919889 File Offset: 0x00917A89
		public void AppendInt(int i, bool bAddComma, bool bAddNULLIfZero, bool bAddNULLIfNegative)
		{
			if ((bAddNULLIfZero && i == 0) || (bAddNULLIfNegative && i < 0))
			{
				this.AppendNULL(bAddComma);
				return;
			}
			this.AppendInt(i, bAddComma);
		}

		// Token: 0x06018106 RID: 98566 RVA: 0x009198A9 File Offset: 0x00917AA9
		public void AppendInt64(long i)
		{
			this.AppendInt64(i, false);
		}

		// Token: 0x06018107 RID: 98567 RVA: 0x009198B3 File Offset: 0x00917AB3
		public void AppendInt64(long i, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			this.m_sbQuery.Append(i.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x06018108 RID: 98568 RVA: 0x009198E5 File Offset: 0x00917AE5
		public void AppendByte(byte b, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			this.m_sbQuery.Append(b.ToString(NumberFormatInfo.InvariantInfo));
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x06018109 RID: 98569 RVA: 0x00919917 File Offset: 0x00917B17
		public void AppendBoolean(bool b)
		{
			this.AppendBoolean(b, false);
		}

		// Token: 0x0601810A RID: 98570 RVA: 0x00919921 File Offset: 0x00917B21
		public void AppendBoolean(bool b, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			if (b)
			{
				this.m_sbQuery.Append('1');
			}
			else
			{
				this.m_sbQuery.Append('0');
			}
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x0601810B RID: 98571 RVA: 0x0091995B File Offset: 0x00917B5B
		public void AppendLiteral(string str)
		{
			this.AppendLiteral(str, false);
		}

		// Token: 0x0601810C RID: 98572 RVA: 0x00919968 File Offset: 0x00917B68
		public void AppendLiteral(string str, bool bAddComma)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			if (str == null)
			{
				this.AppendNULL();
			}
			else
			{
				this.m_sbQuery.Append("N'");
				SPSqlCommand.AppendSqlEscaped(this.m_sbQuery, str);
				this.m_sbQuery.Append('\'');
			}
			if (bAddComma)
			{
				this.m_sbQuery.Append(',');
			}
		}

		// Token: 0x0601810D RID: 98573 RVA: 0x009199C2 File Offset: 0x00917BC2
		public void AppendLiteral(string str, bool bAddComma, bool bAddNULLIfEmpty)
		{
			if (bAddNULLIfEmpty && string.IsNullOrEmpty(str))
			{
				this.AppendNULL(bAddComma);
				return;
			}
			this.AppendLiteral(str, bAddComma);
		}

		// Token: 0x0601810E RID: 98574 RVA: 0x009199DF File Offset: 0x00917BDF
		internal void AppendQuotedIdentifier(string str)
		{
			SPSqlCommand.AppendSqlEscaped(this.m_sbQuery, SqlSession.QuoteIdentifier(str));
		}

		// Token: 0x0601810F RID: 98575 RVA: 0x009199F2 File Offset: 0x00917BF2
		public void AppendLiteralForLike(string str, bool bAddStartQuote, bool bAddEndQuote)
		{
			if (this.m_bRpcSyntax)
			{
				return;
			}
			if (str == null)
			{
				return;
			}
			if (bAddStartQuote)
			{
				this.m_sbQuery.Append("N'");
			}
			SPSqlCommand.AppendSqlEscapedForLike(this.m_sbQuery, str);
			if (bAddEndQuote)
			{
				this.m_sbQuery.Append('\'');
			}
		}

		// Token: 0x06018110 RID: 98576 RVA: 0x00919A30 File Offset: 0x00917C30
		public void AppendExecCommand(string procName, params object[] args)
		{
			this.m_sbQuery.Append(" EXEC ");
			this.m_sbQuery.Append(procName);
			this.m_sbQuery.Append(" ");
			int num = args.Length;
			for (int i = 0; i < num; i++)
			{
				object obj = args[i];
				bool flag = i + 1 < num;
				if (obj is string)
				{
					this.AppendLiteral((string)obj, flag);
				}
				else if (obj is Guid)
				{
					this.AppendGuid((Guid)obj, flag);
				}
				else if (obj is byte[])
				{
					this.AppendBinary((byte[])obj, flag);
				}
				else if (obj is bool)
				{
					this.AppendBoolean((bool)obj, flag);
				}
				else if (obj is byte)
				{
					this.AppendByte((byte)obj, flag);
				}
				else if (obj is int)
				{
					this.AppendInt((int)obj, flag);
				}
				else if (obj is long)
				{
					this.AppendInt64((long)obj, flag);
				}
				else if (obj is double)
				{
					this.AppendDouble((double)obj, flag);
				}
			}
			this.m_sbQuery.Append(" ");
		}

		// Token: 0x1700741B RID: 29723
		// (get) Token: 0x06018111 RID: 98577 RVA: 0x00919B5C File Offset: 0x00917D5C
		public int ReturnValue
		{
			get
			{
				if (this.m_bRpcSyntax)
				{
					if (this.m_paramReturn == null)
					{
						StackTrace stackTrace = new StackTrace(true);
						ULS.SendTraceTag(1832349031U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlCommand.ReturnValue: m_paramReturn is null. Stack trace: {0}", new object[] { stackTrace.ToString() });
					}
					return (int)this.m_paramReturn.Value;
				}
				return 0;
			}
		}

		// Token: 0x1700741C RID: 29724
		// (get) Token: 0x06018112 RID: 98578 RVA: 0x00919BB9 File Offset: 0x00917DB9
		public SqlParameter ReturnValueParam
		{
			get
			{
				if (this.m_bRpcSyntax)
				{
					return this.m_paramReturn;
				}
				return null;
			}
		}

		// Token: 0x06018113 RID: 98579 RVA: 0x00919BCC File Offset: 0x00917DCC
		public static void AppendSqlEscaped(SPChunkedStringBuffer sb, string wz)
		{
			for (int i = 0; i < wz.Length; i++)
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

		// Token: 0x06018114 RID: 98580 RVA: 0x00919C10 File Offset: 0x00917E10
		public static void AppendSqlEscapedForLike(SPChunkedStringBuffer sb, string wz)
		{
			int i = 0;
			while (i < wz.Length)
			{
				char c = wz[i];
				char c2 = c;
				switch (c2)
				{
				case '%':
					goto IL_002D;
				case '&':
					goto IL_0053;
				case '\'':
					sb.Append("''");
					break;
				default:
					if (c2 == '[' || c2 == '_')
					{
						goto IL_002D;
					}
					goto IL_0053;
				}
				IL_005A:
				i++;
				continue;
				IL_002D:
				sb.Append('[');
				sb.Append(c);
				sb.Append(']');
				goto IL_005A;
				IL_0053:
				sb.Append(c);
				goto IL_005A;
			}
		}

		// Token: 0x06018115 RID: 98581 RVA: 0x00919C84 File Offset: 0x00917E84
		public static implicit operator SqlCommand(SPSqlCommand cmd)
		{
			return cmd.SqlCommand;
		}

		// Token: 0x1700741D RID: 29725
		// (get) Token: 0x06018116 RID: 98582 RVA: 0x00919C8C File Offset: 0x00917E8C
		private SqlCommand SqlCommand
		{
			get
			{
				string text = this.m_sbQuery.ToString();
				this.m_command.CommandText = text;
				return this.m_command;
			}
		}

		// Token: 0x0400F503 RID: 62723
		public const int ParameterLimit = 2000;

		// Token: 0x0400F504 RID: 62724
		private bool m_bRpcSyntax;

		// Token: 0x0400F505 RID: 62725
		private SqlCommand m_command;

		// Token: 0x0400F506 RID: 62726
		private SPChunkedStringBuffer m_sbQuery;

		// Token: 0x0400F507 RID: 62727
		private SqlParameter m_paramReturn;

		// Token: 0x0400F508 RID: 62728
		private bool m_Disposed;

		// Token: 0x0400F509 RID: 62729
		private static char[] s_HexDigits = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};
	}
}
