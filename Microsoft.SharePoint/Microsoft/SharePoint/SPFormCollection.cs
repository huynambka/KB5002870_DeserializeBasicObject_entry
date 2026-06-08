using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001499 RID: 5273
	[SubsetCallableType]
	[ClientCallableType(Name = "FormCollection", ServerTypeId = "{078611ea-ce4d-45c0-9b7a-d4b1b46cc327}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPForm), SampleUrl = "{apiroot}/web/lists({listid})/forms")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFormCollection : SPBaseCollection
	{
		// Token: 0x0600D5BD RID: 54717 RVA: 0x00549478 File Offset: 0x00547678
		internal SPFormCollection(SPList list)
		{
			this.m_List = list;
			this.InitForms(this.m_bOnlyFormAttributes, true);
		}

		// Token: 0x0600D5BE RID: 54718 RVA: 0x0054949B File Offset: 0x0054769B
		internal SPFormCollection(SPList list, bool bNeedInitAll)
		{
			this.m_List = list;
			this.InitForms(this.m_bOnlyFormAttributes, bNeedInitAll);
		}

		// Token: 0x17004158 RID: 16728
		// (get) Token: 0x0600D5BF RID: 54719 RVA: 0x005494BE File Offset: 0x005476BE
		internal override bool IsDirty
		{
			get
			{
				return this.isDirty;
			}
		}

		// Token: 0x17004159 RID: 16729
		// (get) Token: 0x0600D5C0 RID: 54720 RVA: 0x005494C6 File Offset: 0x005476C6
		public SPList List
		{
			get
			{
				return this.m_List;
			}
		}

		// Token: 0x1700415A RID: 16730
		// (get) Token: 0x0600D5C1 RID: 54721 RVA: 0x005494CE File Offset: 0x005476CE
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.ThrowIfDirty();
				return this.m_iCount;
			}
		}

		// Token: 0x1700415B RID: 16731
		// (get) Token: 0x0600D5C2 RID: 54722 RVA: 0x005494DC File Offset: 0x005476DC
		public string SchemaXml
		{
			get
			{
				this.ThrowIfDirty();
				SPFormCollection spformCollection = new SPFormCollection(this.List);
				return spformCollection.m_xdForms.DocumentElement.OuterXml;
			}
		}

		// Token: 0x0600D5C3 RID: 54723 RVA: 0x0054950C File Offset: 0x0054770C
		internal static string FormType2String(PAGETYPE formType)
		{
			string text = null;
			switch (formType)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
				text = "DisplayForm";
				break;
			case PAGETYPE.PAGE_EDITFORM:
				text = "EditForm";
				break;
			case PAGETYPE.PAGE_NEWFORM:
				text = "NewForm";
				break;
			}
			return text;
		}

		// Token: 0x0600D5C4 RID: 54724 RVA: 0x00549554 File Offset: 0x00547754
		internal static PAGETYPE FormString2Type(string strType)
		{
			PAGETYPE pagetype = PAGETYPE.PAGE_INVALID;
			if (strType != null)
			{
				if (!(strType == "DisplayForm"))
				{
					if (!(strType == "EditForm"))
					{
						if (strType == "NewForm")
						{
							pagetype = PAGETYPE.PAGE_NEWFORM;
						}
					}
					else
					{
						pagetype = PAGETYPE.PAGE_EDITFORM;
					}
				}
				else
				{
					pagetype = PAGETYPE.PAGE_DISPLAYFORM;
				}
			}
			return pagetype;
		}

		// Token: 0x0600D5C5 RID: 54725 RVA: 0x0054959C File Offset: 0x0054779C
		internal void InitForms(bool bOnlyFormAttributes, bool bNeedInitAll)
		{
			if (!this.m_bOnlyFormAttributes)
			{
				return;
			}
			if (this.m_xdForms != null && bOnlyFormAttributes)
			{
				return;
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
			SPStringCallback spstringCallback = new SPStringCallback();
			this.m_List.Lists.Web.Request.GetSchemaXML(this.m_List.Lists.Web.Url, this.m_List.InternalName, 2U, bOnlyFormAttributes, false, bNeedInitAll, spstringCallback);
			string stringResult = spstringCallback.StringResult;
			this.m_xdForms = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringResult)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				this.m_xdForms.Load(xmlTextReader);
			}
			XmlElement documentElement = this.m_xdForms.DocumentElement;
			XmlNodeList childNodes = documentElement.ChildNodes;
			this.m_iCount = childNodes.Count;
			this.m_bOnlyFormAttributes = bOnlyFormAttributes;
			this.isDirty = false;
		}

		// Token: 0x0600D5C6 RID: 54726 RVA: 0x00549698 File Offset: 0x00547898
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D5C7 RID: 54727 RVA: 0x005496A1 File Offset: 0x005478A1
		internal override void Undirty()
		{
		}

		// Token: 0x1700415C RID: 16732
		public SPForm this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(859072306U, ULSCat.msoulscat_WSS_General, "iIndex", typeof(ArgumentOutOfRangeException));
				}
				return new SPForm(this, this.m_xdForms.DocumentElement.ChildNodes.Item(iIndex));
			}
		}

		// Token: 0x1700415D RID: 16733
		[PoundPercentUnsafe(ID = "84f83502-8ddb-49c4-bef3-cb34efedf683", Message = "Use this[SPResourcePath] instead.")]
		public SPForm this[string url]
		{
			get
			{
				this.ThrowIfDirty();
				SPResourcePath spresourcePath = SPResourcePath.FromLegacyUrl(this.List.ParentWeb.GetServerRelativeUrlFromUrl(url));
				return this[spresourcePath];
			}
		}

		// Token: 0x1700415E RID: 16734
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPForm this[SPResourcePath path]
		{
			get
			{
				SPForm spform = null;
				this.ThrowIfDirty();
				SPResourcePath serverRelativeUrlFromUrl = this.List.ParentWeb.GetServerRelativeUrlFromUrl(path, true, false);
				if (SPResourcePath.IsNullOrEmpty(serverRelativeUrlFromUrl))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(21308230U, ULSCat.msoulscat_WSS_General, "path", typeof(ArgumentNullException));
				}
				foreach (object obj in this.m_xdForms.DocumentElement.ChildNodes)
				{
					XmlElement xmlElement = (XmlElement)obj;
					if (SPUtility.StsCompareStrings(xmlElement.GetAttribute("Url"), serverRelativeUrlFromUrl.DecodedUrl))
					{
						spform = new SPForm(this, xmlElement);
						break;
					}
				}
				if (spform == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(21308231U, ULSCat.msoulscat_WSS_General, "path", typeof(ArgumentException), "CantFindFormMathingUrl", new object[] { SPResourcePath.ToDecodedUrl(path) });
				}
				return spform;
			}
		}

		// Token: 0x1700415F RID: 16735
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.EnumParameter)]
		public SPForm this[PAGETYPE formType]
		{
			[ClientCallableMethod(Name = "GetByPageType", CacheReturnValue = true)]
			get
			{
				string text = null;
				this.ThrowIfDirty();
				text = SPFormCollection.FormType2String(formType);
				if (string.IsNullOrEmpty(text))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(859072309U, ULSCat.msoulscat_WSS_General, "formType", typeof(ArgumentNullException));
				}
				ULS.SendTraceTag(1953194606U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning to search for SPForm of PAGETYPE {0}.", new object[] { text });
				XmlNode xmlNode = null;
				foreach (object obj in this.m_xdForms.DocumentElement.ChildNodes)
				{
					XmlElement xmlElement = (XmlElement)obj;
					int num = string.Compare(xmlElement.GetAttribute("Type"), text, StringComparison.InvariantCultureIgnoreCase);
					int num2 = string.Compare(xmlElement.GetAttribute("Default"), "True", StringComparison.InvariantCultureIgnoreCase);
					if (num == 0 && num2 == 0)
					{
						return new SPForm(this, xmlElement);
					}
					if (num == 0 && xmlNode == null)
					{
						xmlNode = xmlElement;
					}
				}
				if (xmlNode != null)
				{
					ULS.SendTraceTag(1953194608U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to find a default SPForm of type {0}.  So, returning the first SPForm at form schema xml {1}", new object[] { text, xmlNode.OuterXml });
					return new SPForm(this, xmlNode);
				}
				ULS.SendTraceTag(1953194610U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Did not find an SPForm matching type {0}", new object[] { text });
				return null;
			}
		}

		// Token: 0x0600D5CC RID: 54732 RVA: 0x005499A0 File Offset: 0x00547BA0
		[ClientCallableMethod(Name = "GetById", OperationType = OperationType.Read, CacheReturnValue = true)]
		internal SPForm GetById(Guid id)
		{
			foreach (object obj in this)
			{
				SPForm spform = (SPForm)obj;
				if (spform.ID == id)
				{
					return spform;
				}
			}
			throw new ArgumentOutOfRangeException("id");
		}

		// Token: 0x0600D5CD RID: 54733 RVA: 0x00549A0C File Offset: 0x00547C0C
		internal SPForm GetFormFrom(int formId, PAGETYPE formType)
		{
			SPForm spform = null;
			string text = null;
			string text2 = null;
			this.ThrowIfDirty();
			text2 = formId.ToString(CultureInfo.InvariantCulture);
			text = SPFormCollection.FormType2String(formType);
			if (string.IsNullOrEmpty(text))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859072310U, ULSCat.msoulscat_WSS_General, "formType", typeof(ArgumentException));
			}
			ULS.SendTraceTag(1953194612U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Beginning to search for SPForm with form id {0}, form PAGETYPE {1}.", new object[] { text2, text });
			foreach (object obj in this.m_xdForms.DocumentElement.ChildNodes)
			{
				XmlElement xmlElement = (XmlElement)obj;
				int num = string.Compare(xmlElement.GetAttribute("FormID"), text2, StringComparison.CurrentCultureIgnoreCase);
				int num2 = string.Compare(xmlElement.GetAttribute("Type"), text, StringComparison.CurrentCultureIgnoreCase);
				if (num == 0 && num2 == 0)
				{
					spform = new SPForm(this, xmlElement);
					break;
				}
			}
			if (spform == null)
			{
				ULS.SendTraceTag(2020434792U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Did not find an SPForm matching FormId {0}, PageType {1}", new object[] { text2, text });
			}
			return spform;
		}

		// Token: 0x0600D5CE RID: 54734 RVA: 0x00549B50 File Offset: 0x00547D50
		internal void SetDirty()
		{
			ULS.SendTraceTag(2020434793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting the SPFormCollection as dirty for list title {0}, list id {1}", new object[]
			{
				(this.m_List == null) ? "<unknownlist>" : this.m_List.Title,
				(this.m_List == null) ? "<unknownlist>" : this.m_List.InternalName
			});
			this.isDirty = true;
		}

		// Token: 0x0600D5CF RID: 54735 RVA: 0x00549BBC File Offset: 0x00547DBC
		internal void ThrowIfDirty()
		{
			if (this.isDirty)
			{
				ULS.SendTraceTag(2020434804U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPFormCollection is dirty for list title {0}, list id {1}", new object[]
				{
					(this.m_List == null) ? "<unknownlist>" : this.m_List.Title,
					(this.m_List == null) ? "<unknownlist>" : this.m_List.InternalName
				});
				SPUtility.ThrowSPExceptionWithTraceTag(859072311U, ULSCat.msoulscat_WSS_General, "SPFormCollectionIsDirty", new object[0]);
			}
		}

		// Token: 0x04008723 RID: 34595
		private SPList m_List;

		// Token: 0x04008724 RID: 34596
		private int m_iCount;

		// Token: 0x04008725 RID: 34597
		private XmlDocument m_xdForms;

		// Token: 0x04008726 RID: 34598
		private bool m_bOnlyFormAttributes = true;

		// Token: 0x04008727 RID: 34599
		private bool isDirty;
	}
}
