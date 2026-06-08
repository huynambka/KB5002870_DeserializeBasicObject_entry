using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class ListSchemaValidatorImpl : SoapArgumentsValidatorBase, IListSchema
{
	private IListSchema m_Impl;

	internal ListSchemaValidatorImpl(IListSchema impl)
	{
		if (impl == null)
		{
			throw new ArgumentNullException();
		}
		m_Impl = impl;
	}

	public SPChunkedStringBuffer GetList(string strListName)
	{
		return m_Impl.GetList(strListName);
	}

	public SPChunkedStringBuffer GetListAndView(string listName, string viewName)
	{
		if (XmlUtil.AssertNotEmpty(viewName))
		{
			ValidateViewNameAsGUID(viewName);
		}
		return m_Impl.GetListAndView(listName, viewName);
	}

	public void DeleteList(string strListName)
	{
		m_Impl.DeleteList(strListName);
	}

	public SPChunkedStringBuffer AddList(string strListName, string strDescription, int templateID)
	{
		ValidateNotEmptyArgument("listName", strListName);
		ValidateNotEmptyArgument("templateID", templateID.ToString());
		return m_Impl.AddList(strListName, strDescription, templateID);
	}

	public SPChunkedStringBuffer AddListFromFeature(string strListName, string strDescription, Guid featureID, int templateID)
	{
		ValidateNotEmptyArgument("listName", strListName);
		ValidateNotEmptyArgument("templateID", templateID.ToString());
		return m_Impl.AddListFromFeature(strListName, strDescription, featureID, templateID);
	}

	public SPChunkedStringBuffer UpdateList(string strListName, string strListPropXML, string strNewFieldsXML, string strUpdateFieldsXML, string strDeleteFieldsXML, string ListVersion)
	{
		ValidateSyntaxCorrect(strNewFieldsXML, strUpdateFieldsXML, strDeleteFieldsXML);
		ValidateXmlTagName(strListPropXML, "List", "listProperties");
		ValidateXmlTagName(strNewFieldsXML, "Fields", "newFields");
		ValidateXmlTagName(strUpdateFieldsXML, "Fields", "updateFields");
		ValidateXmlTagName(strDeleteFieldsXML, "Fields", "deleteFields");
		return m_Impl.UpdateList(strListName, strListPropXML, strNewFieldsXML, strUpdateFieldsXML, strDeleteFieldsXML, ListVersion);
	}

	public SPChunkedStringBuffer GetListCollection()
	{
		return m_Impl.GetListCollection();
	}

	private void ValidateSyntaxCorrect(string NewFieldsXMLElem, string UpdateFieldsXMLElem, string DeleteFieldsXMLElem)
	{
		XmlListValidator.SyntaxCorrect(new string[3] { NewFieldsXMLElem, UpdateFieldsXMLElem, DeleteFieldsXMLElem });
	}
}
