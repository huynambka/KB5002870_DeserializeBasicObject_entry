using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class ViewSchemaImpl : SPBaseImpl, IViews
{
	internal const string GuidFormat = "B";

	public ViewSchemaImpl(WebService webService)
		: base(webService)
	{
	}

	public SPChunkedStringBuffer GetViewHtml(string strListName, string strViewName)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPView sPView = GetSPView(strListName, strViewName);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			sPView.GetHtmlSchemaXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetView(string strListName, string strViewName)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		SPView sPView = GetSPView(strListName, strViewName);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			GetViewSchema((XmlTextWriter)(object)val2, sPView);
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			SPList sPList = GetSPList(strListName);
			string value = Guid.Empty.ToString("B");
			string value2 = ((object)(SPListTemplateType)(-1)).ToString();
			string text = "Undefined";
			string value3 = ((object)(WebTemplate)(-1)).ToString();
			if (sPList != null)
			{
				_ = sPList.ID;
				value = sPList.ID.ToString("B");
				value2 = ((object)sPList.BaseTemplate).ToString();
				if (sPList.ParentWeb != null)
				{
					value3 = sPList.ParentWeb.WebTemplateId.ToString();
					text = ((sPList.ParentWeb.CurrentUser != null) ? sPList.ParentWeb.CurrentUser.IsSiteAdmin.ToString() : text);
				}
			}
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973259u), "Groove GetView request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "ListId", value },
				{ "SPListTemplateType", value2 },
				{ "IsSiteAdmin", text },
				{ "WebTemplateId", value3 }
			}, (string)null);
		}
		return val;
	}

	internal void GetViewSchema(XmlTextWriter writer, SPView view)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (view == null)
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)5, new object[0]);
		}
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		try
		{
			SPXmlTextWriter val2 = new SPXmlTextWriter(val);
			try
			{
				view.GetSchemaXml((XmlTextWriter)(object)val2);
				((XmlWriter)(object)val2).Flush();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPXmlTextReader val3 = new SPXmlTextReader(val);
			try
			{
				((XmlTextReader)(object)val3).WhitespaceHandling = WhitespaceHandling.Significant;
				bool flag = false;
				((XmlReader)(object)val3).Read();
				while (!((XmlReader)(object)val3).EOF)
				{
					if (flag)
					{
						writer.WriteNode((XmlReader)(object)val3, defattr: true);
					}
					else if (((XmlReader)(object)val3).NodeType == XmlNodeType.Element && ((XmlReader)(object)val3).Name == "View")
					{
						((XmlReader)(object)val3).MoveToElement();
						writer.WriteStartElement(((XmlReader)(object)val3).Prefix, ((XmlReader)(object)val3).LocalName, ((XmlReader)(object)val3).NamespaceURI);
						if (((XmlReader)(object)val3).MoveToFirstAttribute())
						{
							do
							{
								if (((XmlReader)(object)val3).Name == "Url")
								{
									writer.WriteAttributeString(((XmlReader)(object)val3).Name, view.Url);
								}
								else
								{
									writer.WriteAttributeString(((XmlReader)(object)val3).Name, ((XmlReader)(object)val3).Value);
								}
							}
							while (((XmlReader)(object)val3).MoveToNextAttribute());
						}
						flag = true;
						((XmlReader)(object)val3).Read();
					}
					else
					{
						writer.WriteNode((XmlReader)(object)val3, defattr: true);
					}
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public SPChunkedStringBuffer UpdateView(string ListName, string ViewName, string ViewProperties, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit)
	{
		SPView sPView = GetSPView(ListName, ViewName);
		UpdateViewCommon(sPView, ViewProperties, Query, ViewFields, Aggregations, Formats, Rowlimit);
		sPView.Update();
		return GetView(ListName, ViewName);
	}

	public SPChunkedStringBuffer UpdateViewHtml(string ListName, string ViewName, string ViewProperties, string Toolbar, string ViewHeader, string ViewBody, string ViewFooter, string ViewEmpty, string RowLimitExceeded, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit, string OpenApplicationExtension)
	{
		SPView sPView = GetSPView(ListName, ViewName);
		UpdateViewCommon(sPView, ViewProperties, Query, ViewFields, Aggregations, Formats, Rowlimit);
		bool flag = false;
		if (!string.IsNullOrEmpty(Toolbar))
		{
			flag = true;
			sPView.Toolbar = XmlUtil.GetElementInnerXml(Toolbar);
		}
		if (!string.IsNullOrEmpty(ViewHeader))
		{
			flag = true;
			sPView.ViewHeader = XmlUtil.GetElementInnerXml(ViewHeader);
		}
		if (!string.IsNullOrEmpty(ViewBody))
		{
			flag = true;
			sPView.ViewBody = XmlUtil.GetElementInnerXml(ViewBody);
		}
		if (!string.IsNullOrEmpty(ViewFooter))
		{
			flag = true;
			sPView.ViewFooter = XmlUtil.GetElementInnerXml(ViewFooter);
		}
		if (!string.IsNullOrEmpty(ViewEmpty))
		{
			flag = true;
			sPView.ViewEmpty = XmlUtil.GetElementInnerXml(ViewEmpty);
		}
		if (!string.IsNullOrEmpty(RowLimitExceeded))
		{
			flag = true;
			sPView.RowLimitExceeded = XmlUtil.GetElementInnerXml(RowLimitExceeded);
		}
		if (!string.IsNullOrEmpty(OpenApplicationExtension))
		{
			flag = true;
			sPView.OpenApplicationExtension = OpenApplicationExtension;
		}
		if (flag && !((SPSecurableObject)base.Web).DoesUserHavePermissions((SPBasePermissions)262144))
		{
			throw new NotSupportedException(SPResource.GetString("UpdateViewXmlRequireACP", new object[0]));
		}
		sPView.Update();
		return GetViewHtml(ListName, ViewName);
	}

	protected bool UpdateViewCommon(SPView view, string ViewProperties, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit)
	{
		if (!string.IsNullOrEmpty(ViewProperties))
		{
			SetProperties(view, ViewProperties);
		}
		if (!string.IsNullOrEmpty(Query))
		{
			view.Query = XmlUtil.GetElementInnerXml(Query);
		}
		if (!string.IsNullOrEmpty(ViewFields))
		{
			SetFields(view, ViewFields);
		}
		if (!string.IsNullOrEmpty(Aggregations))
		{
			view.Aggregations = XmlUtil.GetElementInnerXml(Aggregations);
			view.AggregationsStatus = XmlUtil.GetElementAttrXml(Aggregations, "Aggregations", "Value");
		}
		if (!string.IsNullOrEmpty(Formats))
		{
			view.Formats = XmlUtil.GetElementInnerXml(Formats);
		}
		if (!string.IsNullOrEmpty(Rowlimit))
		{
			view.RowLimit = Convert.ToUInt32(XmlUtil.GetElementInnerXml(Rowlimit));
			string elementAttrXml = XmlUtil.GetElementAttrXml(Rowlimit, "RowLimit", "Paged");
			if (elementAttrXml != null)
			{
				view.Paged = Convert.ToBoolean(elementAttrXml);
			}
		}
		return true;
	}

	public void DeleteView(string strListName, string strViewID)
	{
		SPView sPView = GetSPView(strListName, strViewID);
		sPView.Views.Delete(sPView.ID);
	}

	protected StringCollection StringCollection(string viewFields)
	{
		StringCollection stringCollection = null;
		if (!string.IsNullOrEmpty(viewFields))
		{
			stringCollection = new StringCollection();
			using StringReader input = new StringReader(viewFields);
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "FieldRef")
				{
					string attribute = xmlTextReader.GetAttribute("Name");
					if (attribute != null)
					{
						stringCollection.Add(attribute);
					}
				}
			}
		}
		return stringCollection;
	}

	public SPChunkedStringBuffer AddView(string ListName, string ViewName, string ViewFields, string Query, string RowLimit, string Type, bool MakeViewDefault)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(ListName);
		uint num = 100u;
		bool flag = true;
		if (!string.IsNullOrEmpty(RowLimit))
		{
			num = Convert.ToUInt32(XmlUtil.GetElementInnerXml(RowLimit));
			string elementAttrXml = XmlUtil.GetElementAttrXml(RowLimit, "RowLimit", "Paged");
			if (elementAttrXml != null)
			{
				flag = Convert.ToBoolean(elementAttrXml);
			}
		}
		SPViewType val = (SPViewType)1;
		if (!string.IsNullOrEmpty(Type))
		{
			if (SPUtilityInternal.StsCompareStrings(Type, "Grid"))
			{
				val = (SPViewType)2048;
			}
			else if (SPUtilityInternal.StsCompareStrings(Type, "Html"))
			{
				val = (SPViewType)1;
			}
			else
			{
				if (!SPUtilityInternal.StsCompareStrings(Type, "Calendar"))
				{
					string message = string.Format(SPResource.GetString("SoapParameterError", new object[0]), "type");
					throw new ArgumentException(message);
				}
				val = (SPViewType)524288;
			}
		}
		SPView view = sPList.Views.Add(ViewName, StringCollection(ViewFields), XmlUtil.AssertNotEmpty(Query) ? XmlUtil.GetElementInnerXml(Query) : Query, num, flag, MakeViewDefault, val, false);
		SPChunkedStringBuffer val2 = new SPChunkedStringBuffer();
		SPXmlTextWriter val3 = new SPXmlTextWriter(val2);
		try
		{
			GetViewSchema((XmlTextWriter)(object)val3, view);
			((XmlWriter)(object)val3).Flush();
			return val2;
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	private bool ValidBool(string stringValue, out bool boolValue)
	{
		bool flag = false;
		boolValue = false;
		try
		{
			boolValue = bool.Parse(stringValue);
			return true;
		}
		catch
		{
			try
			{
				int num = int.Parse(stringValue, NumberFormatInfo.InvariantInfo);
				boolValue = ((num != 0) ? true : false);
				return true;
			}
			catch
			{
				return false;
			}
		}
	}

	private void SetDefaultViewProperty(SPView view, string stringValue)
	{
		if (ValidBool(stringValue, out var boolValue))
		{
			view.DefaultView = boolValue;
		}
	}

	private bool SetProperties(SPView view, string strViewFields)
	{
		if (string.IsNullOrEmpty(strViewFields))
		{
			return true;
		}
		using (StringReader input = new StringReader(strViewFields))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "View") || !xmlTextReader.HasAttributes)
				{
					continue;
				}
				while (xmlTextReader.MoveToNextAttribute())
				{
					string value = xmlTextReader.Value;
					switch (xmlTextReader.Name)
					{
					case "DefaultView":
						SetDefaultViewProperty(view, value);
						break;
					case "Title":
						view.Title = value;
						break;
					case "DisplayName":
						view.Title = value;
						break;
					case "FPModified":
					{
						if (ValidBool(value, out var boolValue))
						{
							view.EditorModified = boolValue;
						}
						break;
					}
					case "Scope":
						switch (value)
						{
						case "Recursive":
							view.Scope = (SPViewScope)1;
							break;
						case "RecursiveAll":
							view.Scope = (SPViewScope)2;
							break;
						case "FilesOnly":
							view.Scope = (SPViewScope)3;
							break;
						default:
							view.Scope = (SPViewScope)0;
							break;
						}
						break;
					}
				}
			}
		}
		return true;
	}

	private bool SetFields(SPView view, string strViewProperties)
	{
		if (string.IsNullOrEmpty(strViewProperties))
		{
			return true;
		}
		using (StringReader input = new StringReader(strViewProperties))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			SPViewFieldCollection viewFields = view.ViewFields;
			viewFields.DeleteAll();
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "FieldRef") || !xmlTextReader.HasAttributes)
				{
					continue;
				}
				while (xmlTextReader.MoveToNextAttribute())
				{
					string value = xmlTextReader.Value;
					string name;
					if ((name = xmlTextReader.Name) != null && name == "Name")
					{
						viewFields.Add(value);
					}
				}
			}
		}
		return true;
	}

	public SPChunkedStringBuffer GetViewCollection(string ListName)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(ListName);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Views");
			foreach (SPView item in (SPBaseCollection)sPList.Views)
			{
				SPView val3 = item;
				val3.GetPropertiesXml((XmlTextWriter)(object)val2, true);
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			string value = Guid.Empty.ToString("B");
			string value2 = ((object)(SPListTemplateType)(-1)).ToString();
			string text = "Undefined";
			string value3 = ((object)(WebTemplate)(-1)).ToString();
			if (sPList != null)
			{
				_ = sPList.ID;
				value = sPList.ID.ToString("B");
				value2 = ((object)sPList.BaseTemplate).ToString();
				if (sPList.ParentWeb != null)
				{
					value3 = sPList.ParentWeb.WebTemplateId.ToString();
					text = ((sPList.ParentWeb.CurrentUser != null) ? sPList.ParentWeb.CurrentUser.IsSiteAdmin.ToString() : text);
				}
			}
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973260u), "Groove GetViewCollection request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "ListId", value },
				{ "SPListTemplateType", value2 },
				{ "IsSiteAdmin", text },
				{ "WebTemplateId", value3 }
			}, (string)null);
		}
		return val;
	}
}
