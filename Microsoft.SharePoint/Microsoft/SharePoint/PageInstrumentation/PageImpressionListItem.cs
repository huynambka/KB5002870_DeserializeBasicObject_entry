using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038D0 RID: 14544
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class PageImpressionListItem
	{
		// Token: 0x1700A948 RID: 43336
		// (get) Token: 0x06021B1B RID: 138011 RVA: 0x00BBE57F File Offset: 0x00BBC77F
		// (set) Token: 0x06021B1C RID: 138012 RVA: 0x00BBE587 File Offset: 0x00BBC787
		public int PageImpressionListIndex { get; protected set; }

		// Token: 0x1700A949 RID: 43337
		// (get) Token: 0x06021B1D RID: 138013 RVA: 0x00BBE590 File Offset: 0x00BBC790
		// (set) Token: 0x06021B1E RID: 138014 RVA: 0x00BBE598 File Offset: 0x00BBC798
		public int Position { get; protected set; }

		// Token: 0x1700A94A RID: 43338
		// (get) Token: 0x06021B1F RID: 138015 RVA: 0x00BBE5A1 File Offset: 0x00BBC7A1
		// (set) Token: 0x06021B20 RID: 138016 RVA: 0x00BBE5A9 File Offset: 0x00BBC7A9
		public string Id { get; set; }

		// Token: 0x1700A94B RID: 43339
		// (get) Token: 0x06021B21 RID: 138017 RVA: 0x00BBE5B2 File Offset: 0x00BBC7B2
		// (set) Token: 0x06021B22 RID: 138018 RVA: 0x00BBE5BA File Offset: 0x00BBC7BA
		public string Name { get; set; }

		// Token: 0x1700A94C RID: 43340
		// (get) Token: 0x06021B23 RID: 138019 RVA: 0x00BBE5C3 File Offset: 0x00BBC7C3
		// (set) Token: 0x06021B24 RID: 138020 RVA: 0x00BBE5CB File Offset: 0x00BBC7CB
		public string Reference { get; set; }

		// Token: 0x1700A94D RID: 43341
		// (get) Token: 0x06021B25 RID: 138021 RVA: 0x00BBE5D4 File Offset: 0x00BBC7D4
		// (set) Token: 0x06021B26 RID: 138022 RVA: 0x00BBE5DC File Offset: 0x00BBC7DC
		public string ClientId { get; set; }

		// Token: 0x1700A94E RID: 43342
		// (get) Token: 0x06021B27 RID: 138023 RVA: 0x00BBE5E5 File Offset: 0x00BBC7E5
		// (set) Token: 0x06021B28 RID: 138024 RVA: 0x00BBE5ED File Offset: 0x00BBC7ED
		public string Author { get; set; }

		// Token: 0x06021B29 RID: 138025 RVA: 0x00BBE5F6 File Offset: 0x00BBC7F6
		internal PageImpressionListItem(int listIndex, int position)
		{
			this.PageImpressionListIndex = listIndex;
			this.Position = position;
		}

		// Token: 0x06021B2A RID: 138026 RVA: 0x00BBE60C File Offset: 0x00BBC80C
		public bool AddField(string fieldName, string fieldValue)
		{
			if (fieldName != null)
			{
				if (fieldName == "FileRef")
				{
					this.Reference = fieldValue;
					return true;
				}
				if (fieldName == "Title")
				{
					this.Name = fieldValue;
					return true;
				}
				if (fieldName == "FileLeafRef")
				{
					if (SPUtility.ContextCompatibilityLevel < 15)
					{
						int num = SPUtility.StsBinaryCompareIndexOf(fieldValue, ";#");
						if (num >= 0)
						{
							fieldValue = fieldValue.Remove(0, num + 2);
						}
					}
					this.Name = fieldValue;
					return true;
				}
				if (fieldName == "ID")
				{
					this.Id = fieldValue;
					return true;
				}
				if (fieldName == "Editor")
				{
					this.Author = fieldValue;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06021B2B RID: 138027 RVA: 0x00BBE6B8 File Offset: 0x00BBC8B8
		public bool AddField(string fieldName, object fieldValue)
		{
			return fieldName != null && (fieldName == "FileRef" || fieldName == "Title" || fieldName == "FileLeafRef" || fieldName == "ID" || fieldName == "Editor") && this.AddField(fieldName, fieldValue.ToString());
		}

		// Token: 0x06021B2C RID: 138028 RVA: 0x00BBE71C File Offset: 0x00BBC91C
		public string GetItemClickData()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[] { this.PageImpressionListIndex, this.Position });
		}

		// Token: 0x0401B180 RID: 110976
		internal const string strEditor = "Editor";

		// Token: 0x0401B181 RID: 110977
		public const string ClickFieldName = "piCD";
	}
}
