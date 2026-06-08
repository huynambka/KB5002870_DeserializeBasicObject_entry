using System;
using System.Collections;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EBF RID: 11967
	internal class ScriptBuilder
	{
		// Token: 0x0601CF22 RID: 118562 RVA: 0x009E5722 File Offset: 0x009E3922
		public static string MakeStringLiteral(string orig)
		{
			if (orig == null)
			{
				return null;
			}
			return "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(orig) + "'";
		}

		// Token: 0x170095C9 RID: 38345
		// (get) Token: 0x0601CF23 RID: 118563 RVA: 0x009E573E File Offset: 0x009E393E
		// (set) Token: 0x0601CF24 RID: 118564 RVA: 0x009E5746 File Offset: 0x009E3946
		public bool DeferScript
		{
			get
			{
				return this._deferScript;
			}
			set
			{
				this._deferScript = value;
			}
		}

		// Token: 0x0601CF25 RID: 118565 RVA: 0x009E574F File Offset: 0x009E394F
		public ScriptBuilder()
		{
			this.InitializeVars(true);
		}

		// Token: 0x0601CF26 RID: 118566 RVA: 0x009E575E File Offset: 0x009E395E
		internal ScriptBuilder(bool includeScriptTags)
		{
			this.InitializeVars(includeScriptTags);
		}

		// Token: 0x0601CF27 RID: 118567 RVA: 0x009E576D File Offset: 0x009E396D
		private void InitializeVars(bool includeScriptTags)
		{
			this.incScriptTags = includeScriptTags;
			this.functions = new Hashtable();
			this.variables = new Hashtable();
			this.statements = new ArrayList();
		}

		// Token: 0x170095CA RID: 38346
		// (get) Token: 0x0601CF28 RID: 118568 RVA: 0x009E5797 File Offset: 0x009E3997
		internal bool IncludeScriptTags
		{
			get
			{
				return this.incScriptTags;
			}
		}

		// Token: 0x0601CF29 RID: 118569 RVA: 0x009E57A0 File Offset: 0x009E39A0
		public ScriptBuilder.ScriptFunction AddFunction(string name)
		{
			ScriptBuilder.ScriptFunction scriptFunction = new ScriptBuilder.ScriptFunction(name);
			this.functions.Add(name, scriptFunction);
			return scriptFunction;
		}

		// Token: 0x0601CF2A RID: 118570 RVA: 0x009E57C2 File Offset: 0x009E39C2
		public void AddStatement(string line)
		{
			this.statements.Add(line);
		}

		// Token: 0x0601CF2B RID: 118571 RVA: 0x009E57D4 File Offset: 0x009E39D4
		public ScriptBuilder.ScriptVariable AddVariable(string name, string initialValue)
		{
			ScriptBuilder.ScriptVariable scriptVariable = new ScriptBuilder.ScriptVariable(name, initialValue);
			this.variables.Add(name, scriptVariable);
			return scriptVariable;
		}

		// Token: 0x170095CB RID: 38347
		// (get) Token: 0x0601CF2C RID: 118572 RVA: 0x009E57F8 File Offset: 0x009E39F8
		public string ScriptText
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(100);
				if (this.incScriptTags)
				{
					string text = (this.DeferScript ? "defer=\"defer\"" : string.Empty);
					stringBuilder.Append("<script type=\"text/javascript\" " + text + ">");
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append("<!--");
					stringBuilder.Append(Environment.NewLine);
				}
				foreach (object obj in this.variables.Values)
				{
					ScriptBuilder.ScriptVariable scriptVariable = (ScriptBuilder.ScriptVariable)obj;
					stringBuilder.Append(scriptVariable.Text);
					stringBuilder.Append(Environment.NewLine);
				}
				foreach (object obj2 in this.functions.Values)
				{
					ScriptBuilder.ScriptFunction scriptFunction = (ScriptBuilder.ScriptFunction)obj2;
					stringBuilder.Append(scriptFunction.Text);
					stringBuilder.Append(Environment.NewLine);
				}
				foreach (object obj3 in this.statements)
				{
					string text2 = (string)obj3;
					stringBuilder.Append(text2);
					stringBuilder.Append(Environment.NewLine);
				}
				if (this.incScriptTags)
				{
					stringBuilder.Append("//-->");
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append("</script>");
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0401818B RID: 98699
		private Hashtable functions;

		// Token: 0x0401818C RID: 98700
		private Hashtable variables;

		// Token: 0x0401818D RID: 98701
		private ArrayList statements;

		// Token: 0x0401818E RID: 98702
		private bool _deferScript;

		// Token: 0x0401818F RID: 98703
		private bool incScriptTags;

		// Token: 0x02002EC0 RID: 11968
		internal class ScriptVariable
		{
			// Token: 0x0601CF2D RID: 118573 RVA: 0x009E59C8 File Offset: 0x009E3BC8
			public ScriptVariable(string theName, string theValue)
			{
				this.name = theName;
				this.initialValue = theValue;
			}

			// Token: 0x170095CC RID: 38348
			// (get) Token: 0x0601CF2E RID: 118574 RVA: 0x009E59E0 File Offset: 0x009E3BE0
			public string Text
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder("var ");
					stringBuilder.Append(this.name);
					stringBuilder.Append("=");
					stringBuilder.Append(this.initialValue);
					stringBuilder.Append(";");
					return stringBuilder.ToString();
				}
			}

			// Token: 0x04018190 RID: 98704
			private string name;

			// Token: 0x04018191 RID: 98705
			private string initialValue;
		}

		// Token: 0x02002EC1 RID: 11969
		internal class ScriptFunction
		{
			// Token: 0x0601CF2F RID: 118575 RVA: 0x009E5A30 File Offset: 0x009E3C30
			public ScriptFunction(string theName)
			{
				this.name = theName;
				this.parameters = new ArrayList();
				this.statements = new ArrayList();
			}

			// Token: 0x0601CF30 RID: 118576 RVA: 0x009E5A55 File Offset: 0x009E3C55
			public void AddParameter(string theName)
			{
				this.parameters.Add(theName);
			}

			// Token: 0x0601CF31 RID: 118577 RVA: 0x009E5A64 File Offset: 0x009E3C64
			public void AddStatement(string line)
			{
				this.statements.Add(line);
			}

			// Token: 0x170095CD RID: 38349
			// (get) Token: 0x0601CF32 RID: 118578 RVA: 0x009E5A74 File Offset: 0x009E3C74
			public string Text
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder("function ", 100);
					stringBuilder.Append(this.name);
					stringBuilder.Append("(");
					for (int i = 0; i < this.parameters.Count; i++)
					{
						stringBuilder.Append(this.parameters[i]);
						if (i != this.parameters.Count - 1)
						{
							stringBuilder.Append(",");
						}
					}
					stringBuilder.Append(")");
					stringBuilder.Append(Environment.NewLine);
					stringBuilder.Append("{");
					stringBuilder.Append(Environment.NewLine);
					foreach (object obj in this.statements)
					{
						string text = (string)obj;
						stringBuilder.Append(text);
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append("}");
					return stringBuilder.ToString();
				}
			}

			// Token: 0x04018192 RID: 98706
			private ArrayList parameters;

			// Token: 0x04018193 RID: 98707
			private ArrayList statements;

			// Token: 0x04018194 RID: 98708
			private string name;
		}
	}
}
