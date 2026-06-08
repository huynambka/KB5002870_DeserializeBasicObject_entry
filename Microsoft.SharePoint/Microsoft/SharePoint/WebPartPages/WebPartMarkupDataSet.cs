using System;
using System.Globalization;
using System.IO;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003025 RID: 12325
	internal class WebPartMarkupDataSet : WebPartDataSet
	{
		// Token: 0x0601DD5A RID: 122202 RVA: 0x00A4EF44 File Offset: 0x00A4D144
		public bool IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields field)
		{
			return null == this.webPartDataList[(int)field, this.m_index];
		}

		// Token: 0x1700994D RID: 39245
		// (get) Token: 0x0601DD5B RID: 122203 RVA: 0x00A4EF5B File Offset: 0x00A4D15B
		public string ListName
		{
			get
			{
				return (string)this.webPartDataList[6, this.m_index];
			}
		}

		// Token: 0x1700994E RID: 39246
		// (get) Token: 0x0601DD5C RID: 122204 RVA: 0x00A4EF74 File Offset: 0x00A4D174
		public int Flags
		{
			get
			{
				return (int)this.webPartDataList[7, this.m_index];
			}
		}

		// Token: 0x1700994F RID: 39247
		// (get) Token: 0x0601DD5D RID: 122205 RVA: 0x00A4EF8D File Offset: 0x00A4D18D
		public int Type
		{
			get
			{
				return (int)this.webPartDataList[8, this.m_index];
			}
		}

		// Token: 0x17009950 RID: 39248
		// (get) Token: 0x0601DD5E RID: 122206 RVA: 0x00A4EFA6 File Offset: 0x00A4D1A6
		public int BaseViewId
		{
			get
			{
				if (this.IsFieldNull(WebPartMarkupDataSet.WebPartMarkupFields.BaseViewId))
				{
					return 0;
				}
				return Convert.ToInt32(this.webPartDataList[9, this.m_index], CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17009951 RID: 39249
		// (get) Token: 0x0601DD5F RID: 122207 RVA: 0x00A4EFD1 File Offset: 0x00A4D1D1
		public override int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x17009952 RID: 39250
		// (get) Token: 0x0601DD60 RID: 122208 RVA: 0x00A4EFD9 File Offset: 0x00A4D1D9
		// (set) Token: 0x0601DD61 RID: 122209 RVA: 0x00A4EFE1 File Offset: 0x00A4D1E1
		public override int Index
		{
			get
			{
				return this.m_index;
			}
			set
			{
				this.m_index = value;
			}
		}

		// Token: 0x17009953 RID: 39251
		// (get) Token: 0x0601DD62 RID: 122210 RVA: 0x00A4EFEA File Offset: 0x00A4D1EA
		public override Guid StorageKey
		{
			get
			{
				return new Guid((string)this.webPartDataList[0, this.m_index]);
			}
		}

		// Token: 0x17009954 RID: 39252
		// (get) Token: 0x0601DD63 RID: 122211 RVA: 0x00A4F008 File Offset: 0x00A4D208
		public override string ID
		{
			get
			{
				return (string)this.webPartDataList[1, this.m_index];
			}
		}

		// Token: 0x17009955 RID: 39253
		// (get) Token: 0x0601DD64 RID: 122212 RVA: 0x00A4F021 File Offset: 0x00A4D221
		public override string ZoneId
		{
			get
			{
				return (string)this.webPartDataList[2, this.m_index];
			}
		}

		// Token: 0x17009956 RID: 39254
		// (get) Token: 0x0601DD65 RID: 122213 RVA: 0x00A4F03A File Offset: 0x00A4D23A
		public override int PartOrder
		{
			get
			{
				return (int)this.webPartDataList[3, this.m_index];
			}
		}

		// Token: 0x17009957 RID: 39255
		// (get) Token: 0x0601DD66 RID: 122214 RVA: 0x00A4F053 File Offset: 0x00A4D253
		// (set) Token: 0x0601DD67 RID: 122215 RVA: 0x00A4F056 File Offset: 0x00A4D256
		public override WebPartType WebPartType
		{
			get
			{
				return WebPartType.Shared;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17009958 RID: 39256
		// (get) Token: 0x0601DD68 RID: 122216 RVA: 0x00A4F05D File Offset: 0x00A4D25D
		public override string Source
		{
			get
			{
				return (string)this.webPartDataList[4, this.m_index];
			}
		}

		// Token: 0x17009959 RID: 39257
		// (get) Token: 0x0601DD69 RID: 122217 RVA: 0x00A4F078 File Offset: 0x00A4D278
		public string AllRegisterDirectives
		{
			get
			{
				if (string.IsNullOrEmpty(this.allRegisterDirectives))
				{
					using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
					{
						if (this.documentDesigner != null)
						{
							RegisterDirectiveManager registerDirectiveManager = this.documentDesigner.GetRegisterDirectiveManager();
							if (registerDirectiveManager != null)
							{
								registerDirectiveManager.AllDirectives.GetHtml(stringWriter, false, false);
								this.allRegisterDirectives = stringWriter.ToString();
							}
						}
					}
				}
				return this.allRegisterDirectives;
			}
		}

		// Token: 0x1700995A RID: 39258
		// (get) Token: 0x0601DD6A RID: 122218 RVA: 0x00A4F0F0 File Offset: 0x00A4D2F0
		public override WebPartDataOrigin DataOrigin
		{
			get
			{
				return WebPartDataOrigin.FromMarkup;
			}
		}

		// Token: 0x1700995B RID: 39259
		// (get) Token: 0x0601DD6B RID: 122219 RVA: 0x00A4F0F3 File Offset: 0x00A4D2F3
		public bool IsVSAttributeMarkup
		{
			get
			{
				return Convert.ToBoolean((int)this.webPartDataList[5, this.m_index]);
			}
		}

		// Token: 0x1700995C RID: 39260
		// (get) Token: 0x0601DD6C RID: 122220 RVA: 0x00A4F111 File Offset: 0x00A4D311
		// (set) Token: 0x0601DD6D RID: 122221 RVA: 0x00A4F125 File Offset: 0x00A4D325
		public override byte[] AllUsersProperties
		{
			get
			{
				return (byte[])this.allUsersPropertiesList[this.m_index];
			}
			set
			{
				this.allUsersPropertiesList[this.m_index] = value;
			}
		}

		// Token: 0x1700995D RID: 39261
		// (get) Token: 0x0601DD6E RID: 122222 RVA: 0x00A4F135 File Offset: 0x00A4D335
		// (set) Token: 0x0601DD6F RID: 122223 RVA: 0x00A4F149 File Offset: 0x00A4D349
		public override byte[] PerUserProperties
		{
			get
			{
				return (byte[])this.perUserPropertiesList[this.m_index];
			}
			set
			{
				this.perUserPropertiesList[this.m_index] = value;
			}
		}

		// Token: 0x0601DD70 RID: 122224 RVA: 0x00A4F15C File Offset: 0x00A4D35C
		public WebPartMarkupDataSet(object[,] _webPartDataList, IServerDocumentDesigner _documentDesigner, IntPtr _pWebPartUpdater)
		{
			this.webPartDataList = _webPartDataList;
			this.m_count = 1 + _webPartDataList.GetUpperBound(1);
			this.documentDesigner = _documentDesigner;
			this.pWebPartUpdater = _pWebPartUpdater;
			this.allUsersPropertiesList = new object[this.m_count];
			this.perUserPropertiesList = new object[this.m_count];
		}

		// Token: 0x04018FBC RID: 102332
		private object[,] webPartDataList;

		// Token: 0x04018FBD RID: 102333
		private object[] allUsersPropertiesList;

		// Token: 0x04018FBE RID: 102334
		private object[] perUserPropertiesList;

		// Token: 0x04018FBF RID: 102335
		private string allRegisterDirectives;

		// Token: 0x04018FC0 RID: 102336
		public IServerDocumentDesigner documentDesigner;

		// Token: 0x04018FC1 RID: 102337
		public IntPtr pWebPartUpdater;

		// Token: 0x04018FC2 RID: 102338
		private int m_count;

		// Token: 0x04018FC3 RID: 102339
		private int m_index;

		// Token: 0x02003026 RID: 12326
		internal enum WebPartMarkupFields
		{
			// Token: 0x04018FC5 RID: 102341
			StorageKey,
			// Token: 0x04018FC6 RID: 102342
			ID,
			// Token: 0x04018FC7 RID: 102343
			ZoneID,
			// Token: 0x04018FC8 RID: 102344
			PartOrder,
			// Token: 0x04018FC9 RID: 102345
			Source,
			// Token: 0x04018FCA RID: 102346
			IsVSAttributeMarkup,
			// Token: 0x04018FCB RID: 102347
			ListName,
			// Token: 0x04018FCC RID: 102348
			Flags,
			// Token: 0x04018FCD RID: 102349
			Type,
			// Token: 0x04018FCE RID: 102350
			BaseViewId
		}
	}
}
