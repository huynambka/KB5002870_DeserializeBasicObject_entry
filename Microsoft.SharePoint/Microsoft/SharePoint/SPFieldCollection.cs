using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001414 RID: 5140
	[ClientCallableType(Name = "FieldCollection", CollectionChildItemType = typeof(SPField), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{D449D756-E113-4d27-A5E7-609CBC3EBA7E}", SampleUrl = "{apiroot}/web/lists({listid})/fields")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldCollection : SPBaseCollection
	{
		// Token: 0x0600CE1A RID: 52762 RVA: 0x00523F3B File Offset: 0x0052213B
		internal SPFieldCollection(SPList list)
		{
			this.m_List = list;
			this.m_FromContentType = false;
		}

		// Token: 0x0600CE1B RID: 52763 RVA: 0x00523F6E File Offset: 0x0052216E
		internal SPFieldCollection(SPListItemCollection itemcoll)
		{
			this.m_itemcoll = itemcoll;
			this.m_List = itemcoll.List;
			this.m_FromContentType = false;
		}

		// Token: 0x0600CE1C RID: 52764 RVA: 0x00523FAD File Offset: 0x005221AD
		public SPFieldCollection(SPWeb web, string strXml)
		{
			this.m_web = web;
			this.m_bAll = true;
			this.m_strExtendedFieldsXml.Append(strXml);
		}

		// Token: 0x0600CE1D RID: 52765 RVA: 0x00523FEC File Offset: 0x005221EC
		internal SPFieldCollection(SPWeb web, SPChunkedStringBuffer csbXml)
		{
			this.m_web = web;
			this.m_bAll = true;
			this.m_strExtendedFieldsXml.Append(csbXml);
		}

		// Token: 0x0600CE1E RID: 52766 RVA: 0x0052402B File Offset: 0x0052222B
		internal SPFieldCollection(SPWeb web, bool bAll)
		{
			this.m_web = web;
			this.m_bAll = bAll;
		}

		// Token: 0x17003E78 RID: 15992
		// (get) Token: 0x0600CE1F RID: 52767 RVA: 0x00524060 File Offset: 0x00522260
		// (set) Token: 0x0600CE20 RID: 52768 RVA: 0x005240E3 File Offset: 0x005222E3
		private Hashtable IdDict
		{
			get
			{
				if (this.m_htIdDict == null)
				{
					this.EnsureFieldsData(false);
					Hashtable hashtable = new Hashtable();
					if (!this.HasExternalDataSource)
					{
						for (int i = 0; i < this.Count; i++)
						{
							string text = (string)this.FieldsSafeArray[1, i];
							Guid guid = new Guid(text);
							if (!hashtable.Contains(guid))
							{
								hashtable[guid] = i;
							}
						}
					}
					this.m_htIdDict = hashtable;
				}
				return this.m_htIdDict;
			}
			set
			{
				this.m_htIdDict = value;
			}
		}

		// Token: 0x17003E79 RID: 15993
		// (get) Token: 0x0600CE21 RID: 52769 RVA: 0x005240EC File Offset: 0x005222EC
		// (set) Token: 0x0600CE22 RID: 52770 RVA: 0x0052419D File Offset: 0x0052239D
		private Hashtable DisplayNameDict
		{
			get
			{
				if (this.m_htDisplayNameDict == null)
				{
					this.EnsureFieldsData(false);
					Hashtable hashtable;
					if (this.HasExternalDataSource)
					{
						hashtable = SPExternalList.BuildFieldsNameDict(this, true);
					}
					else
					{
						hashtable = new Hashtable();
						for (int i = 0; i < this.Count; i++)
						{
							string text = (string)this.FieldsSafeArray[3, i];
							if (!string.IsNullOrEmpty(text))
							{
								if (text.StartsWith("$Resources"))
								{
									text = SPUtility.GetLocalizedString(text, "core", (uint)this.Web.UICulture.LCID);
								}
								if (!hashtable.Contains(text))
								{
									hashtable[text] = i;
								}
							}
						}
					}
					this.m_htDisplayNameDict = hashtable;
				}
				return this.m_htDisplayNameDict;
			}
			set
			{
				this.m_htDisplayNameDict = value;
			}
		}

		// Token: 0x17003E7A RID: 15994
		// (get) Token: 0x0600CE23 RID: 52771 RVA: 0x005241A6 File Offset: 0x005223A6
		internal bool HasNameDict
		{
			get
			{
				return this.m_itemcoll != null && this.m_itemcoll.XmlDataSchema != null;
			}
		}

		// Token: 0x17003E7B RID: 15995
		// (get) Token: 0x0600CE24 RID: 52772 RVA: 0x005241C4 File Offset: 0x005223C4
		// (set) Token: 0x0600CE25 RID: 52773 RVA: 0x00524249 File Offset: 0x00522449
		private Hashtable StaticNameDict
		{
			get
			{
				if (this.m_htStaticNameDict == null)
				{
					this.EnsureFieldsData(false);
					Hashtable hashtable;
					if (this.HasExternalDataSource)
					{
						hashtable = this.InternalNameDict;
					}
					else
					{
						hashtable = new Hashtable();
						for (int i = 0; i < this.Count; i++)
						{
							string text = (string)this.FieldsSafeArray[33, i];
							if (!string.IsNullOrEmpty(text) && !hashtable.Contains(text))
							{
								hashtable[text] = i;
							}
						}
					}
					this.m_htStaticNameDict = hashtable;
				}
				return this.m_htStaticNameDict;
			}
			set
			{
				this.m_htStaticNameDict = value;
			}
		}

		// Token: 0x17003E7C RID: 15996
		// (get) Token: 0x0600CE26 RID: 52774 RVA: 0x00524254 File Offset: 0x00522454
		// (set) Token: 0x0600CE27 RID: 52775 RVA: 0x005242C8 File Offset: 0x005224C8
		internal Hashtable InternalNameDict
		{
			get
			{
				if (this.m_htInternalNameDict == null)
				{
					this.EnsureFieldsData(false);
					Hashtable hashtable;
					if (this.HasExternalDataSource)
					{
						hashtable = SPExternalList.BuildFieldsNameDict(this, false);
					}
					else
					{
						hashtable = new Hashtable();
						for (int i = 0; i < this.Count; i++)
						{
							string text = (string)this.FieldsSafeArray[0, i];
							hashtable[text] = i;
						}
					}
					this.m_htInternalNameDict = hashtable;
				}
				return this.m_htInternalNameDict;
			}
			set
			{
				this.m_htInternalNameDict = value;
			}
		}

		// Token: 0x17003E7D RID: 15997
		// (get) Token: 0x0600CE28 RID: 52776 RVA: 0x005242D4 File Offset: 0x005224D4
		// (set) Token: 0x0600CE29 RID: 52777 RVA: 0x0052437C File Offset: 0x0052257C
		private Hashtable InternalNameWithPrefixDict
		{
			get
			{
				if (this.m_htInternalNameWithPrefixDict == null)
				{
					Hashtable hashtable = new Hashtable();
					foreach (object obj in this.InternalNameDict)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						string text = (string)dictionaryEntry.Key;
						int num = (int)dictionaryEntry.Value;
						hashtable["ows_" + text] = num;
					}
					this.m_htInternalNameWithPrefixDict = hashtable;
				}
				return this.m_htInternalNameWithPrefixDict;
			}
			set
			{
				this.m_htInternalNameWithPrefixDict = value;
			}
		}

		// Token: 0x17003E7E RID: 15998
		// (get) Token: 0x0600CE2A RID: 52778 RVA: 0x00524385 File Offset: 0x00522585
		internal IFieldCollection EntityFieldCollection
		{
			get
			{
				return this.m_fldcollEntity;
			}
		}

		// Token: 0x17003E7F RID: 15999
		// (get) Token: 0x0600CE2B RID: 52779 RVA: 0x0052438D File Offset: 0x0052258D
		internal int[] ViableSPFieldsIndex
		{
			get
			{
				return this.m_rgifldViableSPFields;
			}
		}

		// Token: 0x17003E80 RID: 16000
		// (get) Token: 0x0600CE2C RID: 52780 RVA: 0x00524395 File Offset: 0x00522595
		internal bool ReadOnly
		{
			get
			{
				return this.m_bAll || (this.m_List == null && this.m_web == null) || (this.m_List != null && this.m_List.HasExternalDataSource);
			}
		}

		// Token: 0x17003E81 RID: 16001
		// (get) Token: 0x0600CE2D RID: 52781 RVA: 0x005243C6 File Offset: 0x005225C6
		internal override bool IsDirty
		{
			get
			{
				if (this.HasExternalDataSource)
				{
					return !this.m_fEntityFieldsInited;
				}
				return !this.m_arrFieldSchemaInited;
			}
		}

		// Token: 0x0600CE2E RID: 52782 RVA: 0x005243E3 File Offset: 0x005225E3
		internal void SetWeb(SPWeb web)
		{
			if (this.Web == null)
			{
				this.m_web = web;
			}
		}

		// Token: 0x0600CE2F RID: 52783 RVA: 0x005243F4 File Offset: 0x005225F4
		internal void SetList(SPList list)
		{
			if (this.List == null)
			{
				this.m_List = list;
			}
		}

		// Token: 0x17003E82 RID: 16002
		// (get) Token: 0x0600CE30 RID: 52784 RVA: 0x00524405 File Offset: 0x00522605
		// (set) Token: 0x0600CE31 RID: 52785 RVA: 0x0052440D File Offset: 0x0052260D
		internal bool FromContentType
		{
			get
			{
				return this.m_FromContentType;
			}
			set
			{
				this.m_FromContentType = value;
			}
		}

		// Token: 0x17003E83 RID: 16003
		// (get) Token: 0x0600CE32 RID: 52786 RVA: 0x00524416 File Offset: 0x00522616
		// (set) Token: 0x0600CE33 RID: 52787 RVA: 0x0052441E File Offset: 0x0052261E
		internal SPChunked2DObjectArray FieldsSafeArray
		{
			get
			{
				return this.m_arrFieldSchema;
			}
			set
			{
				this.m_arrFieldSchema = value;
			}
		}

		// Token: 0x17003E84 RID: 16004
		// (get) Token: 0x0600CE34 RID: 52788 RVA: 0x00524427 File Offset: 0x00522627
		// (set) Token: 0x0600CE35 RID: 52789 RVA: 0x0052442F File Offset: 0x0052262F
		internal object[] FieldsSafeArrayFullXML
		{
			get
			{
				return this.m_arrFieldSchemaFull;
			}
			set
			{
				this.m_arrFieldSchemaFull = value;
			}
		}

		// Token: 0x17003E85 RID: 16005
		// (get) Token: 0x0600CE36 RID: 52790 RVA: 0x00524438 File Offset: 0x00522638
		public SPList List
		{
			get
			{
				this.EnsureFieldsData(false);
				return this.m_List;
			}
		}

		// Token: 0x17003E86 RID: 16006
		// (get) Token: 0x0600CE37 RID: 52791 RVA: 0x00524447 File Offset: 0x00522647
		public SPWeb Web
		{
			get
			{
				if (this.m_web != null)
				{
					return this.m_web;
				}
				if (this.m_List != null)
				{
					return this.m_List.Lists.Web;
				}
				return null;
			}
		}

		// Token: 0x17003E87 RID: 16007
		// (get) Token: 0x0600CE38 RID: 52792 RVA: 0x00524472 File Offset: 0x00522672
		public override int Count
		{
			get
			{
				this.EnsureFieldsData(false);
				return this.m_iCount;
			}
		}

		// Token: 0x17003E88 RID: 16008
		// (get) Token: 0x0600CE39 RID: 52793 RVA: 0x00524481 File Offset: 0x00522681
		internal AssociationManager AssociationManager
		{
			get
			{
				return this.m_assocmgr;
			}
		}

		// Token: 0x17003E89 RID: 16009
		// (get) Token: 0x0600CE3A RID: 52794 RVA: 0x0052448C File Offset: 0x0052268C
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "validstr", Type = ClientCallableConstraintType.Custom, Value = "It MUST be an XML document that conforms to the FieldDefinitions type as defined in [MS-WSSCAML] document")]
		public string SchemaXml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x17003E8A RID: 16010
		// (get) Token: 0x0600CE3B RID: 52795 RVA: 0x005244F0 File Offset: 0x005226F0
		public string SchemaXmlWithResourceTokens
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetSchemaXml(spxmlTextWriter, true, true);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600CE3C RID: 52796 RVA: 0x00524558 File Offset: 0x00522758
		internal void GetSchemaXmlInCurrentUICulture(XmlTextWriter xmltw)
		{
			this.GetSchemaXml(xmltw, false, false);
		}

		// Token: 0x0600CE3D RID: 52797 RVA: 0x00524563 File Offset: 0x00522763
		internal void GetSchemaXml(XmlTextWriter xmltw)
		{
			this.GetSchemaXml(xmltw, true, false);
		}

		// Token: 0x0600CE3E RID: 52798 RVA: 0x00524570 File Offset: 0x00522770
		private void GetSchemaXml(XmlTextWriter xmltw, bool bLocalizeUsingWebUICulture, bool bWithResourceToken)
		{
			if (this.HasExternalDataSource)
			{
				SPExternalList.GenerateFieldsSchemaXml(this, xmltw);
				return;
			}
			this.EnsureFieldsData(false);
			SPList splist = null;
			if (this.m_List != null)
			{
				splist = this.m_List;
			}
			else if (this.m_itemcoll != null)
			{
				splist = this.m_itemcoll.List;
			}
			if (this.m_strExtendedFieldsXml.Length == 0)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, splist.InternalName);
				SPChunkedStringCallback spchunkedStringCallback = new SPChunkedStringCallback(this.m_strExtendedFieldsXml);
				splist.Lists.Web.Request.GetSchemaXML(splist.Lists.Web.Url, splist.InternalName, 0U, false, true, true, spchunkedStringCallback);
			}
			if (bWithResourceToken)
			{
				this.m_strExtendedFieldsXml.WriteRaw(xmltw);
			}
			using (SPBstrPtr spbstrPtr = this.m_strExtendedFieldsXml.ToSPBstrPtr())
			{
				if (bLocalizeUsingWebUICulture)
				{
					if (this.m_strLocalizedFieldsXml.Length == 0)
					{
						SPChunkedStringCallback spchunkedStringCallback2 = new SPChunkedStringCallback(this.m_strLocalizedFieldsXml);
						this.Web.Request.LocalizeTextWithCallback(spbstrPtr.ToInt64(), (uint)this.Web.UICulture.LCID, "core", true, spchunkedStringCallback2);
					}
					this.m_strLocalizedFieldsXml.WriteRaw(xmltw);
				}
				else
				{
					using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
					{
						SPChunkedStringCallback spchunkedStringCallback3 = new SPChunkedStringCallback(spchunkedStringBuffer);
						this.Web.Request.LocalizeTextWithCallback(spbstrPtr.ToInt64(), (uint)CultureInfo.CurrentUICulture.LCID, "core", true, spchunkedStringCallback3);
						spchunkedStringBuffer.WriteRaw(xmltw);
					}
				}
			}
		}

		// Token: 0x17003E8B RID: 16011
		public SPField this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.EnsureFieldsData(false);
				return this.EnsureSPField(iIndex);
			}
		}

		// Token: 0x17003E8C RID: 16012
		public SPField this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableParameter(Name = "title")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string displayName]
		{
			[ClientCallableMethod(Name = "GetByTitle", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				if (string.IsNullOrEmpty(displayName))
				{
					throw new ArgumentOutOfRangeException("displayName");
				}
				return this.GetFieldByDisplayName(displayName, true);
			}
		}

		// Token: 0x0600CE41 RID: 52801 RVA: 0x0052473C File Offset: 0x0052293C
		internal SPField GetFieldByDisplayName(string strDisplayName, bool bThrowException)
		{
			object obj = this.DisplayNameDict[strDisplayName];
			if (obj != null)
			{
				return this[(int)obj];
			}
			if (bThrowException)
			{
				string @string = SPResource.GetString(this.Web.LanguageCulture, "FieldNotFound", new object[] { strDisplayName });
				throw new ArgumentException(@string);
			}
			return null;
		}

		// Token: 0x0600CE42 RID: 52802 RVA: 0x00524794 File Offset: 0x00522994
		public SPField TryGetFieldByStaticName(string staticName)
		{
			if (string.IsNullOrEmpty(staticName))
			{
				throw new ArgumentNullException("staticName");
			}
			object obj = this.StaticNameDict[staticName];
			if (obj != null)
			{
				return this[(int)obj];
			}
			return null;
		}

		// Token: 0x0600CE43 RID: 52803 RVA: 0x005247D4 File Offset: 0x005229D4
		internal string GetScope(int i)
		{
			if (this.m_Scopes != null)
			{
				return this.m_Scopes[i];
			}
			if (this.m_strScope == null)
			{
				this.m_strScope = "/" + SPContentType.GetScope(this.List, this.Web);
			}
			return this.m_strScope;
		}

		// Token: 0x17003E8D RID: 16013
		// (get) Token: 0x0600CE44 RID: 52804 RVA: 0x00524825 File Offset: 0x00522A25
		internal bool HasAllAvailableFields
		{
			get
			{
				return this.m_bAll;
			}
		}

		// Token: 0x17003E8E RID: 16014
		public SPField this[Guid id]
		{
			[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				return this.GetFieldById(id, true);
			}
		}

		// Token: 0x17003E8F RID: 16015
		// (get) Token: 0x0600CE46 RID: 52806 RVA: 0x00524837 File Offset: 0x00522A37
		internal bool HasExternalDataSource
		{
			get
			{
				return this.m_List != null && this.m_List.HasExternalDataSource;
			}
		}

		// Token: 0x17003E90 RID: 16016
		// (get) Token: 0x0600CE47 RID: 52807 RVA: 0x0052484E File Offset: 0x00522A4E
		// (set) Token: 0x0600CE48 RID: 52808 RVA: 0x00524856 File Offset: 0x00522A56
		internal bool IgnoreCustomFieldTypeErrors { get; set; }

		// Token: 0x0600CE49 RID: 52809 RVA: 0x00524860 File Offset: 0x00522A60
		private void FetchFieldsFromWeb()
		{
			this.m_web.CheckAccessContentTypesPermission(false);
			SPSite site = this.m_web.Site;
			SqlSession sqlSession = site.SqlSession;
			string text = SPUtility.ServerRelativeUrlForStore(this.m_web.ServerRelativeUrl);
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this.m_web))
			{
				SPSqlCommand spsqlCommand;
				if (this.m_bAll)
				{
					this.m_Scopes = new List<string>();
					spsqlCommand = SPStoredProceduresContent.proc_ListContentTypesInWebRecursive(new Guid?(site.ID), new byte?(0), text);
				}
				else
				{
					spsqlCommand = SPStoredProceduresContent.proc_ListContentTypesInWeb(new Guid?(site.ID), new byte?(0), text);
				}
				using (spsqlCommand)
				{
					this.m_strExtendedFieldsXml.Clear();
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						this.m_strExtendedFieldsXml.Append("<Fields>");
						while (sqlDataReader.Read())
						{
							if (sqlDataReader.IsDBNull(2))
							{
								byte[] array = (byte[])sqlDataReader.GetSqlBinary(0);
								try
								{
									this.m_strExtendedFieldsXml.Append(this.m_web.Request.GetGlobalContentTypeXml(this.m_web.ServerRelativeUrl, 0, 0U, array));
									goto IL_0180;
								}
								catch (SPException ex)
								{
									Guid guid = Guid.Empty;
									try
									{
										guid = new Guid(array);
									}
									catch (ArgumentException)
									{
									}
									ULS.SendTraceTag(947155060U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Unable to locate the xml-definition for FieldName with FieldId '{0}', exception: {1}", new object[]
									{
										(guid == Guid.Empty) ? "(unknown)" : guid.ToString("D"),
										ex.ToString()
									});
									continue;
								}
								goto IL_0169;
							}
							goto IL_0169;
							IL_0180:
							if (this.m_bAll)
							{
								this.m_Scopes.Add("/" + sqlDataReader.GetString(1));
								continue;
							}
							continue;
							IL_0169:
							string @string = sqlDataReader.GetString(2);
							this.m_strExtendedFieldsXml.Append(@string);
							goto IL_0180;
						}
						this.m_strExtendedFieldsXml.Append("</Fields>");
					}
				}
			}
		}

		// Token: 0x0600CE4A RID: 52810 RVA: 0x00524AD4 File Offset: 0x00522CD4
		private void PopulateFieldsSafeArrayFromXml(SPChunkedStringBuffer fieldsSchema)
		{
			this.m_iCount = 0;
			int num = 0;
			int num2 = -4;
			while ((num2 = fieldsSchema.IndexOf("Field", num2 + 5)) > 0)
			{
				if (num2 > 0 && fieldsSchema[num2 - 1] != '/')
				{
					num++;
				}
			}
			this.FieldsSafeArray = new SPChunked2DObjectArray(50, num);
			this.FieldsSafeArrayFullXML = new object[num];
			using (SPXmlTextReader spxmlTextReader = new SPXmlTextReader(fieldsSchema))
			{
				spxmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
				spxmlTextReader.MoveToContent();
				StringBuilder stringBuilder = new StringBuilder(fieldsSchema.Length);
				while (spxmlTextReader.Read())
				{
					if (spxmlTextReader.NodeType == XmlNodeType.Element && spxmlTextReader.Name == "Field" && spxmlTextReader.Depth == 1)
					{
						bool flag = false;
						bool flag2 = false;
						bool flag3 = false;
						StringBuilder stringBuilder2 = new StringBuilder();
						this.FieldsSafeArray[0, this.m_iCount] = spxmlTextReader.GetAttribute("Name");
						this.FieldsSafeArray[1, this.m_iCount] = spxmlTextReader.GetAttribute("ID");
						this.FieldsSafeArray[2, this.m_iCount] = spxmlTextReader.GetAttribute("Type");
						this.FieldsSafeArray[3, this.m_iCount] = spxmlTextReader.GetAttribute("DisplayName");
						this.FieldsSafeArray[4, this.m_iCount] = spxmlTextReader.GetAttribute("Hidden");
						this.FieldsSafeArray[5, this.m_iCount] = spxmlTextReader.GetAttribute("ReadOnly");
						this.FieldsSafeArray[6, this.m_iCount] = spxmlTextReader.GetAttribute("DisplaySize");
						this.FieldsSafeArray[7, this.m_iCount] = spxmlTextReader.GetAttribute("Required");
						this.FieldsSafeArray[8, this.m_iCount] = spxmlTextReader.GetAttribute("AppendOnly");
						this.FieldsSafeArray[9, this.m_iCount] = spxmlTextReader.GetAttribute("ShowAddressBookButton");
						this.FieldsSafeArray[10, this.m_iCount] = spxmlTextReader.GetAttribute("RichText");
						this.FieldsSafeArray[11, this.m_iCount] = spxmlTextReader.GetAttribute("ShowInDisplayForm");
						this.FieldsSafeArray[12, this.m_iCount] = spxmlTextReader.GetAttribute("ShowInNewForm");
						this.FieldsSafeArray[13, this.m_iCount] = spxmlTextReader.GetAttribute("ShowInEditForm");
						this.FieldsSafeArray[14, this.m_iCount] = spxmlTextReader.GetAttribute("WikiLinking");
						this.FieldsSafeArray[15, this.m_iCount] = spxmlTextReader.GetAttribute("Mult");
						this.FieldsSafeArray[16, this.m_iCount] = spxmlTextReader.GetAttribute("Format");
						this.FieldsSafeArray[17, this.m_iCount] = spxmlTextReader.GetAttribute("ShowInListSettings");
						this.FieldsSafeArray[18, this.m_iCount] = spxmlTextReader.GetAttribute("AllowDeletion");
						this.FieldsSafeArray[19, this.m_iCount] = spxmlTextReader.GetAttribute("ShowInViewForms");
						this.FieldsSafeArray[20, this.m_iCount] = spxmlTextReader.GetAttribute("Sortable");
						this.FieldsSafeArray[21, this.m_iCount] = spxmlTextReader.GetAttribute("ClassInfo");
						this.FieldsSafeArray[22, this.m_iCount] = spxmlTextReader.GetAttribute("DisplayNameSrcField");
						this.FieldsSafeArray[23, this.m_iCount] = spxmlTextReader.GetAttribute("Filterable");
						this.FieldsSafeArray[24, this.m_iCount] = spxmlTextReader.GetAttribute("Presence");
						this.FieldsSafeArray[25, this.m_iCount] = spxmlTextReader.GetAttribute("ResultType");
						this.FieldsSafeArray[26, this.m_iCount] = spxmlTextReader.GetAttribute("Direction");
						this.FieldsSafeArray[27, this.m_iCount] = spxmlTextReader.GetAttribute("FieldRef");
						this.FieldsSafeArray[28, this.m_iCount] = spxmlTextReader.GetAttribute("ListItemMenu");
						this.FieldsSafeArray[29, this.m_iCount] = spxmlTextReader.GetAttribute("LinkToItem");
						this.FieldsSafeArray[30, this.m_iCount] = spxmlTextReader.GetAttribute("ListItemMenuAllowed");
						this.FieldsSafeArray[31, this.m_iCount] = spxmlTextReader.GetAttribute("LinkToItemAllowed");
						this.FieldsSafeArray[32, this.m_iCount] = spxmlTextReader.GetAttribute("ShowField");
						this.FieldsSafeArray[33, this.m_iCount] = spxmlTextReader.GetAttribute("StaticName");
						this.FieldsSafeArray[34, this.m_iCount] = spxmlTextReader.GetAttribute("CAMLRendering");
						this.FieldsSafeArray[35, this.m_iCount] = spxmlTextReader.GetAttribute("RichTextMode");
						this.FieldsSafeArray[36, this.m_iCount] = spxmlTextReader.GetAttribute("CountRelated");
						this.FieldsSafeArray[37, this.m_iCount] = spxmlTextReader.GetAttribute("JSLink");
						this.FieldsSafeArray[38, this.m_iCount] = spxmlTextReader.GetAttribute("ServerRender");
						this.FieldsSafeArray[39, this.m_iCount] = spxmlTextReader.GetAttribute("UserSelectionScope");
						this.FieldsSafeArray[40, this.m_iCount] = spxmlTextReader.GetAttribute("CalloutMenu");
						this.FieldsSafeArray[41, this.m_iCount] = spxmlTextReader.GetAttribute("CalloutMenuAllowed");
						this.FieldsSafeArray[42, this.m_iCount] = spxmlTextReader.GetAttribute("FriendlyDisplayFormat");
						this.FieldsSafeArray[43, this.m_iCount] = spxmlTextReader.GetAttribute("Json");
						this.FieldsSafeArray[44, this.m_iCount] = spxmlTextReader.GetAttribute("ClientSideComponentId");
						this.FieldsSafeArray[45, this.m_iCount] = spxmlTextReader.GetAttribute("PinnedToFiltersPane");
						this.FieldsSafeArray[46, this.m_iCount] = spxmlTextReader.GetAttribute("ClientSideComponentProperties");
						this.FieldsSafeArray[47, this.m_iCount] = spxmlTextReader.GetAttribute("ShowInFiltersPane");
						this.FieldsSafeArray[48, this.m_iCount] = spxmlTextReader.GetAttribute("CustomFormatter");
						SPFieldType fieldType = SPField.GetFieldType((string)this.FieldsSafeArray[2, this.m_iCount]);
						if (fieldType == SPFieldType.Computed || fieldType == SPFieldType.Calculated)
						{
							flag3 = true;
						}
						stringBuilder.Length = 0;
						using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
						{
							xmlTextWriter.WriteStartElement("Field");
							xmlTextWriter.WriteAttributes(spxmlTextReader, false);
							if (spxmlTextReader.IsEmptyElement)
							{
								xmlTextWriter.WriteEndElement();
							}
							else
							{
								spxmlTextReader.Read();
								while (spxmlTextReader.Depth > 1)
								{
									if (spxmlTextReader.NodeType == XmlNodeType.Element)
									{
										if (flag3 && !flag && spxmlTextReader.Name == "FieldRefs")
										{
											flag = true;
										}
										if (flag && spxmlTextReader.Name == "FieldRef")
										{
											string attribute = spxmlTextReader.GetAttribute("Name");
											if (!string.IsNullOrEmpty(attribute))
											{
												if (flag2)
												{
													stringBuilder2.Append(';');
												}
												stringBuilder2.Append(attribute);
											}
											flag2 = true;
										}
										xmlTextWriter.WriteStartElement(spxmlTextReader.Prefix, spxmlTextReader.Name, spxmlTextReader.NamespaceURI);
										xmlTextWriter.WriteAttributes(spxmlTextReader, false);
										if (spxmlTextReader.IsEmptyElement)
										{
											xmlTextWriter.WriteEndElement();
										}
									}
									else if (spxmlTextReader.NodeType == XmlNodeType.Text)
									{
										xmlTextWriter.WriteString(spxmlTextReader.Value);
									}
									else if (spxmlTextReader.NodeType == XmlNodeType.Whitespace || spxmlTextReader.NodeType == XmlNodeType.SignificantWhitespace)
									{
										xmlTextWriter.WriteWhitespace(spxmlTextReader.Value);
									}
									else if (spxmlTextReader.NodeType == XmlNodeType.CDATA)
									{
										xmlTextWriter.WriteCData(spxmlTextReader.Value);
									}
									else if (spxmlTextReader.NodeType == XmlNodeType.Comment)
									{
										xmlTextWriter.WriteComment(spxmlTextReader.Value);
									}
									else if (spxmlTextReader.NodeType == XmlNodeType.EndElement)
									{
										xmlTextWriter.WriteFullEndElement();
									}
									spxmlTextReader.Read();
								}
								xmlTextWriter.WriteFullEndElement();
							}
						}
						string text = stringBuilder2.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							this.FieldsSafeArray[49, this.m_iCount] = text;
						}
						this.FieldsSafeArrayFullXML[this.m_iCount] = stringBuilder.ToString();
						this.m_iCount++;
					}
				}
			}
		}

		// Token: 0x0600CE4B RID: 52811 RVA: 0x005253A4 File Offset: 0x005235A4
		private void EnsureFieldsFromEntity()
		{
			if (!this.m_fEntityFieldsInited)
			{
				SPListDataSource dataSource = this.m_List.DataSource;
				dataSource.ScoutEntityFieldCollectionForViableSPFields(this, out this.m_fldcollEntity, out this.m_rgifldViableSPFields, out this.m_cfldViableSPFields, out this.m_assocmgr);
				this.m_iCount = this.m_cfldViableSPFields + this.m_assocmgr.NumSPFieldsRequired;
				this.m_fEntityFieldsInited = true;
			}
		}

		// Token: 0x0600CE4C RID: 52812 RVA: 0x00525403 File Offset: 0x00523603
		private void EnsureFieldsData(bool bGetFullXML)
		{
			if (this.HasExternalDataSource)
			{
				this.EnsureFieldsFromEntity();
				return;
			}
			this.EnsureFieldsSafeArray(bGetFullXML);
		}

		// Token: 0x0600CE4D RID: 52813 RVA: 0x0052541C File Offset: 0x0052361C
		private void EnsureFieldsSafeArray(bool bGetFullXML)
		{
			if (this.m_arrFieldSchemaInited && (!bGetFullXML || this.m_arrFieldSchemaFullInited))
			{
				return;
			}
			if (this.m_strExtendedFieldsXml.Length == 0 && this.m_web != null)
			{
				this.FetchFieldsFromWeb();
			}
			if (this.m_itemcoll != null)
			{
				this.PopulateReturnedFieldsSafeArray();
				this.m_arrFieldSchemaInited = true;
				return;
			}
			if (this.m_strExtendedFieldsXml.Length == 0)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
				SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
				SP1DSafeArrayWriter sp1DSafeArrayWriter = null;
				if (bGetFullXML)
				{
					sp1DSafeArrayWriter = new SP1DSafeArrayWriter();
				}
				SPWeb spweb = (this.m_List.IsUserInformationList ? this.m_List.Lists.Web : this.m_List.ParentWeb);
				spweb.Request.GetFieldsSchemaXml(spweb.Url, this.m_List.InternalName, sp2DSafeArrayWriter, sp1DSafeArrayWriter);
				this.FieldsSafeArray = sp2DSafeArrayWriter.ChunkedDataArray;
				this.m_iCount = sp2DSafeArrayWriter.RowCount;
				if (sp1DSafeArrayWriter != null)
				{
					this.FieldsSafeArrayFullXML = sp1DSafeArrayWriter.DataArray;
					this.m_arrFieldSchemaFullInited = true;
					this.InitializeProjectedFields();
					this.FixFieldsHashTable();
				}
				else
				{
					this.InitializeProjectedFields();
				}
			}
			else
			{
				this.PopulateFieldsSafeArrayFromXml(this.m_strExtendedFieldsXml);
				this.m_arrFieldSchemaFullInited = true;
				this.InitializeProjectedFields();
			}
			this.m_arrFieldSchemaInited = true;
		}

		// Token: 0x0600CE4E RID: 52814 RVA: 0x00525554 File Offset: 0x00523754
		private void GatherListAlias(Dictionary<string, string> listAliasDict, string joinsString)
		{
			if (string.IsNullOrEmpty(joinsString))
			{
				return;
			}
			XmlTextReader xmlTextReader = new XmlTextReader(joinsString, XmlNodeType.Element, null);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.Name == "Join" && xmlTextReader.NodeType == XmlNodeType.Element)
				{
					string attribute = xmlTextReader.GetAttribute("Alias");
					string attribute2 = xmlTextReader.GetAttribute("List");
					if (!string.IsNullOrEmpty(attribute) && !string.IsNullOrEmpty(attribute2))
					{
						listAliasDict.Add(attribute, attribute2);
					}
				}
			}
		}

		// Token: 0x17003E91 RID: 16017
		// (get) Token: 0x0600CE4F RID: 52815 RVA: 0x005255CF File Offset: 0x005237CF
		private List<SPFieldCollection.ProjectedField> ProjectedFields
		{
			get
			{
				if (this.projectedFields == null)
				{
					this.projectedFields = new List<SPFieldCollection.ProjectedField>();
				}
				return this.projectedFields;
			}
		}

		// Token: 0x0600CE50 RID: 52816 RVA: 0x005255EC File Offset: 0x005237EC
		private void InitializeProjectedFields()
		{
			if (this.m_List == null || string.IsNullOrEmpty(this.m_List.projectFieldsString) || string.IsNullOrEmpty(this.m_List.joinsString))
			{
				return;
			}
			if (this.ProjectedFields.Count == 0)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				this.GatherListAlias(dictionary, this.m_List.joinsString);
				XmlTextReader xmlTextReader = new XmlTextReader(this.m_List.projectFieldsString, XmlNodeType.Element, null);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.Name == "Field" && xmlTextReader.NodeType == XmlNodeType.Element)
					{
						string attribute = xmlTextReader.GetAttribute("Name");
						string attribute2 = xmlTextReader.GetAttribute("List");
						string attribute3 = xmlTextReader.GetAttribute("ShowField");
						string attribute4 = xmlTextReader.GetAttribute("WebId");
						if (!string.IsNullOrEmpty(attribute) && !string.IsNullOrEmpty(attribute2) && !string.IsNullOrEmpty(attribute3))
						{
							SPFieldCollection.ProjectedField projectedField = default(SPFieldCollection.ProjectedField);
							projectedField.strName = attribute;
							if (dictionary.ContainsKey(attribute2))
							{
								projectedField.strList = dictionary[attribute2];
							}
							else
							{
								projectedField.strList = attribute;
							}
							projectedField.strShowField = attribute3;
							projectedField.strWebId = attribute4;
							this.ProjectedFields.Add(projectedField);
						}
					}
				}
			}
			if (this.ProjectedFields.Count > 0)
			{
				if (this.FieldsSafeArray.Dimension1Length < this.m_iCount + this.ProjectedFields.Count)
				{
					this.FieldsSafeArray.Resize(this.m_iCount + this.projectedFields.Count);
				}
				for (int i = 0; i < this.FieldsSafeArray.Dimension0Length; i++)
				{
					for (int j = this.m_iCount; j < this.m_iCount + this.ProjectedFields.Count; j++)
					{
						if (i == 0 || i == 3)
						{
							this.FieldsSafeArray[i, j] = this.projectedFields[j - this.m_iCount].strName;
						}
						else if (i == 2)
						{
							this.FieldsSafeArray[i, j] = "Lookup";
						}
						else if (i == 1)
						{
							this.FieldsSafeArray[i, j] = Guid.Empty.ToString();
						}
						else if (i == 5)
						{
							this.FieldsSafeArray[i, j] = "TRUE";
						}
						else
						{
							this.FieldsSafeArray[i, j] = null;
						}
					}
				}
				if (this.m_arrFieldSchemaFullInited)
				{
					if (this.FieldsSafeArrayFullXML.Length < this.m_iCount + this.ProjectedFields.Count)
					{
						object[] array = new object[this.m_iCount + this.ProjectedFields.Count];
						for (int k = 0; k < this.FieldsSafeArrayFullXML.Length; k++)
						{
							array[k] = this.FieldsSafeArrayFullXML[k];
						}
						this.FieldsSafeArrayFullXML = array;
					}
					for (int l = this.m_iCount; l < this.m_iCount + this.ProjectedFields.Count; l++)
					{
						string text = "<Field/>";
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.LoadXml(text);
						XmlNode documentElement = xmlDocument.DocumentElement;
						SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "Type", "Lookup");
						SPGlobal.SetNamedBoolItem(documentElement.OwnerDocument, documentElement, "ReadOnly", true);
						SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "DisplayName", this.projectedFields[l - this.m_iCount].strName);
						SPGlobal.SetNamedStringItem(documentElement.OwnerDocument, documentElement, "ID", Guid.Empty.ToString());
						this.FieldsSafeArrayFullXML[l] = documentElement;
					}
				}
				this.m_iCount += this.ProjectedFields.Count;
			}
		}

		// Token: 0x0600CE51 RID: 52817 RVA: 0x005259D0 File Offset: 0x00523BD0
		private void PopulateReturnedFieldsSafeArray()
		{
			this.FieldsSafeArray = new SPChunked2DObjectArray(50, this.m_itemcoll.NumberOfFields);
			this.m_iCount = this.m_itemcoll.NumberOfFields;
			using (StringReader stringReader = new StringReader(this.m_itemcoll.XmlDataSchema))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
					xmlTextReader.MoveToContent();
					Hashtable internalNameWithPrefixDict = this.m_itemcoll.List.Fields.InternalNameWithPrefixDict;
					SPChunked2DObjectArray fieldsSafeArray = this.m_itemcoll.List.Fields.FieldsSafeArray;
					while (xmlTextReader.Read())
					{
						if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "s:AttributeType")
						{
							string attribute = xmlTextReader.GetAttribute("name");
							int num = int.Parse(xmlTextReader.GetAttribute("rs:number"), NumberFormatInfo.InvariantInfo) - 1;
							if (internalNameWithPrefixDict.ContainsKey(attribute))
							{
								int num2 = (int)internalNameWithPrefixDict[attribute];
								for (int i = 0; i < 50; i++)
								{
									this.FieldsSafeArray[i, num] = fieldsSafeArray[i, num2];
								}
							}
							else
							{
								string text = attribute.Substring("ows_".Length);
								this.FieldsSafeArray[0, num] = text;
								this.FieldsSafeArray[3, num] = xmlTextReader.GetAttribute("rs:name");
								this.FieldsSafeArray[5, num] = "TRUE";
								this.FieldsSafeArray[2, num] = "Lookup";
							}
						}
					}
				}
			}
		}

		// Token: 0x0600CE52 RID: 52818 RVA: 0x00525BAC File Offset: 0x00523DAC
		private void FixFieldsHashTable()
		{
			if (this.m_htIdx2Fld == null)
			{
				return;
			}
			int dimension1Length = this.FieldsSafeArray.Dimension1Length;
			foreach (object obj in this.m_htIdx2Fld.Keys)
			{
				int num = (int)obj;
				SPField spfield = this.m_htIdx2Fld[num] as SPField;
				if (spfield != null && num < dimension1Length)
				{
					Guid id = spfield.Id;
					Guid guid = new Guid((string)this.FieldsSafeArray[1, num]);
					if (id != guid)
					{
						this.NukeHashTables();
						return;
					}
				}
			}
			if (this.m_htInternalNameDict != null)
			{
				foreach (object obj2 in this.m_htInternalNameDict.Keys)
				{
					string text = (string)obj2;
					int num2 = (int)this.m_htInternalNameDict[text];
					if (num2 < dimension1Length && text != (string)this.FieldsSafeArray[0, num2])
					{
						this.NukeHashTables();
						return;
					}
				}
			}
			if (this.m_htDisplayNameDict != null)
			{
				foreach (object obj3 in this.m_htDisplayNameDict.Keys)
				{
					string text2 = (string)obj3;
					int num2 = (int)this.m_htDisplayNameDict[text2];
					if (num2 < dimension1Length)
					{
						string text3 = (string)this.FieldsSafeArray[3, num2];
						if (!string.IsNullOrEmpty(text3) && text3.StartsWith("$Resources"))
						{
							text3 = SPUtility.GetLocalizedString(text3, "core", (uint)this.Web.UICulture.LCID);
						}
						if (text2 != text3)
						{
							this.NukeHashTables();
							return;
						}
					}
				}
			}
			if (this.m_htStaticNameDict != null)
			{
				foreach (object obj4 in this.m_htStaticNameDict.Keys)
				{
					string text4 = (string)obj4;
					int num2 = (int)this.m_htStaticNameDict[text4];
					if (num2 < dimension1Length && text4 != (string)this.FieldsSafeArray[33, num2])
					{
						this.NukeHashTables();
						return;
					}
				}
			}
			if (this.m_htInternalNameWithPrefixDict != null)
			{
				foreach (object obj5 in this.m_htInternalNameWithPrefixDict.Keys)
				{
					string text5 = (string)obj5;
					int num2 = (int)this.m_htInternalNameWithPrefixDict[text5];
					if (num2 < dimension1Length)
					{
						string text6 = (string)this.FieldsSafeArray[0, num2];
						if (string.Compare(text5, "ows_".Length, text6, 0, text6.Length) != 0)
						{
							this.NukeHashTables();
							return;
						}
					}
				}
			}
			if (this.m_htIdDict != null)
			{
				foreach (object obj6 in this.m_htIdDict.Keys)
				{
					Guid guid2 = (Guid)obj6;
					int num2 = (int)this.m_htIdDict[guid2];
					if (num2 < dimension1Length)
					{
						Guid guid = new Guid((string)this.FieldsSafeArray[1, num2]);
						if (guid2 != guid)
						{
							this.NukeHashTables();
							break;
						}
					}
				}
			}
		}

		// Token: 0x0600CE53 RID: 52819 RVA: 0x00525FC4 File Offset: 0x005241C4
		private SPField EnsureSPField(int index)
		{
			if (this.m_htIdx2Fld == null)
			{
				this.m_htIdx2Fld = new Hashtable(this.Count);
			}
			if (this.m_htIdx2Fld[index] == null)
			{
				this.m_htIdx2Fld[index] = this.CreateSPField(index);
			}
			return this.m_htIdx2Fld[index] as SPField;
		}

		// Token: 0x0600CE54 RID: 52820 RVA: 0x0052602C File Offset: 0x0052422C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Delegate)]
		public static void AddSPFieldCreatorDelegate(SPFieldCollection.CreateSPFieldCallback callback)
		{
			try
			{
				SPFieldCollection.s_fieldMutex.AcquireWriterLock(-1);
				SPFieldCollection.s_SPFieldCreatorDelegates.Add(callback);
			}
			finally
			{
				SPFieldCollection.s_fieldMutex.ReleaseWriterLock();
			}
		}

		// Token: 0x0600CE55 RID: 52821 RVA: 0x0052606C File Offset: 0x0052426C
		private SPField CreateSPField(int ifld)
		{
			SPField spfield;
			if (this.HasExternalDataSource)
			{
				spfield = SPExternalList.CreateSPFieldFromEntityField(this, ifld);
			}
			else if (ifld >= this.Count - this.ProjectedFields.Count)
			{
				spfield = this.CreateProjectedField(ifld);
			}
			else
			{
				spfield = this.CreateSPFieldFromSafeArray(ifld);
			}
			return spfield;
		}

		// Token: 0x0600CE56 RID: 52822 RVA: 0x005260B8 File Offset: 0x005242B8
		private SPField CreateProjectedField(int index)
		{
			SPFieldCollection.ProjectedField projectedField = this.projectedFields[index - (this.Count - this.ProjectedFields.Count)];
			SPFieldLookup spfieldLookup = new SPFieldLookup(this, index);
			spfieldLookup.m_strShowField = projectedField.strShowField;
			spfieldLookup.bShowFieldSet = true;
			if (!string.IsNullOrEmpty(projectedField.strWebId))
			{
				spfieldLookup.lookupWebIdSet = true;
				spfieldLookup.lookupWebId = new Guid(projectedField.strWebId);
			}
			spfieldLookup.lookupListSet = true;
			spfieldLookup.lookupList = projectedField.strList;
			spfieldLookup.isProjectedField = true;
			return spfieldLookup;
		}

		// Token: 0x0600CE57 RID: 52823 RVA: 0x00526144 File Offset: 0x00524344
		private SPField CreateSPFieldFromSafeArray(int index)
		{
			string text = (string)this.FieldsSafeArray[2, index];
			switch (SPField.GetFieldType(text))
			{
			case SPFieldType.Invalid:
			{
				Dictionary<string, string> minimalFieldTypeDefinitionCollection = this.Web.MinimalFieldTypeDefinitionCollection;
				string text2 = (string)this.FieldsSafeArray[0, index];
				if (minimalFieldTypeDefinitionCollection.ContainsKey(text))
				{
					try
					{
						SPFieldCollection.s_fieldMutex.AcquireWriterLock(-1);
						foreach (SPFieldCollection.CreateSPFieldCallback createSPFieldCallback in SPFieldCollection.s_SPFieldCreatorDelegates)
						{
							SPField spfield = createSPFieldCallback(minimalFieldTypeDefinitionCollection[text], this, text2);
							if (spfield != null)
							{
								return spfield;
							}
						}
					}
					finally
					{
						SPFieldCollection.s_fieldMutex.ReleaseWriterLock();
					}
					string text3 = minimalFieldTypeDefinitionCollection[text];
					Type dotNetFieldType = SPFieldCollection.GetDotNetFieldType(text3);
					if (!(dotNetFieldType == null))
					{
						return (SPField)Activator.CreateInstance(dotNetFieldType, new object[] { this, text2 });
					}
					string @string = SPResource.GetString("CannotCreateFieldOfGivenType", new object[] { text });
					ULS.SendTraceTag(946614637U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to create field: {0}.", new object[] { @string });
					if (this.IgnoreCustomFieldTypeErrors)
					{
						return new SPField(this, index)
						{
							IsInstalledProperly = false
						};
					}
					throw new SPException(@string);
				}
				string string2 = SPResource.GetString("CannotCreateFieldOfGivenType", new object[] { text });
				ULS.SendTraceTag(946614636U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to create field: {0}.", new object[] { string2 });
				if (this.IgnoreCustomFieldTypeErrors)
				{
					return new SPField(this, index)
					{
						IsInstalledProperly = false
					};
				}
				throw new SPException(string2);
			}
			case SPFieldType.Integer:
				return new SPFieldNumber(this, index);
			case SPFieldType.Text:
				return new SPFieldText(this, index);
			case SPFieldType.Note:
				return new SPFieldMultiLineText(this, index);
			case SPFieldType.DateTime:
				return new SPFieldDateTime(this, index);
			case SPFieldType.Choice:
				return new SPFieldChoice(this, index);
			case SPFieldType.Lookup:
				return new SPFieldLookup(this, index);
			case SPFieldType.Boolean:
				return new SPFieldBoolean(this, index);
			case SPFieldType.Number:
				return new SPFieldNumber(this, index);
			case SPFieldType.Currency:
				return new SPFieldCurrency(this, index);
			case SPFieldType.URL:
				return new SPFieldUrl(this, index);
			case SPFieldType.Computed:
				return new SPFieldComputed(this, index);
			case SPFieldType.Guid:
				return new SPFieldGuid(this, index);
			case SPFieldType.MultiChoice:
				return new SPFieldMultiChoice(this, index);
			case SPFieldType.GridChoice:
				return new SPFieldRatingScale(this, index);
			case SPFieldType.Calculated:
				return new SPFieldCalculated(this, index);
			case SPFieldType.File:
				return new SPFieldFile(this, index);
			case SPFieldType.Attachments:
				return new SPFieldAttachments(this, index);
			case SPFieldType.User:
				return new SPFieldUser(this, index);
			case SPFieldType.Recurrence:
				return new SPFieldRecurrence(this, index);
			case SPFieldType.CrossProjectLink:
				return new SPFieldCrossProjectLink(this, index);
			case SPFieldType.ModStat:
				return new SPFieldModStat(this, index);
			case SPFieldType.PageSeparator:
				return new SPFieldPageSeparator(this, index);
			case SPFieldType.WorkflowStatus:
				return new SPFieldWorkflowStatus(this, index);
			case SPFieldType.AllDayEvent:
				return new SPFieldAllDayEvent(this, index);
			case SPFieldType.WorkflowEventType:
				return new SPFieldNumber(this, index);
			case SPFieldType.Geolocation:
				return new SPFieldGeolocation(this, index);
			case SPFieldType.OutcomeChoice:
				return new OutcomeChoiceField(this, index);
			}
			return new SPField(this, index);
		}

		// Token: 0x0600CE58 RID: 52824 RVA: 0x00526494 File Offset: 0x00524694
		private string AddInternal(string strDisplayName, SPFieldType type, bool bRequired, bool bCompactName, Guid lookupListId, Guid lookupWebId, StringCollection choices)
		{
			string text = strDisplayName;
			if (type == SPFieldType.Attachments || type == SPFieldType.Recurrence || type == SPFieldType.CrossProjectLink || type == SPFieldType.Computed || type == SPFieldType.File || type == SPFieldType.AllDayEvent)
			{
				throw new InvalidOperationException();
			}
			if (type == SPFieldType.GridChoice && this.List != null && this.List.BaseType != SPBaseType.Survey)
			{
				throw new InvalidOperationException();
			}
			string text2 = (bRequired ? "TRUE" : "FALSE");
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("Field");
			if (bCompactName)
			{
				text = SPUtility.MakeAlphaDigit(strDisplayName, 8);
				if (string.IsNullOrEmpty(text))
				{
					text = SPUtility.MakeAlphaDigit(SPResource.GetString("NoTitle", new object[0]), 8);
					if (string.IsNullOrEmpty(text))
					{
						text = "X";
					}
				}
			}
			xmlTextWriter.WriteAttributeString("DisplayName", text);
			xmlTextWriter.WriteAttributeString("Type", type.ToString());
			xmlTextWriter.WriteAttributeString("Required", text2);
			if (type != SPFieldType.Lookup)
			{
				if (type != SPFieldType.Calculated)
				{
					if (type == SPFieldType.User)
					{
						xmlTextWriter.WriteAttributeString("List", "UserInfo");
					}
				}
				else
				{
					xmlTextWriter.WriteAttributeString("ResultType", "Text");
					xmlTextWriter.WriteStartElement("Formula");
					xmlTextWriter.WriteString("=\"\"");
					xmlTextWriter.WriteEndElement();
				}
			}
			else
			{
				if (lookupListId == Guid.Empty)
				{
					throw new ArgumentException();
				}
				if (lookupWebId != Guid.Empty && this.Web != null && this.Web.ID != lookupWebId && this.Web.Site != null)
				{
					SPWeb spweb = this.Web.Site.AllWebs[lookupWebId];
					spweb.Close();
				}
				xmlTextWriter.WriteAttributeString("List", lookupListId.ToString("B").ToUpper(CultureInfo.InvariantCulture));
				if (lookupWebId != Guid.Empty)
				{
					xmlTextWriter.WriteAttributeString("WebId", lookupWebId.ToString());
				}
				else if (this.m_List == null)
				{
					xmlTextWriter.WriteAttributeString("WebId", this.Web.ID.ToString());
				}
			}
			if (choices != null)
			{
				xmlTextWriter.WriteStartElement("CHOICES");
				foreach (string text3 in choices)
				{
					xmlTextWriter.WriteStartElement("CHOICE");
					xmlTextWriter.WriteString(text3);
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			stringWriter.Flush();
			stringWriter.Close();
			text = this.AddFieldAsXml(stringBuilder.ToString());
			if (bCompactName)
			{
				try
				{
					SPField fieldByInternalName = this.GetFieldByInternalName(text, false);
					if (fieldByInternalName != null)
					{
						fieldByInternalName.Title = strDisplayName;
						fieldByInternalName.Update();
					}
				}
				catch
				{
				}
			}
			return text;
		}

		// Token: 0x0600CE59 RID: 52825 RVA: 0x005267AC File Offset: 0x005249AC
		private void RemoveJSLinkIfNecessary(XmlElement xroot)
		{
			if (!SPWebPartManager.CanUserScript(this.Web))
			{
				XmlAttribute xmlAttribute = xroot.Attributes["JSLink"];
				if (xmlAttribute != null)
				{
					ULS.SendTraceTag(9203911U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Monitorable, "Failed to Set FieldXml for JSLink {0} in List{1} at Web {2}", new object[]
					{
						xmlAttribute.Value,
						this.List.Title,
						this.List.ParentWeb.Url
					});
					xroot.Attributes.Remove(xmlAttribute);
				}
			}
		}

		// Token: 0x0600CE5A RID: 52826 RVA: 0x00526830 File Offset: 0x00524A30
		private string AddFieldToWeb(string strXml, bool checkDisplayName, bool isMigration, bool ignoreExistsError, Guid featureId, Guid solutionId)
		{
			SPSite site = this.m_web.Site;
			this.m_web.CheckAccessContentTypesPermission(true);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			this.RemoveJSLinkIfNecessary(documentElement);
			string namedStringItem = SPGlobal.GetNamedStringItem(documentElement, "DisplayName");
			string text = SPGlobal.GetNamedStringItem(documentElement, "Name");
			bool flag = false;
			string text2 = null;
			string namedStringItem2 = SPGlobal.GetNamedStringItem(documentElement, "StaticName");
			Guid guid;
			this.FixFieldV3Attrs(xmlDocument, documentElement, out guid, out text2);
			if (text == null)
			{
				text = text2;
				SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Name", text);
				flag = true;
			}
			string namedStringItem3 = SPGlobal.GetNamedStringItem(documentElement, "RelationshipDeleteBehavior");
			if (!string.IsNullOrEmpty(namedStringItem3) && string.Compare(namedStringItem3, "None", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new SPException(SPResource.GetString("LookupRelationshipsSiteColumnsCannotHaveRI", new object[0]));
			}
			string text3 = ((text != null) ? text : namedStringItem);
			SPFieldCollection availableFields = this.m_web.AvailableFields;
			if (checkDisplayName)
			{
				try
				{
					SPField spfield = availableFields[namedStringItem];
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { namedStringItem }));
				}
				catch (ArgumentException)
				{
				}
			}
			int num = 0;
			while (availableFields.GetFieldByInternalName(text3, false) != null && !isMigration)
			{
				if (!flag)
				{
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { text3 }));
				}
				num++;
				text3 += num.ToString(CultureInfo.InvariantCulture);
				if (namedStringItem2 == null)
				{
					SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "StaticName", text3);
				}
			}
			if (num > 0)
			{
				SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Name", text3);
			}
			string namedStringItem4 = SPGlobal.GetNamedStringItem(documentElement, "Type");
			if (SPField.GetTypeOrBaseTypeIfTypeIsInvalid(this, namedStringItem4) == SPFieldType.Invalid)
			{
				throw new SPException(SPResource.GetString("InvalidFieldType", new object[] { namedStringItem4 }));
			}
			SPUtility.FixXmlForDependentLookup(xmlDocument, documentElement);
			SPFieldCalculated.CheckFormulaForTemplate(this.Web, xmlDocument, documentElement);
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddContentTypeToScope(new Guid?(site.ID), new byte?(0), guid.ToByteArray(), this.m_web.StoreRelativeUrl, documentElement.OuterXml, null, null, null, (featureId != Guid.Empty) ? new Guid?(featureId) : null, (solutionId != Guid.Empty) ? new Guid?(solutionId) : null, null))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					if (ignoreExistsError && returnValue == 85)
					{
						ULS.SendTraceTag(2221015U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "The specified field xml cannot be added to this web {0} because it is already there. Field schema xml: {1}", new object[]
						{
							this.m_web.StoreRelativeUrl,
							strXml
						});
					}
					else
					{
						this.m_web.Request.ThrowError(returnValue);
					}
				}
			}
			return text3;
		}

		// Token: 0x0600CE5B RID: 52827 RVA: 0x00526B60 File Offset: 0x00524D60
		private void DeleteFromWeb(SPField fld)
		{
			this.m_web.CheckAccessContentTypesPermission(true);
			SPSite site = this.m_web.Site;
			SqlSession sqlSession = site.SqlSession;
			if (site.ContentTypesAndFieldActivationPending)
			{
				SPFeatureActivationManager.ProvisionFieldsAndContentTypes(site);
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteFieldTemplateInScope(new Guid?(site.ID), this.m_web.StoreRelativeUrl, new Guid?(fld.Id), fld.InternalName, new int?(SPBaseFieldId.BaseTypesFromFieldId(fld.Id))))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue == 4307)
				{
					throw new SPException(SPResource.GetString("ColumnTemplateInUse", new object[0]));
				}
			}
		}

		// Token: 0x0600CE5C RID: 52828 RVA: 0x00526C28 File Offset: 0x00524E28
		private void NukeHashTables()
		{
			this.InternalNameDict = null;
			this.DisplayNameDict = null;
			this.InternalNameWithPrefixDict = null;
			this.StaticNameDict = null;
			this.IdDict = null;
			this.m_htIdx2Fld = null;
		}

		// Token: 0x0600CE5D RID: 52829 RVA: 0x00526C54 File Offset: 0x00524E54
		internal void SetFieldsStateAsDirty()
		{
			this.SetFieldsStateAsDirty(true);
		}

		// Token: 0x0600CE5E RID: 52830 RVA: 0x00526C60 File Offset: 0x00524E60
		internal void SetFieldsStateAsDirty(bool fResetCTCol)
		{
			this.FieldsSafeArray = null;
			this.m_arrFieldSchemaInited = false;
			this.FieldsSafeArrayFullXML = null;
			this.m_arrFieldSchemaFullInited = false;
			this.projectedFields = null;
			this.m_strExtendedFieldsXml.Clear();
			this.NukeHashTables();
			if (this.m_List != null)
			{
				this.m_List.DirtyProps();
				this.m_List.Lists.SetListsStateAsDirty();
				if (fResetCTCol)
				{
					this.m_List.ResetContentTypes();
				}
			}
			if (this.m_web != null)
			{
				this.m_web.Invalidate(SPContentTypeClass.Field);
			}
		}

		// Token: 0x0600CE5F RID: 52831 RVA: 0x00526CE8 File Offset: 0x00524EE8
		internal void AddFieldAsXmlToWeb(string schemaXml, SPAddFieldOptions op, Guid featureId, Guid solutionId)
		{
			if (this.m_List != null)
			{
				ULS.SendTraceTag(1731294581U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "The specified field xml cannot be added because it is bound to a list. SPList Id: {0}. Field schema xml: {1}", new object[]
				{
					this.m_List.ID.ToString("B"),
					schemaXml
				});
				throw new InvalidOperationException();
			}
			bool flag = (op & SPAddFieldOptions.AddFieldCheckDisplayName) != SPAddFieldOptions.Default;
			string text = this.AddFieldToWeb(schemaXml, flag, false, true, featureId, solutionId);
			this.SetFieldsStateAsDirty();
			SPField fieldByInternalName = this.GetFieldByInternalName(text);
			fieldByInternalName.OnAdded(op);
			string typeName = fieldByInternalName.FieldTypeDefinition.TypeName;
			FieldsTrackLog fieldsTrackLog = new FieldsTrackLog("Add", typeName, "SPWeb");
			SPSimpleUsageEventLog.WriteLog(fieldsTrackLog);
		}

		// Token: 0x0600CE60 RID: 52832 RVA: 0x00526D98 File Offset: 0x00524F98
		internal string AddFieldAsXmlInternal(string schemaXml, bool addToDefaultView, SPAddFieldOptions op)
		{
			return this.AddFieldAsXmlInternal(schemaXml, addToDefaultView, op, false, true);
		}

		// Token: 0x0600CE61 RID: 52833 RVA: 0x00526DA8 File Offset: 0x00524FA8
		internal string AddFieldAsXmlInternal(string schemaXml, bool addToDefaultView, SPAddFieldOptions op, bool isMigration, bool fResetCTCol)
		{
			if (!SPKillSwitch.IsActivated(SPFieldCollection.BcsSiteColumnBugFix, "2018-04-18", "SOX_BusinessConnectivityServices"))
			{
				ULS.SendTraceTag(37298763U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "BcsSiteColumnBugFix killswitch is inactive");
				return this.AddFieldAsXml(schemaXml, addToDefaultView, op, isMigration, fResetCTCol);
			}
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection", new object[0]));
			}
			string text = null;
			bool flag = (op & SPAddFieldOptions.AddFieldCheckDisplayName) != SPAddFieldOptions.Default;
			string text4;
			if (this.m_List != null)
			{
				Guid guid;
				string text3;
				string text2 = this.TranslateFieldSchema(schemaXml, out guid, out text3, out text);
				SPField fieldById = this.GetFieldById(guid, false);
				if (fieldById != null)
				{
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { guid.ToString() }));
				}
				if (string.IsNullOrEmpty(text3))
				{
					throw new SPException(SPResource.GetString("NoDisplayName", new object[0]));
				}
				if (flag && this.DisplayNameDict.ContainsKey(text3))
				{
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { text3 }));
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
				if (addToDefaultView)
				{
					op |= SPAddFieldOptions.AddFieldToDefaultView;
				}
				text4 = this.m_List.Lists.Web.Request.AddField(this.m_List.Lists.Web.Url, this.m_List.InternalName, text2, (int)op);
				this.SetFieldsStateAsDirty(fResetCTCol);
			}
			else
			{
				text4 = this.AddFieldToWeb(schemaXml, flag, isMigration, false, Guid.Empty, Guid.Empty);
				this.SetFieldsStateAsDirty(fResetCTCol);
			}
			SPField fieldByInternalName = this.GetFieldByInternalName(text4);
			bool flag2 = false;
			if (this.m_List != null && text != null && text != fieldByInternalName.InternalName)
			{
				fieldByInternalName.StaticName = fieldByInternalName.InternalName;
				flag2 = true;
			}
			else if (this.m_List == null && !flag2 && fieldByInternalName.TitleResource != null && !fieldByInternalName.IsTaxField)
			{
				fieldByInternalName.TitleResource.SetValueForUICulture(CultureInfo.CurrentUICulture, fieldByInternalName.InternalName);
				flag2 = true;
			}
			if (flag2)
			{
				fieldByInternalName.Update();
			}
			fieldByInternalName.OnAdded(op);
			if (string.CompareOrdinal(fieldByInternalName.TypeAsKnownString, "Geolocation") == 0)
			{
				if (fieldByInternalName.Type == SPFieldType.Geolocation)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDNORMALUSAGE);
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDEXTENDEDUSAGE);
				}
				if (string.CompareOrdinal(fieldByInternalName.ColName, "geography1") == 0 && this.m_List != null && this.m_List.BaseTemplate == SPListTemplateType.Contacts)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDINCONTACTLISTS);
				}
			}
			string text5 = "SPWeb";
			if (this.m_List != null)
			{
				text5 = this.m_List.GetType().Name;
			}
			string typeName = fieldByInternalName.FieldTypeDefinition.TypeName;
			FieldsTrackLog fieldsTrackLog = new FieldsTrackLog("Add", typeName, text5);
			SPSimpleUsageEventLog.WriteLog(fieldsTrackLog);
			return text4;
		}

		// Token: 0x0600CE62 RID: 52834 RVA: 0x00527078 File Offset: 0x00525278
		internal string AddFieldAsXml(string schemaXml, bool addToDefaultView, SPAddFieldOptions addFieldOptions, bool isMigration, bool resetContentTypes)
		{
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection", new object[0]));
			}
			string text = null;
			bool flag = (addFieldOptions & SPAddFieldOptions.AddFieldCheckDisplayName) != SPAddFieldOptions.Default;
			string text4;
			if (this.m_List != null)
			{
				Guid guid;
				string text3;
				string text2 = this.TranslateFieldSchema(schemaXml, out guid, out text3, out text);
				bool flag2 = this.GetFieldById(guid, false) != null;
				if (flag2)
				{
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { guid.ToString() }));
				}
				if (string.IsNullOrEmpty(text3))
				{
					throw new SPException(SPResource.GetString("NoDisplayName", new object[0]));
				}
				if (flag && this.DisplayNameDict.ContainsKey(text3))
				{
					throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { text3 }));
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
				if (addToDefaultView)
				{
					addFieldOptions |= SPAddFieldOptions.AddFieldToDefaultView;
				}
				text4 = this.m_List.Lists.Web.Request.AddField(this.m_List.Lists.Web.Url, this.m_List.InternalName, text2, (int)addFieldOptions);
			}
			else
			{
				text4 = this.AddFieldToWeb(schemaXml, flag, isMigration, false, Guid.Empty, Guid.Empty);
			}
			this.SetFieldsStateAsDirty(resetContentTypes);
			SPField fieldByInternalName = this.GetFieldByInternalName(text4);
			fieldByInternalName.OnAdded(addFieldOptions);
			if (this.m_List != null && text != null && text != fieldByInternalName.InternalName)
			{
				fieldByInternalName.StaticName = fieldByInternalName.InternalName;
				fieldByInternalName.Update();
			}
			else if (this.m_List == null && fieldByInternalName.TitleResource != null && !fieldByInternalName.IsTaxField)
			{
				fieldByInternalName.TitleResource.SetValueForUICulture(CultureInfo.CurrentUICulture, fieldByInternalName.InternalName);
				fieldByInternalName.Update();
			}
			if ("Geolocation".Equals(fieldByInternalName.TypeAsKnownString, StringComparison.OrdinalIgnoreCase))
			{
				if (fieldByInternalName.Type == SPFieldType.Geolocation)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDNORMALUSAGE);
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDEXTENDEDUSAGE);
				}
				if ("geography1".Equals(fieldByInternalName.ColName, StringComparison.OrdinalIgnoreCase) && this.m_List != null && this.m_List.BaseTemplate == SPListTemplateType.Contacts)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_GEOLOCATIONFIELDINCONTACTLISTS);
				}
			}
			string text5 = ((this.m_List == null) ? "SPWeb" : this.m_List.GetType().Name);
			FieldsTrackLog fieldsTrackLog = new FieldsTrackLog("Add", fieldByInternalName.FieldTypeDefinition.TypeName, text5);
			SPSimpleUsageEventLog.WriteLog(fieldsTrackLog);
			return text4;
		}

		// Token: 0x0600CE63 RID: 52835 RVA: 0x00527300 File Offset: 0x00525500
		private bool FixFieldV3Attrs(XmlDocument xd, XmlElement xe, out Guid fid, out string name)
		{
			string[] array = new string[] { "ID", "SourceID", "StaticName" };
			bool flag = false;
			name = null;
			fid = Guid.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				string text2 = SPGlobal.GetNamedStringItem(xe, text);
				if (text2 == null || text2.Length == 0)
				{
					flag = true;
					string text3;
					if ((text3 = text) != null)
					{
						if (!(text3 == "ID"))
						{
							if (!(text3 == "SourceID"))
							{
								if (text3 == "StaticName")
								{
									text2 = SPGlobal.GetNamedStringItem(xe, "Name");
									if (text2 == null || text2.Length == 0)
									{
										text2 = SPUtility.GetLocalizedString(SPGlobal.GetNamedStringItem(xe, "DisplayName"), "core", (uint)this.Web.UICulture.LCID);
									}
									string text4 = XmlConvert.EncodeLocalName(text2);
									if (text4 != text2)
									{
										text2 = SPStringUtility.EscapedCodeToLower(text4);
									}
									name = text4;
								}
							}
							else if (this.m_List != null)
							{
								text2 = this.m_List.ID.ToString("B");
							}
							else
							{
								text2 = this.m_web.ID.ToString("B");
							}
						}
						else
						{
							fid = Guid.NewGuid();
							text2 = fid.ToString("B");
						}
					}
					SPGlobal.SetNamedStringItem(xd, xe, text, text2);
				}
				else if (i == 0)
				{
					fid = new Guid(text2);
					string text5 = fid.ToString("B");
					if (text2 != text5)
					{
						text2 = text5;
						flag = true;
						SPGlobal.SetNamedStringItem(xd, xe, text, text2);
					}
				}
				else if (i == 2)
				{
					name = text2;
				}
			}
			return flag;
		}

		// Token: 0x0600CE64 RID: 52836 RVA: 0x005274C8 File Offset: 0x005256C8
		private static Type GetDotNetFieldType(string sTypeName)
		{
			Type type = null;
			try
			{
				type = SPTypeSerializer.DeserializeType(sTypeName, true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1667789108U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to determine the field type '{0}': {1}", new object[]
				{
					sTypeName,
					ex.ToString()
				});
			}
			if (type == null)
			{
				string text = sTypeName.Replace("14.0.0.0", "15.0.0.0");
				try
				{
					type = SPTypeSerializer.DeserializeType(text, true);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(591555U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Failed to determine the field type '{0}': {1}", new object[]
					{
						text,
						ex2.ToString()
					});
				}
			}
			return type;
		}

		// Token: 0x0600CE65 RID: 52837 RVA: 0x00527588 File Offset: 0x00525788
		private string TranslateFieldSchema(string schemaXml, out Guid fid, out string strDisp, out string strStaticNew)
		{
			StringBuilder stringBuilder = new StringBuilder(schemaXml.Length);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlAttribute xmlAttribute = documentElement.Attributes["DisplayName"];
			this.RemoveJSLinkIfNecessary(documentElement);
			if (xmlAttribute != null)
			{
				strDisp = xmlAttribute.Value;
			}
			else
			{
				strDisp = string.Empty;
			}
			xmlAttribute = documentElement.Attributes["StaticName"];
			strStaticNew = null;
			string text;
			bool flag = this.FixFieldV3Attrs(xmlDocument, documentElement, out fid, out text);
			string namedStringItem = SPGlobal.GetNamedStringItem(documentElement, "Type");
			if (SPField.GetFieldType(namedStringItem) == SPFieldType.Calculated && this.m_List != null)
			{
				XmlNode xmlNode = documentElement.SelectSingleNode("FieldRefs");
				if (xmlNode != null)
				{
					documentElement.RemoveChild(xmlNode);
					flag = true;
				}
			}
			bool namedBoolItem = SPGlobal.GetNamedBoolItem(documentElement, "RichText");
			if (SPField.GetFieldType(namedStringItem) == SPFieldType.Note && this.m_List != null && namedBoolItem)
			{
				XmlNode xmlNode2 = documentElement.SelectSingleNode("Default");
				if (xmlNode2 != null)
				{
					SPStringCallback spstringCallback = new SPStringCallback();
					this.Web.Request.GetSafeHtml(xmlNode2.InnerText, false, spstringCallback);
					xmlNode2.InnerText = spstringCallback.StringResult;
					flag = true;
				}
			}
			if (flag)
			{
				if (xmlAttribute == null)
				{
					strStaticNew = text;
				}
				if (xmlAttribute == null && this.m_List != null)
				{
					int num = 0;
					while (this.GetFieldByInternalName(text, false) != null)
					{
						num++;
						text += num.ToString(CultureInfo.InvariantCulture);
						SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "StaticName", text);
					}
				}
				xmlDocument.WriteTo(xmlTextWriter);
				xmlTextWriter.Flush();
				xmlTextWriter.Close();
				return stringBuilder.ToString();
			}
			xmlTextWriter.Close();
			return schemaXml;
		}

		// Token: 0x0600CE66 RID: 52838 RVA: 0x0052776C File Offset: 0x0052596C
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600CE67 RID: 52839 RVA: 0x00527775 File Offset: 0x00525975
		internal override void Undirty()
		{
			this.Undirty(false);
		}

		// Token: 0x0600CE68 RID: 52840 RVA: 0x0052777E File Offset: 0x0052597E
		internal void Undirty(bool bGetFullXML)
		{
			this.EnsureFieldsData(bGetFullXML);
		}

		// Token: 0x0600CE69 RID: 52841 RVA: 0x00527788 File Offset: 0x00525988
		internal int GetIndexForInternalName(string internalName)
		{
			if (this.InternalNameDict.ContainsKey(internalName))
			{
				return (int)this.InternalNameDict[internalName];
			}
			throw new SPException(SPResource.GetString("FieldNotFound", new object[] { internalName }));
		}

		// Token: 0x0600CE6A RID: 52842 RVA: 0x005277D0 File Offset: 0x005259D0
		internal void GetInternalAndDisplayNamesByIndex(int iIndex, out string IntName, out string DispName)
		{
			if (iIndex < 0 || iIndex >= this.Count)
			{
				IntName = string.Empty;
				DispName = string.Empty;
			}
			this.EnsureFieldsData(false);
			if (this.HasExternalDataSource)
			{
				IEnumerator<IField> enumerator = null;
				enumerator = this.EntityFieldCollection.GetEnumerator();
				SPExternalList.MoveNextViableAsSPField(ref enumerator);
				for (int i = 0; i < this.Count; i++)
				{
					if (i == iIndex)
					{
						if (enumerator.Current != null)
						{
							IntName = enumerator.Current.Name;
						}
						else
						{
							IntName = string.Empty;
						}
						DispName = IntName;
						return;
					}
					SPExternalList.MoveNextViableAsSPField(ref enumerator);
				}
				throw new ArgumentOutOfRangeException("iIndex");
			}
			IntName = (string)this.FieldsSafeArray[0, iIndex];
			DispName = (string)this.FieldsSafeArray[3, iIndex];
			if (!string.IsNullOrEmpty(DispName) && DispName.StartsWith("$Resources"))
			{
				DispName = SPUtility.GetLocalizedString(DispName, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
		}

		// Token: 0x0600CE6B RID: 52843 RVA: 0x005278BD File Offset: 0x00525ABD
		public SPField CreateNewField(string typeName, string displayName)
		{
			if (this.HasExternalDataSource)
			{
				SPExternalList.ThrowNotSupportedExceptionForMethod("CreateNewField", base.GetType());
			}
			return this.CreateNewFieldInternal(typeName, displayName);
		}

		// Token: 0x0600CE6C RID: 52844 RVA: 0x005278E0 File Offset: 0x00525AE0
		private Type GetDotNetTypeForFieldType(string typeName)
		{
			SPFieldTypeDefinitionCollection fieldTypeDefinitionCollection = this.Web.FieldTypeDefinitionCollection;
			string text = null;
			Type type = null;
			if (fieldTypeDefinitionCollection[typeName] != null)
			{
				text = fieldTypeDefinitionCollection[typeName].FieldTypeClass;
			}
			if (!string.IsNullOrEmpty(text))
			{
				type = SPFieldCollection.GetDotNetFieldType(text);
			}
			if (type == null)
			{
				throw new SPException(SPResource.GetString("CannotCreateFieldOfGivenType", new object[] { typeName }));
			}
			return type;
		}

		// Token: 0x0600CE6D RID: 52845 RVA: 0x00527948 File Offset: 0x00525B48
		internal SPField CreateNewFieldInternal(string typeName, string displayName)
		{
			Type dotNetTypeForFieldType = this.GetDotNetTypeForFieldType(typeName);
			return (SPField)Activator.CreateInstance(dotNetTypeForFieldType, new object[] { this, typeName, displayName });
		}

		// Token: 0x0600CE6E RID: 52846 RVA: 0x00527980 File Offset: 0x00525B80
		internal SPField CreateNewFieldWithInternalName(string typeName, string internalName)
		{
			Type dotNetTypeForFieldType = this.GetDotNetTypeForFieldType(typeName);
			SPField spfield = (SPField)Activator.CreateInstance(dotNetTypeForFieldType, new object[] { this, internalName });
			spfield.m_strTypeNameExternalData = typeName;
			return spfield;
		}

		// Token: 0x0600CE6F RID: 52847 RVA: 0x005279B9 File Offset: 0x00525BB9
		[ClientCallableMethod(Name = "GetByInternalNameOrTitle", CacheReturnValue = true, OperationType = OperationType.Read)]
		public SPField GetField([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strName)
		{
			return this.GetField(strName, true);
		}

		// Token: 0x0600CE70 RID: 52848 RVA: 0x005279C4 File Offset: 0x00525BC4
		internal SPField GetField(string strName, bool bThrowException)
		{
			this.EnsureFieldsData(false);
			SPField spfield = this.GetFieldByInternalName(strName, false);
			if (spfield == null)
			{
				spfield = this.GetFieldByDisplayName(strName, false);
			}
			if (spfield == null)
			{
				spfield = this.TryGetFieldByStaticName(strName);
			}
			if (spfield == null && SPContext.Current != null && SPContext.Current.IsDesignTime && strName != "ContentTypeId")
			{
				try
				{
					SPContentType contentType = SPContext.Current.ContentType;
					if (contentType != null)
					{
						spfield = contentType.Fields.GetFieldByInternalName(strName, false);
						if (spfield == null)
						{
							spfield = contentType.Fields.GetFieldByDisplayName(strName, false);
						}
					}
				}
				catch (InvalidOperationException)
				{
					if (bThrowException)
					{
						throw;
					}
				}
			}
			if (spfield == null && bThrowException)
			{
				throw new ArgumentException(SPResource.GetString("FieldGoneByName", new object[] { strName }));
			}
			return spfield;
		}

		// Token: 0x0600CE71 RID: 52849 RVA: 0x00527A88 File Offset: 0x00525C88
		public bool ContainsField(string fieldName)
		{
			bool flag = this.DisplayNameDict.ContainsKey(fieldName);
			if (flag)
			{
				return true;
			}
			flag = this.InternalNameDict.ContainsKey(fieldName);
			return flag || this.InternalNameWithPrefixDict.ContainsKey(fieldName);
		}

		// Token: 0x0600CE72 RID: 52850 RVA: 0x00527AC7 File Offset: 0x00525CC7
		public bool ContainsFieldWithStaticName(string staticName)
		{
			return this.StaticNameDict.ContainsKey(staticName);
		}

		// Token: 0x0600CE73 RID: 52851 RVA: 0x00527AD5 File Offset: 0x00525CD5
		public bool Contains(Guid fieldId)
		{
			return this.IdDict.Contains(fieldId);
		}

		// Token: 0x0600CE74 RID: 52852 RVA: 0x00527AE8 File Offset: 0x00525CE8
		public SPField GetFieldByInternalName(string strName)
		{
			return this.GetFieldByInternalName(strName, true);
		}

		// Token: 0x0600CE75 RID: 52853 RVA: 0x00527AF4 File Offset: 0x00525CF4
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal SPField GetFieldByInternalName(string strName, bool bThrowException)
		{
			if (!string.IsNullOrEmpty(strName))
			{
				try
				{
					object obj = this.InternalNameDict[strName];
					if (obj != null)
					{
						return this[(int)obj];
					}
					obj = this.InternalNameWithPrefixDict[strName];
					if (obj != null)
					{
						return this[(int)obj];
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1698195300U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Exception thrown while fetching field by internal name '{0}' {1}", new object[]
					{
						strName,
						ex.ToString()
					});
					if (bThrowException)
					{
						throw;
					}
				}
			}
			if (bThrowException)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					SPResource.GetString("FieldGoneByName", new object[] { strName }),
					" ",
					(this.m_web != null) ? this.m_web.Url : "",
					" ",
					(this.m_List != null) ? this.m_List.RootFolderUrl : ""
				}));
			}
			return null;
		}

		// Token: 0x0600CE76 RID: 52854 RVA: 0x00527C1C File Offset: 0x00525E1C
		internal string GetViewFieldsForContextualListItem()
		{
			if (this.HasExternalDataSource)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(2048);
			IDictionaryEnumerator enumerator = this.InternalNameDict.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int num = (int)enumerator.Value;
				string text = (string)this.FieldsSafeArray[2, num];
				SPFieldType typeOrBaseTypeIfTypeIsInvalid = SPField.GetTypeOrBaseTypeIfTypeIsInvalid(this, text);
				if (typeOrBaseTypeIfTypeIsInvalid != SPFieldType.Note)
				{
					stringBuilder.Append("<FieldRef Name=\"");
					stringBuilder.Append((string)enumerator.Key);
					stringBuilder.Append("\"/>");
				}
			}
			if (stringBuilder.Length != 0)
			{
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x0600CE77 RID: 52855 RVA: 0x00527CBC File Offset: 0x00525EBC
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal SPField GetFieldById(Guid fieldId, bool bThrowException)
		{
			object obj = this.IdDict[fieldId];
			if (obj != null)
			{
				return this[(int)obj];
			}
			if (bThrowException)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					SPResource.GetString("NonExistantField", new object[0]),
					" ",
					fieldId.ToString("B"),
					" ",
					(this.m_web != null) ? this.m_web.Url : "",
					" ",
					(this.m_List != null) ? this.m_List.RootFolderUrl : ""
				}));
			}
			return null;
		}

		// Token: 0x0600CE78 RID: 52856 RVA: 0x00527D79 File Offset: 0x00525F79
		public string Add(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException();
			}
			return this.AddFieldAsXml(field.SchemaXmlWithResourceTokens, false, SPAddFieldOptions.AddFieldInternalNameHint);
		}

		// Token: 0x0600CE79 RID: 52857 RVA: 0x00527D94 File Offset: 0x00525F94
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
		internal SPField Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPField field)
		{
			string text = this.Add(field);
			return this.GetFieldByInternalName(text);
		}

		// Token: 0x0600CE7A RID: 52858 RVA: 0x00527DB4 File Offset: 0x00525FB4
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to get the field.")]
		[ClientCallableExceptionConstraint(FixedId = "g", ErrorType = typeof(SPException), Condition = "One or more field types are not installed properly.", ErrorCode = -2130575340)]
		[ClientCallableExceptionConstraint(FixedId = "f", ErrorType = typeof(SPException), Condition = "Formula is empty for the calculated field type.", ErrorCode = -2130575199)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "Functionality is unavailable for fields not associated with a list OR User tried to add a new field using a duplicate ID OR User tried to add a relationship behavior to a Site column OR User tried to update a config db while object has been changed by another user OR User tried to add a field without specifying a display name OR User tried to set UCC to true for a field which cannot be set to false", ErrorCode = -2146232832)]
		[ClientCallableExceptionConstraint(FixedId = "e", ErrorType = typeof(ArgumentException), Condition = "Field with the specified internal name or title does not exist in the collection at the given scope.")]
		[ClientCallableExceptionConstraint(FixedId = "d", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a join throttle failure.", ErrorCode = -2147024749)]
		[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a throttle failure.", ErrorCode = -2147024860)]
		[ClientCallableMethod(Name = "AddField", ClientLibraryTargets = ClientLibraryTargets.RESTful, ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
		internal SPField Add_Rest(SPFieldCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("paramters");
			}
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection", new object[0]));
			}
			string text = this.AddInternal(parameters.Title, (SPFieldType)parameters.Type, parameters.Required, parameters.IsCompactName, parameters.LookupListId, parameters.LookupWebId, parameters.Choices);
			SPField fieldByInternalName = this.GetFieldByInternalName(text, false);
			SPFieldLookup spfieldLookup = fieldByInternalName as SPFieldLookup;
			if (spfieldLookup != null && !string.IsNullOrEmpty(parameters.LookupFieldName))
			{
				spfieldLookup.LookupField = parameters.LookupFieldName;
				spfieldLookup.Update();
			}
			return fieldByInternalName;
		}

		// Token: 0x0600CE7B RID: 52859 RVA: 0x00527E54 File Offset: 0x00526054
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPField Create_Rest(SPFieldEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("paramters");
			}
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection", new object[0]));
			}
			if (parameters.Type == SPFieldType.Lookup)
			{
				throw new SPException(SPResource.GetString("UseAddFieldInstead", new object[0]));
			}
			string text = this.Add(parameters.Title, parameters.Type, parameters.Required);
			SPField fieldByInternalName = this.GetFieldByInternalName(text, false);
			if (fieldByInternalName != null && RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(fieldByInternalName);
				fieldByInternalName.Update();
			}
			return fieldByInternalName;
		}

		// Token: 0x0600CE7C RID: 52860 RVA: 0x00527EEA File Offset: 0x005260EA
		public string Add(string strDisplayName, SPFieldType type, bool bRequired)
		{
			return this.Add(strDisplayName, type, bRequired, false, null);
		}

		// Token: 0x0600CE7D RID: 52861 RVA: 0x00527EF8 File Offset: 0x005260F8
		public string Add(string strDisplayName, SPFieldType type, bool bRequired, bool bCompactName, StringCollection choices)
		{
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection", new object[0]));
			}
			if (type == SPFieldType.Lookup)
			{
				throw new SPException(SPResource.GetString("UseAddLookupInstead", new object[0]));
			}
			return this.AddInternal(strDisplayName, type, bRequired, bCompactName, Guid.Empty, Guid.Empty, choices);
		}

		// Token: 0x0600CE7E RID: 52862 RVA: 0x00527F54 File Offset: 0x00526154
		public string AddLookup(string displayName, Guid lookupListId, bool bRequired)
		{
			return this.AddInternal(displayName, SPFieldType.Lookup, bRequired, false, lookupListId, Guid.Empty, null);
		}

		// Token: 0x0600CE7F RID: 52863 RVA: 0x00527F68 File Offset: 0x00526168
		[ClientCallableMethod(Name = "AddDependentLookup", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ReturnObjectIdentity = true, AddReturnValueToCollection = true)]
		internal SPField AddDependentLookup_Client(string displayName, SPField primaryLookupField, string lookupField)
		{
			string text = this.AddDependentLookup(displayName, primaryLookupField.Id);
			SPField fieldByInternalName = this.GetFieldByInternalName(text);
			SPFieldLookup spfieldLookup = fieldByInternalName as SPFieldLookup;
			spfieldLookup.LookupField = lookupField;
			spfieldLookup.Update();
			return fieldByInternalName;
		}

		// Token: 0x0600CE80 RID: 52864 RVA: 0x00527FA0 File Offset: 0x005261A0
		[ClientCallableMethod(Name = "AddDependentLookupField", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPField AddDependentLookup_Rest(string displayName, Guid primaryLookupFieldId, string showField)
		{
			string text = this.AddDependentLookup(displayName, primaryLookupFieldId);
			SPField fieldByInternalName = this.GetFieldByInternalName(text);
			SPFieldLookup spfieldLookup = fieldByInternalName as SPFieldLookup;
			spfieldLookup.LookupField = showField;
			spfieldLookup.Update();
			return fieldByInternalName;
		}

		// Token: 0x0600CE81 RID: 52865 RVA: 0x00527FD3 File Offset: 0x005261D3
		public string AddDependentLookup(string displayName, Guid primaryLookupFieldId)
		{
			return this.AddDependentLookupInternal(displayName, primaryLookupFieldId, null, SPAddFieldOptions.Default);
		}

		// Token: 0x0600CE82 RID: 52866 RVA: 0x00527FE0 File Offset: 0x005261E0
		internal string AddDependentLookupInternal(string displayName, Guid primaryLookupFieldId, string strShowField, SPAddFieldOptions op)
		{
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			if (primaryLookupFieldId == Guid.Empty)
			{
				throw new ArgumentNullException("primaryLookupFieldId");
			}
			SPFieldLookup spfieldLookup = this.GetFieldById(primaryLookupFieldId, false) as SPFieldLookup;
			if (spfieldLookup == null || spfieldLookup.IsDependentLookup)
			{
				throw new SPException(SPResource.GetString("InvalidPrimaryLookup", new object[0]));
			}
			SPFieldLookup spfieldLookup2 = this.CreateNewField("Lookup", displayName) as SPFieldLookup;
			if (spfieldLookup2 == null)
			{
				throw new SPException(SPResource.GetString("CannotCreateFieldOfGivenType", new object[] { "Lookup" }));
			}
			bool flag = false;
			SPList parentList = spfieldLookup.ParentList;
			if (parentList != null)
			{
				SPView defaultView = parentList.DefaultView;
				if (defaultView != null)
				{
					SPViewFieldCollection viewFields = defaultView.ViewFields;
					if (viewFields != null && viewFields.Exists(spfieldLookup.InternalName))
					{
						flag = true;
					}
				}
			}
			spfieldLookup2.LookupList = spfieldLookup.LookupList;
			spfieldLookup2.LookupWebId = spfieldLookup.LookupWebId;
			if (!string.IsNullOrEmpty(strShowField))
			{
				spfieldLookup2.LookupField = strShowField;
			}
			spfieldLookup2.PrimaryFieldId = spfieldLookup.Id.ToString();
			spfieldLookup2.ReadOnlyField = true;
			spfieldLookup2.AllowMultipleValues = spfieldLookup.AllowMultipleValues;
			spfieldLookup2.UnlimitedLengthInDocumentLibrary = spfieldLookup.UnlimitedLengthInDocumentLibrary;
			if (this.Web.RegionalSettings.IsRightToLeft)
			{
				spfieldLookup2.Direction = spfieldLookup.Direction;
			}
			string text;
			if (this.List == null)
			{
				spfieldLookup2.Group = spfieldLookup.Group;
				text = this.Add(spfieldLookup2);
			}
			else
			{
				text = this.AddFieldAsXml(spfieldLookup2.SchemaXml, flag, op);
			}
			return text;
		}

		// Token: 0x0600CE83 RID: 52867 RVA: 0x00528169 File Offset: 0x00526369
		public string AddLookup(string displayName, Guid lookupListId, Guid lookupWebId, bool bRequired)
		{
			return this.AddInternal(displayName, SPFieldType.Lookup, bRequired, false, lookupListId, lookupWebId, null);
		}

		// Token: 0x0600CE84 RID: 52868 RVA: 0x00528179 File Offset: 0x00526379
		public string AddFieldAsXml(string strXml)
		{
			return this.AddFieldAsXml(strXml, false, SPAddFieldOptions.Default);
		}

		// Token: 0x0600CE85 RID: 52869 RVA: 0x00528184 File Offset: 0x00526384
		public string AddFieldAsXml(string schemaXml, bool addToDefaultView, SPAddFieldOptions op)
		{
			return this.AddFieldAsXmlInternal(schemaXml, addToDefaultView, op);
		}

		// Token: 0x0600CE86 RID: 52870 RVA: 0x00528190 File Offset: 0x00526390
		[ClientCallableMethod(Name = "AddFieldAsXml", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to get the field.")]
		internal SPField AddFieldAsXml_Client([ClientCallableConstraint(FixedId = "validxml", Type = ClientCallableConstraintType.Custom, Value = "MUST be a valid Collaborative Application Markup Language (CAML) string according to the schema specified in [MS-WSSFO2], section 2.2.9.3.3.1")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string schemaXml, bool addToDefaultView, SPAddFieldOptions options)
		{
			string text = this.AddFieldAsXml(schemaXml, addToDefaultView, options);
			return this.GetFieldByInternalName(text);
		}

		// Token: 0x0600CE87 RID: 52871 RVA: 0x005281B0 File Offset: 0x005263B0
		[ClientCallableExceptionConstraint(FixedId = "e", ErrorType = typeof(ArgumentException), Condition = "Field with the specified internal name or title does not exist in the collection at the given scope.")]
		[ClientCallableMethod(Name = "CreateFieldAsXml", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, AddReturnValueToCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a throttle failure.", ErrorCode = -2147024860)]
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(UnauthorizedAccessException), Condition = "User does not have permissions to get the field.")]
		[ClientCallableExceptionConstraint(FixedId = "f", ErrorType = typeof(SPException), Condition = "Formula is empty for the calculated field type.", ErrorCode = -2130575199)]
		[ClientCallableExceptionConstraint(FixedId = "d", ErrorType = typeof(SPQueryThrottledException), Condition = "There is a join throttle failure.", ErrorCode = -2147024749)]
		[ClientCallableExceptionConstraint(FixedId = "g", ErrorType = typeof(SPException), Condition = "One or more field types are not installed properly.", ErrorCode = -2130575340)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "Functionality is unavailable for fields not associated with a list OR User tried to add a new field using a duplicate ID OR User tried to add a field with a duplicate name and the AddFieldOptions.AddFieldCheckDisplayName input parameter is specified OR User tried to add a relationship behavior to a Site column OR User tried to update a config db while object has been changed by another user OR User tried to add a field without specifying a display name OR User tried to set UCC to true for a field which cannot be set to false", ErrorCode = -2146232832)]
		internal SPField AddFieldAsXml_Rest([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPXmlSchemaFieldCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			bool flag = (parameters.Options & SPAddFieldOptions.AddFieldToDefaultView) != SPAddFieldOptions.Default;
			string text = this.AddFieldAsXml(parameters.SchemaXml, flag, parameters.Options);
			return this.GetFieldByInternalName(text);
		}

		// Token: 0x0600CE88 RID: 52872 RVA: 0x005281F8 File Offset: 0x005263F8
		internal string AddFieldAsXmlFromContentType(string schemaXml)
		{
			return this.AddFieldAsXmlInternal(schemaXml, false, SPAddFieldOptions.AddFieldInternalNameHint);
		}

		// Token: 0x0600CE89 RID: 52873 RVA: 0x00528204 File Offset: 0x00526404
		public void Delete(string strName)
		{
			using (new SPIgnoreCustomFieldTypeErrorsInScope(this))
			{
				if (this.ReadOnly)
				{
					throw new SPException(SPResource.GetString("NotAvailOnDetachedFieldCollection", new object[0]));
				}
				this.EnsureFieldsData(false);
				SPField field = this.GetField(strName, false);
				if (field == null)
				{
					throw new ArgumentException();
				}
				if (!field.CanBeDeleted)
				{
					throw new InvalidOperationException();
				}
				SPFieldLookup spfieldLookup = field as SPFieldLookup;
				if (spfieldLookup != null && !spfieldLookup.IsDependentLookup)
				{
					string[] array = spfieldLookup.GetDependentLookupInternalNames().ToArray();
					if (array.Length != 0)
					{
						throw new SPException(SPResource.GetString("DependentLookupsNotDeleted", new object[0]));
					}
				}
				field.OnDeleting();
				string text = "SPWeb";
				string typeName = field.FieldTypeDefinition.TypeName;
				if (this.m_List != null)
				{
					SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
					string text2 = ((field.SchemaXml != null) ? field.SchemaXml : "");
					this.m_List.Lists.Web.Request.RemoveField(this.m_List.Lists.Web.Url, this.m_List.InternalName, field.InternalName, text2);
					text = this.m_List.GetType().Name;
				}
				else
				{
					this.DeleteFromWeb(field);
				}
				this.SetFieldsStateAsDirty();
				FieldsTrackLog fieldsTrackLog = new FieldsTrackLog("Delete", typeName, text);
				SPSimpleUsageEventLog.WriteLog(fieldsTrackLog);
			}
		}

		// Token: 0x040083F0 RID: 33776
		private const string JoinElement = "Join";

		// Token: 0x040083F1 RID: 33777
		private const string FieldElement = "Field";

		// Token: 0x040083F2 RID: 33778
		private const string AliasAttribute = "Alias";

		// Token: 0x040083F3 RID: 33779
		private const string NameAttribute = "Name";

		// Token: 0x040083F4 RID: 33780
		private const string ListAttribute = "List";

		// Token: 0x040083F5 RID: 33781
		private const string ShowFieldAttribute = "ShowField";

		// Token: 0x040083F6 RID: 33782
		private const string WebAttribute = "WebId";

		// Token: 0x040083F7 RID: 33783
		private static readonly Guid BcsSiteColumnBugFix = new Guid("4e1d988b-a23e-42be-b6a9-94695a0aec5d");

		// Token: 0x040083F8 RID: 33784
		private SPList m_List;

		// Token: 0x040083F9 RID: 33785
		private SPWeb m_web;

		// Token: 0x040083FA RID: 33786
		private SPListItemCollection m_itemcoll;

		// Token: 0x040083FB RID: 33787
		private bool m_bAll;

		// Token: 0x040083FC RID: 33788
		private int m_iCount = -1;

		// Token: 0x040083FD RID: 33789
		private SPChunked2DObjectArray m_arrFieldSchema;

		// Token: 0x040083FE RID: 33790
		private bool m_arrFieldSchemaInited;

		// Token: 0x040083FF RID: 33791
		private object[] m_arrFieldSchemaFull;

		// Token: 0x04008400 RID: 33792
		private bool m_arrFieldSchemaFullInited;

		// Token: 0x04008401 RID: 33793
		private SPChunkedStringBuffer m_strExtendedFieldsXml = new SPChunkedStringBuffer();

		// Token: 0x04008402 RID: 33794
		private SPChunkedStringBuffer m_strLocalizedFieldsXml = new SPChunkedStringBuffer();

		// Token: 0x04008403 RID: 33795
		private Hashtable m_htIdx2Fld;

		// Token: 0x04008404 RID: 33796
		private Hashtable m_htInternalNameDict;

		// Token: 0x04008405 RID: 33797
		private Hashtable m_htInternalNameWithPrefixDict;

		// Token: 0x04008406 RID: 33798
		private Hashtable m_htDisplayNameDict;

		// Token: 0x04008407 RID: 33799
		private Hashtable m_htStaticNameDict;

		// Token: 0x04008408 RID: 33800
		private Hashtable m_htIdDict;

		// Token: 0x04008409 RID: 33801
		private string m_strScope;

		// Token: 0x0400840A RID: 33802
		private bool m_FromContentType;

		// Token: 0x0400840B RID: 33803
		private List<string> m_Scopes;

		// Token: 0x0400840C RID: 33804
		private IFieldCollection m_fldcollEntity;

		// Token: 0x0400840D RID: 33805
		private bool m_fEntityFieldsInited;

		// Token: 0x0400840E RID: 33806
		private int[] m_rgifldViableSPFields;

		// Token: 0x0400840F RID: 33807
		internal int m_cfldViableSPFields;

		// Token: 0x04008410 RID: 33808
		private AssociationManager m_assocmgr;

		// Token: 0x04008411 RID: 33809
		private List<SPFieldCollection.ProjectedField> projectedFields;

		// Token: 0x04008412 RID: 33810
		private static List<SPFieldCollection.CreateSPFieldCallback> s_SPFieldCreatorDelegates = new List<SPFieldCollection.CreateSPFieldCallback>();

		// Token: 0x04008413 RID: 33811
		private static ReaderWriterLock s_fieldMutex = new ReaderWriterLock();

		// Token: 0x02001415 RID: 5141
		private struct ProjectedField
		{
			// Token: 0x04008415 RID: 33813
			public string strName;

			// Token: 0x04008416 RID: 33814
			public string strList;

			// Token: 0x04008417 RID: 33815
			public string strWebId;

			// Token: 0x04008418 RID: 33816
			public string strShowField;
		}

		// Token: 0x02001416 RID: 5142
		// (Invoke) Token: 0x0600CE8C RID: 52876
		public delegate SPField CreateSPFieldCallback(string fieldClassName, SPFieldCollection collection, string fieldName);
	}
}
