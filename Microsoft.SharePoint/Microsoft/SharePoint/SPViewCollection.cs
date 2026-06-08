using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016FE RID: 5886
	[SubsetCallableType]
	[ClientCallableType(Name = "ViewCollection", CollectionChildItemType = typeof(SPView), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{03C5D7A9-9541-4482-9919-CA0CCCF565A0}", SampleUrl = "{apiroot}/web/lists({listid})/Views")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPViewCollection : SPBaseCollection
	{
		// Token: 0x0600F090 RID: 61584 RVA: 0x005E2AFF File Offset: 0x005E0CFF
		internal SPViewCollection(SPList list)
		{
			this.m_List = list;
			this.EnsureViewSchema(true, true);
		}

		// Token: 0x0600F091 RID: 61585 RVA: 0x005E2B16 File Offset: 0x005E0D16
		internal SPViewCollection(SPList list, bool fullBlownSchema)
		{
			this.m_List = list;
			this.EnsureViewSchema(fullBlownSchema, true);
		}

		// Token: 0x0600F092 RID: 61586 RVA: 0x005E2B2D File Offset: 0x005E0D2D
		internal SPViewCollection(SPList list, bool fullBlownSchema, bool needInitAllViews)
		{
			this.m_List = list;
			this.EnsureViewSchema(fullBlownSchema, needInitAllViews);
		}

		// Token: 0x170049BF RID: 18879
		// (get) Token: 0x0600F093 RID: 61587 RVA: 0x005E2B44 File Offset: 0x005E0D44
		public SPList List
		{
			get
			{
				return this.m_List;
			}
		}

		// Token: 0x170049C0 RID: 18880
		// (get) Token: 0x0600F094 RID: 61588 RVA: 0x005E2B4C File Offset: 0x005E0D4C
		internal override bool IsDirty
		{
			get
			{
				if (this.m_bPartialViewSchema)
				{
					return !this.m_bPartialViewsDataInited;
				}
				return !this.m_bViewsDataInited;
			}
		}

		// Token: 0x0600F095 RID: 61589 RVA: 0x005E2B69 File Offset: 0x005E0D69
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600F096 RID: 61590 RVA: 0x005E2B72 File Offset: 0x005E0D72
		internal override void Undirty()
		{
			this.EnsureViewSchema(this.m_bFullBlownSchema, !this.m_bPartialViewSchema);
		}

		// Token: 0x170049C1 RID: 18881
		// (get) Token: 0x0600F097 RID: 61591 RVA: 0x005E2B89 File Offset: 0x005E0D89
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureViewSchema(this.m_bFullBlownSchema, !this.m_bPartialViewSchema);
				return this.m_iCount;
			}
		}

		// Token: 0x170049C2 RID: 18882
		// (get) Token: 0x0600F098 RID: 61592 RVA: 0x005E2BA8 File Offset: 0x005E0DA8
		public string SchemaXml
		{
			get
			{
				if (this.m_List.HasExternalDataSource)
				{
					using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
					{
						using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
						{
							spxmlTextWriter.WriteStartElement("Views");
							foreach (object obj in this)
							{
								SPView spview = (SPView)obj;
								spview.GetSchemaXml(spxmlTextWriter);
							}
							spxmlTextWriter.WriteEndElement();
							spxmlTextWriter.Flush();
						}
						return spchunkedStringBuffer.ToString();
					}
				}
				if (!this.m_bFullBlownSchema)
				{
					this.EnsureViewSchema(true, true);
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
				SPStringCallback spstringCallback = new SPStringCallback();
				this.m_List.Lists.Web.Request.GetSchemaXML(this.m_List.Lists.Web.Url, this.m_List.InternalName, 1U, false, false, true, spstringCallback);
				return spstringCallback.StringResult;
			}
		}

		// Token: 0x170049C3 RID: 18883
		// (get) Token: 0x0600F099 RID: 61593 RVA: 0x005E2CE4 File Offset: 0x005E0EE4
		internal SPView DefaultView
		{
			get
			{
				if (this.m_iDefaultViewIndex == -1)
				{
					return null;
				}
				return this[this.m_iDefaultViewIndex];
			}
		}

		// Token: 0x170049C4 RID: 18884
		// (get) Token: 0x0600F09A RID: 61594 RVA: 0x005E2CFD File Offset: 0x005E0EFD
		internal SPView MobileDefaultView
		{
			get
			{
				if (this.m_iMobileDefaultViewIndex == -1)
				{
					return null;
				}
				return this[this.m_iMobileDefaultViewIndex];
			}
		}

		// Token: 0x0600F09B RID: 61595 RVA: 0x005E2D16 File Offset: 0x005E0F16
		internal void SetViewsStateAsDirty()
		{
			this.m_bViewsDataInited = false;
			this.m_bPartialViewsDataInited = false;
			this.m_arrViewSchema = null;
			this.m_List.Lists.SetListsStateAsDirty();
		}

		// Token: 0x0600F09C RID: 61596 RVA: 0x005E2D40 File Offset: 0x005E0F40
		internal void EnsureViewSchema(bool fullBlownSchema, bool bNeedInitallViews)
		{
			if ((this.m_bViewsDataInited || (!bNeedInitallViews && this.m_bPartialViewsDataInited)) && (this.m_bFullBlownSchema || !fullBlownSchema))
			{
				return;
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			int num;
			int num2;
			if (this.m_List.Lists.Web.Site != null)
			{
				using (SPClaimsOperationContextScope.Create(SPClaimsOperationContext.CreateFromSiteSubscriptionId(this.m_List.Lists.Web.Site.SafeSubScriptionId), null))
				{
					this.m_List.Lists.Web.Request.GetViewsSchemaXml(this.m_List.Lists.Web.Url, this.m_List.InternalName, fullBlownSchema, bNeedInitallViews, sp2DSafeArrayWriter, out num, out num2);
					goto IL_0110;
				}
			}
			this.m_List.Lists.Web.Request.GetViewsSchemaXml(this.m_List.Lists.Web.Url, this.m_List.InternalName, fullBlownSchema, bNeedInitallViews, sp2DSafeArrayWriter, out num, out num2);
			IL_0110:
			this.m_iDefaultViewIndex = num;
			this.m_iMobileDefaultViewIndex = num2;
			if (bNeedInitallViews)
			{
				this.m_bViewsDataInited = true;
				this.m_bPartialViewsDataInited = true;
			}
			else
			{
				this.m_iDefaultViewIndex = num;
				this.m_bPartialViewsDataInited = true;
			}
			this.m_arrViewSchema = sp2DSafeArrayWriter.DataArray;
			this.m_iCount = sp2DSafeArrayWriter.RowCount;
			this.m_bFullBlownSchema = fullBlownSchema;
			this.m_bPartialViewSchema = !bNeedInitallViews;
		}

		// Token: 0x170049C5 RID: 18885
		public SPView this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPView(this, this.m_arrViewSchema, iIndex);
			}
		}

		// Token: 0x170049C6 RID: 18886
		public SPView this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string strTitle]
		{
			[ClientCallableMethod(Name = "GetByTitle", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				for (int i = 0; i < this.Count; i++)
				{
					SPView spview = new SPView(this, this.m_arrViewSchema, i);
					if (spview.Title == strTitle)
					{
						return spview;
					}
				}
				throw new ArgumentException(SPResource.GetString("InvalidViewSpecified", new object[0]));
			}
		}

		// Token: 0x0600F09F RID: 61599 RVA: 0x005E2F3D File Offset: 0x005E113D
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPView GetById(Guid guidId)
		{
			return this[guidId];
		}

		// Token: 0x0600F0A0 RID: 61600 RVA: 0x005E2F48 File Offset: 0x005E1148
		internal SPView TryGetById(Guid guid)
		{
			for (int i = 0; i < this.Count; i++)
			{
				Guid guid2 = new Guid((string)this.m_arrViewSchema[0, i]);
				if (guid == guid2)
				{
					return new SPView(this, this.m_arrViewSchema, i);
				}
			}
			return null;
		}

		// Token: 0x170049C7 RID: 18887
		public SPView this[Guid guid]
		{
			get
			{
				for (int i = 0; i < this.Count; i++)
				{
					Guid guid2 = new Guid((string)this.m_arrViewSchema[0, i]);
					if (guid == guid2)
					{
						return new SPView(this, this.m_arrViewSchema, i);
					}
				}
				throw new ArgumentException(SPResource.GetString("InvalidViewSpecified", new object[0]));
			}
		}

		// Token: 0x0600F0A2 RID: 61602 RVA: 0x005E2FFC File Offset: 0x005E11FC
		public SPView GetViewByBaseViewId(string baseViewId)
		{
			foreach (object obj in this)
			{
				SPView spview = (SPView)obj;
				if (spview.BaseViewID == baseViewId)
				{
					return spview;
				}
			}
			return null;
		}

		// Token: 0x0600F0A3 RID: 61603 RVA: 0x005E3060 File Offset: 0x005E1260
		internal SPView GetViewByDisplayName(string strDisplayName, bool ignoreCase = false)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPView spview = new SPView(this, this.m_arrViewSchema, i);
				if (string.Compare(spview.Title, strDisplayName, ignoreCase) == 0)
				{
					return spview;
				}
			}
			return null;
		}

		// Token: 0x0600F0A4 RID: 61604 RVA: 0x005E30A0 File Offset: 0x005E12A0
		internal SPView GetViewByPath(string strViewPath, bool ignoreCase = false)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPView spview = new SPView(this, this.m_arrViewSchema, i);
				if (string.Compare(spview.Path.DecodedUrl, strViewPath, ignoreCase) == 0)
				{
					return spview;
				}
			}
			return null;
		}

		// Token: 0x0600F0A5 RID: 61605 RVA: 0x005E30E4 File Offset: 0x005E12E4
		internal SPView GetViewByServerRelativePath(string strViewPath, bool ignoreCase = false)
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPView spview = new SPView(this, this.m_arrViewSchema, i);
				if (string.Compare(spview.ServerRelativePath.DecodedUrl, strViewPath, ignoreCase) == 0)
				{
					return spview;
				}
			}
			return null;
		}

		// Token: 0x0600F0A6 RID: 61606 RVA: 0x005E3128 File Offset: 0x005E1328
		internal SPView GetDefaultViewForContentType(SPContentTypeId id)
		{
			foreach (object obj in this)
			{
				SPView spview = (SPView)obj;
				if (spview.DefaultViewForContentType && spview.ContentTypeId == id)
				{
					return spview;
				}
			}
			return this.DefaultView;
		}

		// Token: 0x0600F0A7 RID: 61607 RVA: 0x005E3198 File Offset: 0x005E1398
		internal SPView GetMobileDefaultViewForContentType(SPContentTypeId id)
		{
			foreach (object obj in this)
			{
				SPView spview = (SPView)obj;
				if (spview.DefaultViewForContentType && spview.ContentTypeId == id && spview.MobileView)
				{
					return spview;
				}
			}
			return this.MobileDefaultView;
		}

		// Token: 0x0600F0A8 RID: 61608 RVA: 0x005E3210 File Offset: 0x005E1410
		public static string SPViewTypeToString(SPViewCollection.SPViewType type)
		{
			string text = null;
			if (type <= SPViewCollection.SPViewType.Recurrence)
			{
				if (type != SPViewCollection.SPViewType.Html)
				{
					if (type != SPViewCollection.SPViewType.Grid)
					{
						if (type == SPViewCollection.SPViewType.Recurrence)
						{
							text = "RECURRENCE";
						}
					}
					else
					{
						text = "GRID";
					}
				}
				else
				{
					text = "HTML";
				}
			}
			else if (type != SPViewCollection.SPViewType.Chart)
			{
				if (type != SPViewCollection.SPViewType.Calendar)
				{
					if (type == SPViewCollection.SPViewType.Gantt)
					{
						text = "GANTT";
					}
				}
				else
				{
					text = "CALENDAR";
				}
			}
			else
			{
				text = "CHART";
			}
			return text;
		}

		// Token: 0x0600F0A9 RID: 61609 RVA: 0x005E3288 File Offset: 0x005E1488
		public static SPViewCollection.SPViewType StringToSPViewType(string type)
		{
			switch (type)
			{
			case "HTML":
				return SPViewCollection.SPViewType.Html;
			case "GRID":
				return SPViewCollection.SPViewType.Grid;
			case "CALENDAR":
				return SPViewCollection.SPViewType.Calendar;
			case "RECURRENCE":
				return SPViewCollection.SPViewType.Recurrence;
			case "CHART":
				return SPViewCollection.SPViewType.Chart;
			case "GANTT":
				return SPViewCollection.SPViewType.Gantt;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600F0AA RID: 61610 RVA: 0x005E3354 File Offset: 0x005E1554
		public SPView Add(string strViewName, StringCollection strCollViewFields, string strQuery, uint iRowLimit, bool bPaged, bool bMakeViewDefault)
		{
			return this.Add(strViewName, strCollViewFields, strQuery, iRowLimit, bPaged, bMakeViewDefault, SPViewCollection.SPViewType.Html, false);
		}

		// Token: 0x0600F0AB RID: 61611 RVA: 0x005E3374 File Offset: 0x005E1574
		public SPView Add(string strViewName, StringCollection strCollViewFields, string strQuery, uint iRowLimit, bool bPaged, bool bMakeViewDefault, SPViewCollection.SPViewType type, bool bPersonalView)
		{
			return this.Add(strViewName, strCollViewFields, strQuery, null, null, iRowLimit, bPaged, bMakeViewDefault, type, bPersonalView, -1);
		}

		// Token: 0x0600F0AC RID: 61612 RVA: 0x005E3398 File Offset: 0x005E1598
		public SPView Add(string strViewName, StringCollection strCollViewFields, string strQuery, string strJoins, string strProjectedFields, uint iRowLimit, bool bPaged, bool bMakeViewDefault, SPViewCollection.SPViewType type, bool bPersonalView)
		{
			return this.Add(strViewName, strCollViewFields, strQuery, strJoins, strProjectedFields, iRowLimit, bPaged, bMakeViewDefault, type, bPersonalView, -1);
		}

		// Token: 0x0600F0AD RID: 61613 RVA: 0x005E33C0 File Offset: 0x005E15C0
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		[ClientCallableExceptionConstraint(FixedId = "invalidViewType", Condition = "The view type is invalid for the list template type.", ErrorType = typeof(InvalidOperationException))]
		internal SPView Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPViewCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			string title = parameters.Title;
			StringCollection stringCollection = parameters.ViewFields;
			if ((stringCollection == null || stringCollection.Count == 0) && this.DefaultView != null)
			{
				stringCollection = this.DefaultView.ViewFields.ToStringCollection();
			}
			string query = parameters.Query;
			uint rowLimit = parameters.RowLimit;
			bool paged = parameters.Paged;
			bool setAsDefaultView = parameters.SetAsDefaultView;
			SPViewCollection.SPViewType spviewType = parameters.ViewType;
			if (spviewType == SPViewCollection.SPViewType.Invalid)
			{
				spviewType = SPViewCollection.SPViewType.Html;
			}
			bool personalView = parameters.PersonalView;
			return this.Add(title, stringCollection, query, null, null, rowLimit, paged, setAsDefaultView, spviewType, personalView, -1);
		}

		// Token: 0x0600F0AE RID: 61614 RVA: 0x005E3458 File Offset: 0x005E1658
		internal SPView Add(string strViewName, StringCollection strCollViewFields, string strQuery, string strJoins, string strProjectedFields, uint iRowLimit, bool bPaged, bool bMakeViewDefault, SPViewCollection.SPViewType type, bool bPersonalView, int lBaseViewId)
		{
			if ((type == SPViewCollection.SPViewType.Calendar && this.m_List.BaseTemplate == SPListTemplateType.Survey) || (type == SPViewCollection.SPViewType.Recurrence && this.m_List.BaseTemplate != SPListTemplateType.Events))
			{
				throw new InvalidOperationException();
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<View />");
			XmlElement documentElement = xmlDocument.DocumentElement;
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Type", SPViewCollection.SPViewTypeToString(type));
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
			string text = null;
			this.m_List.Lists.Web.Request.GetFileUrlFromViewTitle(this.m_List.Lists.Web.Url, this.m_List.InternalName, strViewName, out text);
			string text2 = text;
			string text3 = this.List.ParentWebUrl;
			if (!SPUtilityInternal.StsEndsWith(text3, "/"))
			{
				text3 += "/";
			}
			text2 = text3 + text2;
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Url", text2);
			SPGlobal.SetNamedBoolItem(xmlDocument, documentElement, "Personal", bPersonalView);
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "DisplayName", strViewName);
			SPView spview = new SPView(this, xmlDocument);
			spview.DefaultView = bMakeViewDefault;
			spview.Joins = strJoins;
			spview.ProjectedFields = strProjectedFields;
			SPViewFieldCollection viewFields = spview.ViewFields;
			if (strCollViewFields != null)
			{
				for (int i = 0; i < strCollViewFields.Count; i++)
				{
					viewFields.Add(strCollViewFields[i]);
				}
			}
			spview.Query = ((strQuery == null) ? "" : strQuery);
			spview.RowLimit = iRowLimit;
			spview.Paged = bPaged;
			if (type == SPViewCollection.SPViewType.Calendar)
			{
				SPViewStyle spviewStyle = this.m_List.Lists.Web.ViewStyles.StyleByID(9);
				spview.ApplyStyle(spviewStyle);
			}
			uint num = Convert.ToUInt32(type, CultureInfo.InvariantCulture);
			if (bPersonalView)
			{
				num |= 262144U;
			}
			if (lBaseViewId < 0)
			{
				SPListTemplateType baseTemplate = this.m_List.BaseTemplate;
				if (baseTemplate != SPListTemplateType.Survey && baseTemplate != SPListTemplateType.PictureLibrary && baseTemplate != SPListTemplateType.UserInformation)
				{
					num |= 4U;
				}
			}
			if (!SPKillSwitch.IsActivated(SPViewCollection.s_CalendarViewKillSwitch, "07/04/2016", "CalendarViewBaseViewID") && type == SPViewCollection.SPViewType.Calendar && lBaseViewId == -1)
			{
				lBaseViewId = 2;
			}
			string text4 = null;
			this.m_List.Lists.Web.Request.CreateView(this.m_List.Lists.Web.Url, this.m_List.InternalName, strViewName, lBaseViewId, documentElement.InnerXml, text, num, bMakeViewDefault, out text4);
			SPGlobal.SetNamedStringItem(xmlDocument, documentElement, "Name", text4);
			spview.ExistsInDatabase = true;
			this.SetViewsStateAsDirty();
			return spview;
		}

		// Token: 0x0600F0AF RID: 61615 RVA: 0x005E3700 File Offset: 0x005E1900
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPView Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPViewCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			StringCollection stringCollection = parameters.ViewFields;
			if ((stringCollection == null || stringCollection.Count == 0) && this.DefaultView != null)
			{
				stringCollection = this.DefaultView.ViewFields.ToStringCollection();
			}
			SPViewCollection.SPViewType spviewType = parameters.ViewType;
			if (spviewType == SPViewCollection.SPViewType.Invalid)
			{
				spviewType = SPViewCollection.SPViewType.Html;
			}
			bool personalView = parameters.PersonalView;
			SPView spview = this.Add(parameters.Title, stringCollection, parameters.Query, null, null, parameters.RowLimit, parameters.Paged, parameters.SetAsDefaultView, spviewType, personalView, -1);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(spview);
				spview.Update();
			}
			return spview;
		}

		// Token: 0x0600F0B0 RID: 61616 RVA: 0x005E37A0 File Offset: 0x005E19A0
		public void Delete(Guid id)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, this.m_List.InternalName);
			SPView spview = this[id];
			this.m_List.Lists.Web.Request.DeleteView(this.m_List.Lists.Web.Url, this.m_List.InternalName, spview.InternalName);
			this.SetViewsStateAsDirty();
		}

		// Token: 0x04009624 RID: 38436
		private SPList m_List;

		// Token: 0x04009625 RID: 38437
		private int m_iCount;

		// Token: 0x04009626 RID: 38438
		private object[,] m_arrViewSchema;

		// Token: 0x04009627 RID: 38439
		private bool m_bViewsDataInited;

		// Token: 0x04009628 RID: 38440
		private bool m_bPartialViewsDataInited;

		// Token: 0x04009629 RID: 38441
		private int m_iDefaultViewIndex;

		// Token: 0x0400962A RID: 38442
		private int m_iMobileDefaultViewIndex;

		// Token: 0x0400962B RID: 38443
		private bool m_bFullBlownSchema;

		// Token: 0x0400962C RID: 38444
		private bool m_bPartialViewSchema;

		// Token: 0x0400962D RID: 38445
		private static readonly Guid s_CalendarViewKillSwitch = new Guid("6A0697A6-2CE5-49FA-8427-F21725801550");

		// Token: 0x020016FF RID: 5887
		[SubsetCallableType]
		[ClientCallableType(Name = "ViewType")]
		public enum SPViewType
		{
			// Token: 0x0400962F RID: 38447
			[ClientCallable(Name = "None")]
			Invalid,
			// Token: 0x04009630 RID: 38448
			Html,
			// Token: 0x04009631 RID: 38449
			Grid = 2048,
			// Token: 0x04009632 RID: 38450
			Calendar = 524288,
			// Token: 0x04009633 RID: 38451
			Recurrence = 8193,
			// Token: 0x04009634 RID: 38452
			Chart = 131072,
			// Token: 0x04009635 RID: 38453
			Gantt = 67108864
		}
	}
}
