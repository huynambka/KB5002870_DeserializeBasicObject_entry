using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class ViewSchemaValidatorImpl : SoapArgumentsValidatorBase, IViews
{
	private IViews m_Impl;

	internal ViewSchemaValidatorImpl(IViews impl)
	{
		if (impl == null)
		{
			throw new ArgumentNullException();
		}
		m_Impl = impl;
	}

	public SPChunkedStringBuffer GetViewHtml(string strListName, string strViewName)
	{
		if (XmlUtil.AssertNotEmpty(strViewName))
		{
			ValidateViewNameAsGUID(strViewName);
		}
		return m_Impl.GetViewHtml(strListName, strViewName);
	}

	public SPChunkedStringBuffer GetView(string strListName, string strViewName)
	{
		if (XmlUtil.AssertNotEmpty(strViewName))
		{
			ValidateViewNameAsGUID(strViewName);
		}
		return m_Impl.GetView(strListName, strViewName);
	}

	private void UpdateViewCommonValidation(string ViewProperties, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit)
	{
		ValidateXmlTagName(ViewProperties, "View", "viewProperties");
		ValidateXmlTagName(Query, "Query");
		ValidateXmlTagName(ViewFields, "ViewFields");
		ValidateXmlTagName(Aggregations, "Aggregations");
		ValidateXmlTagName(Formats, "Formats");
		ValidateXmlTagName(Rowlimit, "RowLimit");
	}

	public SPChunkedStringBuffer UpdateView(string ListName, string ViewName, string ViewProperties, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit)
	{
		if (XmlUtil.AssertNotEmpty(ViewName))
		{
			ValidateViewNameAsGUID(ViewName);
		}
		UpdateViewCommonValidation(ViewProperties, Query, ViewFields, Aggregations, Formats, Rowlimit);
		return m_Impl.UpdateView(ListName, ViewName, ViewProperties, Query, ViewFields, Aggregations, Formats, Rowlimit);
	}

	public SPChunkedStringBuffer UpdateViewHtml(string ListName, string ViewName, string ViewProperties, string Toolbar, string ViewHeader, string ViewBody, string ViewFooter, string ViewEmpty, string RowLimitExceeded, string Query, string ViewFields, string Aggregations, string Formats, string Rowlimit, string OpenApplicationExtension)
	{
		if (XmlUtil.AssertNotEmpty(ViewName))
		{
			ValidateViewNameAsGUID(ViewName);
		}
		UpdateViewCommonValidation(ViewProperties, Query, ViewFields, Aggregations, Formats, Rowlimit);
		ValidateXmlTagName(Toolbar, "Toolbar");
		ValidateXmlTagName(ViewHeader, "ViewHeader");
		ValidateXmlTagName(ViewBody, "ViewBody");
		ValidateXmlTagName(ViewFooter, "ViewFooter");
		ValidateXmlTagName(ViewEmpty, "ViewEmpty");
		ValidateXmlTagName(RowLimitExceeded, "RowLimitExceeded");
		return m_Impl.UpdateViewHtml(ListName, ViewName, ViewProperties, Toolbar, ViewHeader, ViewBody, ViewFooter, ViewEmpty, RowLimitExceeded, Query, ViewFields, Aggregations, Formats, Rowlimit, OpenApplicationExtension);
	}

	public void DeleteView(string strListName, string strViewID)
	{
		if (XmlUtil.AssertNotEmpty(strViewID))
		{
			ValidateViewNameAsGUID(strViewID);
		}
		m_Impl.DeleteView(strListName, strViewID);
	}

	public SPChunkedStringBuffer AddView(string ListName, string ViewName, string ViewFields, string Query, string RowLimit, string Type, bool MakeViewDefault)
	{
		ValidateNotEmptyArgument("viewName", ViewName);
		ValidateNoneNullArgument("viewFields", ViewFields);
		ValidateNoneNullArgument("query", Query);
		ValidateXmlTagName(Query, "Query");
		ValidateXmlTagName(ViewFields, "ViewFields");
		ValidateXmlTagName(RowLimit, "RowLimit");
		try
		{
			if (!string.IsNullOrEmpty(RowLimit))
			{
				uint num = Convert.ToUInt32(XmlUtil.GetElementInnerXml(RowLimit));
				if (num > int.MaxValue)
				{
					throw new Exception();
				}
			}
		}
		catch (Exception)
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)1, new object[1] { "rowLimit" });
		}
		return m_Impl.AddView(ListName, ViewName, ViewFields, Query, RowLimit, Type, MakeViewDefault);
	}

	public SPChunkedStringBuffer GetViewCollection(string ListName)
	{
		return m_Impl.GetViewCollection(ListName);
	}
}
