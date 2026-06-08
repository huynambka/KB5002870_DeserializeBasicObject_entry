using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Client.Rest;

internal class EdmParserNode
{
	private IList<EdmParserNode> m_nodeList;

	private string m_value;

	private bool m_valueInited;

	public Tokens TokenType { get; set; }

	public string TokenValue { get; set; }

	public int TokenPosition { get; set; }

	public EdmParserNodeType NodeType { get; set; }

	public EdmParserNode Exp1 { get; set; }

	public EdmParserNode Exp2 { get; set; }

	public IList<EdmParserNode> NodeList
	{
		get
		{
			if (m_nodeList == null)
			{
				m_nodeList = new List<EdmParserNode>();
			}
			return m_nodeList;
		}
	}

	public bool HasNodeList
	{
		get
		{
			if (m_nodeList != null)
			{
				return m_nodeList.Count > 0;
			}
			return false;
		}
	}

	public string Value
	{
		get
		{
			if (!m_valueInited)
			{
				switch (TokenType)
				{
				case Tokens.DateTime:
				case Tokens.DateTimeOffset:
				case Tokens.Guid:
				case Tokens.Binary:
				{
					int num = TokenValue.IndexOf('\'');
					if (num < 0 || num == TokenValue.Length - 1)
					{
						throw new InvalidOperationException(Resources.GetString("InvalidEdmValue", TokenValue));
					}
					int num2 = TokenValue.IndexOf('\'', num + 1);
					if (num2 < 0)
					{
						throw new InvalidOperationException(Resources.GetString("InvalidEdmValue", TokenValue));
					}
					m_value = TokenValue.Substring(num + 1, num2 - num - 1);
					break;
				}
				case Tokens.Double:
					m_value = TokenValue.TrimEnd('d', 'D');
					break;
				case Tokens.Decimal:
					m_value = TokenValue.TrimEnd('m', 'M');
					break;
				case Tokens.Single:
					m_value = TokenValue.TrimEnd('f', 'F');
					break;
				case Tokens.Integer64:
					m_value = TokenValue.TrimEnd('l', 'L');
					break;
				case Tokens.String:
					m_value = TokenValue.Substring(1, TokenValue.Length - 2);
					m_value = m_value.Replace("''", "'");
					break;
				default:
					m_value = TokenValue;
					break;
				}
				m_valueInited = true;
			}
			return m_value;
		}
	}

	public object ValueObject => TokenType switch
	{
		Tokens.True => true, 
		Tokens.False => false, 
		Tokens.String => Value, 
		Tokens.Single => float.Parse(Value, CultureInfo.InvariantCulture), 
		Tokens.Double => double.Parse(Value, CultureInfo.InvariantCulture), 
		Tokens.Integer => int.Parse(Value, CultureInfo.InvariantCulture), 
		Tokens.Integer64 => long.Parse(Value, CultureInfo.InvariantCulture), 
		Tokens.Guid => new Guid(Value), 
		Tokens.Null => null, 
		Tokens.DateTime => DateTime.Parse(Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind), 
		Tokens.DateTimeOffset => DateTimeOffset.Parse(Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind), 
		Tokens.Binary => ODataUtility.ParseHexBinary(Value), 
		_ => Value, 
	};

	public EdmParserNode(EdmParserNodeType nodeType, ParserContext parserContext)
	{
		NodeType = nodeType;
		TokenType = parserContext.LastTokenType;
		TokenValue = parserContext.LastTokenValue;
		TokenPosition = parserContext.LastTokenPosition;
	}
}
