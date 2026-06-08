using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;

namespace System.Data
{
	// Token: 0x02000026 RID: 38
	public sealed class XmlValidator
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600009E RID: 158 RVA: 0x0000439C File Offset: 0x0000259C
		public static XmlValidator Default
		{
			get
			{
				return XmlValidator._default;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000043A3 File Offset: 0x000025A3
		public XmlValidator()
			: this(DefaultAllowList.Members)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000043B0 File Offset: 0x000025B0
		public XmlValidator(IEnumerable<Type> allowedTypes)
		{
			foreach (Type type in allowedTypes)
			{
				this._allowedTypes.Add(type);
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000441C File Offset: 0x0000261C
		public void ValidateXml(string xml)
		{
			if (string.IsNullOrWhiteSpace(xml))
			{
				return;
			}
			this.ValidateXml(XDocument.Load(XmlUtil.CreateSafeXmlReader(xml)));
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004438 File Offset: 0x00002638
		private bool IsAllowedExpression(string expression)
		{
			return expression.IndexOf("CONVERT", StringComparison.OrdinalIgnoreCase) < 0;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000444C File Offset: 0x0000264C
		private bool IsAllowedType(string typeName, AssemblyName assemblyName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			while (!this._allowedTypes.Contains(typeName, assemblyName))
			{
				if (!typeName.EndsWith("[]", StringComparison.Ordinal))
				{
					return false;
				}
				typeName = typeName.Substring(0, typeName.Length - 2);
			}
			return true;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000044A8 File Offset: 0x000026A8
		private bool IsAllowedType(ParsedType parsedType)
		{
			Stack<ParsedType> stack = new Stack<ParsedType>();
			stack.Push(parsedType);
			while (stack.Count > 0)
			{
				ParsedType parsedType2 = stack.Pop();
				this._typeMapper.Remap(parsedType2);
				if (!this._allowedTypes.Contains(parsedType2.BaseName, parsedType2.AssemblyName) || parsedType2.HasReference || parsedType2.HasPointer)
				{
					return false;
				}
				foreach (ParsedType parsedType3 in parsedType2.InnerTypes)
				{
					stack.Push(parsedType3);
				}
			}
			return true;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000454C File Offset: 0x0000274C
		private void ValidateExpressionIsAllowed(string expression)
		{
			if (!this.IsAllowedExpression(expression))
			{
				this.ThrowInvalidExpressionException(expression);
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004560 File Offset: 0x00002760
		private void ValidateTypeIsAllowed(string fullTypeName)
		{
			SPFarm local = SPFarm.Local;
			if (null != local && local.ServerDebugFlags.Contains(53021))
			{
				TypeInAssembly typeInAssembly = TypeNameParser.ParseAssemblyQualifiedName(fullTypeName);
				if (!this.IsAllowedType(typeInAssembly.TypeNameText, typeInAssembly.AssemblyNameText))
				{
					this.ThrowInvalidTypeException(fullTypeName);
					return;
				}
			}
			else
			{
				ParsedType parsedType = TypeNameParser.Default.ParseTypeName(fullTypeName);
				if (!this.IsAllowedType(parsedType))
				{
					this.ThrowInvalidTypeException(fullTypeName);
				}
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000045D0 File Offset: 0x000027D0
		private void ValidateXml(XDocument document)
		{
			foreach (XElement xelement in document.Descendants())
			{
				foreach (XAttribute xattribute in xelement.Attributes(Constants.MSD_DATATYPE_XName))
				{
					this.ValidateTypeIsAllowed(xattribute.Value);
				}
				foreach (XAttribute xattribute2 in xelement.Attributes(Constants.MSD_INSTANCETYPE_XName))
				{
					this.ValidateTypeIsAllowed(xattribute2.Value);
				}
				foreach (XAttribute xattribute3 in xelement.Attributes(Constants.MSD_EXPRESSION_XName))
				{
					this.ValidateExpressionIsAllowed(xattribute3.Value);
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004704 File Offset: 0x00002904
		private void ThrowInvalidExpressionException(string expression)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The expression '{0}' is forbidden.", new object[] { expression }));
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004734 File Offset: 0x00002934
		private void ThrowInvalidTypeException(string typeName)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The parsed type '{0}' is forbidden.", new object[] { typeName }));
		}

		// Token: 0x04000049 RID: 73
		private readonly TypeMap _allowedTypes = new TypeMap();

		// Token: 0x0400004A RID: 74
		private readonly XmlValidator.TypeMappingProvider _typeMapper = new XmlValidator.TypeMappingProvider();

		// Token: 0x0400004B RID: 75
		private static readonly XmlValidator _default = new XmlValidator();

		// Token: 0x02000027 RID: 39
		public class TypeMappingProvider
		{
			// Token: 0x060000AB RID: 171 RVA: 0x0000476D File Offset: 0x0000296D
			private void AddMapping<T>()
			{
				this._mapping.Add(typeof(T).FullName, typeof(T));
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00004794 File Offset: 0x00002994
			public TypeMappingProvider()
			{
				this.AddMapping<SqlBinary>();
				this.AddMapping<SqlBoolean>();
				this.AddMapping<SqlByte>();
				this.AddMapping<SqlBytes>();
				this.AddMapping<SqlChars>();
				this.AddMapping<SqlDateTime>();
				this.AddMapping<SqlDecimal>();
				this.AddMapping<SqlDouble>();
				this.AddMapping<SqlGuid>();
				this.AddMapping<SqlInt16>();
				this.AddMapping<SqlInt32>();
				this.AddMapping<SqlInt64>();
				this.AddMapping<SqlMoney>();
				this.AddMapping<SqlSingle>();
				this.AddMapping<SqlString>();
				this._mapping.Add("Type", typeof(Type));
			}

			// Token: 0x060000AD RID: 173 RVA: 0x00004828 File Offset: 0x00002A28
			public void Remap(ParsedType parsedType)
			{
				if (parsedType.AssemblyName != null)
				{
					return;
				}
				Type type;
				if (this._mapping.TryGetValue(parsedType.TypeName, out type))
				{
					parsedType.TypeName = type.FullName;
					parsedType.BaseName = XmlValidator.TypeMappingProvider.GetBaseType(type).FullName;
					parsedType.AssemblyName = type.Assembly.GetName();
					return;
				}
				parsedType.AssemblyName = XmlValidator.TypeMappingProvider.MscorlibAssemblyName;
			}

			// Token: 0x060000AE RID: 174 RVA: 0x00004890 File Offset: 0x00002A90
			public static Type GetBaseType(Type type)
			{
				Type type2 = null;
				while (type != type2)
				{
					type2 = type;
					if (type.IsArray || type.IsPointer)
					{
						type = type.GetElementType();
					}
					else
					{
						if (!type.IsGenericType || type.IsGenericTypeDefinition)
						{
							break;
						}
						type = type.GetGenericTypeDefinition();
					}
				}
				return type;
			}

			// Token: 0x0400004C RID: 76
			private static readonly AssemblyName MscorlibAssemblyName = typeof(object).Assembly.GetName();

			// Token: 0x0400004D RID: 77
			private readonly IDictionary<string, Type> _mapping = new Dictionary<string, Type>();
		}
	}
}
