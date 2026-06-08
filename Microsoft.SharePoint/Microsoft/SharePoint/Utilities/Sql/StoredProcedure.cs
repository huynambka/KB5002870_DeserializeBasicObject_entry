using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE7 RID: 11495
	[Serializable]
	internal class StoredProcedure
	{
		// Token: 0x0601BD45 RID: 113989 RVA: 0x00975CD6 File Offset: 0x00973ED6
		public StoredProcedure(string name, string body, params StoredProcedureParameter[] parameters)
		{
			this.Name = name;
			this.Body = body;
			this.Parameters = parameters;
		}

		// Token: 0x1700912C RID: 37164
		// (get) Token: 0x0601BD46 RID: 113990 RVA: 0x00975CF3 File Offset: 0x00973EF3
		// (set) Token: 0x0601BD47 RID: 113991 RVA: 0x00975CFB File Offset: 0x00973EFB
		public string Name { get; private set; }

		// Token: 0x1700912D RID: 37165
		// (get) Token: 0x0601BD48 RID: 113992 RVA: 0x00975D04 File Offset: 0x00973F04
		// (set) Token: 0x0601BD49 RID: 113993 RVA: 0x00975D0C File Offset: 0x00973F0C
		public string Body { get; private set; }

		// Token: 0x1700912E RID: 37166
		// (get) Token: 0x0601BD4A RID: 113994 RVA: 0x00975D15 File Offset: 0x00973F15
		// (set) Token: 0x0601BD4B RID: 113995 RVA: 0x00975D1D File Offset: 0x00973F1D
		public StoredProcedureParameter[] Parameters { get; private set; }

		// Token: 0x1700912F RID: 37167
		// (get) Token: 0x0601BD4C RID: 113996 RVA: 0x00975D28 File Offset: 0x00973F28
		public bool HasTVPParameter
		{
			get
			{
				bool flag = false;
				foreach (StoredProcedureParameter storedProcedureParameter in this.Parameters)
				{
					if (storedProcedureParameter.TableValuedParameter != null)
					{
						flag = true;
						break;
					}
				}
				return flag;
			}
		}

		// Token: 0x0601BD4D RID: 113997 RVA: 0x00975D5D File Offset: 0x00973F5D
		public void GenerateDropStoredProcedure(TextWriter tw, string schemaName)
		{
			tw.Write("\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{1}].[' + N'{0}' + N']') AND type = 'P') DROP PROCEDURE [{1}].[{0}]\r\nGO\r\n", this.Name, schemaName);
		}

		// Token: 0x0601BD4E RID: 113998 RVA: 0x00975D71 File Offset: 0x00973F71
		public void GenerateStoredProcedure(TextWriter tw, string schemaName)
		{
			this.GenerateStoredProcedure(tw, true, true, schemaName);
		}

		// Token: 0x0601BD4F RID: 113999 RVA: 0x00975D80 File Offset: 0x00973F80
		public void GenerateStoredProcedure(TextWriter tw, bool dropExistingWithTVP, bool dropExistingWithoutTVP, string schemaName)
		{
			if ((this.HasTVPParameter && dropExistingWithTVP) || (!this.HasTVPParameter && dropExistingWithoutTVP))
			{
				this.GenerateDropStoredProcedure(tw, schemaName);
			}
			tw.Write("\r\nCREATE PROCEDURE {3}.[{0}]\r\n    {1}\r\nAS\r\n    {2}\r\nGO\r\n", new object[]
			{
				this.Name,
				this.GetParameters(),
				this.Body,
				schemaName
			});
		}

		// Token: 0x0601BD50 RID: 114000 RVA: 0x00975DE0 File Offset: 0x00973FE0
		public void Verify()
		{
			foreach (StoredProcedureParameter storedProcedureParameter in this.Parameters)
			{
				if (!storedProcedureParameter.Name.StartsWith("@", StringComparison.Ordinal))
				{
					throw new InvalidOperationException("All stored procedure parameters should start with \"@\".");
				}
			}
		}

		// Token: 0x0601BD51 RID: 114001 RVA: 0x00975E24 File Offset: 0x00974024
		private string GetParameters()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (StoredProcedureParameter storedProcedureParameter in this.Parameters)
			{
				if (!flag)
				{
					stringBuilder.Append(",\r\n    ");
				}
				stringBuilder.Append(storedProcedureParameter.ToString());
				flag = false;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040174D2 RID: 95442
		private const string DropExistingTemplate = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[{1}].[' + N'{0}' + N']') AND type = 'P') DROP PROCEDURE [{1}].[{0}]\r\nGO\r\n";

		// Token: 0x040174D3 RID: 95443
		private const string StoredProcedureTemplate = "\r\nCREATE PROCEDURE {3}.[{0}]\r\n    {1}\r\nAS\r\n    {2}\r\nGO\r\n";

		// Token: 0x040174D4 RID: 95444
		private const string ParameterDelimiter = ",\r\n    ";
	}
}
