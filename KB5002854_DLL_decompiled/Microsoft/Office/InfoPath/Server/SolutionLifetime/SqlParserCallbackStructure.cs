using System.Text;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SqlParserCallbackStructure
{
	internal StringBuilder _commandTextWithQBE;

	internal string _currentCommandText;

	internal int _lastWritten;

	internal XPathNodeIterator _qbeNodes;

	internal DbLiteralInfo _dbLiteralInfo;

	private SchemaNavigator _topLevelSchemaElement;

	internal bool _isShapeQuery;

	internal SchemaNavigator TopLevelSchemaElement => _topLevelSchemaElement.Clone() as SchemaNavigator;

	internal SqlParserCallbackStructure()
	{
	}

	internal void Init(StringBuilder commandTextBuilder, string commandText, string connectionString, XPathNavigator parentNode, SchemaNavigator solutionSchemaRoot, string namespaceUri, DataAdapter adapter, DataAdapterCredentials credentials)
	{
		_commandTextWithQBE = commandTextBuilder;
		_currentCommandText = commandText;
		_lastWritten = 0;
		if (parentNode != null)
		{
			_qbeNodes = parentNode.Select("/*[local-name()='myFields']/*[local-name()='queryFields']/*");
		}
		_isShapeQuery = false;
		_dbLiteralInfo = new DbLiteralInfo();
		_dbLiteralInfo.Init(new DataAdapterInformation(adapter.Name, adapter.Kind, Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter.AdapterType.DatabaseQuery), connectionString, credentials);
		_topLevelSchemaElement = DatabaseHelper.FindRootElement(solutionSchemaRoot, namespaceUri);
	}
}
