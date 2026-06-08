using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal static class Util
{
	internal static void EnsureNotNull(string parameterName, object parameter)
	{
		if (parameter == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static void EnsureNotNullOrEmpty(string parameterName, string parameter)
	{
		if (string.IsNullOrEmpty(parameter))
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static void Serialize<T>(T obj, Stream stream) where T : class
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		XmlWriter xmlWriter = XmlWriter.Create(stream);
		xmlSerializer.Serialize(xmlWriter, obj);
	}

	internal static byte[] Serialize<T>(T obj, bool compress) where T : class
	{
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = null;
		if (compress)
		{
			gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		XmlWriter xmlWriter = XmlWriter.Create(compress ? ((Stream)gZipStream) : ((Stream)memoryStream));
		xmlSerializer.Serialize(xmlWriter, obj);
		if (compress)
		{
			gZipStream.Close();
		}
		byte[] buffer = memoryStream.GetBuffer();
		memoryStream.Close();
		return buffer;
	}

	internal static T Deserialize<T>(Stream stream) where T : class
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		XmlReader xmlReader = XmlReader.Create(stream);
		return (T)xmlSerializer.Deserialize(xmlReader);
	}

	internal static T Deserialize<T>(byte[] buffer, bool decompress) where T : class
	{
		MemoryStream memoryStream = new MemoryStream(buffer);
		GZipStream gZipStream = null;
		if (decompress)
		{
			gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		}
		T result = Deserialize<T>(decompress ? ((Stream)gZipStream) : ((Stream)memoryStream));
		if (decompress)
		{
			gZipStream.Close();
		}
		memoryStream.Close();
		return result;
	}

	private static object GetPropertyValue(string propertyName, IMetadataObject metadataObject)
	{
		INamedPropertyDictionary properties = metadataObject.GetProperties();
		object result = default(object);
		((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue(propertyName, ref result);
		return result;
	}

	internal static string GetStringProperty(string propertyName, IMetadataObject metadataObject)
	{
		string result = null;
		INamedPropertyDictionary properties = metadataObject.GetProperties();
		object propertyValue = GetPropertyValue(propertyName, metadataObject);
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue(propertyName, ref propertyValue))
		{
			if (!(propertyValue is string))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidPropertyTypeError, CultureInfo.InvariantCulture), ((object)metadataObject).GetType().Name, ((IMetadataStruct)metadataObject).Name, propertyValue.GetType().FullName, propertyName, typeof(string).FullName));
			}
			result = (string)propertyValue;
		}
		return result;
	}

	internal static T? GetPrimitveProperty<T>(string propertyName, IMetadataObject metadataObject) where T : struct
	{
		T? result = null;
		INamedPropertyDictionary properties = metadataObject.GetProperties();
		object propertyValue = GetPropertyValue(propertyName, metadataObject);
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue(propertyName, ref propertyValue))
		{
			if (!(propertyValue is T))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidPropertyTypeError, CultureInfo.InvariantCulture), ((object)metadataObject).GetType().Name, ((IMetadataStruct)metadataObject).Name, propertyValue.GetType().FullName, propertyName, typeof(T).FullName));
			}
			result = (T)propertyValue;
		}
		return result;
	}

	internal static T GetProperty<T>(string propertyName, IMetadataObject metadataObject) where T : class
	{
		T result = null;
		INamedPropertyDictionary properties = metadataObject.GetProperties();
		object propertyValue = GetPropertyValue(propertyName, metadataObject);
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue(propertyName, ref propertyValue))
		{
			if (!(propertyValue is T result2))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidPropertyTypeError, CultureInfo.InvariantCulture), ((object)metadataObject).GetType().Name, ((IMetadataStruct)metadataObject).Name, propertyValue.GetType().FullName, propertyName, typeof(T).FullName));
			}
			return result2;
		}
		return result;
	}

	internal static T GetPrimitiveField<T>(string fieldName, IEntityInstance entityInstance, IMethodInstance methodInstance) where T : struct
	{
		object obj = ((IFieldValueDictionary)entityInstance)[fieldName];
		if (obj == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidFieldTypeError, CultureInfo.InvariantCulture), ((IMetadataStruct)methodInstance).Name, ((IMetadataStruct)methodInstance.GetMethod()).Name, typeof(object), fieldName, typeof(T).FullName));
		}
		Type type = obj.GetType();
		if (typeof(T).IsAssignableFrom(obj.GetType()))
		{
			return (T)obj;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidFieldTypeError, CultureInfo.InvariantCulture), ((IMetadataStruct)methodInstance).Name, ((IMetadataStruct)methodInstance.GetMethod()).Name, type.FullName, fieldName, typeof(T).FullName));
	}

	internal static string GetStringField(string fieldName, IEntityInstance entityInstance, IMethodInstance methodInstance)
	{
		object obj = ((IFieldValueDictionary)entityInstance)[fieldName];
		if (obj == null)
		{
			return null;
		}
		Type type = obj.GetType();
		if (obj is string)
		{
			return (string)obj;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidFieldTypeError, CultureInfo.InvariantCulture), ((IMetadataStruct)methodInstance).Name, ((IMetadataStruct)methodInstance.GetMethod()).Name, type.FullName, fieldName, typeof(string).FullName));
	}

	internal static string GetIdentityAsString(IEntityInstance entityInstance)
	{
		if (entityInstance.GetIdentity() == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		object[] identifierValues = entityInstance.GetIdentity().GetIdentifierValues();
		foreach (object obj in identifierValues)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(";");
			}
			stringBuilder.Append(obj.ToString());
		}
		return stringBuilder.ToString();
	}

	internal static string ComputePath(string rootPath, string child)
	{
		return (string.IsNullOrEmpty(rootPath) ? string.Empty : (rootPath + ".")) + child;
	}

	internal static string ComputePath(string rootPath, int index)
	{
		return rootPath + "[" + index + "]";
	}

	internal static object FindFieldWithProperty(string propertyName, string path, ITypeDescriptor typeDescriptor, IEntityInstance entityInstance)
	{
		object obj = ((IFieldValueDictionary)entityInstance)[path];
		if (obj == null || ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)typeDescriptor).GetProperties()).ContainsKey(propertyName))
		{
			return obj;
		}
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)typeDescriptor.GetChildTypeDescriptors())
		{
			obj = FindFieldWithProperty(propertyName, ComputePath(path, ((IMetadataStruct)item).Name), item, entityInstance);
			if (obj != null)
			{
				return obj;
			}
		}
		return null;
	}

	internal static bool HasProperty(string propertyName, IMetadataObject metadataObject)
	{
		EnsureNotNull("metadataObject", metadataObject);
		EnsureNotNullOrEmpty("propertyName", propertyName);
		INamedPropertyDictionary properties = metadataObject.GetProperties();
		return ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(propertyName);
	}

	internal static bool IsContainer(IEntity entity)
	{
		EnsureNotNull("entity", entity);
		foreach (KeyValuePair<string, IAssociation> item in (IEnumerable<KeyValuePair<string, IAssociation>>)entity.GetSourceAssociations())
		{
			if (HasProperty("DirectoryLink", (IMetadataObject)(object)item.Value))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsSmartContainer(IMethodInstance viewAccessor)
	{
		return ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)viewAccessor).GetProperties()).ContainsKey("DeletedCountField");
	}

	internal static bool HasChangeLog(IEntity entity)
	{
		IMethodInstance stereoType = GetStereoType(entity, (MethodInstanceType)11, throwIfNotFound: false);
		IMethodInstance stereoType2 = GetStereoType(entity, (MethodInstanceType)12, throwIfNotFound: false);
		if (stereoType != null && stereoType2 != null)
		{
			return !IsContainer(entity);
		}
		return false;
	}

	internal static IMethodInstance GetStereoType(IEntity entity, MethodInstanceType methodInstanceType, bool throwIfNotFound)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected I4, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)entity).GetMethodInstances(methodInstanceType);
		if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances).Count > 0)
		{
			return ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)methodInstances)[0].Value;
		}
		if (throwIfNotFound)
		{
			switch (methodInstanceType - 1)
			{
			default:
				switch (methodInstanceType - 11)
				{
				case 0:
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_ChangedIdEnumeratorMethodInstanceNotFound, CultureInfo.InvariantCulture), new object[1] { ((IMetadataStruct)entity).Name }));
				case 1:
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_DeletedIdEnumeratorMethodInstanceNotFound, CultureInfo.InvariantCulture), new object[1] { ((IMetadataStruct)entity).Name }));
				}
				if ((int)methodInstanceType != 17)
				{
					break;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_BinarySecurityDescriptorAccessorMethodInstanceNotFound, CultureInfo.InvariantCulture), new object[1] { ((IMetadataStruct)entity).Name }));
			case 4:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_IdEnumeratorMethodInstanceNotFound, CultureInfo.InvariantCulture), new object[1] { ((IMetadataStruct)entity).Name }));
			case 1:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_SpecificFinderMethodInstanceNotFound, CultureInfo.InvariantCulture), new object[1] { ((IMetadataStruct)entity).Name }));
			case 0:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_FinderMethodInstanceNotFound, CultureInfo.InvariantCulture), new object[1] { ((IMetadataStruct)entity).Name }));
			case 2:
			case 3:
				break;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_MethodInstanceNotFound, CultureInfo.InvariantCulture), new object[2]
			{
				((object)methodInstanceType).ToString(),
				((IMetadataStruct)entity).Name
			}));
		}
		return null;
	}

	internal static bool CompareEntity(IEntity entity1, IEntity entity2)
	{
		if (string.Equals(((IMetadataStruct)entity1).Name, ((IMetadataStruct)entity2).Name, StringComparison.Ordinal))
		{
			return string.Equals(((IDataClass)entity1).Namespace, ((IDataClass)entity2).Namespace, StringComparison.Ordinal);
		}
		return false;
	}

	internal static bool IsPrimitive(ITypeDescriptor typeDescriptor)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)typeDescriptor).GetProperties();
		if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptor.GetChildTypeDescriptors()).Count == 0 && !((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("EntityName"))
		{
			return !((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("EntityNamespace");
		}
		return false;
	}

	internal static void OverrideThrottleRuleToMax(IMetadataCatalog catalog)
	{
		ILoadController loadController = catalog.GetLoadController();
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)1, (ThrottleType)1);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)1, (ThrottleType)4);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)2, (ThrottleType)2);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)2, (ThrottleType)4);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)3, (ThrottleType)2);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)3, (ThrottleType)4);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)0, (ThrottleType)3);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)4, (ThrottleType)1);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)4, (ThrottleType)2);
		OverrideThrottleRuleToMaxInThrottleScope(loadController, (ThrottleScope)4, (ThrottleType)3);
	}

	internal static void OverrideThrottleRuleToMaxInThrottleScope(ILoadController loadController, ThrottleScope throttleScope, ThrottleType throttleType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (loadController.IsThrottleRuleEnabled(throttleScope, throttleType))
		{
			int throttleRuleMax = loadController.GetThrottleRuleMax(throttleScope, throttleType);
			loadController.OverrideThrottleRuleDefault(throttleScope, throttleType, throttleRuleMax);
		}
	}
}
