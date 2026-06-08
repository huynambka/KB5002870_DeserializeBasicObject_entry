using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003028 RID: 12328
	internal class WebPartResultSet : WebPartDataSet
	{
		// Token: 0x17009963 RID: 39267
		// (get) Token: 0x0601DD7E RID: 122238 RVA: 0x00A4F3BE File Offset: 0x00A4D5BE
		public override int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x0601DD7F RID: 122239 RVA: 0x00A4F3C6 File Offset: 0x00A4D5C6
		public bool IsFieldNull(WebPartResultSet.Fields field)
		{
			return null == this.m_resultSet[(int)field, this.m_index];
		}

		// Token: 0x17009964 RID: 39268
		// (get) Token: 0x0601DD80 RID: 122240 RVA: 0x00A4F3DD File Offset: 0x00A4D5DD
		// (set) Token: 0x0601DD81 RID: 122241 RVA: 0x00A4F3E5 File Offset: 0x00A4D5E5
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

		// Token: 0x17009965 RID: 39269
		// (get) Token: 0x0601DD82 RID: 122242 RVA: 0x00A4F3EE File Offset: 0x00A4D5EE
		public int BaseViewId
		{
			get
			{
				if (this.IsFieldNull(WebPartResultSet.Fields.BaseViewId))
				{
					return 0;
				}
				return Convert.ToInt32(this.m_resultSet[25, this.m_index], CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17009966 RID: 39270
		// (get) Token: 0x0601DD83 RID: 122243 RVA: 0x00A4F419 File Offset: 0x00A4D619
		public string PropertyResources
		{
			get
			{
				return (string)this.m_resultSet[26, this.m_index];
			}
		}

		// Token: 0x17009967 RID: 39271
		// (get) Token: 0x0601DD84 RID: 122244 RVA: 0x00A4F433 File Offset: 0x00A4D633
		public override Guid StorageKey
		{
			get
			{
				return new Guid((byte[])this.m_resultSet[0, this.m_index]);
			}
		}

		// Token: 0x17009968 RID: 39272
		// (get) Token: 0x0601DD85 RID: 122245 RVA: 0x00A4F451 File Offset: 0x00A4D651
		public string ListName
		{
			get
			{
				return (string)this.m_resultSet[22, this.m_index];
			}
		}

		// Token: 0x17009969 RID: 39273
		// (get) Token: 0x0601DD86 RID: 122246 RVA: 0x00A4F46B File Offset: 0x00A4D66B
		public string ListTitle
		{
			get
			{
				return (string)this.m_resultSet[28, this.m_index];
			}
		}

		// Token: 0x1700996A RID: 39274
		// (get) Token: 0x0601DD87 RID: 122247 RVA: 0x00A4F485 File Offset: 0x00A4D685
		public string ListDescription
		{
			get
			{
				return (string)this.m_resultSet[27, this.m_index];
			}
		}

		// Token: 0x1700996B RID: 39275
		// (get) Token: 0x0601DD88 RID: 122248 RVA: 0x00A4F49F File Offset: 0x00A4D69F
		public string ListDefaultView
		{
			get
			{
				return (string)this.m_resultSet[29, this.m_index];
			}
		}

		// Token: 0x1700996C RID: 39276
		// (get) Token: 0x0601DD89 RID: 122249 RVA: 0x00A4F4B9 File Offset: 0x00A4D6B9
		public override string ZoneId
		{
			get
			{
				return (string)this.m_resultSet[1, this.m_index];
			}
		}

		// Token: 0x1700996D RID: 39277
		// (get) Token: 0x0601DD8A RID: 122250 RVA: 0x00A4F4D2 File Offset: 0x00A4D6D2
		public override int PartOrder
		{
			get
			{
				return (int)this.m_resultSet[16, this.m_index];
			}
		}

		// Token: 0x1700996E RID: 39278
		// (get) Token: 0x0601DD8B RID: 122251 RVA: 0x00A4F4EC File Offset: 0x00A4D6EC
		public bool IsIncluded
		{
			get
			{
				return (bool)this.m_resultSet[11, this.m_index];
			}
		}

		// Token: 0x1700996F RID: 39279
		// (get) Token: 0x0601DD8C RID: 122252 RVA: 0x00A4F506 File Offset: 0x00A4D706
		public FrameState FrameState
		{
			get
			{
				return (FrameState)this.m_resultSet[12, this.m_index];
			}
		}

		// Token: 0x17009970 RID: 39280
		// (get) Token: 0x0601DD8D RID: 122253 RVA: 0x00A4F520 File Offset: 0x00A4D720
		public int Flags
		{
			get
			{
				return (int)this.m_resultSet[17, this.m_index];
			}
		}

		// Token: 0x17009971 RID: 39281
		// (get) Token: 0x0601DD8E RID: 122254 RVA: 0x00A4F53A File Offset: 0x00A4D73A
		public byte FormType
		{
			get
			{
				return (byte)this.m_resultSet[23, this.m_index];
			}
		}

		// Token: 0x17009972 RID: 39282
		// (get) Token: 0x0601DD8F RID: 122255 RVA: 0x00A4F554 File Offset: 0x00A4D754
		// (set) Token: 0x0601DD90 RID: 122256 RVA: 0x00A4F58B File Offset: 0x00A4D78B
		public Guid WebPartTypeID
		{
			get
			{
				byte[] array = (byte[])this.m_resultSet[2, this.m_index];
				Guid empty = Guid.Empty;
				if (array != null)
				{
					empty = new Guid(array);
				}
				return empty;
			}
			set
			{
				this.m_resultSet[2, this.m_index] = value.ToByteArray();
			}
		}

		// Token: 0x17009973 RID: 39283
		// (get) Token: 0x0601DD91 RID: 122257 RVA: 0x00A4F5A6 File Offset: 0x00A4D7A6
		public override string ID
		{
			get
			{
				return (string)this.m_resultSet[15, this.m_index];
			}
		}

		// Token: 0x17009974 RID: 39284
		// (get) Token: 0x0601DD92 RID: 122258 RVA: 0x00A4F5C0 File Offset: 0x00A4D7C0
		// (set) Token: 0x0601DD93 RID: 122259 RVA: 0x00A4F5D9 File Offset: 0x00A4D7D9
		public string AssemblyFullName
		{
			get
			{
				return (string)this.m_resultSet[3, this.m_index];
			}
			set
			{
				this.m_resultSet[3, this.m_index] = value;
			}
		}

		// Token: 0x17009975 RID: 39285
		// (get) Token: 0x0601DD94 RID: 122260 RVA: 0x00A4F5EE File Offset: 0x00A4D7EE
		// (set) Token: 0x0601DD95 RID: 122261 RVA: 0x00A4F607 File Offset: 0x00A4D807
		public string TypeFullName
		{
			get
			{
				return (string)this.m_resultSet[4, this.m_index];
			}
			set
			{
				this.m_resultSet[4, this.m_index] = value;
			}
		}

		// Token: 0x17009976 RID: 39286
		// (get) Token: 0x0601DD96 RID: 122262 RVA: 0x00A4F61C File Offset: 0x00A4D81C
		// (set) Token: 0x0601DD97 RID: 122263 RVA: 0x00A4F648 File Offset: 0x00A4D848
		public Guid SolutionId
		{
			get
			{
				Guid? fieldAsGuid = this.GetFieldAsGuid(WebPartResultSet.Fields.SolutionId);
				if (fieldAsGuid != null)
				{
					return fieldAsGuid.Value;
				}
				return Guid.Empty;
			}
			set
			{
				if (!Guid.Empty.Equals(value))
				{
					this.SetField(WebPartResultSet.Fields.SolutionId, new Guid?(value));
					return;
				}
				this.SetFieldDirectly(WebPartResultSet.Fields.SolutionId, null);
			}
		}

		// Token: 0x17009977 RID: 39287
		// (get) Token: 0x0601DD98 RID: 122264 RVA: 0x00A4F67B File Offset: 0x00A4D87B
		// (set) Token: 0x0601DD99 RID: 122265 RVA: 0x00A4F684 File Offset: 0x00A4D884
		public Guid? SolutionWebId
		{
			get
			{
				return this.GetFieldAsGuid(WebPartResultSet.Fields.SolutionWebId);
			}
			set
			{
				this.SetField(WebPartResultSet.Fields.SolutionWebId, value);
			}
		}

		// Token: 0x17009978 RID: 39288
		// (get) Token: 0x0601DD9A RID: 122266 RVA: 0x00A4F690 File Offset: 0x00A4D890
		public string SolutionHash
		{
			get
			{
				return (string)this.m_resultSet[7, this.m_index];
			}
		}

		// Token: 0x17009979 RID: 39289
		// (get) Token: 0x0601DD9B RID: 122267 RVA: 0x00A4F6B8 File Offset: 0x00A4D8B8
		public string SolutionValidatorsHash
		{
			get
			{
				return (string)this.m_resultSet[8, this.m_index];
			}
		}

		// Token: 0x1700997A RID: 39290
		// (get) Token: 0x0601DD9C RID: 122268 RVA: 0x00A4F6E0 File Offset: 0x00A4D8E0
		public string SolutionValidationErrorUrl
		{
			get
			{
				string text = (string)this.m_resultSet[9, this.m_index];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700997B RID: 39291
		// (get) Token: 0x0601DD9D RID: 122269 RVA: 0x00A4F710 File Offset: 0x00A4D910
		public string SolutionValidationErrorMessage
		{
			get
			{
				string text = (string)this.m_resultSet[10, this.m_index];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700997C RID: 39292
		// (get) Token: 0x0601DD9E RID: 122270 RVA: 0x00A4F740 File Offset: 0x00A4D940
		// (set) Token: 0x0601DD9F RID: 122271 RVA: 0x00A4F75A File Offset: 0x00A4D95A
		public override byte[] AllUsersProperties
		{
			get
			{
				return (byte[])this.m_resultSet[13, this.m_index];
			}
			set
			{
				this.m_resultSet[13, this.m_index] = value;
			}
		}

		// Token: 0x1700997D RID: 39293
		// (get) Token: 0x0601DDA0 RID: 122272 RVA: 0x00A4F770 File Offset: 0x00A4D970
		// (set) Token: 0x0601DDA1 RID: 122273 RVA: 0x00A4F78A File Offset: 0x00A4D98A
		public override byte[] PerUserProperties
		{
			get
			{
				return (byte[])this.m_resultSet[14, this.m_index];
			}
			set
			{
				this.m_resultSet[14, this.m_index] = value;
			}
		}

		// Token: 0x1700997E RID: 39294
		// (get) Token: 0x0601DDA2 RID: 122274 RVA: 0x00A4F7A0 File Offset: 0x00A4D9A0
		// (set) Token: 0x0601DDA3 RID: 122275 RVA: 0x00A4F7BA File Offset: 0x00A4D9BA
		public string[] Links
		{
			get
			{
				return (string[])this.m_resultSet[30, this.m_index];
			}
			set
			{
				this.m_resultSet[30, this.m_index] = value;
			}
		}

		// Token: 0x1700997F RID: 39295
		// (get) Token: 0x0601DDA4 RID: 122276 RVA: 0x00A4F7D0 File Offset: 0x00A4D9D0
		// (set) Token: 0x0601DDA5 RID: 122277 RVA: 0x00A4F7EA File Offset: 0x00A4D9EA
		public override WebPartType WebPartType
		{
			get
			{
				return (WebPartType)this.m_resultSet[18, this.m_index];
			}
			set
			{
				this.m_resultSet[18, this.m_index] = value;
			}
		}

		// Token: 0x17009980 RID: 39296
		// (get) Token: 0x0601DDA6 RID: 122278 RVA: 0x00A4F805 File Offset: 0x00A4DA05
		public int Version
		{
			get
			{
				if (this.m_resultSet[19, this.m_index] == null)
				{
					return 1;
				}
				return (int)this.m_resultSet[19, this.m_index];
			}
		}

		// Token: 0x17009981 RID: 39297
		// (get) Token: 0x0601DDA7 RID: 122279 RVA: 0x00A4F836 File Offset: 0x00A4DA36
		public byte[] AllUsersCache
		{
			get
			{
				return (byte[])this.m_resultSet[20, this.m_index];
			}
		}

		// Token: 0x17009982 RID: 39298
		// (get) Token: 0x0601DDA8 RID: 122280 RVA: 0x00A4F850 File Offset: 0x00A4DA50
		public byte[] PerUserCache
		{
			get
			{
				return (byte[])this.m_resultSet[21, this.m_index];
			}
		}

		// Token: 0x17009983 RID: 39299
		// (get) Token: 0x0601DDA9 RID: 122281 RVA: 0x00A4F86A File Offset: 0x00A4DA6A
		public override string Source
		{
			get
			{
				return (string)this.m_resultSet[24, this.m_index];
			}
		}

		// Token: 0x17009984 RID: 39300
		// (get) Token: 0x0601DDAA RID: 122282 RVA: 0x00A4F884 File Offset: 0x00A4DA84
		public override WebPartDataOrigin DataOrigin
		{
			get
			{
				return WebPartDataOrigin.FromDataBase;
			}
		}

		// Token: 0x0601DDAB RID: 122283 RVA: 0x00A4F887 File Offset: 0x00A4DA87
		public WebPartResultSet(object[,] resultSet, int count)
		{
			this.m_resultSet = resultSet;
			this.m_count = count;
		}

		// Token: 0x0601DDAC RID: 122284 RVA: 0x00A4F8A0 File Offset: 0x00A4DAA0
		private Guid? GetFieldAsGuid(WebPartResultSet.Fields field)
		{
			byte[] array = (byte[])this.m_resultSet[(int)field, this.m_index];
			if (array != null)
			{
				return new Guid?(new Guid(array));
			}
			return null;
		}

		// Token: 0x0601DDAD RID: 122285 RVA: 0x00A4F8E0 File Offset: 0x00A4DAE0
		private void SetField(WebPartResultSet.Fields field, Guid? value)
		{
			if (value != null)
			{
				this.SetFieldDirectly(field, value.Value.ToByteArray());
				return;
			}
			this.SetFieldDirectly(field, null);
		}

		// Token: 0x0601DDAE RID: 122286 RVA: 0x00A4F915 File Offset: 0x00A4DB15
		private void SetFieldDirectly(WebPartResultSet.Fields field, object value)
		{
			this.m_resultSet[(int)field, this.m_index] = value;
		}

		// Token: 0x04018FD4 RID: 102356
		private object[,] m_resultSet;

		// Token: 0x04018FD5 RID: 102357
		private int m_count;

		// Token: 0x04018FD6 RID: 102358
		private int m_index;

		// Token: 0x02003029 RID: 12329
		internal enum Fields
		{
			// Token: 0x04018FD8 RID: 102360
			StorageKey,
			// Token: 0x04018FD9 RID: 102361
			ZoneID,
			// Token: 0x04018FDA RID: 102362
			WebPartTypeID,
			// Token: 0x04018FDB RID: 102363
			Assembly,
			// Token: 0x04018FDC RID: 102364
			Class,
			// Token: 0x04018FDD RID: 102365
			SolutionId,
			// Token: 0x04018FDE RID: 102366
			SolutionWebId,
			// Token: 0x04018FDF RID: 102367
			SolutionHash,
			// Token: 0x04018FE0 RID: 102368
			SolutionValidatorsHash,
			// Token: 0x04018FE1 RID: 102369
			SolutionValidationErrorUrl,
			// Token: 0x04018FE2 RID: 102370
			SolutionValidationErrorMessage,
			// Token: 0x04018FE3 RID: 102371
			IsIncluded,
			// Token: 0x04018FE4 RID: 102372
			FrameState,
			// Token: 0x04018FE5 RID: 102373
			AllUsersProperties,
			// Token: 0x04018FE6 RID: 102374
			PerUserProperties,
			// Token: 0x04018FE7 RID: 102375
			ID,
			// Token: 0x04018FE8 RID: 102376
			PartOrder,
			// Token: 0x04018FE9 RID: 102377
			Flags,
			// Token: 0x04018FEA RID: 102378
			AllUsers,
			// Token: 0x04018FEB RID: 102379
			Version,
			// Token: 0x04018FEC RID: 102380
			AllUsersCache,
			// Token: 0x04018FED RID: 102381
			PerUserCache,
			// Token: 0x04018FEE RID: 102382
			ListInternalName,
			// Token: 0x04018FEF RID: 102383
			FormType,
			// Token: 0x04018FF0 RID: 102384
			Source,
			// Token: 0x04018FF1 RID: 102385
			BaseViewId,
			// Token: 0x04018FF2 RID: 102386
			PropertyResources,
			// Token: 0x04018FF3 RID: 102387
			ListDescription,
			// Token: 0x04018FF4 RID: 102388
			ListTitle,
			// Token: 0x04018FF5 RID: 102389
			ListDefaultViewUrl,
			// Token: 0x04018FF6 RID: 102390
			Links
		}
	}
}
