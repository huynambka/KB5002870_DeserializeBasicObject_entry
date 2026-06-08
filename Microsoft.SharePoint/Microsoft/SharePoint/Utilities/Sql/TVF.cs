using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE4 RID: 11492
	[Serializable]
	internal class TVF
	{
		// Token: 0x1700911F RID: 37151
		// (get) Token: 0x0601BD15 RID: 113941 RVA: 0x00974B69 File Offset: 0x00972D69
		public ForceSeekOptions ForceSeekOption
		{
			get
			{
				return this.m_fsOption;
			}
		}

		// Token: 0x17009120 RID: 37152
		// (get) Token: 0x0601BD16 RID: 113942 RVA: 0x00974B71 File Offset: 0x00972D71
		public string SchemaName
		{
			get
			{
				return this.m_schemaName;
			}
		}

		// Token: 0x17009121 RID: 37153
		// (get) Token: 0x0601BD17 RID: 113943 RVA: 0x00974B79 File Offset: 0x00972D79
		public string FunctionBase
		{
			get
			{
				return this.m_funcbase;
			}
		}

		// Token: 0x17009122 RID: 37154
		// (get) Token: 0x0601BD18 RID: 113944 RVA: 0x00974B81 File Offset: 0x00972D81
		public string FunctionName
		{
			get
			{
				return this.m_funcname;
			}
		}

		// Token: 0x17009123 RID: 37155
		// (get) Token: 0x0601BD19 RID: 113945 RVA: 0x00974B89 File Offset: 0x00972D89
		public IList<Restriction> Restrictions
		{
			get
			{
				return this.m_params.AsReadOnly();
			}
		}

		// Token: 0x0601BD1A RID: 113946 RVA: 0x00974B98 File Offset: 0x00972D98
		public void UpdateRestrictions(List<Restriction> restrictions)
		{
			List<Restriction> @params = this.m_params;
			try
			{
				this.m_params = restrictions;
				this.VerifyIndexColumns();
			}
			catch
			{
				this.m_params = @params;
				throw;
			}
		}

		// Token: 0x17009124 RID: 37156
		// (get) Token: 0x0601BD1B RID: 113947 RVA: 0x00974BD8 File Offset: 0x00972DD8
		public Index Index
		{
			get
			{
				return this.m_idx;
			}
		}

		// Token: 0x17009125 RID: 37157
		// (get) Token: 0x0601BD1C RID: 113948 RVA: 0x00974BE0 File Offset: 0x00972DE0
		public Index ClusteredIndexForUnion
		{
			get
			{
				return this.m_ciForUnion;
			}
		}

		// Token: 0x17009126 RID: 37158
		// (get) Token: 0x0601BD1D RID: 113949 RVA: 0x00974BE8 File Offset: 0x00972DE8
		// (set) Token: 0x0601BD1E RID: 113950 RVA: 0x00974BF0 File Offset: 0x00972DF0
		public TVF.LockHint LockHints { get; set; }

		// Token: 0x0601BD1F RID: 113951 RVA: 0x00974BFC File Offset: 0x00972DFC
		public TVF(string functionBase, string functionSuffix, Index index, params Restriction[] restrictions)
			: this(functionBase, functionSuffix, index, null, false, TVF.LockHint.None, ColumnCollection.AllColumns, restrictions)
		{
		}

		// Token: 0x0601BD20 RID: 113952 RVA: 0x00974C1C File Offset: 0x00972E1C
		public TVF(string functionSuffix, Index index, TVF.LockHint lockHints, params Restriction[] restrictions)
			: this(functionSuffix, index, lockHints, ForceSeekOptions.IndexHint, restrictions)
		{
		}

		// Token: 0x0601BD21 RID: 113953 RVA: 0x00974C2C File Offset: 0x00972E2C
		internal TVF(string functionSuffix, Index index, TVF.LockHint lockHints, ForceSeekOptions fsOption, params Restriction[] restrictions)
			: this("dbo", index.Table.Name, functionSuffix, index, null, false, lockHints, fsOption, ColumnCollection.AllColumns, restrictions)
		{
		}

		// Token: 0x0601BD22 RID: 113954 RVA: 0x00974C60 File Offset: 0x00972E60
		public TVF(string functionBase, string functionSuffix, Index index, TVF.LockHint lockHints, params Restriction[] restrictions)
			: this(functionBase, functionSuffix, index, null, false, lockHints, ColumnCollection.AllColumns, restrictions)
		{
		}

		// Token: 0x0601BD23 RID: 113955 RVA: 0x00974C84 File Offset: 0x00972E84
		public TVF(string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, TVF.LockHint lockHints, ColumnCollection columnsToSelect, params Restriction[] restrictions)
			: this(functionBase, functionSuffix, index, ciIndexForUnion, false, lockHints, columnsToSelect, restrictions)
		{
		}

		// Token: 0x0601BD24 RID: 113956 RVA: 0x00974CA4 File Offset: 0x00972EA4
		public TVF(string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, bool forPaging, TVF.LockHint lockHints, ColumnCollection columnsToSelect, params Restriction[] restrictions)
			: this("dbo", functionBase, functionSuffix, index, ciIndexForUnion, forPaging, lockHints, columnsToSelect, restrictions)
		{
		}

		// Token: 0x0601BD25 RID: 113957 RVA: 0x00974CCC File Offset: 0x00972ECC
		public TVF(string schemaName, string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, bool forPaging, TVF.LockHint lockHints, ColumnCollection columnsToSelect, params Restriction[] restrictions)
			: this(schemaName, functionBase, functionSuffix, index, ciIndexForUnion, forPaging, lockHints, ForceSeekOptions.IndexHint, columnsToSelect, restrictions)
		{
		}

		// Token: 0x0601BD26 RID: 113958 RVA: 0x00974CF0 File Offset: 0x00972EF0
		internal TVF(string schemaName, string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, bool forPaging, TVF.LockHint lockHints, ForceSeekOptions fsOption, ColumnCollection columnsToSelect, params Restriction[] restrictions)
		{
			this.m_fsOption = fsOption;
			this.m_schemaName = schemaName;
			this.m_funcbase = functionBase;
			this.m_funcname = functionSuffix;
			this.m_params = new List<Restriction>(restrictions);
			this.m_idx = index;
			this.LockHints = lockHints;
			this.m_ciForUnion = ciIndexForUnion;
			this.m_forPaging = forPaging;
			this.m_columnsToSelect = ((columnsToSelect == null) ? ColumnCollection.AllColumns : columnsToSelect);
			this.VerifyIndexColumns();
		}

		// Token: 0x0601BD27 RID: 113959 RVA: 0x00974D68 File Offset: 0x00972F68
		public List<string> GetAllNames()
		{
			List<string> list = new List<string>();
			foreach (object obj in Enum.GetValues(typeof(TVF.LockHint)))
			{
				TVF.LockHint lockHint = (TVF.LockHint)obj;
				if ((lockHint & this.LockHints) == lockHint)
				{
					string text = TVF.FunctionNameHinted(lockHint, this.m_funcbase, this.m_funcname);
					list.Add(text);
					if (this.m_ciForUnion != null)
					{
						list.Add(text + "_NotForDelete");
						list.Add(text + "_Value");
					}
				}
			}
			return list;
		}

		// Token: 0x0601BD28 RID: 113960 RVA: 0x00974E1C File Offset: 0x0097301C
		public void GenerateTVF(TextWriter tw, bool addForceSeek)
		{
			this.GenerateTVF(tw, addForceSeek, true, null, this.SchemaName);
		}

		// Token: 0x0601BD29 RID: 113961 RVA: 0x00974E2E File Offset: 0x0097302E
		public void GenerateTVF(TextWriter tw, bool addForceSeek, bool dropExisting)
		{
			this.GenerateTVF(tw, addForceSeek, dropExisting, null, this.SchemaName);
		}

		// Token: 0x0601BD2A RID: 113962 RVA: 0x00974E40 File Offset: 0x00973040
		public void GenerateTVF(TextWriter tw, bool addForceSeek, bool dropExisting, SPDatabaseObjectPermissionManager permMgr, string schemaName)
		{
			if (this.m_ciForUnion != null)
			{
				tw.Write(this.GenerateTVFWithUnionAllForLastParam(addForceSeek));
				return;
			}
			if (this.m_forPaging)
			{
				this.GenerateTVFForPaging(tw, dropExisting, permMgr, schemaName);
				return;
			}
			string parameters = TVF.GetParameters(this.m_idx, this.m_params);
			string where = TVF.GetWhere(this.m_idx, this.m_params);
			string text = this.m_columnsToSelect.ToString();
			foreach (object obj in Enum.GetValues(typeof(TVF.LockHint)))
			{
				TVF.LockHint lockHint = (TVF.LockHint)obj;
				if ((lockHint & this.LockHints) == lockHint)
				{
					string text2 = TVF.FunctionNameHinted(lockHint, this.m_funcbase, this.m_funcname);
					string text3 = TVF.FunctionHint(lockHint);
					if (dropExisting)
					{
						tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n", schemaName, text2);
					}
					string text4;
					if (addForceSeek)
					{
						string colsForForceseek = TVF.GetColsForForceseek(this.m_idx, this.m_params);
						if (this.m_fsOption == ForceSeekOptions.IndexAndColumnHint && !string.IsNullOrWhiteSpace(colsForForceseek))
						{
							text4 = string.Format(CultureInfo.InvariantCulture, "FORCESEEK({0}({1}))", new object[]
							{
								this.m_idx.Name,
								colsForForceseek
							});
						}
						else if (this.m_fsOption == ForceSeekOptions.IndexHint && parameters.Length > 0)
						{
							text4 = string.Format(CultureInfo.InvariantCulture, "FORCESEEK, INDEX={0}", new object[] { this.m_idx.Name });
						}
						else
						{
							text4 = string.Format(CultureInfo.InvariantCulture, "INDEX={0}", new object[] { this.m_idx.Name });
						}
					}
					else
					{
						text4 = string.Format(CultureInfo.InvariantCulture, "INDEX={0}", new object[] { this.m_idx.Name });
					}
					if (!string.IsNullOrWhiteSpace(text3))
					{
						text4 = text3 + text4;
					}
					tw.WriteLine("\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        {3}\r\n    FROM\r\n        [{0}].[{4}] WITH ({5})\r\n    WHERE\r\n        {6}\r\nGO\r\n", new object[]
					{
						schemaName,
						text2,
						parameters,
						text,
						this.m_idx.Table.Name,
						text4,
						where
					});
					tw.WriteLine();
					if (permMgr != null)
					{
						string grantPermissionScript = permMgr.GetGrantPermissionScript(text2, DatabaseObjectType.TVF, schemaName);
						tw.WriteLine(grantPermissionScript);
						tw.WriteLine("GO");
					}
				}
			}
		}

		// Token: 0x0601BD2B RID: 113963 RVA: 0x009750CC File Offset: 0x009732CC
		private void GenerateTVFForPaging(TextWriter tw, bool dropExisting, SPDatabaseObjectPermissionManager permMgr, string schemaName)
		{
			string parameters = TVF.GetParameters(this.m_idx, this.m_params);
			foreach (object obj in Enum.GetValues(typeof(TVF.LockHint)))
			{
				TVF.LockHint lockHint = (TVF.LockHint)obj;
				if ((lockHint & this.LockHints) == lockHint)
				{
					string text = TVF.FunctionNameHinted(lockHint, this.m_funcbase, this.m_funcname);
					string text2 = TVF.FunctionHint(lockHint);
					if (dropExisting)
					{
						tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n", schemaName, text);
					}
					tw.WriteLine("\r\n        CREATE FUNCTION [{0}].[{1}]\r\n        (\r\n            {2}\r\n        )\r\n        RETURNS TABLE AS RETURN\r\n            {3}\r\n        GO", new object[]
					{
						schemaName,
						text,
						parameters,
						this.m_idx.Table.GetQueryForPaging(this.m_idx, this.m_params, this.SchemaName, text2)
					});
					if (permMgr != null)
					{
						string grantPermissionScript = permMgr.GetGrantPermissionScript(text, DatabaseObjectType.TVF, schemaName);
						tw.WriteLine(grantPermissionScript);
						tw.WriteLine("GO");
					}
				}
			}
		}

		// Token: 0x0601BD2C RID: 113964 RVA: 0x009751F0 File Offset: 0x009733F0
		private string GenerateTVFWithUnionAllForLastParam(bool addForceSeek)
		{
			StringBuilder stringBuilder = new StringBuilder(this.m_params.Count * 30);
			List<Restriction> list = new List<Restriction>(this.m_params.Count);
			foreach (Restriction restriction in this.m_params)
			{
				list.Add(restriction);
			}
			string paramName = list[list.Count - 1].ParamName;
			ParameterLikeRestrictionNoNull parameterLikeRestrictionNoNull = new ParameterLikeRestrictionNoNull(paramName);
			List<Restriction> list2 = new List<Restriction>(list.Count + 1);
			foreach (Restriction restriction2 in list)
			{
				list2.Add(restriction2);
			}
			list2.Add(parameterLikeRestrictionNoNull);
			string parameters = TVF.GetParameters(this.m_idx, list2);
			string where = TVF.GetWhere(this.m_idx, list);
			list[list.Count - 1] = parameterLikeRestrictionNoNull;
			string where2 = TVF.GetWhere(this.m_idx, list);
			foreach (object obj in Enum.GetValues(typeof(TVF.LockHint)))
			{
				TVF.LockHint lockHint = (TVF.LockHint)obj;
				if ((lockHint & this.LockHints) == lockHint)
				{
					string text = TVF.FunctionNameHinted(lockHint, this.m_funcbase, this.m_funcname);
					string text2 = text + "_NotForDelete";
					string text3 = TVF.FunctionHint(lockHint);
					string text4 = "ON\n";
					foreach (Column column in this.m_ciForUnion.Columns)
					{
						if (text4 != "ON\n")
						{
							text4 += " AND\n";
						}
						if (column.Nullable)
						{
							text4 += string.Format(CultureInfo.InvariantCulture, "                    ((T1.{0} IS NULL AND T2.{0} IS NULL) OR (T1.{0} = T2.{0}))", new object[] { column.Name });
						}
						else
						{
							text4 += string.Format(CultureInfo.InvariantCulture, "                    T1.{0} = T2.{0}", new object[] { column.Name });
						}
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        T1.*\r\n    FROM\r\n    (SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}) AS T2\r\n    INNER LOOP JOIN\r\n        {3} AS T1 WITH (INDEX={9}{6})\r\n    {10}\r\nGO\r\n", new object[]
					{
						this.SchemaName,
						text2,
						parameters,
						this.m_idx.Table.Name,
						text3,
						this.m_idx.Name,
						(parameters.Length > 0 && addForceSeek) ? ", FORCESEEK" : "",
						where,
						where2,
						this.m_ciForUnion.Name,
						text4
					});
					string text5 = text + "_Value";
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}\r\nGO\r\n", new object[]
					{
						this.SchemaName,
						text5,
						parameters,
						this.m_idx.Table.Name,
						text3,
						this.m_idx.Name,
						(parameters.Length > 0 && addForceSeek) ? ", FORCESEEK" : "",
						where,
						where2
					});
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601BD2D RID: 113965 RVA: 0x009755E0 File Offset: 0x009737E0
		private static string FunctionNameHinted(TVF.LockHint lh, string functionBase, string functionSuffix)
		{
			string text;
			if (lh <= TVF.LockHint.ReadPast)
			{
				if (lh <= TVF.LockHint.RepeatableRead)
				{
					switch (lh)
					{
					case TVF.LockHint.NoLock:
						text = "NoLock_";
						goto IL_00BD;
					case TVF.LockHint.UpdLock:
						text = "UpdLock_";
						goto IL_00BD;
					case TVF.LockHint.NoLock | TVF.LockHint.UpdLock:
						break;
					case TVF.LockHint.XLock:
						text = "XLock_";
						goto IL_00BD;
					default:
						if (lh == TVF.LockHint.RepeatableRead)
						{
							text = "RepeatableRead_";
							goto IL_00BD;
						}
						break;
					}
				}
				else
				{
					if (lh == TVF.LockHint.HoldLock)
					{
						text = "HoldLock_";
						goto IL_00BD;
					}
					if (lh == TVF.LockHint.ReadPast)
					{
						text = "ReadPast_";
						goto IL_00BD;
					}
				}
			}
			else if (lh <= TVF.LockHint.UpdHoldLock)
			{
				if (lh == TVF.LockHint.PagLock)
				{
					text = "PagLock_";
					goto IL_00BD;
				}
				if (lh == TVF.LockHint.UpdHoldLock)
				{
					text = "UpdHoldLock_";
					goto IL_00BD;
				}
			}
			else
			{
				if (lh == TVF.LockHint.TabHoldLock)
				{
					text = "TabHoldLock_";
					goto IL_00BD;
				}
				if (lh == TVF.LockHint.ReadPastXLock)
				{
					text = "ReadPastXLock_";
					goto IL_00BD;
				}
			}
			text = "";
			IL_00BD:
			return string.Format(CultureInfo.InvariantCulture, "TVF_{0}_{1}{2}", new object[] { functionBase, text, functionSuffix });
		}

		// Token: 0x0601BD2E RID: 113966 RVA: 0x009756D0 File Offset: 0x009738D0
		private static string FunctionHint(TVF.LockHint lh)
		{
			if (lh <= TVF.LockHint.ReadPast)
			{
				if (lh <= TVF.LockHint.RepeatableRead)
				{
					switch (lh)
					{
					case TVF.LockHint.NoLock:
						return "NOLOCK, ";
					case TVF.LockHint.UpdLock:
						return "UPDLOCK, ";
					case TVF.LockHint.NoLock | TVF.LockHint.UpdLock:
						break;
					case TVF.LockHint.XLock:
						return "XLOCK, ";
					default:
						if (lh == TVF.LockHint.RepeatableRead)
						{
							return "REPEATABLEREAD, ";
						}
						break;
					}
				}
				else
				{
					if (lh == TVF.LockHint.HoldLock)
					{
						return "HOLDLOCK, ";
					}
					if (lh == TVF.LockHint.ReadPast)
					{
						return "READPAST, ";
					}
				}
			}
			else if (lh <= TVF.LockHint.UpdHoldLock)
			{
				if (lh == TVF.LockHint.PagLock)
				{
					return "PAGLOCK, ";
				}
				if (lh == TVF.LockHint.UpdHoldLock)
				{
					return "UPDLOCK, HOLDLOCK, ";
				}
			}
			else
			{
				if (lh == TVF.LockHint.TabHoldLock)
				{
					return "TABLOCK, HOLDLOCK, ";
				}
				if (lh == TVF.LockHint.ReadPastXLock)
				{
					return "READPAST, XLOCK, ";
				}
			}
			return "";
		}

		// Token: 0x0601BD2F RID: 113967 RVA: 0x0097577C File Offset: 0x0097397C
		private static string GetParameters(Index index, List<Restriction> restricts)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (Restriction restriction in restricts)
			{
				string parameter = restriction.GetParameter(index.Table);
				if (parameter != null)
				{
					if (!flag)
					{
						stringBuilder.Append(",\r\n    ");
					}
					stringBuilder.Append(parameter);
					flag = false;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601BD30 RID: 113968 RVA: 0x009757FC File Offset: 0x009739FC
		private static string GetWhere(Index index, List<Restriction> restricts)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (Restriction restriction in restricts)
			{
				string where = restriction.GetWhere(index.Table);
				if (!flag)
				{
					stringBuilder.Append(" AND\r\n        ");
				}
				stringBuilder.Append(where);
				flag = false;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601BD31 RID: 113969 RVA: 0x00975878 File Offset: 0x00973A78
		private static bool ListRestrictionAnyForceSeek(Column col, List<Restriction> restricts)
		{
			foreach (Restriction restriction in restricts)
			{
				bool flag = false;
				if (restriction is ConstantRestriction)
				{
					flag = true;
				}
				else if (restriction is ParameterRestriction)
				{
					flag = true;
				}
				else if (restriction is ConstantOrConstantRestriction)
				{
					flag = ((ConstantOrConstantRestriction)restriction).ShouldUseInIndexSeek;
				}
				if (flag && restriction.ParamName.Equals(col.Name, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601BD32 RID: 113970 RVA: 0x0097590C File Offset: 0x00973B0C
		private static string GetColsForForceseek(Index index, List<Restriction> restricts)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (Column column in index.Columns)
			{
				if (!TVF.ListRestrictionAnyForceSeek(column, restricts))
				{
					break;
				}
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(column.Name);
				flag = false;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601BD33 RID: 113971 RVA: 0x00975988 File Offset: 0x00973B88
		private void VerifyIndexColumns()
		{
			int i = -1;
			foreach (Column column in this.m_idx.Columns)
			{
				bool flag = false;
				foreach (Restriction restriction in this.m_params)
				{
					if (string.Compare(restriction.ParamName, column.Name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
				i++;
			}
			if (i != -1 && i != this.m_idx.Columns.Count - 1)
			{
				for (i++; i < this.m_idx.Columns.Count; i++)
				{
					foreach (Restriction restriction2 in this.m_params)
					{
						if (string.Compare(restriction2.ParamName, this.m_idx.Columns[i].Name, StringComparison.OrdinalIgnoreCase) == 0)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "TVFs : WARNING Function {0} specifies column {1} that doesn't match index {2}.", new object[]
							{
								this.m_funcbase + "_" + this.m_funcname,
								restriction2.ParamName,
								this.m_idx.Name
							}));
						}
					}
				}
			}
			if (this.m_ciForUnion != null && !Index.IsIndexTypeClustered(this.m_idx.Table.Indicies[this.m_ciForUnion.Name].Type))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "CI {0} for TVF_{1}_{2} is not correct CI", new object[]
				{
					this.m_ciForUnion.Name,
					this.m_funcbase,
					this.m_funcname
				}));
			}
		}

		// Token: 0x040174AB RID: 95403
		private const string ParameterDelimiter = ",\r\n    ";

		// Token: 0x040174AC RID: 95404
		public const string ColumnDelimiter = ",\r\n        ";

		// Token: 0x040174AD RID: 95405
		private const string WhereDelimiter = " AND\r\n        ";

		// Token: 0x040174AE RID: 95406
		private const string DropFunctionTemplate = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n";

		// Token: 0x040174AF RID: 95407
		internal const string RefreshFunctionTemplate = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[{1}].[{0}]'\r\n";

		// Token: 0x040174B0 RID: 95408
		internal const string RefreshViewTemplate = "\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[{0}].[{1}]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n";

		// Token: 0x040174B1 RID: 95409
		private const string FunctionTemplate = "\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        {3}\r\n    FROM\r\n        [{0}].[{4}] WITH ({5})\r\n    WHERE\r\n        {6}\r\nGO\r\n";

		// Token: 0x040174B2 RID: 95410
		private const string s_NotForDeleteSuffix = "_NotForDelete";

		// Token: 0x040174B3 RID: 95411
		private const string s_ValueSuffix = "_Value";

		// Token: 0x040174B4 RID: 95412
		private const string FunctionTemplateForEqLike = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        T1.*\r\n    FROM\r\n    (SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}) AS T2\r\n    INNER LOOP JOIN\r\n        {3} AS T1 WITH (INDEX={9}{6})\r\n    {10}\r\nGO\r\n";

		// Token: 0x040174B5 RID: 95413
		private const string ValueFunctionTemplateForEqLike = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}\r\nGO\r\n";

		// Token: 0x040174B6 RID: 95414
		private string m_schemaName;

		// Token: 0x040174B7 RID: 95415
		private string m_funcbase;

		// Token: 0x040174B8 RID: 95416
		private string m_funcname;

		// Token: 0x040174B9 RID: 95417
		private List<Restriction> m_params;

		// Token: 0x040174BA RID: 95418
		private Index m_idx;

		// Token: 0x040174BB RID: 95419
		private Index m_ciForUnion;

		// Token: 0x040174BC RID: 95420
		private bool m_forPaging;

		// Token: 0x040174BD RID: 95421
		private ColumnCollection m_columnsToSelect;

		// Token: 0x040174BE RID: 95422
		private ForceSeekOptions m_fsOption;

		// Token: 0x040174BF RID: 95423
		internal static string s_TVFRegex = "TVF_[\\w_]+";

		// Token: 0x02002CE5 RID: 11493
		[Flags]
		public enum LockHint
		{
			// Token: 0x040174C2 RID: 95426
			None = 0,
			// Token: 0x040174C3 RID: 95427
			NoLock = 1,
			// Token: 0x040174C4 RID: 95428
			UpdLock = 2,
			// Token: 0x040174C5 RID: 95429
			XLock = 4,
			// Token: 0x040174C6 RID: 95430
			RepeatableRead = 8,
			// Token: 0x040174C7 RID: 95431
			HoldLock = 16,
			// Token: 0x040174C8 RID: 95432
			ReadPast = 32,
			// Token: 0x040174C9 RID: 95433
			PagLock = 64,
			// Token: 0x040174CA RID: 95434
			UpdHoldLock = 128,
			// Token: 0x040174CB RID: 95435
			TabHoldLock = 256,
			// Token: 0x040174CC RID: 95436
			ReadPastXLock = 512
		}
	}
}
