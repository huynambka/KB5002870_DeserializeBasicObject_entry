using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class ScriptWriter : IDisposable
{
	internal enum Literal
	{
		Function,
		Var,
		Plus,
		Minus,
		Eval,
		Return,
		Null,
		True,
		False,
		LeftParenthesis,
		RightParenthesis,
		LeftCurlyBracket,
		RightCurlyBracket
	}

	private TextWriter _writer;

	private bool _currentListHasContent;

	private static string[] ScriptLiteralMap = GenerateScriptLiteralMap();

	internal event EventHandler OnClose;

	internal ScriptWriter(TextWriter writer)
	{
		_writer = writer;
	}

	[Conditional("DEBUG")]
	internal void SetIndent(bool indent)
	{
	}

	internal void WriteLiteralStatement(Literal literal)
	{
		_writer.Write(" ");
		_writer.Write(ScriptLiteralMap[(int)literal]);
		_writer.Write(" ");
	}

	internal void WriteLiteralValue(Literal literal)
	{
		EnsureSeperator();
		_writer.Write(ScriptLiteralMap[(int)literal]);
		_currentListHasContent = true;
	}

	internal void WriteValue(int value)
	{
		EnsureSeperator();
		_writer.Write(value.ToString(CultureInfo.InvariantCulture));
		_currentListHasContent = true;
	}

	internal void WriteValue(bool value)
	{
		EnsureSeperator();
		_writer.Write(value ? "true" : "false");
		_currentListHasContent = true;
	}

	internal void WriteValue(double value)
	{
		EnsureSeperator();
		_writer.Write(value.ToString(CultureInfo.InvariantCulture));
		_currentListHasContent = true;
	}

	internal void WriteValue(string value)
	{
		EnsureSeperator();
		_writer.Write('"');
		SPHttpUtility.EcmaScriptStringLiteralEncode(value, _writer);
		_writer.Write('"');
		_currentListHasContent = true;
	}

	internal void WriteStartArray()
	{
		EnsureSeperator();
		_writer.Write("[");
		_currentListHasContent = false;
	}

	internal void WriteEndArray()
	{
		_writer.Write("]");
		_currentListHasContent = true;
	}

	internal void WriteStartGroup()
	{
		EnsureSeperator();
		WriteLiteralStatement(Literal.LeftParenthesis);
		_currentListHasContent = false;
	}

	internal void WriteEndGroup()
	{
		WriteLiteralStatement(Literal.RightParenthesis);
		_currentListHasContent = true;
	}

	internal void WriteStartVariableDeclaration(string variableName)
	{
		_writer.Write("\r\nvar ");
		WriteIdentifier(variableName);
		_writer.Write(" =\r\n ");
		_currentListHasContent = false;
	}

	internal void WriteStartGlobalVariableDeclaration(string variableName)
	{
		_writer.Write("\r\nwindow.");
		WriteIdentifier(variableName);
		_writer.Write(" =\r\n ");
		_currentListHasContent = false;
	}

	internal void WriteEndVariableDeclaration()
	{
		_writer.Write(";");
		_currentListHasContent = false;
	}

	internal void WriteStartFunctionDeclaration(string functionName)
	{
		_writer.Write("\r\nfunction ");
		WriteIdentifier(functionName);
		_writer.Write("()");
		WriteStartScope();
		_currentListHasContent = false;
	}

	internal void WriteEndFunctionDeclaration()
	{
		WriteEndScope();
		_writer.Write(";");
		_currentListHasContent = false;
	}

	internal void WriteUnsafeFunctionBody(string functionBody)
	{
		_writer.Write(functionBody);
		_currentListHasContent = false;
	}

	internal void WriteStartFunctionCall(string functionName)
	{
		EnsureSeperator();
		WriteIdentifier(functionName);
		_writer.Write("(");
		_currentListHasContent = false;
	}

	internal void WriteEndFunctionCall()
	{
		_writer.Write(")");
		_currentListHasContent = true;
	}

	internal void WriteStartScope()
	{
		_writer.Write("{\r\n");
		_currentListHasContent = false;
	}

	internal void WriteEndScope()
	{
		_writer.Write("\r\n");
		_writer.Write("}");
		_currentListHasContent = false;
	}

	internal void WriteVariableReference(string variableName)
	{
		EnsureSeperator();
		WriteIdentifier(variableName);
		_currentListHasContent = true;
	}

	[Conditional("DEBUG")]
	internal void WriteComment(string comment)
	{
		_writer.Write(" /*");
		_writer.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(comment));
		_writer.Write("*/ ");
	}

	private void WriteIdentifier(string identifier)
	{
		if (string.IsNullOrEmpty(identifier))
		{
			throw new ArgumentException(string.Empty, "identifier");
		}
		for (int i = 0; i < identifier.Length; i++)
		{
			char c = identifier[i];
			if (i != 0 && ('0' > c || c > '9') && ('a' > c || c > 'z') && ('A' > c || c > 'Z') && c != '_' && c != '.')
			{
				throw new ArgumentException(string.Empty, "identifier");
			}
		}
		_writer.Write(identifier);
	}

	private void EnsureSeperator()
	{
		if (_currentListHasContent)
		{
			_writer.Write(",");
		}
	}

	private static string[] GenerateScriptLiteralMap()
	{
		return new string[13]
		{
			"function", "var", "+", "-", "eval", "return", "null", "true", "false", "(",
			")", "{", "}"
		};
	}

	internal void Close()
	{
		if (this.OnClose != null)
		{
			this.OnClose(this, new EventArgs());
		}
	}

	internal void WriteUnSafeInternalByteArrayAsValue(byte[] uncheckedBuffer, Encoding encoding)
	{
		EnsureSeperator();
		_writer.Write(encoding.GetChars(uncheckedBuffer));
		_currentListHasContent = true;
	}

	void IDisposable.Dispose()
	{
		Close();
		GC.SuppressFinalize(this);
	}
}
