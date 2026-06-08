using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A0 RID: 6048
	internal class ListItemFieldHelper
	{
		// Token: 0x0600FB24 RID: 64292 RVA: 0x0062B187 File Offset: 0x00629387
		internal ListItemFieldHelper(ExportObjectManager objectManager)
		{
			this.m_ObjectManager = objectManager;
			this.m_List = new List<ListItemField>();
			this.m_Added = new Hashtable();
		}

		// Token: 0x17004D47 RID: 19783
		// (get) Token: 0x0600FB25 RID: 64293 RVA: 0x0062B1AC File Offset: 0x006293AC
		public Guid ListId
		{
			get
			{
				return this.m_ListId;
			}
		}

		// Token: 0x17004D48 RID: 19784
		// (get) Token: 0x0600FB26 RID: 64294 RVA: 0x0062B1B4 File Offset: 0x006293B4
		public int TotalRows
		{
			get
			{
				return this.m_Rows;
			}
		}

		// Token: 0x17004D49 RID: 19785
		// (get) Token: 0x0600FB27 RID: 64295 RVA: 0x0062B1BC File Offset: 0x006293BC
		public List<ListItemField> Fields
		{
			get
			{
				return this.m_List;
			}
		}

		// Token: 0x0600FB28 RID: 64296 RVA: 0x0062B1C4 File Offset: 0x006293C4
		public string GenerateSqlColumnNames()
		{
			if (this.m_ColumnNames == null)
			{
				this.m_ColumnNames = new StringBuilder();
				this.m_Added.Clear();
			}
			bool flag = !SPFarm.CheckFlag(ServerDebugFlags.ExportWebSqlInjectionFix);
			for (int i = 0; i < this.m_List.Count; i++)
			{
				ListItemField listItemField = this.m_List[i];
				ListItemLookupField listItemLookupField = listItemField as ListItemLookupField;
				if (listItemLookupField == null || !listItemLookupField.IsMultiValue)
				{
					if (!this.m_Added.Contains(listItemField.SqlColumnName))
					{
						this.m_Added.Add(listItemField.SqlColumnName, "x");
						this.m_ColumnNames.AppendFormat("{0},", flag ? ListItemFieldHelper.QuoteIdentifier(listItemField.SqlColumnName) : listItemField.SqlColumnName);
					}
					if (listItemField.HasSqlColumnName2 && !this.m_Added.Contains(listItemField.SqlColumnName2))
					{
						this.m_Added.Add(listItemField.SqlColumnName2, "x");
						this.m_ColumnNames.AppendFormat("{0},", flag ? ListItemFieldHelper.QuoteIdentifier(listItemField.SqlColumnName2) : listItemField.SqlColumnName2);
					}
				}
			}
			return this.m_ColumnNames.ToString();
		}

		// Token: 0x0600FB29 RID: 64297 RVA: 0x0062B2EE File Offset: 0x006294EE
		private static string QuoteIdentifier(string identifier)
		{
			return string.Format("[{0}]", identifier.Replace("]", "]]"));
		}

		// Token: 0x0600FB2A RID: 64298 RVA: 0x0062B30C File Offset: 0x0062950C
		public void SetNewList(SPWeb web, Guid listId)
		{
			if (!this.m_ObjectManager.NonDocLibListWithModeration.ContainsKey(listId))
			{
				SPList splist = web.Lists[listId];
				this.m_ObjectManager.NonDocLibListWithModeration.Add(listId, splist.BaseType != SPBaseType.DocumentLibrary && splist.EnableModeration);
			}
			this.m_List.Clear();
			this.m_Added.Clear();
			this.m_ColumnNames = null;
			this.AddNewList(web, listId);
		}

		// Token: 0x0600FB2B RID: 64299 RVA: 0x0062B384 File Offset: 0x00629584
		public void AddNewList(SPWeb web, Guid listId)
		{
			this.m_ListId = listId;
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			SPChunkedStringCallback spchunkedStringCallback = new SPChunkedStringCallback(spchunkedStringBuffer);
			web.Request.GetSchemaXML(web.Url, listId.ToString("B"), 0U, false, false, true, spchunkedStringCallback);
			using (SPXmlTextReader spxmlTextReader = new SPXmlTextReader(spchunkedStringBuffer))
			{
				while (spxmlTextReader.Read())
				{
					if (spxmlTextReader.IsStartElement("Field"))
					{
						bool flag = false;
						string text = string.Empty;
						int num = 0;
						int num2 = 0;
						Guid guid = Guid.Empty;
						if ((!spxmlTextReader.MoveToAttribute("Type") || (!(spxmlTextReader.GetAttribute("Type") == "Calculated") && !(spxmlTextReader.GetAttribute("Type") == "Computed"))) && spxmlTextReader.MoveToAttribute("ColName"))
						{
							string value = spxmlTextReader.Value;
							if (!string.IsNullOrEmpty(value))
							{
								char c = value[value.Length - 1];
								if (c >= '0' && c <= '9')
								{
									if (spxmlTextReader.MoveToAttribute("ColName2"))
									{
										text = spxmlTextReader.Value;
										if (!string.IsNullOrEmpty(text))
										{
											c = text[text.Length - 1];
											if (c >= '0' && c <= '9')
											{
												flag = true;
											}
										}
									}
									if (spxmlTextReader.MoveToAttribute("ID"))
									{
										try
										{
											guid = new Guid(spxmlTextReader.Value);
										}
										catch (ArgumentNullException)
										{
										}
										catch (FormatException)
										{
										}
									}
									if (spxmlTextReader.MoveToAttribute("RowOrdinal"))
									{
										try
										{
											num = int.Parse(spxmlTextReader.Value, CultureInfo.InvariantCulture);
										}
										catch (ArgumentNullException)
										{
										}
										catch (FormatException)
										{
										}
									}
									if (flag)
									{
										num2 = num;
										if (spxmlTextReader.MoveToAttribute("RowOrdinal2"))
										{
											try
											{
												num2 = int.Parse(spxmlTextReader.Value, CultureInfo.InvariantCulture);
											}
											catch (ArgumentNullException)
											{
											}
											catch (FormatException)
											{
											}
										}
									}
									spxmlTextReader.MoveToAttribute("Name");
									string value2 = spxmlTextReader.Value;
									string attribute = spxmlTextReader.GetAttribute("Type");
									SPFieldType fieldType = SPField.GetFieldType(attribute);
									string text2 = spxmlTextReader.GetAttribute("List");
									ListItemField listItemField;
									if (!string.IsNullOrEmpty(text2) || fieldType == SPFieldType.Lookup || fieldType == SPFieldType.User)
									{
										if (string.IsNullOrEmpty(text2) && fieldType == SPFieldType.User)
										{
											text2 = "UserInfo";
										}
										string attribute2 = spxmlTextReader.GetAttribute("Mult");
										bool flag2 = attribute2 != null && attribute2 == "TRUE";
										Guid guid2 = new Guid(spxmlTextReader.GetAttribute("ID"));
										listItemField = new ListItemLookupField(value2, value, num, text2, flag2, guid2);
									}
									else
									{
										if (fieldType == SPFieldType.WorkflowStatus || fieldType == SPFieldType.WorkflowEventType || value2.StartsWith("Workflow"))
										{
											continue;
										}
										listItemField = new ListItemField(value2, value, num);
										if (guid != Guid.Empty)
										{
											listItemField.Id = guid;
										}
									}
									if (flag)
									{
										listItemField.SqlColumnName2 = text;
										listItemField.Row2 = num2;
									}
									this.m_List.Add(listItemField);
									int num3 = num + 1;
									if (num3 > this.m_Rows)
									{
										this.m_Rows = num3;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04009B27 RID: 39719
		private Guid m_ListId;

		// Token: 0x04009B28 RID: 39720
		private List<ListItemField> m_List;

		// Token: 0x04009B29 RID: 39721
		private int m_Rows;

		// Token: 0x04009B2A RID: 39722
		private Hashtable m_Added;

		// Token: 0x04009B2B RID: 39723
		private StringBuilder m_ColumnNames;

		// Token: 0x04009B2C RID: 39724
		private ExportObjectManager m_ObjectManager;
	}
}
