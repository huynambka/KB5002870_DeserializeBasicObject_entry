namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServiceListSchema
{
	SoapXmlElement GetList(string strListName);

	SoapXmlElement GetListAndView(string listName, string viewName);

	SoapXmlElement AddList(string strListName, string strDescription, int templateID);

	SoapXmlElement UpdateList(string strListName, SoapXmlElement strListPropXML, SoapXmlElement strNewFieldsXML, SoapXmlElement strUpdateFieldsXML, SoapXmlElement strDeleteFieldsXML, string ListVersion);

	void DeleteList(string strListName);

	SoapXmlElement GetListCollection();
}
