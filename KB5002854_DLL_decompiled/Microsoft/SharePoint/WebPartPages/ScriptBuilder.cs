using System;
using System.Collections;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class ScriptBuilder
{
	internal class ScriptVariable
	{
		private string name;

		private string initialValue;

		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder("var ");
				stringBuilder.Append(name);
				stringBuilder.Append("=");
				stringBuilder.Append(initialValue);
				stringBuilder.Append(";");
				return stringBuilder.ToString();
			}
		}

		public ScriptVariable(string theName, string theValue)
		{
			name = theName;
			initialValue = theValue;
		}
	}

	internal class ScriptFunction
	{
		private ArrayList parameters;

		private ArrayList statements;

		private string name;

		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder("function ", 100);
				stringBuilder.Append(name);
				stringBuilder.Append("(");
				for (int i = 0; i < parameters.Count; i++)
				{
					stringBuilder.Append(parameters[i]);
					if (i != parameters.Count - 1)
					{
						stringBuilder.Append(",");
					}
				}
				stringBuilder.Append(")");
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append("{");
				stringBuilder.Append(Environment.NewLine);
				foreach (string statement in statements)
				{
					stringBuilder.Append(statement);
					stringBuilder.Append(Environment.NewLine);
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		public ScriptFunction(string theName)
		{
			name = theName;
			parameters = new ArrayList();
			statements = new ArrayList();
		}

		public void AddParameter(string theName)
		{
			parameters.Add(theName);
		}

		public void AddStatement(string line)
		{
			statements.Add(line);
		}
	}

	private Hashtable functions;

	private Hashtable variables;

	private ArrayList statements;

	private bool _deferScript;

	private bool incScriptTags;

	public bool DeferScript
	{
		get
		{
			return _deferScript;
		}
		set
		{
			_deferScript = value;
		}
	}

	internal bool IncludeScriptTags => incScriptTags;

	public string ScriptText
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(100);
			if (incScriptTags)
			{
				string text = (DeferScript ? "defer=\"defer\"" : string.Empty);
				stringBuilder.Append("<script type=\"text/javascript\" " + text + ">");
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append("<!--");
				stringBuilder.Append(Environment.NewLine);
			}
			foreach (ScriptVariable value2 in variables.Values)
			{
				stringBuilder.Append(value2.Text);
				stringBuilder.Append(Environment.NewLine);
			}
			foreach (ScriptFunction value3 in functions.Values)
			{
				stringBuilder.Append(value3.Text);
				stringBuilder.Append(Environment.NewLine);
			}
			foreach (string statement in statements)
			{
				stringBuilder.Append(statement);
				stringBuilder.Append(Environment.NewLine);
			}
			if (incScriptTags)
			{
				stringBuilder.Append("//-->");
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append("</script>");
			}
			return stringBuilder.ToString();
		}
	}

	public static string MakeStringLiteral(string orig)
	{
		if (orig == null)
		{
			return null;
		}
		return "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(orig) + "'";
	}

	public ScriptBuilder()
	{
		InitializeVars(includeScriptTags: true);
	}

	internal ScriptBuilder(bool includeScriptTags)
	{
		InitializeVars(includeScriptTags);
	}

	private void InitializeVars(bool includeScriptTags)
	{
		incScriptTags = includeScriptTags;
		functions = new Hashtable();
		variables = new Hashtable();
		statements = new ArrayList();
	}

	public ScriptFunction AddFunction(string name)
	{
		ScriptFunction scriptFunction = new ScriptFunction(name);
		functions.Add(name, scriptFunction);
		return scriptFunction;
	}

	public void AddStatement(string line)
	{
		statements.Add(line);
	}

	public ScriptVariable AddVariable(string name, string initialValue)
	{
		ScriptVariable scriptVariable = new ScriptVariable(name, initialValue);
		variables.Add(name, scriptVariable);
		return scriptVariable;
	}
}
