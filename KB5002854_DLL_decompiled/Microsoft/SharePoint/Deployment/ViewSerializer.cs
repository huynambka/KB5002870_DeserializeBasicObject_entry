using System;
using System.Data;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class ViewSerializer : DeploymentSerializationSurrogate
{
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
			GetDataFromDataSet(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		SPList sPList = obj as SPList;
		InitializeImport(info, context.Context as ImportStreamingContext);
		XmlDocument xmlDocument = (XmlDocument)info.GetValue("Schema", typeof(XmlDocument));
		Guid objectId = new Guid(info.GetString("SourceListId"));
		SPView sPView = null;
		if (!base.ImportSettings.RetainObjectIdentity || base.ImportObjectManager.IsSystemObject(objectId, SPObjectType.List))
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(xmlDocument.DocumentElement, "DisplayName");
			namedStringItem = SPUtility.GetLocalizedString(namedStringItem, null, sPList.Lists.Web.Language);
			try
			{
				using (new ThreadCultureScope(sPList.Lists.Web))
				{
					sPView = sPList.Views[namedStringItem];
				}
			}
			catch (ArgumentException)
			{
			}
		}
		else
		{
			Guid guid = new Guid(SPGlobal.GetNamedStringItem(xmlDocument.DocumentElement, "Name"));
			try
			{
				sPView = sPList.Views[guid];
			}
			catch (ArgumentException)
			{
			}
		}
		if (sPView == null)
		{
			CreateView(xmlDocument, sPList);
		}
		else
		{
			try
			{
				UpdateView(sPView, sPList, xmlDocument);
			}
			catch (Exception ex3)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Cannot update view because of: {0}", new object[1] { ex3.Message }));
				sPView = null;
			}
		}
		return sPView;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
		ExportObjectManager objectManager = exportStreamingContext.ObjectManager;
		DataRow dataRow = (DataRow)obj;
		Guid guid = new Guid(dataRow.ItemArray[0].ToString());
		exportStreamingContext.ViewForms.AddViewOrForms(guid, WebPartType.View);
		info.AddValue("Name", guid);
		PAGETYPE pAGETYPE = (PAGETYPE)Convert.ToInt32((byte)dataRow.ItemArray[2]);
		info.AddValue("DefaultView", pAGETYPE == PAGETYPE.PAGE_DEFAULTVIEW);
		uint num = Convert.ToUInt32(dataRow.ItemArray[3], CultureInfo.InvariantCulture);
		info.AddValue("Flags", num);
		string viewTypeFromFlags = GetViewTypeFromFlags(num);
		if (viewTypeFromFlags != null)
		{
			info.AddValue("Type", viewTypeFromFlags);
		}
		info.AddValue("Hidden", (int)dataRow.ItemArray[4] != 0);
		info.AddValue("Threaded", (int)dataRow.ItemArray[5] != 0);
		info.AddValue("FPModified", (int)dataRow.ItemArray[6] != 0);
		info.AddValue("ReadOnly", (int)dataRow.ItemArray[7] != 0);
		string value = (string)dataRow.ItemArray[8];
		SPViewScope sPViewScope = SPViewScope.Default;
		if (!string.IsNullOrEmpty(value))
		{
			sPViewScope = (SPViewScope)Enum.Parse(typeof(SPViewScope), value);
			info.AddValue("Scope", sPViewScope.ToString());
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
		info.AddValue("TabularView", (num & 4) != 0);
		info.AddValue("AggregateView", (int)dataRow.ItemArray[35] != 0);
		info.AddValue("IncludeRootFolder", (int)dataRow.ItemArray[36] != 0);
		info.AddValue("IncludeVersions", (int)dataRow.ItemArray[37] != 0);
		if (!(dataRow.ItemArray[13] is DBNull))
		{
			info.AddValue("DisplayName", dataRow.ItemArray[13]);
		}
		if (!(dataRow.ItemArray[14] is DBNull))
		{
			SPContentTypeId sPContentTypeId = new SPContentTypeId(dataRow.ItemArray[14] as byte[]);
			if (!sPContentTypeId.Equals(SPBuiltInContentTypeId.System))
			{
				info.AddValue("ContentTypeID", sPContentTypeId.ToString());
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
			byte[] varCompressedBytes = (byte[])dataRow.ItemArray[17];
			string pbstrFullSchema = null;
			SPWeb currentWeb = objectManager.CurrentWeb;
			currentWeb.Request.UnCompressListSchemaForExport(currentWeb.Url, varCompressedBytes, out pbstrFullSchema);
			info.AddValue("SchemaXml", new XmlString(pbstrFullSchema, XmlStringType.Element), typeof(XmlString));
		}
	}

	private string GetViewTypeFromFlags(uint flags)
	{
		string result = null;
		if ((flags & 0x800) != 0)
		{
			result = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Grid);
		}
		else if ((flags & 0x20000) != 0)
		{
			result = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Chart);
		}
		else if ((flags & 0x80000) != 0)
		{
			result = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Calendar);
		}
		else if ((flags & 0x4000000) != 0)
		{
			result = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Gantt);
		}
		else if ((flags & 0x2001) != 0)
		{
			result = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Recurrence);
		}
		else if ((flags & 1) != 0)
		{
			result = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Html);
		}
		return result;
	}

	private static void CreateView(XmlDocument viewXmlDoc, SPList list)
	{
		string bstrViewXml = "<Views>" + viewXmlDoc.DocumentElement.OuterXml + "</Views>";
		SPSecurity.SetListInHttpContext(HttpContext.Current, list.InternalName);
		list.Lists.Web.Request.CreateViewOnImport(list.Lists.Web.Url, list.InternalName, bstrViewXml);
		list.SetViewsAsDirty();
	}

	private static void UpdateView(SPView view, SPList list, XmlDocument viewXmlDoc)
	{
		SPView sPView = new SPView(view.Views, viewXmlDoc);
		bool flag = viewXmlDoc.DocumentElement.FirstChild != null;
		if (sPView.StyleID != null && view.StyleID != sPView.StyleID)
		{
			SPViewStyle viewStyle = list.Lists.Web.ViewStyles.StyleByID(int.Parse(sPView.StyleID, CultureInfo.InvariantCulture));
			view.ApplyStyle(viewStyle);
		}
		view.Title = sPView.Title;
		view.Hidden = sPView.Hidden;
		view.Scope = sPView.Scope;
		view.DefaultView = sPView.DefaultView;
		view.WebPartIdProperty = sPView.WebPartIdProperty;
		view.TabularView = sPView.TabularView;
		if ((!(view.Type != "HTML") || !(view.Type != "RECURRENCE") || !(view.Type != "CALENDAR")) && !view.PersonalView)
		{
			view.MobileView = sPView.MobileView;
			view.MobileDefaultView = sPView.MobileDefaultView;
			if (flag)
			{
				view.MobileItemLimit = sPView.MobileItemLimit;
				view.MobileSimpleViewField = sPView.MobileSimpleViewField;
			}
		}
		if (flag)
		{
			view.Query = sPView.Query;
			view.RowLimit = sPView.RowLimit;
			view.Paged = sPView.Paged;
			view.RowLimitExceeded = sPView.RowLimitExceeded;
			view.Toolbar = sPView.Toolbar;
			view.Formats = sPView.Formats;
			if (sPView.Aggregations != null)
			{
				view.Aggregations = sPView.Aggregations;
			}
			if (sPView.AggregationsStatus != null)
			{
				view.AggregationsStatus = sPView.AggregationsStatus;
			}
			view.ViewBody = sPView.ViewBody;
			view.ViewEmpty = sPView.ViewEmpty;
			view.ViewFooter = sPView.ViewFooter;
			view.ViewHeader = sPView.ViewHeader;
			view.GroupByFooter = sPView.GroupByFooter;
			view.GroupByHeader = sPView.GroupByHeader;
			view.ViewData = sPView.ViewData;
			if (sPView.ViewFields.Count > 0)
			{
				view.ViewFields.XmlNode.InnerXml = sPView.ViewFields.XmlNode.InnerXml;
			}
		}
		view.Update();
	}
}
