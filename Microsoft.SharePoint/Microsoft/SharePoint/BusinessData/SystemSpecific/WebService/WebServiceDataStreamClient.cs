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
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037C1 RID: 14273
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class WebServiceDataStreamClient : IDataStreamClient, IDisposable
	{
		// Token: 0x060210B1 RID: 135345 RVA: 0x00B78F00 File Offset: 0x00B77100
		internal static bool IsAllowedType(Type type)
		{
			if (Util.IsPrimitive(type) || Array.IndexOf<Type>(WebServiceDataStreamClient.allowedTypes, type) != -1)
			{
				return true;
			}
			if (type.IsArray)
			{
				return WebServiceDataStreamClient.IsAllowedType(type.GetElementType());
			}
			if (type.IsGenericType && (typeof(IEnumerable).IsAssignableFrom(type) || type.GetGenericTypeDefinition() == typeof(Nullable<>)))
			{
				Type[] genericArguments = type.GetGenericArguments();
				foreach (Type type2 in genericArguments)
				{
					if (!WebServiceDataStreamClient.IsAllowedType(type2))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060210B2 RID: 135346 RVA: 0x00B78F9B File Offset: 0x00B7719B
		public WebServiceDataStreamClient()
		{
			this.dataStream = null;
		}

		// Token: 0x060210B3 RID: 135347 RVA: 0x00B78FAC File Offset: 0x00B771AC
		public void SetStream(Stream stream)
		{
			this.dataStream = stream;
			this.reader = XmlReader.Create(stream, new XmlReaderSettings
			{
				CheckCharacters = false,
				ConformanceLevel = ConformanceLevel.Fragment,
				DtdProcessing = DtdProcessing.Prohibit,
				ValidationType = ValidationType.None,
				ValidationFlags = XmlSchemaValidationFlags.None,
				IgnoreComments = true,
				IgnoreProcessingInstructions = true,
				CloseInput = true
			});
			this.reader.ReadToFollowing("R");
			this.readClosingElement = !this.reader.IsEmptyElement;
			this.reader.ReadStartElement();
		}

		// Token: 0x060210B4 RID: 135348 RVA: 0x00B7903C File Offset: 0x00B7723C
		public object[] GetStreamData(IParameterCollection parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (this.dataStream == null)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_DataWasNotReadYet"));
			}
			object[] array = new object[parameters.Count];
			bool flag = true;
			for (int i = 0; i < parameters.Count; i++)
			{
				IParameter parameter = parameters[i];
				if (i == parameters.Count - 1 && parameter.GetRootTypeDescriptor().IsCollection)
				{
					ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
					ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
					if (childTypeDescriptors.Count != 1)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IsCollectionHasMultipleChildren"), new object[]
						{
							rootTypeDescriptor.Name,
							rootTypeDescriptor.Id,
							rootTypeDescriptor.GetParameter().Name,
							rootTypeDescriptor.GetParameter().Id
						}));
					}
					array[i] = new WebServiceDataStreamClient.StreamEnumerator(this.reader, parameter.TypeReflector.GetDotNetType(childTypeDescriptors[0]));
					flag = false;
				}
				else
				{
					array[i] = this.GetSingleObject(parameter.TypeReflector.GetDotNetType(parameter.GetRootTypeDescriptor()));
				}
			}
			if (flag)
			{
				if (this.readClosingElement)
				{
					this.reader.ReadEndElement();
				}
				this.reader.Close();
			}
			return array;
		}

		// Token: 0x060210B5 RID: 135349 RVA: 0x00B791A4 File Offset: 0x00B773A4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060210B6 RID: 135350 RVA: 0x00B791B3 File Offset: 0x00B773B3
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.reader != null)
				{
					this.reader.Close();
				}
				if (this.dataStream != null)
				{
					this.dataStream.Dispose();
				}
			}
		}

		// Token: 0x060210B7 RID: 135351 RVA: 0x00B791E0 File Offset: 0x00B773E0
		public static XmlSerializer GetSerializer(Type forType)
		{
			XmlSerializer xmlSerializer = null;
			if (WebServiceDataStreamClient.serializerCache == null)
			{
				lock (WebServiceDataStreamClient.SyncRoot)
				{
					WebServiceDataStreamClient.serializerCache = new Dictionary<Type, XmlSerializer>();
					xmlSerializer = new XmlSerializer(forType);
					WebServiceDataStreamClient.serializerCache.Add(forType, xmlSerializer);
					return xmlSerializer;
				}
			}
			if (!WebServiceDataStreamClient.serializerCache.TryGetValue(forType, out xmlSerializer))
			{
				lock (WebServiceDataStreamClient.SyncRoot)
				{
					if (!WebServiceDataStreamClient.serializerCache.TryGetValue(forType, out xmlSerializer))
					{
						xmlSerializer = new XmlSerializer(forType);
						WebServiceDataStreamClient.serializerCache.Add(forType, xmlSerializer);
					}
				}
			}
			return xmlSerializer;
		}

		// Token: 0x060210B8 RID: 135352 RVA: 0x00B7929C File Offset: 0x00B7749C
		private object GetSingleObject(Type t)
		{
			return WebServiceDataStreamClient.ExtractObjectFromStream(this.reader, t);
		}

		// Token: 0x060210B9 RID: 135353 RVA: 0x00B792AC File Offset: 0x00B774AC
		private static object ExtractObjectFromStream(XmlReader reader, Type t)
		{
			if (!WebServiceDataStreamClient.IsAllowedType(t))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialization of type {0} is not allowed", new object[] { t.Name }));
			}
			XmlSerializer xmlSerializer = new XmlSerializer(t);
			return xmlSerializer.Deserialize(reader);
		}

		// Token: 0x0401AC7F RID: 109695
		private Stream dataStream;

		// Token: 0x0401AC80 RID: 109696
		private XmlReader reader;

		// Token: 0x0401AC81 RID: 109697
		private static IDictionary<Type, XmlSerializer> serializerCache;

		// Token: 0x0401AC82 RID: 109698
		private static object SyncRoot = new object();

		// Token: 0x0401AC83 RID: 109699
		private bool readClosingElement;

		// Token: 0x0401AC84 RID: 109700
		private static Type[] allowedTypes = new Type[] { typeof(DynamicType) };

		// Token: 0x020037C2 RID: 14274
		private class StreamEnumerator : IEnumerator
		{
			// Token: 0x060210BB RID: 135355 RVA: 0x00B79329 File Offset: 0x00B77529
			public StreamEnumerator(XmlReader reader, Type t)
			{
				this.reader = reader;
				this.type = t;
				this.closed = false;
				this.opened = false;
			}

			// Token: 0x1700A7B7 RID: 42935
			// (get) Token: 0x060210BC RID: 135356 RVA: 0x00B7934D File Offset: 0x00B7754D
			public object Current
			{
				get
				{
					if (!this.opened || this.closed)
					{
						throw new InvalidOperationException();
					}
					return this.current;
				}
			}

			// Token: 0x060210BD RID: 135357 RVA: 0x00B7936C File Offset: 0x00B7756C
			public bool MoveNext()
			{
				if (this.closed)
				{
					return false;
				}
				if (this.reader.NodeType == XmlNodeType.Element)
				{
					this.current = WebServiceDataStreamClient.ExtractObjectFromStream(this.reader, this.type);
					this.opened = true;
					return true;
				}
				this.current = null;
				this.reader.ReadEndElement();
				this.reader.Close();
				this.closed = true;
				return false;
			}

			// Token: 0x060210BE RID: 135358 RVA: 0x00B793D6 File Offset: 0x00B775D6
			public void Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0401AC85 RID: 109701
			private XmlReader reader;

			// Token: 0x0401AC86 RID: 109702
			private Type type;

			// Token: 0x0401AC87 RID: 109703
			private object current;

			// Token: 0x0401AC88 RID: 109704
			private bool closed;

			// Token: 0x0401AC89 RID: 109705
			private bool opened;
		}
	}
}
