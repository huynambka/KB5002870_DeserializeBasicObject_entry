using System.Xml;
using Microsoft.Office.Access.Server.UI;

namespace Microsoft.Office.Access.Server;

internal interface IFormXmlParser
{
	XmlNamespaceManager NamespaceManager { get; }

	void ProcessSourceObject(string sourceObject, StaticControlInfo controlInfo);

	bool IsExpression(string controlSource);

	string GetValidFieldName(string fieldName);

	void ProcessRowSource(ComboInfo comboInfo, XmlNode rowSource);

	bool CheckAndStoreAggregateExpression(string controlSource, out string trimmedExpression);

	void IncludeField(string fieldName);

	Expression ParseExpression(string expression);

	string ProcessWhereCondition(string where);
}
