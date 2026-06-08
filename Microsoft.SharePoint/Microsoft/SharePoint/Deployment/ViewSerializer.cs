using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018AD RID: 6317
	internal class ViewSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FFDE RID: 65502 RVA: 0x0064ABB8 File Offset: 0x00648DB8
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (obj is DataRow)
			{
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600FFDF RID: 65503 RVA: 0x0064ABF4 File Offset: 0x00648DF4
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPList splist = obj as SPList;
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			XmlDocument xmlDocument = (XmlDocument)info.GetValue("Schema", typeof(XmlDocument));
			Guid guid = new Guid(info.GetString("SourceListId"));
			SPView spview = null;
			if (!base.ImportSettings.RetainObjectIdentity || base.ImportObjectManager.IsSystemObject(guid, SPObjectType.List))
			{
				string text = SPGlobal.GetNamedStringItem(xmlDocument.DocumentElement, "DisplayName");
				text = SPUtility.GetLocalizedString(text, null, splist.Lists.Web.Language);
				try
				{
					using (new ThreadCultureScope(splist.Lists.Web))
					{
						spview = splist.Views[text];
					}
					goto IL_00EE;
				}
				catch (ArgumentException)
				{
					goto IL_00EE;
				}
			}
			Guid guid2 = new Guid(SPGlobal.GetNamedStringItem(xmlDocument.DocumentElement, "Name"));
			try
			{
				spview = splist.Views[guid2];
			}
			catch (ArgumentException)
			{
			}
			IL_00EE:
			if (spview == null)
			{
				ViewSerializer.CreateView(xmlDocument, splist);
			}
			else
			{
				try
				{
					ViewSerializer.UpdateView(spview, splist, xmlDocument);
				}
				catch (Exception ex)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Cannot update view because of: {0}", new object[] { ex.Message }));
					spview = null;
				}
			}
			return spview;
		}

		// Token: 0x0600FFE0 RID: 65504 RVA: 0x0064AD78 File Offset: 0x00648F78
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
			ExportObjectManager objectManager = exportStreamingContext.ObjectManager;
			DataRow dataRow = (DataRow)obj;
			Guid guid = new Guid(dataRow.ItemArray[0].ToString());
			exportStreamingContext.ViewForms.AddViewOrForms(guid, WebPartType.View);
			info.AddValue("Name", guid);
			PAGETYPE pagetype = (PAGETYPE)Convert.ToInt32((byte)dataRow.ItemArray[2]);
			info.AddValue("DefaultView", pagetype == PAGETYPE.PAGE_DEFAULTVIEW);
			uint num = Convert.ToUInt32(dataRow.ItemArray[3], CultureInfo.InvariantCulture);
			info.AddValue("Flags", num);
			string viewTypeFromFlags = this.GetViewTypeFromFlags(num);
			if (viewTypeFromFlags != null)
			{
				info.AddValue("Type", viewTypeFromFlags);
			}
			info.AddValue("Hidden", (int)dataRow.ItemArray[4] != 0);
			info.AddValue("Threaded", (int)dataRow.ItemArray[5] != 0);
			info.AddValue("FPModified", (int)dataRow.ItemArray[6] != 0);
			info.AddValue("ReadOnly", (int)dataRow.ItemArray[7] != 0);
			string text = (string)dataRow.ItemArray[8];
			if (!string.IsNullOrEmpty(text))
			{
				SPViewScope spviewScope = (SPViewScope)Enum.Parse(typeof(SPViewScope), text);
				info.AddValue("Scope", spviewScope.ToString());
			}
			info.AddValue("RecurrenceRowset", (int)dataRow.ItemArray[9] != 0);
			info.AddValue("ModerationType", dataRow.ItemArray[10]);
			info.AddValue("Personal", (int)dataRow.ItemArray[11] != 0);
			info.AddValue("OrderedView", (int)dataRow.ItemArray[12] != 0);
			info.AddValue("MobileView", (int)dataRow.ItemArray[28] != 0);
			info.AddValue("MobileDefaultView", (int)dataRow.ItemArray[29] != 0);
			info.AddValue("DefaultViewForContentType", (int)dataRow.ItemArray[30] != 0);
			info.AddValue("HackLockWeb", (int)dataRow.ItemArray[31] != 0);
			info.AddValue("FailIfEmpty", (int)dataRow.ItemArray[32] != 0);
			info.AddValue("FreeForm", (int)dataRow.ItemArray[33] != 0);
			info.AddValue("FileDialog", (int)dataRow.ItemArray[34] != 0);
			info.AddValue("TabularView", (num & 4U) != 0U);
			info.AddValue("AggregateView", (int)dataRow.ItemArray[35] != 0);
			info.AddValue("IncludeRootFolder", (int)dataRow.ItemArray[36] != 0);
			info.AddValue("IncludeVersions", (int)dataRow.ItemArray[37] != 0);
			if (!(dataRow.ItemArray[13] is DBNull))
			{
				info.AddValue("DisplayName", dataRow.ItemArray[13]);
			}
			if (!(dataRow.ItemArray[14] is DBNull))
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(dataRow.ItemArray[14] as byte[]);
				if (!spcontentTypeId.Equals(SPBuiltInContentTypeId.System))
				{
					info.AddValue("ContentTypeID", spcontentTypeId.ToString());
				}
			}
			info.AddValue("Url", dataRow.ItemArray[15]);
			info.AddValue("WebPartTypeId", dataRow.ItemArray[25]);
			info.AddValue("FileId", dataRow.ItemArray[26]);
			if (!(dataRow.ItemArray[16] is DBNull))
			{
				info.AddValue("BaseViewID", dataRow.ItemArray[16]);
			}
			if (!(dataRow.ItemArray[21] is DBNull))
			{
				info.AddValue("WebPartZoneID", dataRow.ItemArray[21]);
			}
			if (!(dataRow.ItemArray[22] is DBNull))
			{
				info.AddValue("IsIncluded", dataRow.ItemArray[22]);
			}
			if (!(dataRow.ItemArray[23] is DBNull))
			{
				info.AddValue("WebPartOrder", dataRow.ItemArray[23]);
			}
			if (!(dataRow.ItemArray[24] is DBNull))
			{
				info.AddValue("FrameState", dataRow.ItemArray[24]);
			}
			if (!(dataRow.ItemArray[20] is DBNull))
			{
				info.AddValue("WebPartIdProperty", dataRow.ItemArray[20]);
			}
			if (!(dataRow.ItemArray[17] is DBNull))
			{
				byte[] array = (byte[])dataRow.ItemArray[17];
				string text2 = null;
				SPWeb currentWeb = objectManager.CurrentWeb;
				currentWeb.Request.UnCompressListSchemaForExport(currentWeb.Url, array, out text2);
				info.AddValue("SchemaXml", new XmlString(text2, XmlStringType.Element), typeof(XmlString));
			}
		}

		// Token: 0x0600FFE1 RID: 65505 RVA: 0x0064B2A0 File Offset: 0x006494A0
		private string GetViewTypeFromFlags(uint flags)
		{
			string text = null;
			if ((flags & 2048U) != 0U)
			{
				text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Grid);
			}
			else if ((flags & 131072U) != 0U)
			{
				text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Chart);
			}
			else if ((flags & 524288U) != 0U)
			{
				text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Calendar);
			}
			else if ((flags & 67108864U) != 0U)
			{
				text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Gantt);
			}
			else if ((flags & 8193U) != 0U)
			{
				text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Recurrence);
			}
			else if ((flags & 1U) != 0U)
			{
				text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Html);
			}
			return text;
		}

		// Token: 0x0600FFE2 RID: 65506 RVA: 0x0064B32C File Offset: 0x0064952C
		private static void CreateView(XmlDocument viewXmlDoc, SPList list)
		{
			string text = "<Views>" + viewXmlDoc.DocumentElement.OuterXml + "</Views>";
			SPSecurity.SetListInHttpContext(HttpContext.Current, list.InternalName);
			list.Lists.Web.Request.CreateViewOnImport(list.Lists.Web.Url, list.InternalName, text);
			list.SetViewsAsDirty();
		}

		// Token: 0x0600FFE3 RID: 65507 RVA: 0x0064B398 File Offset: 0x00649598
		private static void UpdateView(SPView view, SPList list, XmlDocument viewXmlDoc)
		{
			SPView spview = new SPView(view.Views, viewXmlDoc);
			bool flag = viewXmlDoc.DocumentElement.FirstChild != null;
			if (spview.StyleID != null && view.StyleID != spview.StyleID)
			{
				SPViewStyle spviewStyle = list.Lists.Web.ViewStyles.StyleByID(int.Parse(spview.StyleID, CultureInfo.InvariantCulture));
				view.ApplyStyle(spviewStyle);
			}
			view.Title = spview.Title;
			view.Hidden = spview.Hidden;
			view.Scope = spview.Scope;
			view.DefaultView = spview.DefaultView;
			view.WebPartIdProperty = spview.WebPartIdProperty;
			view.TabularView = spview.TabularView;
			if ((!(view.Type != "HTML") || !(view.Type != "RECURRENCE") || !(view.Type != "CALENDAR")) && !view.PersonalView)
			{
				view.MobileView = spview.MobileView;
				view.MobileDefaultView = spview.MobileDefaultView;
				if (flag)
				{
					view.MobileItemLimit = spview.MobileItemLimit;
					view.MobileSimpleViewField = spview.MobileSimpleViewField;
				}
			}
			if (flag)
			{
				view.Query = spview.Query;
				view.RowLimit = spview.RowLimit;
				view.Paged = spview.Paged;
				view.RowLimitExceeded = spview.RowLimitExceeded;
				view.Toolbar = spview.Toolbar;
				view.Formats = spview.Formats;
				if (spview.Aggregations != null)
				{
					view.Aggregations = spview.Aggregations;
				}
				if (spview.AggregationsStatus != null)
				{
					view.AggregationsStatus = spview.AggregationsStatus;
				}
				view.ViewBody = spview.ViewBody;
				view.ViewEmpty = spview.ViewEmpty;
				view.ViewFooter = spview.ViewFooter;
				view.ViewHeader = spview.ViewHeader;
				view.GroupByFooter = spview.GroupByFooter;
				view.GroupByHeader = spview.GroupByHeader;
				view.ViewData = spview.ViewData;
				if (spview.ViewFields.Count > 0)
				{
					view.ViewFields.XmlNode.InnerXml = spview.ViewFields.XmlNode.InnerXml;
				}
			}
			view.Update();
		}
	}
}
