using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02000192 RID: 402
	internal class Utility
	{
		// Token: 0x0600178D RID: 6029 RVA: 0x001994BC File Offset: 0x001976BC
		public static Utility.TriState ParseTriState(string text)
		{
			string text2;
			if ((text2 = text.Trim()) != null)
			{
				if (text2 == "-1")
				{
					return Utility.TriState.NotSet;
				}
				if (text2 == "0")
				{
					return Utility.TriState.False;
				}
				if (text2 == "1")
				{
					return Utility.TriState.True;
				}
			}
			throw new ArgumentException("Not a valid TriState value.");
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x0019950C File Offset: 0x0019770C
		public static bool IsTriState(Utility.TriState state)
		{
			switch (state)
			{
			case Utility.TriState.NotSet:
			case Utility.TriState.False:
			case Utility.TriState.True:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x02000193 RID: 403
		public enum TriState
		{
			// Token: 0x04000AFC RID: 2812
			NotSet = -1,
			// Token: 0x04000AFD RID: 2813
			False,
			// Token: 0x04000AFE RID: 2814
			True
		}

		// Token: 0x02000194 RID: 404
		public class Javascript
		{
			// Token: 0x06001790 RID: 6032 RVA: 0x0019953C File Offset: 0x0019773C
			public static void AppendExternalFileSection(StringBuilder sb, string filePath)
			{
				sb.Append("<script type=\"text/javascript\" src=\"");
				sb.Append(Utility.Javascript.HtmlUrlAttributeEncode(filePath));
				sb.Append("\"></script>");
			}

			// Token: 0x06001791 RID: 6033 RVA: 0x00199563 File Offset: 0x00197763
			public static void AppendSectionHead(StringBuilder sb)
			{
				sb.Append("<script type=\"text/javascript\">\n<!--\n");
			}

			// Token: 0x06001792 RID: 6034 RVA: 0x00199571 File Offset: 0x00197771
			public static void AppendSectionEnd(StringBuilder sb)
			{
				sb.Append("\n//-->\n</script>");
			}

			// Token: 0x06001793 RID: 6035 RVA: 0x0019957F File Offset: 0x0019777F
			public static void AppendCode(StringBuilder sb, string code)
			{
				sb.Append(code);
			}

			// Token: 0x06001794 RID: 6036 RVA: 0x00199589 File Offset: 0x00197789
			private static string EcmaScriptStringLiteralEncode(string value)
			{
				return SPHttpUtility.EcmaScriptStringLiteralEncode(value);
			}

			// Token: 0x06001795 RID: 6037 RVA: 0x00199591 File Offset: 0x00197791
			private static string HtmlUrlAttributeEncode(string value)
			{
				return SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(value));
			}

			// Token: 0x02000195 RID: 405
			public class FunctionBuilder
			{
				// Token: 0x06001797 RID: 6039 RVA: 0x001995A8 File Offset: 0x001977A8
				public FunctionBuilder(string name)
				{
					if (string.IsNullOrEmpty(name))
					{
						throw new ArgumentNullException("name");
					}
					this.sb.Append("function ");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(name));
					this.sb.Append("(){return ({");
				}

				// Token: 0x06001798 RID: 6040 RVA: 0x00199610 File Offset: 0x00197810
				public void AppendVariable(string name, string value)
				{
					this.sb.Append("'");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(name));
					this.sb.Append("':'");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(value));
					this.sb.Append("',");
				}

				// Token: 0x06001799 RID: 6041 RVA: 0x00199674 File Offset: 0x00197874
				public void AppendVariable(string name, int value)
				{
					this.sb.Append("'");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(name));
					this.sb.Append("':");
					this.sb.Append(value);
					this.sb.Append(",");
				}

				// Token: 0x0600179A RID: 6042 RVA: 0x001996D4 File Offset: 0x001978D4
				public void AppendVariable(string name, long value)
				{
					this.sb.Append("'");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(name));
					this.sb.Append("':");
					this.sb.Append(value);
					this.sb.Append(",");
				}

				// Token: 0x0600179B RID: 6043 RVA: 0x00199734 File Offset: 0x00197934
				public void AppendVariable(string name, bool value)
				{
					this.sb.Append("'");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(name));
					this.sb.Append("':");
					this.sb.Append(value ? "true" : "false");
					this.sb.Append(",");
				}

				// Token: 0x0600179C RID: 6044 RVA: 0x001997A4 File Offset: 0x001979A4
				public void AppendVariable(string name, double value)
				{
					this.sb.Append("'");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(name));
					this.sb.Append("':");
					this.sb.Append(value.ToString(CultureInfo.InvariantCulture));
					this.sb.Append(",");
				}

				// Token: 0x0600179D RID: 6045 RVA: 0x0019980E File Offset: 0x00197A0E
				public void AppendNullVariable(string name)
				{
					this.sb.Append("'");
					this.sb.Append(Utility.Javascript.EcmaScriptStringLiteralEncode(name));
					this.sb.Append("':null,");
				}

				// Token: 0x0600179E RID: 6046 RVA: 0x00199844 File Offset: 0x00197A44
				public override string ToString()
				{
					return this.sb.ToString(0, this.sb.Length - 1) + "})}";
				}

				// Token: 0x04000AFF RID: 2815
				private StringBuilder sb = new StringBuilder();
			}
		}
	}
}
