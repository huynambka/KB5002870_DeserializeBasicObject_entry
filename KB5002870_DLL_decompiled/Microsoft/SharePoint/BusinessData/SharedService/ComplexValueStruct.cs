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

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "ComplexValueStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[KnownType(typeof(DefaultValueStruct))]
[KnownType(typeof(PropertyStruct))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComplexValueStruct
{
	private static char[] delimiters = new char[1] { '\t' };

	private static Type[] allowedTypes = new Type[2]
	{
		typeof(CommandType),
		typeof(DbAuthenticationMode)
	};

	[DataMember]
	private object wcfMarshallableValue;

	[DataMember]
	private string wcfMarshallableValueTypeName;

	[DataMember]
	private string wcfMarshallableValueAssemblyQualifiedTypeName;

	[DataMember]
	private bool needsTypeReflectionResolution;

	public bool NeedsTypeReflectionResolution => needsTypeReflectionResolution;

	internal object SerializableForm
	{
		get
		{
			if (NeedsTypeReflectionResolution)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("__pvtSerialD");
				stringBuilder.Append('\t');
				stringBuilder.Append('\t');
				stringBuilder.Append(wcfMarshallableValueTypeName.Replace(" ", ""));
				stringBuilder.Append('\t');
				stringBuilder.Append(wcfMarshallableValue.ToString());
				return stringBuilder.ToString();
			}
			if (wcfMarshallableValueAssemblyQualifiedTypeName != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("__pvtSerialS");
				stringBuilder2.Append('\t');
				stringBuilder2.Append(wcfMarshallableValueAssemblyQualifiedTypeName.Replace(" ", ""));
				stringBuilder2.Append('\t');
				stringBuilder2.Append(wcfMarshallableValueTypeName.Replace(" ", ""));
				stringBuilder2.Append('\t');
				stringBuilder2.Append(wcfMarshallableValue.ToString());
				return stringBuilder2.ToString();
			}
			return wcfMarshallableValue;
		}
	}

	internal static bool IsAllowedType(Type type)
	{
		if (Util.IsPrimitive(type) || Array.IndexOf(allowedTypes, type) != -1)
		{
			return true;
		}
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			Type type2 = type.GetGenericArguments()[0];
			return IsAllowedType(type2);
		}
		return false;
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	internal ComplexValueStruct(object value, bool fromDB)
	{
		needsTypeReflectionResolution = false;
		string text = value as string;
		if (fromDB)
		{
			if (text != null && (text.StartsWith("__pvtSerialD", StringComparison.Ordinal) || text.StartsWith("__pvtSerialS", StringComparison.Ordinal)))
			{
				string[] array = text.Split(delimiters, StringSplitOptions.None);
				wcfMarshallableValueTypeName = array[2];
				wcfMarshallableValueAssemblyQualifiedTypeName = array[1];
				wcfMarshallableValue = array[3];
				needsTypeReflectionResolution = text.StartsWith("__pvtSerialD", StringComparison.Ordinal);
			}
			else
			{
				wcfMarshallableValue = value;
			}
			return;
		}
		wcfMarshallableValue = value;
		Type type = value?.GetType();
		if (type != null && (string.IsNullOrEmpty(type.Assembly.Location) || !Util.IsPrimitive(type)))
		{
			if (string.IsNullOrEmpty(type.Assembly.Location))
			{
				wcfMarshallableValueTypeName = type.FullName;
				wcfMarshallableValueAssemblyQualifiedTypeName = null;
				needsTypeReflectionResolution = true;
			}
			else if (!Util.IsPrimitive(type) && !string.IsNullOrEmpty(type.Assembly.Location))
			{
				wcfMarshallableValueTypeName = type.FullName;
				wcfMarshallableValueAssemblyQualifiedTypeName = type.AssemblyQualifiedName;
			}
			XmlSerializer xmlSerializer = new XmlSerializer(type);
			StringBuilder stringBuilder = new StringBuilder(10);
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			xmlSerializer.Serialize(stringWriter, value);
			stringWriter.Flush();
			stringWriter.Close();
			wcfMarshallableValue = stringBuilder.ToString();
		}
	}

	internal object GetValue()
	{
		Type valueType = null;
		if (wcfMarshallableValueAssemblyQualifiedTypeName != null)
		{
			valueType = GetStaticType();
		}
		return GetValue(valueType);
	}

	internal object GetValue(ITypeReflector reflector, ILobSystemStruct lobSystemStruct, InterpretedRule[] rules)
	{
		Type type = null;
		if (NeedsTypeReflectionResolution)
		{
			type = reflector.ResolveDotNetType(wcfMarshallableValueTypeName + ", " + ((IMetadataStruct)lobSystemStruct).Name, lobSystemStruct);
			if (rules != null && rules.Length > 0)
			{
				type = RuleInterpretingTypeReflector.ApplyRulesForwardForType(type, rules);
			}
		}
		else if (wcfMarshallableValueAssemblyQualifiedTypeName != null)
		{
			type = GetStaticType();
		}
		return GetValue(type);
	}

	internal object GetValue(ITypeReflector reflector, ITypeDescriptor typeDescriptor)
	{
		Type valueType = null;
		if (NeedsTypeReflectionResolution)
		{
			valueType = reflector.GetDotNetType(typeDescriptor);
		}
		else if (wcfMarshallableValueAssemblyQualifiedTypeName != null)
		{
			valueType = GetStaticType();
		}
		return GetValue(valueType);
	}

	private object GetValue(Type valueType)
	{
		if (valueType != null)
		{
			if (!IsAllowedType(valueType))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialization of type {0} is not allowed", new object[1] { valueType.Name }));
			}
			XmlSerializer xmlSerializer = new XmlSerializer(valueType);
			StringReader stringReader = new StringReader(wcfMarshallableValue.ToString());
			object result = null;
			using (XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
			{
				XmlResolver = null
			}))
			{
				result = xmlSerializer.Deserialize(xmlReader);
			}
			stringReader.Close();
			return result;
		}
		return wcfMarshallableValue;
	}

	private Type GetStaticType()
	{
		Type type = Type.GetType(wcfMarshallableValueAssemblyQualifiedTypeName);
		if (type == null)
		{
			type = Type.GetType(wcfMarshallableValueTypeName);
		}
		if (type == null)
		{
			try
			{
				Type.GetType(wcfMarshallableValueAssemblyQualifiedTypeName, throwOnError: true);
			}
			catch (Exception ex)
			{
				throw new MetadataException(ex.Message, ex);
			}
		}
		return type;
	}
}
