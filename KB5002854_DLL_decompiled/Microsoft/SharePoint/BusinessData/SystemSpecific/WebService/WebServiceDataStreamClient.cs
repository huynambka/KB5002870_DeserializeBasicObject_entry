using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class WebServiceDataStreamClient : IDataStreamClient, IDisposable
{
	private class StreamEnumerator : IEnumerator
	{
		private XmlReader reader;

		private Type type;

		private object current;

		private bool closed;

		private bool opened;

		public object Current
		{
			get
			{
				if (!opened || closed)
				{
					throw new InvalidOperationException();
				}
				return current;
			}
		}

		public StreamEnumerator(XmlReader reader, Type t)
		{
			this.reader = reader;
			type = t;
			closed = false;
			opened = false;
		}

		public bool MoveNext()
		{
			if (closed)
			{
				return false;
			}
			if (reader.NodeType == XmlNodeType.Element)
			{
				current = ExtractObjectFromStream(reader, type);
				opened = true;
				return true;
			}
			current = null;
			reader.ReadEndElement();
			reader.Close();
			closed = true;
			return false;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	private Stream dataStream;

	private XmlReader reader;

	private static IDictionary<Type, XmlSerializer> serializerCache;

	private static object SyncRoot = new object();

	private bool readClosingElement;

	private static Type[] allowedTypes = new Type[1] { typeof(DynamicType) };

	internal static bool IsAllowedType(Type type)
	{
		if (Util.IsPrimitive(type) || Array.IndexOf(allowedTypes, type) != -1)
		{
			return true;
		}
		if (type.IsArray)
		{
			return IsAllowedType(type.GetElementType());
		}
		if (type.IsGenericType && (typeof(IEnumerable).IsAssignableFrom(type) || type.GetGenericTypeDefinition() == typeof(Nullable<>)))
		{
			Type[] genericArguments = type.GetGenericArguments();
			Type[] array = genericArguments;
			foreach (Type type2 in array)
			{
				if (!IsAllowedType(type2))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public WebServiceDataStreamClient()
	{
		dataStream = null;
	}

	public void SetStream(Stream stream)
	{
		dataStream = stream;
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = false;
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		xmlReaderSettings.ValidationType = ValidationType.None;
		xmlReaderSettings.ValidationFlags = XmlSchemaValidationFlags.None;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		xmlReaderSettings.CloseInput = true;
		reader = XmlReader.Create(stream, xmlReaderSettings);
		reader.ReadToFollowing("R");
		readClosingElement = !reader.IsEmptyElement;
		reader.ReadStartElement();
	}

	public object[] GetStreamData(IParameterCollection parameters)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (dataStream == null)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
		}
		object[] array = new object[((IReadOnlyCollection<IParameter>)(object)parameters).Count];
		bool flag = true;
		for (int i = 0; i < ((IReadOnlyCollection<IParameter>)(object)parameters).Count; i++)
		{
			IParameter val = ((IReadOnlyCollection<IParameter>)(object)parameters)[i];
			if (i == ((IReadOnlyCollection<IParameter>)(object)parameters).Count - 1 && val.GetRootTypeDescriptor().IsCollection)
			{
				ITypeDescriptor rootTypeDescriptor = val.GetRootTypeDescriptor();
				ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
				if (((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count != 1)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), ((IMetadataStruct)rootTypeDescriptor).Name, ((IMetadataStruct)rootTypeDescriptor).Id, ((IMetadataStruct)rootTypeDescriptor.GetParameter()).Name, ((IMetadataStruct)rootTypeDescriptor.GetParameter()).Id));
				}
				array[i] = new StreamEnumerator(reader, val.TypeReflector.GetDotNetType(((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0]));
				flag = false;
			}
			else
			{
				array[i] = GetSingleObject(val.TypeReflector.GetDotNetType(val.GetRootTypeDescriptor()));
			}
		}
		if (flag)
		{
			if (readClosingElement)
			{
				reader.ReadEndElement();
			}
			reader.Close();
		}
		return array;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (reader != null)
			{
				reader.Close();
			}
			if (dataStream != null)
			{
				dataStream.Dispose();
			}
		}
	}

	public static XmlSerializer GetSerializer(Type forType)
	{
		XmlSerializer value = null;
		if (serializerCache == null)
		{
			lock (SyncRoot)
			{
				serializerCache = new Dictionary<Type, XmlSerializer>();
				value = new XmlSerializer(forType);
				serializerCache.Add(forType, value);
			}
		}
		else if (!serializerCache.TryGetValue(forType, out value))
		{
			lock (SyncRoot)
			{
				if (!serializerCache.TryGetValue(forType, out value))
				{
					value = new XmlSerializer(forType);
					serializerCache.Add(forType, value);
				}
			}
		}
		return value;
	}

	private object GetSingleObject(Type t)
	{
		return ExtractObjectFromStream(reader, t);
	}

	private static object ExtractObjectFromStream(XmlReader reader, Type t)
	{
		if (!IsAllowedType(t))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialization of type {0} is not allowed", new object[1] { t.Name }));
		}
		XmlSerializer xmlSerializer = new XmlSerializer(t);
		return xmlSerializer.Deserialize(reader);
	}
}
