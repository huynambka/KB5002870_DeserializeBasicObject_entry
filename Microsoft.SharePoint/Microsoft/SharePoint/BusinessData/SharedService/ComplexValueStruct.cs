using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003742 RID: 14146
	[DataContract(Name = "ComplexValueStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[KnownType(typeof(PropertyStruct))]
	[KnownType(typeof(DefaultValueStruct))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class ComplexValueStruct
	{
		// Token: 0x06020B9C RID: 134044 RVA: 0x00B5A764 File Offset: 0x00B58964
		internal static bool IsAllowedType(Type type)
		{
			if (Microsoft.SharePoint.BusinessData.Infrastructure.Util.IsPrimitive(type) || Array.IndexOf<Type>(ComplexValueStruct.allowedTypes, type) != -1)
			{
				return true;
			}
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				Type type2 = type.GetGenericArguments()[0];
				return ComplexValueStruct.IsAllowedType(type2);
			}
			return false;
		}

		// Token: 0x06020B9D RID: 134045 RVA: 0x00B5A7BC File Offset: 0x00B589BC
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		internal ComplexValueStruct(object value, bool fromDB)
		{
			this.needsTypeReflectionResolution = false;
			string text = value as string;
			if (!fromDB)
			{
				this.wcfMarshallableValue = value;
				Type type = ((value != null) ? value.GetType() : null);
				if (type != null && (string.IsNullOrEmpty(type.Assembly.Location) || !Microsoft.SharePoint.BusinessData.Infrastructure.Util.IsPrimitive(type)))
				{
					if (string.IsNullOrEmpty(type.Assembly.Location))
					{
						this.wcfMarshallableValueTypeName = type.FullName;
						this.wcfMarshallableValueAssemblyQualifiedTypeName = null;
						this.needsTypeReflectionResolution = true;
					}
					else if (!Microsoft.SharePoint.BusinessData.Infrastructure.Util.IsPrimitive(type) && !string.IsNullOrEmpty(type.Assembly.Location))
					{
						this.wcfMarshallableValueTypeName = type.FullName;
						this.wcfMarshallableValueAssemblyQualifiedTypeName = type.AssemblyQualifiedName;
					}
					XmlSerializer xmlSerializer = new XmlSerializer(type);
					StringBuilder stringBuilder = new StringBuilder(10);
					StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
					xmlSerializer.Serialize(stringWriter, value);
					stringWriter.Flush();
					stringWriter.Close();
					this.wcfMarshallableValue = stringBuilder.ToString();
				}
				return;
			}
			if (text != null && (text.StartsWith("__pvtSerialD", StringComparison.Ordinal) || text.StartsWith("__pvtSerialS", StringComparison.Ordinal)))
			{
				string[] array = text.Split(ComplexValueStruct.delimiters, StringSplitOptions.None);
				this.wcfMarshallableValueTypeName = array[2];
				this.wcfMarshallableValueAssemblyQualifiedTypeName = array[1];
				this.wcfMarshallableValue = array[3];
				this.needsTypeReflectionResolution = text.StartsWith("__pvtSerialD", StringComparison.Ordinal);
				return;
			}
			this.wcfMarshallableValue = value;
		}

		// Token: 0x1700A6C3 RID: 42691
		// (get) Token: 0x06020B9E RID: 134046 RVA: 0x00B5A921 File Offset: 0x00B58B21
		public bool NeedsTypeReflectionResolution
		{
			get
			{
				return this.needsTypeReflectionResolution;
			}
		}

		// Token: 0x06020B9F RID: 134047 RVA: 0x00B5A92C File Offset: 0x00B58B2C
		internal object GetValue()
		{
			Type type = null;
			if (this.wcfMarshallableValueAssemblyQualifiedTypeName != null)
			{
				type = this.GetStaticType();
			}
			return this.GetValue(type);
		}

		// Token: 0x06020BA0 RID: 134048 RVA: 0x00B5A954 File Offset: 0x00B58B54
		internal object GetValue(ITypeReflector reflector, ILobSystemStruct lobSystemStruct, InterpretedRule[] rules)
		{
			Type type = null;
			if (this.NeedsTypeReflectionResolution)
			{
				type = reflector.ResolveDotNetType(this.wcfMarshallableValueTypeName + ", " + lobSystemStruct.Name, lobSystemStruct);
				if (rules != null && rules.Length > 0)
				{
					type = RuleInterpretingTypeReflector.ApplyRulesForwardForType(type, rules);
				}
			}
			else if (this.wcfMarshallableValueAssemblyQualifiedTypeName != null)
			{
				type = this.GetStaticType();
			}
			return this.GetValue(type);
		}

		// Token: 0x06020BA1 RID: 134049 RVA: 0x00B5A9B4 File Offset: 0x00B58BB4
		internal object GetValue(ITypeReflector reflector, ITypeDescriptor typeDescriptor)
		{
			Type type = null;
			if (this.NeedsTypeReflectionResolution)
			{
				type = reflector.GetDotNetType(typeDescriptor);
			}
			else if (this.wcfMarshallableValueAssemblyQualifiedTypeName != null)
			{
				type = this.GetStaticType();
			}
			return this.GetValue(type);
		}

		// Token: 0x06020BA2 RID: 134050 RVA: 0x00B5A9EC File Offset: 0x00B58BEC
		private object GetValue(Type valueType)
		{
			if (!(valueType != null))
			{
				return this.wcfMarshallableValue;
			}
			if (!ComplexValueStruct.IsAllowedType(valueType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialization of type {0} is not allowed", new object[] { valueType.Name }));
			}
			XmlSerializer xmlSerializer = new XmlSerializer(valueType);
			StringReader stringReader = new StringReader(this.wcfMarshallableValue.ToString());
			object obj = null;
			using (XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
			{
				XmlResolver = null
			}))
			{
				obj = xmlSerializer.Deserialize(xmlReader);
			}
			stringReader.Close();
			return obj;
		}

		// Token: 0x1700A6C4 RID: 42692
		// (get) Token: 0x06020BA3 RID: 134051 RVA: 0x00B5AA98 File Offset: 0x00B58C98
		internal object SerializableForm
		{
			get
			{
				if (this.NeedsTypeReflectionResolution)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("__pvtSerialD");
					stringBuilder.Append('\t');
					stringBuilder.Append('\t');
					stringBuilder.Append(this.wcfMarshallableValueTypeName.Replace(" ", ""));
					stringBuilder.Append('\t');
					stringBuilder.Append(this.wcfMarshallableValue.ToString());
					return stringBuilder.ToString();
				}
				if (this.wcfMarshallableValueAssemblyQualifiedTypeName != null)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append("__pvtSerialS");
					stringBuilder2.Append('\t');
					stringBuilder2.Append(this.wcfMarshallableValueAssemblyQualifiedTypeName.Replace(" ", ""));
					stringBuilder2.Append('\t');
					stringBuilder2.Append(this.wcfMarshallableValueTypeName.Replace(" ", ""));
					stringBuilder2.Append('\t');
					stringBuilder2.Append(this.wcfMarshallableValue.ToString());
					return stringBuilder2.ToString();
				}
				return this.wcfMarshallableValue;
			}
		}

		// Token: 0x06020BA4 RID: 134052 RVA: 0x00B5AB9C File Offset: 0x00B58D9C
		private Type GetStaticType()
		{
			Type type = Type.GetType(this.wcfMarshallableValueAssemblyQualifiedTypeName);
			if (type == null)
			{
				type = Type.GetType(this.wcfMarshallableValueTypeName);
			}
			if (type == null)
			{
				try
				{
					Type.GetType(this.wcfMarshallableValueAssemblyQualifiedTypeName, true);
				}
				catch (Exception ex)
				{
					throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(ex.Message, ex);
				}
			}
			return type;
		}

		// Token: 0x0401AA7C RID: 109180
		private static char[] delimiters = new char[] { '\t' };

		// Token: 0x0401AA7D RID: 109181
		private static Type[] allowedTypes = new Type[]
		{
			typeof(CommandType),
			typeof(DbAuthenticationMode)
		};

		// Token: 0x0401AA7E RID: 109182
		[DataMember]
		private object wcfMarshallableValue;

		// Token: 0x0401AA7F RID: 109183
		[DataMember]
		private string wcfMarshallableValueTypeName;

		// Token: 0x0401AA80 RID: 109184
		[DataMember]
		private string wcfMarshallableValueAssemblyQualifiedTypeName;

		// Token: 0x0401AA81 RID: 109185
		[DataMember]
		private bool needsTypeReflectionResolution;
	}
}
