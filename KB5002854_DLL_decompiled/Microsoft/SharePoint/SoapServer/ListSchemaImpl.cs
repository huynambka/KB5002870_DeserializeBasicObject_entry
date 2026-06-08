using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class ListSchemaImpl : SPBaseImpl, IListSchema
{
	internal enum CommitType
	{
		ADD,
		DELETE,
		UPDATE
	}

	internal const string GuidFormat = "B";

	public ListSchemaImpl(WebService webService)
		: base(webService)
	{
	}

	public SPChunkedStringBuffer GetList(string strListName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			GetList((XmlTextWriter)(object)val2, strListName, bFetchMetaData: true);
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public void GetList(XmlTextWriter w, string strListName, bool bFetchMetaData)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(strListName, bFetchMetaData);
		GetListSchema(w, sPList);
		if (base.Context.Request == null || !SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			return;
		}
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
		SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973256u), "Groove GetList request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
		{
			{ "ListId", value },
			{ "SPListTemplateType", value2 },
			{ "IsSiteAdmin", text },
			{ "WebTemplateId", value3 }
		}, (string)null);
	}

	public SPChunkedStringBuffer GetListAndView(string listName, string viewName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("ListAndView");
			GetList((XmlTextWriter)(object)val2, listName, bFetchMetaData: true);
			GetView((XmlTextWriter)(object)val2, listName, viewName);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			SPList sPList = GetSPList(listName);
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
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973257u), "Groove GetListAndView request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "ListId", value },
				{ "SPListTemplateType", value2 },
				{ "IsSiteAdmin", text },
				{ "WebTemplateId", value3 }
			}, (string)null);
		}
		return val;
	}

	private void GetView(XmlTextWriter w, string listName, string viewName)
	{
		SPView sPView = GetSPView(listName, viewName);
		if (sPView != null || (viewName != null && viewName.Length != 0))
		{
			ViewSchemaImpl viewSchemaImpl = new ViewSchemaImpl(m_WebService);
			viewSchemaImpl.GetViewSchema(w, sPView);
		}
	}

	protected void GetListSchema(XmlTextWriter w, SPList list)
	{
		list.GetSchemaXml(w, false);
	}

	public void DeleteList(string strListName)
	{
		SPList sPList = GetSPList(strListName, bGetMetaData: false);
		if (base.Site.WebApplication.RecycleBinEnabled)
		{
			sPList.Recycle();
		}
		else
		{
			sPList.Delete();
		}
	}

	public SPChunkedStringBuffer AddList(string strListName, string strDescription, int templateID)
	{
		SPListCollection lists = base.Web.Lists;
		string strListName2 = lists.Add(strListName, strDescription, (SPListTemplateType)templateID).ToString("B").ToUpper();
		return GetList(strListName2);
	}

	public SPChunkedStringBuffer AddListFromFeature(string strListName, string strDescription, Guid featureID, int templateID)
	{
		if (templateID == 0)
		{
			throw new ArgumentException(SPResource.GetString("SoapParameterError", new object[1] { "templateID" }));
		}
		SPListCollection lists = base.Web.Lists;
		string strListName2 = lists.Add(strListName, strDescription, (string)null, featureID.ToString(), templateID, (string)null).ToString("B").ToUpper();
		return GetList(strListName2);
	}

	public SPChunkedStringBuffer UpdateList(string strListName, string strListPropXML, string strNewFieldsXML, string strUpdateFieldsXML, string strDeleteFieldsXML, string ListVersion)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		SPList sPList = GetSPList(strListName, bGetMetaData: false);
		uint num = 0u;
		if (!string.IsNullOrEmpty(ListVersion))
		{
			num = Convert.ToUInt32(ListVersion);
			if (sPList.Version != num)
			{
				throw new COMException(SPResource.GetString("ListVersionMismatch", new object[0]), -2130575339);
			}
		}
		ULS.SendTraceTag(1667839539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateList: ListName - {0}", new object[1] { (strListName == null) ? string.Empty : strListName });
		ULS.SendTraceTag(1667839540u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateList: ListPropXmlData - {0}", new object[1] { (strListPropXML == null) ? string.Empty : strListPropXML });
		ULS.SendTraceTag(1667839541u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateList: NewFieldsXmlData - {0}", new object[1] { (strNewFieldsXML == null) ? string.Empty : strNewFieldsXML });
		ULS.SendTraceTag(1667839542u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateList: UpdateFieldsXmlData - {0}", new object[1] { (strUpdateFieldsXML == null) ? string.Empty : strUpdateFieldsXML });
		ULS.SendTraceTag(1667839543u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "UpdateList: DeleteFieldsXmlData - {0}", new object[1] { (strDeleteFieldsXML == null) ? string.Empty : strDeleteFieldsXML });
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Results");
			UpdateAbstractListFields(sPList.Fields, sPList.Views, sPList.DefaultView, strNewFieldsXML, strUpdateFieldsXML, strDeleteFieldsXML, (XmlTextWriter)(object)val2);
			UpdateProp(sPList, strListPropXML, (XmlTextWriter)(object)val2);
			sPList = GetSPList(strListName, bGetMetaData: false);
			((XmlWriter)(object)val2).WriteStartElement("ListProperties");
			SPChunkedStringBuffer val3 = new SPChunkedStringBuffer();
			try
			{
				SPXmlTextWriter val4 = new SPXmlTextWriter(val3);
				try
				{
					sPList.GetSchemaXml((XmlTextWriter)(object)val4, false);
					((XmlWriter)(object)val4).Flush();
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
				SPXmlTextReader val5 = new SPXmlTextReader(val3);
				try
				{
					XmlUtil.CopyXmlElementAttributes2Writer((XmlTextWriter)(object)val2, (XmlTextReader)(object)val5);
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public static void UpdateAbstractListFields(SPFieldCollection fields, SPViewCollection views, SPView defaultView, string strNewFieldsXML, string strUpdateFieldsXML, string strDeleteFieldsXML, XmlTextWriter responseWriter)
	{
		responseWriter.WriteStartElement("NewFields");
		ParseAndCommit(fields, views, defaultView, strNewFieldsXML, CommitType.ADD, responseWriter);
		responseWriter.WriteEndElement();
		responseWriter.WriteStartElement("UpdateFields");
		ParseAndCommit(fields, views, defaultView, strUpdateFieldsXML, CommitType.UPDATE, responseWriter);
		responseWriter.WriteEndElement();
		responseWriter.WriteStartElement("DeleteFields");
		ParseAndCommit(fields, views, defaultView, strDeleteFieldsXML, CommitType.DELETE, responseWriter);
		responseWriter.WriteEndElement();
	}

	protected static void ParseAndCommit(SPFieldCollection fields, SPViewCollection views, SPView defaultView, string strListFieldsXML, CommitType type, XmlTextWriter xmlwResult)
	{
		if (string.IsNullOrEmpty(strListFieldsXML) || xmlwResult == null)
		{
			return;
		}
		StringReader input = new StringReader(strListFieldsXML);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name == "Method")
			{
				string attribute = xmlTextReader.GetAttribute("ID");
				if (attribute != null)
				{
					xmlwResult.WriteStartElement("Method");
					xmlwResult.WriteAttributeString("ID", attribute);
					string attribute2 = xmlTextReader.GetAttribute("AddToView");
					xmlTextReader.ReadStartElement();
					ParseAndCommit(fields, views, defaultView, xmlTextReader, type, xmlwResult, attribute2);
					xmlwResult.WriteEndElement();
				}
			}
		}
	}

	protected static string MakeFaultReturnString(Exception ex)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		string text = "ErrorCode";
		string text2 = "ErrorText";
		if (ex is SPQueryThrottledException)
		{
			SPQueryThrottledException ex2 = (SPQueryThrottledException)ex;
			return XmlUtil.CreateElementVal(text, "0x" + ((SPException)ex2).ErrorCode.ToString("x8")) + XmlUtil.CreateElementVal(text2, ((Exception)(object)ex2).Message);
		}
		if (ex is COMException)
		{
			COMException ex3 = (COMException)ex;
			return XmlUtil.CreateElementVal(text, "0x" + ex3.ErrorCode.ToString("x8")) + XmlUtil.CreateElementVal(text2, ex3.Message);
		}
		if (ex is SPException)
		{
			SPException ex4 = (SPException)ex;
			if (ex4.ErrorCode == -2130575302)
			{
				return XmlUtil.CreateElementVal(text, "0x" + ex4.ErrorCode.ToString("x8")) + XmlUtil.CreateElementVal(text2, ((Exception)(object)ex4).Message);
			}
			return XmlUtil.CreateElementVal(text, "0x80004005") + XmlUtil.CreateElementVal(text2, "Operation Failed");
		}
		return XmlUtil.CreateElementVal(text, "0x80004005") + XmlUtil.CreateElementVal(text2, "Operation Failed");
	}

	public static string MakeFaultReturnString(ErrorCodeAndString ecs)
	{
		return XmlUtil.CreateElementVal("ErrorCode", "0x" + ecs.ErrorCode.ToString("x8")) + XmlUtil.CreateElementVal("ErrorText", ecs.ErrorString);
	}

	public static string MakeSuccessReturnString(string strAppend)
	{
		string text = "ErrorCode";
		string text2 = "0x00000000";
		return XmlUtil.CreateElementVal(text, text2) + strAppend;
	}

	protected static bool ParseAndCommit(SPFieldCollection fields, SPViewCollection views, SPView defaultView, XmlTextReader reader, CommitType type, XmlTextWriter xmlwResult, string AddToView)
	{
		bool flag = false;
		if (reader.NodeType == XmlNodeType.Element && reader.Name == "Field")
		{
			string attribute = reader.GetAttribute("Name");
			string attribute2 = reader.GetAttribute("ID");
			string text = reader.ReadOuterXml();
			switch (type)
			{
			case CommitType.UPDATE:
				try
				{
					SPField val2 = null;
					if (SPUtility.IsGuid(attribute2))
					{
						Guid guid = new Guid(attribute2);
						val2 = fields[guid];
						val2.SchemaXml = text;
						xmlwResult.WriteRaw(MakeSuccessReturnString(fields[guid].SchemaXml));
						flag = true;
					}
					else
					{
						int count = ((SPBaseCollection)fields).Count;
						int num = 0;
						for (num = 0; num < count; num++)
						{
							val2 = fields[num];
							if (SPUtilityInternal.StsCompareStrings(val2.InternalName, attribute))
							{
								val2.SchemaXml = text;
								xmlwResult.WriteRaw(MakeSuccessReturnString(fields.GetFieldByInternalName(attribute).SchemaXml));
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						xmlwResult.WriteRaw(MakeFaultReturnString(SoapErrors.GetErrorInfo((SoapErrorsEnum)7)));
					}
				}
				catch (Exception ex2)
				{
					xmlwResult.WriteRaw(MakeFaultReturnString(ex2));
					Globals.DebugWrite2Log(ex2);
				}
				return flag;
			case CommitType.ADD:
				try
				{
					string text2 = fields.AddFieldAsXml(text);
					xmlwResult.WriteRaw(MakeSuccessReturnString(fields.GetFieldByInternalName(text2).SchemaXml));
					if (AddToView != null && views != null)
					{
						SPView sPView = SPBaseImpl.GetSPView(views, defaultView, AddToView);
						if (sPView != null)
						{
							sPView.ViewFields.Add(text2);
							sPView.Update();
						}
					}
					flag = true;
				}
				catch (Exception ex3)
				{
					xmlwResult.WriteRaw(MakeFaultReturnString(ex3));
					Globals.DebugWrite2Log(ex3);
				}
				return flag;
			case CommitType.DELETE:
				try
				{
					SPField val = null;
					if (SPUtility.IsGuid(attribute2))
					{
						val = fields[new Guid(attribute2)];
						fields.Delete(val.InternalName);
					}
					else
					{
						fields.Delete(attribute);
					}
					xmlwResult.WriteRaw(MakeSuccessReturnString(""));
					flag = true;
				}
				catch (Exception ex)
				{
					xmlwResult.WriteRaw(MakeFaultReturnString(ex));
					Globals.DebugWrite2Log(ex);
				}
				return flag;
			}
		}
		return flag;
	}

	protected void UpdateProp(SPList spList, string strListPropXML, XmlTextWriter xmlwResult)
	{
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(strListPropXML))
		{
			return;
		}
		spList = GetSPList(spList.ID.ToString("B").ToUpper(), bGetMetaData: false);
		StringReader input = new StringReader(strListPropXML);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		bool flag = false;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType != XmlNodeType.Element || !(xmlTextReader.Name == "List"))
			{
				continue;
			}
			if (xmlTextReader.HasAttributes)
			{
				while (xmlTextReader.MoveToNextAttribute())
				{
					string value = xmlTextReader.Value;
					switch (xmlTextReader.Name)
					{
					case "Title":
						spList.Title = value;
						flag = true;
						break;
					case "Description":
						spList.Description = value;
						flag = true;
						break;
					case "Direction":
						spList.Direction = value;
						flag = true;
						break;
					case "EnableAssignedToEmail":
						if (spList is SPIssueList)
						{
							((SPIssueList)spList).EnableAssignedToEmail = Convert.ToBoolean(value);
							flag = true;
						}
						break;
					case "AllowMultiResponses":
						spList.AllowMultiResponses = Convert.ToBoolean(value);
						flag = true;
						break;
					case "EnableAttachments":
						spList.EnableAttachments = Convert.ToBoolean(value);
						flag = true;
						break;
					case "EnableModeration":
						spList.EnableModeration = Convert.ToBoolean(value);
						flag = true;
						break;
					case "EnableVersioning":
						spList.EnableVersioning = Convert.ToBoolean(value);
						flag = true;
						break;
					case "Hidden":
						spList.Hidden = Convert.ToBoolean(value);
						flag = true;
						break;
					case "MultipleDataList":
						spList.MultipleDataList = Convert.ToBoolean(value);
						flag = true;
						break;
					case "Ordered":
						spList.Ordered = Convert.ToBoolean(value);
						flag = true;
						break;
					case "ShowUser":
						spList.ShowUser = Convert.ToBoolean(value);
						flag = true;
						break;
					case "RequireCheckout":
						spList.ForceCheckout = Convert.ToBoolean(value);
						flag = true;
						break;
					case "EnableMinorVersion":
						spList.EnableMinorVersions = Convert.ToBoolean(value);
						flag = true;
						break;
					case "OnQuickLaunch":
						spList.OnQuickLaunch = Convert.ToBoolean(value);
						flag = true;
						break;
					case "PreserveEmptyValues":
						if (Convert.ToBoolean(value))
						{
							SPList obj3 = spList;
							obj3.CalculationOptions = (SPCalculationOptions)(obj3.CalculationOptions | 1);
						}
						else
						{
							SPList obj4 = spList;
							obj4.CalculationOptions = (SPCalculationOptions)(obj4.CalculationOptions & -2);
						}
						flag = true;
						break;
					case "StrictTypeCoercion":
						if (Convert.ToBoolean(value))
						{
							SPList obj = spList;
							obj.CalculationOptions = (SPCalculationOptions)(obj.CalculationOptions | 2);
						}
						else
						{
							SPList obj2 = spList;
							obj2.CalculationOptions = (SPCalculationOptions)(obj2.CalculationOptions & -3);
						}
						flag = true;
						break;
					case "EnforceDataValidation":
						spList.EnforceDataValidation = Convert.ToBoolean(value);
						flag = true;
						break;
					}
				}
			}
			if (xmlTextReader.IsEmptyElement)
			{
				continue;
			}
			xmlTextReader.Read();
			if (xmlTextReader.IsStartElement("Validation"))
			{
				if (xmlTextReader.MoveToAttribute("Message"))
				{
					spList.ValidationMessage = xmlTextReader.Value;
				}
				else
				{
					spList.ValidationMessage = null;
				}
				xmlTextReader.Read();
				if (xmlTextReader.NodeType == XmlNodeType.Text)
				{
					spList.ValidationFormula = xmlTextReader.Value;
				}
				else
				{
					spList.ValidationFormula = null;
				}
				xmlTextReader.Read();
				flag = true;
			}
		}
		if (flag)
		{
			spList.Update();
		}
	}

	public SPChunkedStringBuffer GetListCollection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Lists");
			foreach (SPList item in (SPBaseCollection)base.Web.Lists)
			{
				SPList val3 = item;
				val3.GetPropertiesXml((XmlTextWriter)(object)val2, false);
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
			string text = "Undefined";
			string value = ((object)(WebTemplate)(-1)).ToString();
			if (base.Web != null)
			{
				text = ((base.Web.CurrentUser != null) ? base.Web.CurrentUser.IsSiteAdmin.ToString() : text);
				value = base.Web.WebTemplateId.ToString();
			}
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973258u), "Groove GetListCollection request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "IsSiteAdmin", text },
				{ "WebTemplateId", value }
			}, (string)null);
		}
		return val;
	}
}
