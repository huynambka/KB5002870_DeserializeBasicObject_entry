using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class ParseContext
{
	private TokenStr tokStr;

	private Stack parentStack;

	private XmlDocument parentDoc;

	private TokenType _errTok;

	internal TokenStr TokStr
	{
		get
		{
			return tokStr;
		}
		set
		{
			tokStr = value;
		}
	}

	internal Stack ParentStack => parentStack;

	internal XmlDocument ParentDoc
	{
		get
		{
			return parentDoc;
		}
		set
		{
			parentDoc = value;
		}
	}

	internal ParseContext(SubString text)
	{
		tokStr = new TokenStr(text);
		_errTok = TokenType.Null;
		parentDoc = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<root xmlns:ot=\"http://schemas.microsoft.com/frontpage/sqlparse/outputtag\"/>")))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			parentDoc.Load(xmlTextReader);
		}
		parentStack = new Stack();
		parentStack.Push(parentDoc.DocumentElement);
	}

	internal void logErrTokenExpected(TokenType tok)
	{
		_errTok = tok;
	}

	internal bool errorLogged()
	{
		return _errTok != TokenType.Null;
	}

	internal TokenType errorToken()
	{
		return _errTok;
	}
}
