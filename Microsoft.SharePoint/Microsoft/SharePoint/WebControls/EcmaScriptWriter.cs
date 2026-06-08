using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002289 RID: 8841
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class EcmaScriptWriter : TextWriter, IDisposable
	{
		// Token: 0x06015B5D RID: 88925 RVA: 0x00851B90 File Offset: 0x0084FD90
		public EcmaScriptWriter(TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.m_Writer = writer;
		}

		// Token: 0x06015B5E RID: 88926 RVA: 0x00851BAD File Offset: 0x0084FDAD
		public EcmaScriptWriter(StringBuilder stringBuilder)
			: this(stringBuilder, CultureInfo.InvariantCulture)
		{
		}

		// Token: 0x06015B5F RID: 88927 RVA: 0x00851BBB File Offset: 0x0084FDBB
		public EcmaScriptWriter(StringBuilder stringBuilder, IFormatProvider formatProvider)
		{
			this.m_Writer = new StringWriter(stringBuilder, formatProvider);
		}

		// Token: 0x06015B60 RID: 88928 RVA: 0x00851BD0 File Offset: 0x0084FDD0
		public override void Close()
		{
			base.Close();
		}

		// Token: 0x17006737 RID: 26423
		// (get) Token: 0x06015B61 RID: 88929 RVA: 0x00851BD8 File Offset: 0x0084FDD8
		public override Encoding Encoding
		{
			get
			{
				return this.m_Writer.Encoding;
			}
		}

		// Token: 0x06015B62 RID: 88930 RVA: 0x00851BE5 File Offset: 0x0084FDE5
		public override void Write(string value)
		{
			this.m_Writer.Write(value);
		}

		// Token: 0x06015B63 RID: 88931 RVA: 0x00851BF3 File Offset: 0x0084FDF3
		public override void Write(char[] buffer, int index, int count)
		{
			this.m_Writer.Write(buffer, index, count);
		}

		// Token: 0x06015B64 RID: 88932 RVA: 0x00851C03 File Offset: 0x0084FE03
		public virtual void WriteBeginScript()
		{
			this.m_Writer.WriteLine("<script type=\"text/javascript\" defer=\"true\">");
			this.m_Writer.WriteLine("//<![CDATA[");
		}

		// Token: 0x06015B65 RID: 88933 RVA: 0x00851C25 File Offset: 0x0084FE25
		public virtual void WriteEndScript()
		{
			this.m_Writer.WriteLine("//]]");
			this.m_Writer.WriteLine("</script>");
		}

		// Token: 0x06015B66 RID: 88934 RVA: 0x00851C48 File Offset: 0x0084FE48
		public virtual void WriteBeginNamespace(string namespacePath)
		{
			if (namespacePath == null)
			{
				throw new ArgumentNullException("namespacePath");
			}
			if (this.m_OpenNamespace != null)
			{
				throw new InvalidOperationException("Namespaces cannot be nested.");
			}
			this.m_OpenNamespace = namespacePath;
			this.m_Writer.Write("Type.registerNamespace(");
			this.WriteStringLiteral(namespacePath);
			this.m_Writer.WriteLine(");");
		}

		// Token: 0x06015B67 RID: 88935 RVA: 0x00851CA4 File Offset: 0x0084FEA4
		public virtual void WriteEndNamespace()
		{
			if (this.m_OpenNamespace == null)
			{
				throw new InvalidOperationException("No matching end namespace instruction.");
			}
			if (this.m_OpenTypeInfo != null)
			{
				throw new InvalidOperationException("Missing end type instruction.");
			}
			this.m_OpenNamespace = null;
		}

		// Token: 0x06015B68 RID: 88936 RVA: 0x00851CD3 File Offset: 0x0084FED3
		public virtual void WriteBeginClass(string typeName)
		{
			this.WriteBeginType(EcmaType.Class, typeName, null, null);
		}

		// Token: 0x06015B69 RID: 88937 RVA: 0x00851CDF File Offset: 0x0084FEDF
		public virtual void WriteBeginClass(string typeName, string baseTypeName)
		{
			this.WriteBeginType(EcmaType.Class, typeName, baseTypeName, null);
		}

		// Token: 0x06015B6A RID: 88938 RVA: 0x00851CEB File Offset: 0x0084FEEB
		public virtual void WriteBeginClass(string typeName, string baseTypeName, string interfaceTypeNames)
		{
			this.WriteBeginType(EcmaType.Class, typeName, baseTypeName, interfaceTypeNames);
		}

		// Token: 0x06015B6B RID: 88939 RVA: 0x00851CF7 File Offset: 0x0084FEF7
		public virtual void WriteEndClass()
		{
			this.WriteEndType(EcmaType.Class);
		}

		// Token: 0x06015B6C RID: 88940 RVA: 0x00851D00 File Offset: 0x0084FF00
		public virtual void WriteBeginConstructor(string parameters, string baseConstructorParameters)
		{
			this.ValidateBeginWriteTypeMember();
			if (this.m_OpenTypeInfo.ConstructorExists)
			{
				throw new NotSupportedException("Multiple class constructors are not supported.");
			}
			this.m_OpenTypeInfo.ConstructorExists = true;
			this.m_OpenTypeInfo.OpenMemberInfo = new EcmaScriptWriter.EcmaMemberInfo(EcmaMemberType.Constructor);
			this.m_Writer.Write(this.m_OpenNamespace);
			this.m_Writer.Write('.');
			this.m_Writer.Write(this.m_OpenTypeInfo.TypeName);
			this.m_Writer.Write(" = function(");
			if (!string.IsNullOrEmpty(parameters))
			{
				this.m_Writer.Write(parameters);
			}
			this.m_Writer.WriteLine(") {");
			this.WriteTypePrefix();
			this.Write("initializeBase(this");
			if (!string.IsNullOrEmpty(baseConstructorParameters))
			{
				this.Write(", [");
				this.Write(baseConstructorParameters);
				this.Write("]");
			}
			this.WriteLine(");");
		}

		// Token: 0x06015B6D RID: 88941 RVA: 0x00851DF1 File Offset: 0x0084FFF1
		public virtual void WriteEndConstructor()
		{
			this.ValidateWriteEndTypeMember(EcmaMemberType.Constructor);
			this.m_OpenTypeInfo.OpenMemberInfo = null;
			this.m_Writer.WriteLine("}");
		}

		// Token: 0x06015B6E RID: 88942 RVA: 0x00851E16 File Offset: 0x00850016
		public virtual void WriteBeginMethod(string name, string parameters)
		{
			this.WriteBeginMethod(name, parameters, EcmaMemberAttributes.Public);
		}

		// Token: 0x06015B6F RID: 88943 RVA: 0x00851E24 File Offset: 0x00850024
		public virtual void WriteBeginMethod(string name, string parameters, EcmaMemberAttributes attributes)
		{
			if (string.IsNullOrEmpty("name"))
			{
				throw new ArgumentNullException("name");
			}
			if (this.m_OpenTypeInfo != null)
			{
				this.ValidateBeginWriteTypeMember();
				if (EcmaType.Class != this.m_OpenTypeInfo.Type)
				{
					throw new NotSupportedException("Unsupported type.");
				}
				if (!this.m_OpenTypeInfo.ConstructorExists)
				{
					this.WriteBeginConstructor(null, null);
					this.WriteEndConstructor();
				}
				this.m_OpenTypeInfo.OpenMemberInfo = new EcmaScriptWriter.EcmaMemberInfo(EcmaMemberType.Method);
				this.WriteTypePrefix();
				if (EcmaMemberAttributes.Static != attributes)
				{
					this.m_Writer.Write("prototype.");
				}
				if (EcmaMemberAttributes.Private == attributes)
				{
					this.m_Writer.Write('_');
				}
				this.m_Writer.Write(name);
				this.m_Writer.Write(" = function(");
			}
			else
			{
				this.m_Writer.Write("function ");
				if (EcmaMemberAttributes.Private == attributes)
				{
					this.m_Writer.Write('_');
				}
				this.m_Writer.Write(name);
				this.m_Writer.Write('(');
			}
			if (!string.IsNullOrEmpty(parameters))
			{
				this.m_Writer.Write(parameters);
			}
			this.m_Writer.WriteLine(") {");
		}

		// Token: 0x06015B70 RID: 88944 RVA: 0x00851F45 File Offset: 0x00850145
		public virtual void WriteEndMethod()
		{
			if (this.m_OpenTypeInfo != null)
			{
				this.ValidateWriteEndTypeMember(EcmaMemberType.Method);
				this.m_OpenTypeInfo.OpenMemberInfo = null;
			}
			this.m_Writer.WriteLine("}");
		}

		// Token: 0x06015B71 RID: 88945 RVA: 0x00851F74 File Offset: 0x00850174
		public virtual void WriteStringLiteral(string value)
		{
			if (value == null)
			{
				this.m_Writer.Write("null");
				return;
			}
			if (value.Length == 0)
			{
				this.m_Writer.Write("''");
				return;
			}
			this.m_Writer.Write("'");
			SPHttpUtility.EcmaScriptStringLiteralEncode(value, this.m_Writer);
			this.m_Writer.Write("'");
		}

		// Token: 0x06015B72 RID: 88946 RVA: 0x00851FDC File Offset: 0x008501DC
		private void WriteBeginType(EcmaType type, string typeName, string baseTypeName, string interfaceTypeNames)
		{
			if (type != EcmaType.Class)
			{
				throw new NotSupportedException("Unsupported type.");
			}
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (this.m_OpenNamespace == null)
			{
				throw new InvalidOperationException("Types must be declared inside a namespace.");
			}
			if (this.m_OpenTypeInfo != null)
			{
				throw new NotSupportedException("Nested types are not supported.");
			}
			this.m_OpenTypeInfo = new EcmaScriptWriter.EcmaTypeInfo(EcmaType.Class, typeName, baseTypeName, interfaceTypeNames);
		}

		// Token: 0x06015B73 RID: 88947 RVA: 0x0085203C File Offset: 0x0085023C
		private void WriteEndType(EcmaType type)
		{
			if (this.m_OpenTypeInfo == null || type != this.m_OpenTypeInfo.Type)
			{
				throw new InvalidOperationException("No matching begin type instruction.");
			}
			if (EcmaType.Class == this.m_OpenTypeInfo.Type)
			{
				this.WriteTypePrefix();
				this.m_Writer.Write("registerClass(");
				this.WriteStringLiteral(this.m_OpenNamespace + "." + this.m_OpenTypeInfo.TypeName);
				this.m_Writer.Write(", ");
				this.m_Writer.Write(string.IsNullOrEmpty(this.m_OpenTypeInfo.BaseTypeName) ? "null" : this.m_OpenTypeInfo.BaseTypeName);
				if (!string.IsNullOrEmpty(this.m_OpenTypeInfo.InterfaceTypeNames))
				{
					this.m_Writer.Write(", ");
					this.m_Writer.Write(this.m_OpenTypeInfo.InterfaceTypeNames);
				}
				this.m_Writer.WriteLine(");");
				this.m_OpenTypeInfo = null;
				return;
			}
			throw new NotSupportedException("Unsupported type.");
		}

		// Token: 0x06015B74 RID: 88948 RVA: 0x0085214C File Offset: 0x0085034C
		private void WriteTypePrefix()
		{
			if (this.m_OpenNamespace != null && this.m_OpenTypeInfo != null)
			{
				this.m_Writer.Write(this.m_OpenNamespace);
				this.m_Writer.Write('.');
				this.m_Writer.Write(this.m_OpenTypeInfo.TypeName);
				this.m_Writer.Write('.');
			}
		}

		// Token: 0x06015B75 RID: 88949 RVA: 0x008521AA File Offset: 0x008503AA
		private void ValidateBeginWriteTypeMember()
		{
			if (this.m_OpenNamespace == null)
			{
				throw new InvalidOperationException("Type members must be declared inside a namespace.");
			}
			if (this.m_OpenTypeInfo == null)
			{
				throw new InvalidOperationException("Type members must be declared inside a type.");
			}
			if (this.m_OpenTypeInfo.OpenMemberInfo != null)
			{
				throw new InvalidOperationException("Type members cannot be nested.");
			}
		}

		// Token: 0x06015B76 RID: 88950 RVA: 0x008521EA File Offset: 0x008503EA
		private void ValidateWriteEndTypeMember(EcmaMemberType memberType)
		{
			if (this.m_OpenTypeInfo == null || this.m_OpenTypeInfo.OpenMemberInfo == null || memberType != this.m_OpenTypeInfo.OpenMemberInfo.Type)
			{
				throw new InvalidOperationException("No matching begin type member instruction.");
			}
		}

		// Token: 0x06015B77 RID: 88951 RVA: 0x0085221F File Offset: 0x0085041F
		void IDisposable.Dispose()
		{
			this.m_Writer.Dispose();
		}

		// Token: 0x0400DFD7 RID: 57303
		private TextWriter m_Writer;

		// Token: 0x0400DFD8 RID: 57304
		private string m_OpenNamespace;

		// Token: 0x0400DFD9 RID: 57305
		private EcmaScriptWriter.EcmaTypeInfo m_OpenTypeInfo;

		// Token: 0x0200228A RID: 8842
		private sealed class EcmaMemberInfo
		{
			// Token: 0x06015B78 RID: 88952 RVA: 0x0085222C File Offset: 0x0085042C
			internal EcmaMemberInfo(EcmaMemberType type)
			{
				this.Type = type;
			}

			// Token: 0x0400DFDA RID: 57306
			public readonly EcmaMemberType Type;

			// Token: 0x0400DFDB RID: 57307
			internal bool Open;
		}

		// Token: 0x0200228B RID: 8843
		private sealed class EcmaTypeInfo
		{
			// Token: 0x06015B79 RID: 88953 RVA: 0x0085223B File Offset: 0x0085043B
			internal EcmaTypeInfo(EcmaType type, string typeName, string baseTypeName, string interfaceTypeNames)
			{
				this.Type = type;
				this.TypeName = typeName;
				this.BaseTypeName = baseTypeName;
				this.InterfaceTypeNames = interfaceTypeNames;
			}

			// Token: 0x0400DFDC RID: 57308
			public readonly EcmaType Type;

			// Token: 0x0400DFDD RID: 57309
			public readonly string TypeName;

			// Token: 0x0400DFDE RID: 57310
			public readonly string BaseTypeName;

			// Token: 0x0400DFDF RID: 57311
			public readonly string InterfaceTypeNames;

			// Token: 0x0400DFE0 RID: 57312
			internal bool ConstructorExists;

			// Token: 0x0400DFE1 RID: 57313
			internal EcmaScriptWriter.EcmaMemberInfo OpenMemberInfo;
		}
	}
}
