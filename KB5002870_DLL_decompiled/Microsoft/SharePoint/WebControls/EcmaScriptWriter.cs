using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EcmaScriptWriter : TextWriter, IDisposable
{
	private sealed class EcmaMemberInfo
	{
		public readonly EcmaMemberType Type;

		internal bool Open;

		internal EcmaMemberInfo(EcmaMemberType type)
		{
			Type = type;
		}
	}

	private sealed class EcmaTypeInfo
	{
		public readonly EcmaType Type;

		public readonly string TypeName;

		public readonly string BaseTypeName;

		public readonly string InterfaceTypeNames;

		internal bool ConstructorExists;

		internal EcmaMemberInfo OpenMemberInfo;

		internal EcmaTypeInfo(EcmaType type, string typeName, string baseTypeName, string interfaceTypeNames)
		{
			Type = type;
			TypeName = typeName;
			BaseTypeName = baseTypeName;
			InterfaceTypeNames = interfaceTypeNames;
		}
	}

	private TextWriter m_Writer;

	private string m_OpenNamespace;

	private EcmaTypeInfo m_OpenTypeInfo;

	public override Encoding Encoding => m_Writer.Encoding;

	public EcmaScriptWriter(TextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		m_Writer = writer;
	}

	public EcmaScriptWriter(StringBuilder stringBuilder)
		: this(stringBuilder, CultureInfo.InvariantCulture)
	{
	}

	public EcmaScriptWriter(StringBuilder stringBuilder, IFormatProvider formatProvider)
	{
		m_Writer = new StringWriter(stringBuilder, formatProvider);
	}

	public override void Close()
	{
		base.Close();
	}

	public override void Write(string value)
	{
		m_Writer.Write(value);
	}

	public override void Write(char[] buffer, int index, int count)
	{
		m_Writer.Write(buffer, index, count);
	}

	public virtual void WriteBeginScript()
	{
		m_Writer.WriteLine("<script type=\"text/javascript\" defer=\"true\">");
		m_Writer.WriteLine("//<![CDATA[");
	}

	public virtual void WriteEndScript()
	{
		m_Writer.WriteLine("//]]");
		m_Writer.WriteLine("</script>");
	}

	public virtual void WriteBeginNamespace(string namespacePath)
	{
		if (namespacePath == null)
		{
			throw new ArgumentNullException("namespacePath");
		}
		if (m_OpenNamespace != null)
		{
			throw new InvalidOperationException("Namespaces cannot be nested.");
		}
		m_OpenNamespace = namespacePath;
		m_Writer.Write("Type.registerNamespace(");
		WriteStringLiteral(namespacePath);
		m_Writer.WriteLine(");");
	}

	public virtual void WriteEndNamespace()
	{
		if (m_OpenNamespace == null)
		{
			throw new InvalidOperationException("No matching end namespace instruction.");
		}
		if (m_OpenTypeInfo != null)
		{
			throw new InvalidOperationException("Missing end type instruction.");
		}
		m_OpenNamespace = null;
	}

	public virtual void WriteBeginClass(string typeName)
	{
		WriteBeginType(EcmaType.Class, typeName, null, null);
	}

	public virtual void WriteBeginClass(string typeName, string baseTypeName)
	{
		WriteBeginType(EcmaType.Class, typeName, baseTypeName, null);
	}

	public virtual void WriteBeginClass(string typeName, string baseTypeName, string interfaceTypeNames)
	{
		WriteBeginType(EcmaType.Class, typeName, baseTypeName, interfaceTypeNames);
	}

	public virtual void WriteEndClass()
	{
		WriteEndType(EcmaType.Class);
	}

	public virtual void WriteBeginConstructor(string parameters, string baseConstructorParameters)
	{
		ValidateBeginWriteTypeMember();
		if (m_OpenTypeInfo.ConstructorExists)
		{
			throw new NotSupportedException("Multiple class constructors are not supported.");
		}
		m_OpenTypeInfo.ConstructorExists = true;
		m_OpenTypeInfo.OpenMemberInfo = new EcmaMemberInfo(EcmaMemberType.Constructor);
		m_Writer.Write(m_OpenNamespace);
		m_Writer.Write('.');
		m_Writer.Write(m_OpenTypeInfo.TypeName);
		m_Writer.Write(" = function(");
		if (!string.IsNullOrEmpty(parameters))
		{
			m_Writer.Write(parameters);
		}
		m_Writer.WriteLine(") {");
		WriteTypePrefix();
		Write("initializeBase(this");
		if (!string.IsNullOrEmpty(baseConstructorParameters))
		{
			Write(", [");
			Write(baseConstructorParameters);
			Write("]");
		}
		WriteLine(");");
	}

	public virtual void WriteEndConstructor()
	{
		ValidateWriteEndTypeMember(EcmaMemberType.Constructor);
		m_OpenTypeInfo.OpenMemberInfo = null;
		m_Writer.WriteLine("}");
	}

	public virtual void WriteBeginMethod(string name, string parameters)
	{
		WriteBeginMethod(name, parameters, EcmaMemberAttributes.Public);
	}

	public virtual void WriteBeginMethod(string name, string parameters, EcmaMemberAttributes attributes)
	{
		if (string.IsNullOrEmpty("name"))
		{
			throw new ArgumentNullException("name");
		}
		if (m_OpenTypeInfo != null)
		{
			ValidateBeginWriteTypeMember();
			if (EcmaType.Class != m_OpenTypeInfo.Type)
			{
				throw new NotSupportedException("Unsupported type.");
			}
			if (!m_OpenTypeInfo.ConstructorExists)
			{
				WriteBeginConstructor(null, null);
				WriteEndConstructor();
			}
			m_OpenTypeInfo.OpenMemberInfo = new EcmaMemberInfo(EcmaMemberType.Method);
			WriteTypePrefix();
			if (EcmaMemberAttributes.Static != attributes)
			{
				m_Writer.Write("prototype.");
			}
			if (EcmaMemberAttributes.Private == attributes)
			{
				m_Writer.Write('_');
			}
			m_Writer.Write(name);
			m_Writer.Write(" = function(");
		}
		else
		{
			m_Writer.Write("function ");
			if (EcmaMemberAttributes.Private == attributes)
			{
				m_Writer.Write('_');
			}
			m_Writer.Write(name);
			m_Writer.Write('(');
		}
		if (!string.IsNullOrEmpty(parameters))
		{
			m_Writer.Write(parameters);
		}
		m_Writer.WriteLine(") {");
	}

	public virtual void WriteEndMethod()
	{
		if (m_OpenTypeInfo != null)
		{
			ValidateWriteEndTypeMember(EcmaMemberType.Method);
			m_OpenTypeInfo.OpenMemberInfo = null;
		}
		m_Writer.WriteLine("}");
	}

	public virtual void WriteStringLiteral(string value)
	{
		if (value == null)
		{
			m_Writer.Write("null");
			return;
		}
		if (value.Length == 0)
		{
			m_Writer.Write("''");
			return;
		}
		m_Writer.Write("'");
		SPHttpUtility.EcmaScriptStringLiteralEncode(value, m_Writer);
		m_Writer.Write("'");
	}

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
		if (m_OpenNamespace == null)
		{
			throw new InvalidOperationException("Types must be declared inside a namespace.");
		}
		if (m_OpenTypeInfo != null)
		{
			throw new NotSupportedException("Nested types are not supported.");
		}
		m_OpenTypeInfo = new EcmaTypeInfo(EcmaType.Class, typeName, baseTypeName, interfaceTypeNames);
	}

	private void WriteEndType(EcmaType type)
	{
		if (m_OpenTypeInfo == null || type != m_OpenTypeInfo.Type)
		{
			throw new InvalidOperationException("No matching begin type instruction.");
		}
		if (EcmaType.Class == m_OpenTypeInfo.Type)
		{
			WriteTypePrefix();
			m_Writer.Write("registerClass(");
			WriteStringLiteral(m_OpenNamespace + "." + m_OpenTypeInfo.TypeName);
			m_Writer.Write(", ");
			m_Writer.Write(string.IsNullOrEmpty(m_OpenTypeInfo.BaseTypeName) ? "null" : m_OpenTypeInfo.BaseTypeName);
			if (!string.IsNullOrEmpty(m_OpenTypeInfo.InterfaceTypeNames))
			{
				m_Writer.Write(", ");
				m_Writer.Write(m_OpenTypeInfo.InterfaceTypeNames);
			}
			m_Writer.WriteLine(");");
			m_OpenTypeInfo = null;
			return;
		}
		throw new NotSupportedException("Unsupported type.");
	}

	private void WriteTypePrefix()
	{
		if (m_OpenNamespace != null && m_OpenTypeInfo != null)
		{
			m_Writer.Write(m_OpenNamespace);
			m_Writer.Write('.');
			m_Writer.Write(m_OpenTypeInfo.TypeName);
			m_Writer.Write('.');
		}
	}

	private void ValidateBeginWriteTypeMember()
	{
		if (m_OpenNamespace == null)
		{
			throw new InvalidOperationException("Type members must be declared inside a namespace.");
		}
		if (m_OpenTypeInfo == null)
		{
			throw new InvalidOperationException("Type members must be declared inside a type.");
		}
		if (m_OpenTypeInfo.OpenMemberInfo != null)
		{
			throw new InvalidOperationException("Type members cannot be nested.");
		}
	}

	private void ValidateWriteEndTypeMember(EcmaMemberType memberType)
	{
		if (m_OpenTypeInfo == null || m_OpenTypeInfo.OpenMemberInfo == null || memberType != m_OpenTypeInfo.OpenMemberInfo.Type)
		{
			throw new InvalidOperationException("No matching begin type member instruction.");
		}
	}

	void IDisposable.Dispose()
	{
		m_Writer.Dispose();
	}
}
