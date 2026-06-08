using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal interface IListSchema
{
	SPChunkedStringBuffer GetList(string strListName);

	SPChunkedStringBuffer GetListAndView(string listName, string viewName);

	SPChunkedStringBuffer AddList(string strListName, string strDescription, int templateID);

	SPChunkedStringBuffer AddListFromFeature(string strListName, string strDescription, Guid featureID, int templateID);

	SPChunkedStringBuffer UpdateList(string strListName, string strListPropXML, string strNewFieldsXML, string strUpdateFieldsXML, string strDeleteFieldsXML, string ListVersion);

	void DeleteList(string strListName);

	SPChunkedStringBuffer GetListCollection();
}
