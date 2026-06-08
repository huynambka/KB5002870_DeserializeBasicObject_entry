using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018BA RID: 6330
	internal class XmlFormatter : Formatter
	{
		// Token: 0x06010022 RID: 65570 RVA: 0x00650708 File Offset: 0x0064E908
		public XmlFormatter(ISurrogateSelector surrogates, StreamingContext context)
		{
			if (surrogates == null)
			{
				throw new ArgumentNullException("surrogates");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.m_surrogates = surrogates;
			this.m_context = context;
		}

		// Token: 0x17004E77 RID: 20087
		// (get) Token: 0x06010023 RID: 65571 RVA: 0x00650740 File Offset: 0x0064E940
		// (set) Token: 0x06010024 RID: 65572 RVA: 0x00650748 File Offset: 0x0064E948
		public override ISurrogateSelector SurrogateSelector
		{
			get
			{
				return this.m_surrogates;
			}
			set
			{
				this.m_surrogates = value;
			}
		}

		// Token: 0x17004E78 RID: 20088
		// (get) Token: 0x06010025 RID: 65573 RVA: 0x00650751 File Offset: 0x0064E951
		// (set) Token: 0x06010026 RID: 65574 RVA: 0x00650759 File Offset: 0x0064E959
		public override StreamingContext Context
		{
			get
			{
				return this.m_context;
			}
			set
			{
				this.m_context = value;
			}
		}

		// Token: 0x17004E79 RID: 20089
		// (get) Token: 0x06010027 RID: 65575 RVA: 0x00650762 File Offset: 0x0064E962
		// (set) Token: 0x06010028 RID: 65576 RVA: 0x0065077D File Offset: 0x0064E97D
		public override SerializationBinder Binder
		{
			get
			{
				if (this.m_binder == null)
				{
					this.m_binder = new XmlSerializationBinder();
				}
				return this.m_binder;
			}
			set
			{
				this.m_binder = value;
			}
		}

		// Token: 0x06010029 RID: 65577 RVA: 0x00650788 File Offset: 0x0064E988
		public override void Serialize(Stream serializationStream, object topLevelObject)
		{
			ExportObject exportObject = (ExportObject)topLevelObject;
			this.m_xmlWriter = ((ExportStreamingContext)this.m_context.Context).XmlWriter;
			if (!exportObject.IsDeleted && !exportObject.IsSiteRename)
			{
				this.SerializeObject(exportObject, null, null, true);
			}
			else
			{
				if (!string.IsNullOrEmpty(exportObject.Url))
				{
					SPLoggerObject sploggerObject = new SPLoggerObject(exportObject.ObjectType.ToString(), SPUtility.GetUrlFileName(exportObject.Url));
					if (exportObject.IsDeleted)
					{
						((ExportStreamingContext)this.m_context.Context).Settings.Logger.Log(DeploymentLogSeverity.Progress, sploggerObject, SPResource.GetString("ExportDeleteObjectEvent", new object[] { exportObject.Url }));
					}
					else if (exportObject.IsSiteRename)
					{
						((ExportStreamingContext)this.m_context.Context).Settings.Logger.Log(DeploymentLogSeverity.Progress, sploggerObject, SPResource.GetString("ExportSiteRenameObjectEvent", new object[] { exportObject.Url }));
					}
				}
				XmlFormatter.StartEnvelope(this.m_xmlWriter, exportObject);
				XmlFormatter.CloseEnvelope(this.m_xmlWriter);
				if (exportObject.ObjectType == SPObjectType.List)
				{
					ExportObjectManager objectManager = ((ExportStreamingContext)this.m_context.Context).ObjectManager;
					objectManager.ListToRootFolderMap.Add(exportObject.Id, exportObject.Url);
				}
			}
			if (exportObject.SPObject != null && exportObject.SPObject is SPWeb)
			{
				((SPWeb)exportObject.SPObject).Dispose();
			}
		}

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x0601002A RID: 65578 RVA: 0x00650908 File Offset: 0x0064EB08
		// (remove) Token: 0x0601002B RID: 65579 RVA: 0x00650940 File Offset: 0x0064EB40
		public event EventHandler<SPObjectBeforeDeserializeEventArgs> BeforeDeserialize;

		// Token: 0x0601002C RID: 65580 RVA: 0x00650975 File Offset: 0x0064EB75
		internal void OnBeforeDeserialize(SPObjectBeforeDeserializeEventArgs e)
		{
			if (this.BeforeDeserialize != null)
			{
				this.BeforeDeserialize(this, e);
			}
		}

		// Token: 0x0601002D RID: 65581 RVA: 0x0065098C File Offset: 0x0064EB8C
		public override object Deserialize(Stream serializationStream)
		{
			DeploymentObject deploymentObject = new DeploymentObject();
			this.m_xmlReader = ((ImportStreamingContext)this.m_context.Context).XmlReader;
			this.ReadEnvelope(deploymentObject);
			if (this.BeforeDeserialize != null)
			{
				this.OnBeforeDeserialize(new SPObjectBeforeDeserializeEventArgs(deploymentObject.Id));
			}
			string attribute = this.m_xmlReader.GetAttribute("ObjectType");
			object obj;
			using (new SPImportUsageMonitoredScope("import", ((ImportStreamingContext)this.m_context.Context).Site.ID, deploymentObject))
			{
				deploymentObject.Type = XmlFormatter.GetObjectTypeFromXmlType(attribute);
				if (deploymentObject.IsDeleted)
				{
					this.DeserializeDeletedObject(deploymentObject);
				}
				else if (deploymentObject.IsSiteRename)
				{
					this.DeserializeSiteRenameObject(deploymentObject);
				}
				else
				{
					this.m_xmlReader.ReadToDescendant(XmlFormatter.GetElementName(deploymentObject.Type));
					deploymentObject.SPObject = this.DeserializeObject(deploymentObject.Type, false, deploymentObject);
				}
				obj = deploymentObject;
			}
			return obj;
		}

		// Token: 0x0601002E RID: 65582 RVA: 0x00650A8C File Offset: 0x0064EC8C
		private void SerializeObject(object obj, ISerializationSurrogate surrogate, string elementName, bool bNeedEnvelope)
		{
			ExportObject exportObject = obj as ExportObject;
			Type type;
			if (exportObject != null)
			{
				object spobject = exportObject.SPObject;
				type = ((spobject == null) ? exportObject.Type : spobject.GetType());
				ULS.SendTraceTag(20992841U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Serializing [{0}] [{1}] [{2}]. Parent id [{3}].", new object[]
				{
					type.Name,
					exportObject.Id.ToString(),
					exportObject.Url,
					exportObject.ParentId.ToString()
				});
			}
			else
			{
				type = obj.GetType();
			}
			if (surrogate == null)
			{
				ISurrogateSelector surrogateSelector = null;
				surrogate = this.m_surrogates.GetSurrogate(type, this.m_context, out surrogateSelector);
			}
			if (string.IsNullOrEmpty(elementName))
			{
				elementName = XmlFormatter.GetElementName(type);
			}
			if (surrogate != null)
			{
				SerializationInfo serializationInfo = new SerializationInfo(type, new FormatterConverter());
				try
				{
					surrogate.GetObjectData(obj, serializationInfo, this.m_context);
				}
				catch (Exception ex)
				{
					if (ex is SqlException)
					{
						throw;
					}
					DeploymentSerializationSurrogate deploymentSerializationSurrogate = surrogate as DeploymentSerializationSurrogate;
					if (deploymentSerializationSurrogate != null && deploymentSerializationSurrogate.LoggerObject != null)
					{
						((ExportStreamingContext)this.m_context.Context).Settings.Logger.Log(DeploymentLogSeverity.Error, deploymentSerializationSurrogate.LoggerObject, ex, false);
					}
					throw;
				}
				if (serializationInfo.MemberCount > 0)
				{
					if (bNeedEnvelope)
					{
						XmlFormatter.StartEnvelope(this.m_xmlWriter, (ExportObject)obj);
					}
					this.m_xmlWriter.WriteStartElement(elementName, "urn:deployment-manifest-schema");
					foreach (SerializationEntry serializationEntry in serializationInfo)
					{
						if (serializationEntry.Value != null)
						{
							if (serializationEntry.ObjectType == typeof(string))
							{
								this.WriteString((string)serializationEntry.Value, serializationEntry.Name);
							}
							else if (serializationEntry.ObjectType == typeof(XmlString))
							{
								this.WriteRawXml((XmlString)serializationEntry.Value, serializationEntry.Name);
							}
							else if (serializationEntry.Value is byte[])
							{
								this.WriteByteArray((byte[])serializationEntry.Value, serializationEntry.Name);
							}
							else if (serializationEntry.Value is IEnumerable)
							{
								this.WriteArray(serializationEntry.Value, serializationEntry.Name, serializationEntry.ObjectType);
							}
							else if (serializationEntry.Value is ExportObject)
							{
								this.SerializeObject(serializationEntry.Value, null, null, false);
							}
							else
							{
								this.WriteMember(serializationEntry.Name, serializationEntry.Value);
							}
						}
					}
					this.m_xmlWriter.WriteEndElement();
					if (bNeedEnvelope)
					{
						XmlFormatter.CloseEnvelope(this.m_xmlWriter);
					}
				}
			}
		}

		// Token: 0x0601002F RID: 65583 RVA: 0x00650D54 File Offset: 0x0064EF54
		private object DeserializeObject(string xmlType, bool isChildObject)
		{
			Type type = XmlFormatter.GetObjectTypeFromXmlType(xmlType);
			if (type == null)
			{
				type = this.Binder.BindToType(null, xmlType);
			}
			return this.DeserializeObject(type, isChildObject, null);
		}

		// Token: 0x06010030 RID: 65584 RVA: 0x00650D88 File Offset: 0x0064EF88
		private object DeserializeObject(Type objectType, bool isChildObject, DeploymentObject envelope)
		{
			if (objectType != null && !isChildObject)
			{
				ULS.SendTraceTag(18129536U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Deserializing [{0}] [{1}] [{2}]. Parent id [{3}].", new object[]
				{
					objectType.Name,
					envelope.Id.ToString(),
					envelope.Url,
					envelope.ParentId.ToString()
				});
			}
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			object obj;
			if (XmlFormatter.DirectParseElement(objectType))
			{
				obj = this.ParseObjectDirect(envelope, objectType);
			}
			else if (objectType == typeof(ArrayList))
			{
				obj = this.ParseCollection(objectType, isChildObject);
			}
			else if (objectType != null)
			{
				obj = this.ParseObject(objectType, isChildObject);
			}
			else
			{
				obj = this.m_xmlReader.ReadOuterXml();
				obj = ((string)obj).Replace("xmlns=\"urn:deployment-manifest-schema\"", "");
			}
			stopwatch.Stop();
			if (objectType != null && !isChildObject)
			{
				long num = (long)stopwatch.Elapsed.TotalMilliseconds;
				SPImportSettings settings = ((ImportStreamingContext)this.m_context.Context).Settings;
				settings.Logger.Statistics.IncrementObjectStats(objectType.Name, num, true);
			}
			return obj;
		}

		// Token: 0x06010031 RID: 65585 RVA: 0x00650ED0 File Offset: 0x0064F0D0
		private object ParseCollection(Type objectType, bool isChildObject)
		{
			ArrayList arrayList = new ArrayList();
			if (!this.m_xmlReader.IsEmptyElement)
			{
				string name = this.m_xmlReader.Name;
				this.m_xmlReader.Read();
				string name2 = this.m_xmlReader.Name;
				while (this.m_xmlReader.Name == name2)
				{
					string text = string.Empty;
					if (this.m_xmlReader.SchemaInfo.SchemaType.Name != null)
					{
						text = this.m_xmlReader.SchemaInfo.SchemaType.Name;
					}
					object obj = this.DeserializeObject(text, isChildObject);
					arrayList.Add(obj);
				}
				if (name.Equals("Versions") && name2.Equals("File"))
				{
					SPImportSettings settings = ((ImportStreamingContext)this.m_context.Context).Settings;
					settings.Logger.Statistics.IncrementObjectAccumulatedVersions(typeof(SPFile).Name, (long)arrayList.Count);
				}
				this.m_xmlReader.Read();
			}
			else
			{
				this.m_xmlReader.Read();
			}
			return arrayList;
		}

		// Token: 0x06010032 RID: 65586 RVA: 0x00650FE8 File Offset: 0x0064F1E8
		private object ParseObjectDirect(object objParent, Type objectType)
		{
			ISurrogateSelector surrogateSelector = null;
			ISerializationSurrogate surrogate = this.m_surrogates.GetSurrogate(objectType, this.m_context, out surrogateSelector);
			SerializationInfo serializationInfo = new SerializationInfo(objectType, new FormatterConverter());
			return this.CallSetObjectData(objParent, serializationInfo, surrogate, surrogateSelector);
		}

		// Token: 0x06010033 RID: 65587 RVA: 0x00651022 File Offset: 0x0064F222
		private static bool CallPreSubElement(Type objectType)
		{
			return objectType == typeof(SPSite) || objectType == typeof(SPWeb);
		}

		// Token: 0x06010034 RID: 65588 RVA: 0x00651048 File Offset: 0x0064F248
		private static bool CallPostSubElement(Type objectType)
		{
			return true;
		}

		// Token: 0x06010035 RID: 65589 RVA: 0x0065104C File Offset: 0x0064F24C
		private object ParseObject(Type objectType, bool isChildObject)
		{
			string name = this.m_xmlReader.Name;
			bool flag = XmlFormatter.CallPreSubElement(objectType);
			bool flag2 = XmlFormatter.CallPostSubElement(objectType);
			bool isEmptyElement = this.m_xmlReader.IsEmptyElement;
			object obj = null;
			SerializationInfo serializationInfo = new SerializationInfo(objectType, new FormatterConverter());
			if (XmlFormatter.ShouldParseElement(objectType))
			{
				if (this.m_xmlReader.MoveToFirstAttribute())
				{
					do
					{
						serializationInfo.AddValue(this.m_xmlReader.Name, this.m_xmlReader.ReadContentAsObject());
					}
					while (this.m_xmlReader.MoveToNextAttribute());
				}
				if (flag)
				{
					CommonInfo.SetPreSubElement(serializationInfo);
					ISurrogateSelector surrogateSelector = null;
					ISerializationSurrogate surrogate = this.m_surrogates.GetSurrogate(objectType, this.m_context, out surrogateSelector);
					obj = this.CallSetObjectData(obj, serializationInfo, surrogate, surrogateSelector);
				}
				bool flag3 = this.m_xmlReader.Read();
				while (flag3 && this.m_xmlReader.NodeType != XmlNodeType.EndElement && this.m_xmlReader.Name != name)
				{
					string name2 = this.m_xmlReader.Name;
					string text = string.Empty;
					if (this.m_xmlReader.SchemaInfo.SchemaType.Name != null)
					{
						text = this.m_xmlReader.SchemaInfo.SchemaType.Name;
					}
					object obj2;
					if (XmlFormatter.DirectParseSubElement(objectType, text))
					{
						obj2 = this.ParseObjectDirect(obj, XmlFormatter.GetObjectTypeFromXmlType(text));
					}
					else if (this.ShouldParseSubElements(objectType, text))
					{
						obj2 = this.DeserializeObject(text, true);
					}
					else
					{
						obj2 = this.m_xmlReader.ReadOuterXml();
						obj2 = ((string)obj2).Replace("xmlns=\"urn:deployment-manifest-schema\"", "");
					}
					serializationInfo.AddValue(name2, obj2);
				}
				if (flag2)
				{
					CommonInfo.SetPostSubElement(serializationInfo);
					if (isChildObject)
					{
						obj = serializationInfo;
					}
					else
					{
						ISurrogateSelector surrogateSelector2 = null;
						ISerializationSurrogate surrogate2 = this.m_surrogates.GetSurrogate(objectType, this.m_context, out surrogateSelector2);
						obj = this.CallSetObjectData(obj, serializationInfo, surrogate2, surrogateSelector2);
					}
				}
			}
			else
			{
				obj = this.m_xmlReader.ReadOuterXml();
				obj = ((string)obj).Replace("xmlns=\"urn:deployment-manifest-schema\"", "");
				serializationInfo.AddValue(name, obj);
				ISurrogateSelector surrogateSelector3 = null;
				ISerializationSurrogate surrogate3 = this.m_surrogates.GetSurrogate(objectType, this.m_context, out surrogateSelector3);
				obj = this.CallSetObjectData(obj, serializationInfo, surrogate3, surrogateSelector3);
			}
			if (this.m_xmlReader.Name == name && this.m_xmlReader.NodeType == XmlNodeType.EndElement)
			{
				this.m_xmlReader.Read();
			}
			return obj;
		}

		// Token: 0x06010036 RID: 65590 RVA: 0x006512A4 File Offset: 0x0064F4A4
		private void DeserializeDeletedObject(DeploymentObject deployObject)
		{
			ISurrogateSelector surrogateSelector = null;
			ISerializationSurrogate surrogate = this.m_surrogates.GetSurrogate(deployObject.Type, this.m_context, out surrogateSelector);
			SerializationInfo serializationInfo = new SerializationInfo(deployObject.Type, new FormatterConverter());
			this.CallSetObjectData(deployObject, serializationInfo, surrogate, surrogateSelector);
			this.m_xmlReader.Read();
		}

		// Token: 0x06010037 RID: 65591 RVA: 0x006512F8 File Offset: 0x0064F4F8
		private void DeserializeSiteRenameObject(DeploymentObject deployObject)
		{
			ISurrogateSelector surrogateSelector = null;
			ISerializationSurrogate surrogate = this.m_surrogates.GetSurrogate(deployObject.Type, this.m_context, out surrogateSelector);
			SerializationInfo serializationInfo = new SerializationInfo(deployObject.Type, new FormatterConverter());
			this.CallSetObjectData(deployObject, serializationInfo, surrogate, surrogateSelector);
			this.m_xmlReader.Read();
		}

		// Token: 0x06010038 RID: 65592 RVA: 0x0065134C File Offset: 0x0064F54C
		private object CallSetObjectData(object obj, SerializationInfo objectData, ISerializationSurrogate surrogate, ISurrogateSelector selector)
		{
			if (surrogate == null)
			{
				throw new ArgumentNullException("surrogate");
			}
			SPImportSettings settings = ((ImportStreamingContext)this.m_context.Context).Settings;
			object obj3;
			try
			{
				ImportObjectManager objectManager = ((ImportStreamingContext)this.m_context.Context).ObjectManager;
				objectManager.EnableRetry();
				object obj2;
				do
				{
					objectManager.ClearRetryState();
					obj2 = surrogate.SetObjectData(obj, objectData, this.m_context, selector);
				}
				while (objectManager.ShouldRetry());
				obj3 = obj2;
			}
			catch (Exception ex)
			{
				DeploymentSerializationSurrogate deploymentSerializationSurrogate = surrogate as DeploymentSerializationSurrogate;
				if (deploymentSerializationSurrogate != null && deploymentSerializationSurrogate.LoggerObject != null)
				{
					if (SPUtility.IsSaveConflictException(ex))
					{
						return null;
					}
					settings.Logger.Log(DeploymentLogSeverity.Error, deploymentSerializationSurrogate.LoggerObject, ex, false);
					if (!settings.HaltOnNonfatalError && (deploymentSerializationSurrogate is ListItemSerializer || deploymentSerializationSurrogate is FileSerializer || deploymentSerializationSurrogate is UserSolutionSerializer) && !DeploymentLogger.IsCatastrophicSystemError(ex) && !DeploymentLogger.IsQuotaError(ex))
					{
						return null;
					}
				}
				throw;
			}
			finally
			{
				ImportObjectManager objectManager2 = ((ImportStreamingContext)this.m_context.Context).ObjectManager;
				objectManager2.DisableRetry();
			}
			return obj3;
		}

		// Token: 0x06010039 RID: 65593 RVA: 0x00651470 File Offset: 0x0064F670
		public static void StartEnvelope(XmlTextWriter xw, ExportObject exportObject)
		{
			xw.WriteStartElement("SPObject", "urn:deployment-manifest-schema");
			xw.WriteAttributeString("Id", exportObject.Id.ToString());
			xw.WriteAttributeString("ObjectType", XmlFormatter.GetXmlTypeFromSPObjectType(exportObject.Type));
			xw.WriteAttributeString("ParentId", (exportObject.ParentId != Guid.Empty) ? exportObject.ParentId.ToString() : string.Empty);
			xw.WriteAttributeString("ParentWebId", (exportObject.ParentWebId != Guid.Empty) ? exportObject.ParentWebId.ToString() : string.Empty);
			if (exportObject.ParentWebUrl != null)
			{
				xw.WriteAttributeString("ParentWebUrl", exportObject.ParentWebUrl);
			}
			if (exportObject.Url != null)
			{
				xw.WriteAttributeString("Url", exportObject.Url);
			}
			if (exportObject.IsDeleted)
			{
				xw.WriteStartAttribute("IsDeleted");
				xw.WriteValue(exportObject.IsDeleted);
				xw.WriteEndAttribute();
				SPContentTypeId contentTypeId = exportObject.ContentTypeId;
				xw.WriteAttributeString("ContentTypeId", exportObject.ContentTypeId.ToString());
			}
			if (exportObject.IsSiteRename)
			{
				xw.WriteStartAttribute("IsSiteRename");
				xw.WriteValue(exportObject.IsSiteRename);
				xw.WriteEndAttribute();
			}
		}

		// Token: 0x0601003A RID: 65594 RVA: 0x006515D4 File Offset: 0x0064F7D4
		public static void CloseEnvelope(XmlTextWriter xw)
		{
			xw.WriteEndElement();
		}

		// Token: 0x0601003B RID: 65595 RVA: 0x006515DC File Offset: 0x0064F7DC
		protected override void WriteArray(object array, string name, Type objectType)
		{
			ISurrogateSelector surrogateSelector = null;
			ISerializationSurrogate surrogate = this.m_surrogates.GetSurrogate(objectType, this.m_context, out surrogateSelector);
			string collectionItemElementName = XmlFormatter.GetCollectionItemElementName(objectType);
			this.m_xmlWriter.WriteStartElement(name, "urn:deployment-manifest-schema");
			foreach (object obj in ((IEnumerable)array))
			{
				this.SerializeObject(obj, surrogate, collectionItemElementName, false);
			}
			this.m_xmlWriter.WriteEndElement();
		}

		// Token: 0x0601003C RID: 65596 RVA: 0x00651678 File Offset: 0x0064F878
		public static void WriteBoolean(XmlWriter xw, bool value, string name)
		{
			xw.WriteStartAttribute(name);
			xw.WriteValue(value);
			xw.WriteEndAttribute();
		}

		// Token: 0x0601003D RID: 65597 RVA: 0x0065168E File Offset: 0x0064F88E
		protected override void WriteBoolean(bool value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x0601003E RID: 65598 RVA: 0x006516B3 File Offset: 0x0064F8B3
		protected override void WriteByte(byte value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue((int)value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x0601003F RID: 65599 RVA: 0x006516D8 File Offset: 0x0064F8D8
		protected void WriteByteArray(byte[] value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x06010040 RID: 65600 RVA: 0x006516FD File Offset: 0x0064F8FD
		protected override void WriteChar(char value, string name)
		{
			this.m_xmlWriter.WriteAttributeString(name, value.ToString());
		}

		// Token: 0x06010041 RID: 65601 RVA: 0x00651712 File Offset: 0x0064F912
		protected override void WriteDateTime(DateTime value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x06010042 RID: 65602 RVA: 0x00651737 File Offset: 0x0064F937
		protected override void WriteDecimal(decimal value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x06010043 RID: 65603 RVA: 0x0065175C File Offset: 0x0064F95C
		protected override void WriteDouble(double value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x06010044 RID: 65604 RVA: 0x00651781 File Offset: 0x0064F981
		protected override void WriteInt16(short value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue((int)value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x06010045 RID: 65605 RVA: 0x006517A6 File Offset: 0x0064F9A6
		protected override void WriteInt32(int value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x06010046 RID: 65606 RVA: 0x006517CB File Offset: 0x0064F9CB
		protected override void WriteInt64(long value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x06010047 RID: 65607 RVA: 0x006517F0 File Offset: 0x0064F9F0
		protected override void WriteObjectRef(object obj, string name, Type objectType)
		{
			if (objectType == typeof(DBNull))
			{
				return;
			}
			this.SerializeObject(obj, null, null, false);
		}

		// Token: 0x06010048 RID: 65608 RVA: 0x0065180F File Offset: 0x0064FA0F
		protected override void WriteSByte(sbyte value, string name)
		{
			this.m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06010049 RID: 65609 RVA: 0x00651829 File Offset: 0x0064FA29
		protected override void WriteSingle(float value, string name)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(value);
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x0601004A RID: 65610 RVA: 0x0065184E File Offset: 0x0064FA4E
		protected override void WriteTimeSpan(TimeSpan value, string name)
		{
			this.m_xmlWriter.WriteAttributeString(name, value.ToString());
		}

		// Token: 0x0601004B RID: 65611 RVA: 0x00651869 File Offset: 0x0064FA69
		protected override void WriteUInt16(ushort value, string name)
		{
			this.m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0601004C RID: 65612 RVA: 0x00651883 File Offset: 0x0064FA83
		protected override void WriteUInt32(uint value, string name)
		{
			this.m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0601004D RID: 65613 RVA: 0x0065189D File Offset: 0x0064FA9D
		protected override void WriteUInt64(ulong value, string name)
		{
			this.m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0601004E RID: 65614 RVA: 0x006518B7 File Offset: 0x0064FAB7
		protected override void WriteValueType(object obj, string name, Type tp1)
		{
			this.m_xmlWriter.WriteStartAttribute(name);
			this.m_xmlWriter.WriteValue(obj.ToString());
			this.m_xmlWriter.WriteEndAttribute();
		}

		// Token: 0x0601004F RID: 65615 RVA: 0x006518E1 File Offset: 0x0064FAE1
		private void WriteString(string value, string name)
		{
			this.m_xmlWriter.WriteAttributeString(name, value);
		}

		// Token: 0x06010050 RID: 65616 RVA: 0x006518F0 File Offset: 0x0064FAF0
		protected void WriteRawXml(XmlString xml, string name)
		{
			if (xml.Type == XmlStringType.Fragment || xml.Type == XmlStringType.CData)
			{
				this.m_xmlWriter.WriteStartElement(name, "urn:deployment-manifest-schema");
			}
			if (xml.Type == XmlStringType.CData)
			{
				this.m_xmlWriter.WriteCData(xml.InnerString);
			}
			else
			{
				this.m_xmlWriter.WriteRaw(xml.InnerString);
			}
			if (xml.Type == XmlStringType.Fragment || xml.Type == XmlStringType.CData)
			{
				this.m_xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x06010051 RID: 65617 RVA: 0x0065196C File Offset: 0x0064FB6C
		public static string GetXmlTypeFromSPObjectType(Type objectType)
		{
			string text = string.Empty;
			if (objectType == typeof(SPSite))
			{
				text = "SPSite";
			}
			else if (objectType == typeof(SPWeb))
			{
				text = "SPWeb";
			}
			else if (objectType == typeof(SPList))
			{
				text = "SPList";
			}
			else if (objectType == typeof(SPDocumentLibrary))
			{
				text = "SPDocumentLibrary";
			}
			else if (objectType == typeof(SPPictureLibrary))
			{
				text = "SPPictureLibrary";
			}
			else if (objectType == typeof(SPListItem))
			{
				text = "SPListItem";
			}
			else if (objectType == typeof(SPFolder))
			{
				text = "SPFolder";
			}
			else if (objectType == typeof(SPFile))
			{
				text = "SPFile";
			}
			else if (objectType == typeof(SPAlert))
			{
				text = "SPAlert";
			}
			else if (objectType == typeof(SPFeature))
			{
				text = "SPFeature";
			}
			else if (objectType == typeof(DeploymentWebStructure))
			{
				text = "DeploymentWebStructure";
			}
			else if (objectType == typeof(DeploymentUsers))
			{
				text = "DeploymentUsers";
			}
			else if (objectType == typeof(DeploymentUserX))
			{
				text = "DeploymentUserX";
			}
			else if (objectType == typeof(DeploymentGroups))
			{
				text = "DeploymentGroups";
			}
			else if (objectType == typeof(DeploymentGroupX))
			{
				text = "DeploymentGroupX";
			}
			else if (objectType == typeof(DeploymentRoles))
			{
				text = "DeploymentRoles";
			}
			else if (objectType == typeof(DeploymentRoleX))
			{
				text = "DeploymentRoleX";
			}
			else if (objectType == typeof(DeploymentRoleAssignments))
			{
				text = "DeploymentRoleAssignments";
			}
			else if (objectType == typeof(DeploymentRoleAssignmentX))
			{
				text = "DeploymentRoleAssignmentX";
			}
			else if (objectType == typeof(SPContentType))
			{
				text = "SPContentType";
			}
			else if (objectType == typeof(DeploymentFieldTemplate))
			{
				text = "DeploymentFieldTemplate";
			}
			else
			{
				if (!(objectType == typeof(DeploymentSharedWithObject)))
				{
					throw new InvalidOperationException();
				}
				text = "DeploymentSharedWithObject";
			}
			return text;
		}

		// Token: 0x06010052 RID: 65618 RVA: 0x00651BF8 File Offset: 0x0064FDF8
		public static SPObjectType GetDeploymentObjectTypeFromSPObjectType(Type objectType)
		{
			SPObjectType spobjectType;
			if (objectType == typeof(SPSite))
			{
				spobjectType = SPObjectType.Min;
			}
			else if (objectType == typeof(SPWeb))
			{
				spobjectType = SPObjectType.Web;
			}
			else if (objectType == typeof(SPList) || objectType == typeof(SPDocumentLibrary) || objectType == typeof(SPPictureLibrary))
			{
				spobjectType = SPObjectType.List;
			}
			else if (objectType == typeof(SPListItem))
			{
				spobjectType = SPObjectType.ListItem;
			}
			else if (objectType == typeof(SPAlert))
			{
				spobjectType = SPObjectType.Alert;
			}
			else if (objectType == typeof(SPFolder))
			{
				spobjectType = SPObjectType.Folder;
			}
			else if (objectType == typeof(SPFile))
			{
				spobjectType = SPObjectType.File;
			}
			else if (objectType == typeof(SPFeature))
			{
				spobjectType = SPObjectType.Feature;
			}
			else if (objectType == typeof(DeploymentWebStructure))
			{
				spobjectType = SPObjectType.WebStructure;
			}
			else if (objectType == typeof(SPContentType))
			{
				spobjectType = SPObjectType.ContentType;
			}
			else if (objectType == typeof(DeploymentFieldTemplate))
			{
				spobjectType = SPObjectType.Field;
			}
			else if (objectType == typeof(DeploymentUsers))
			{
				spobjectType = SPObjectType.Users;
			}
			else if (objectType == typeof(DeploymentUserX))
			{
				spobjectType = SPObjectType.UserX;
			}
			else if (objectType == typeof(DeploymentGroups))
			{
				spobjectType = SPObjectType.Groups;
			}
			else if (objectType == typeof(DeploymentGroupX))
			{
				spobjectType = SPObjectType.GroupX;
			}
			else if (objectType == typeof(DeploymentRoles))
			{
				spobjectType = SPObjectType.Roles;
			}
			else if (objectType == typeof(DeploymentRoleX))
			{
				spobjectType = SPObjectType.RoleX;
			}
			else if (objectType == typeof(DeploymentRoleAssignments))
			{
				spobjectType = SPObjectType.RoleAssignments;
			}
			else if (objectType == typeof(DeploymentRoleAssignmentX))
			{
				spobjectType = SPObjectType.RoleAssignmentX;
			}
			else
			{
				if (!(objectType == typeof(DeploymentSharedWithObject)))
				{
					throw new InvalidOperationException();
				}
				spobjectType = SPObjectType.SharedWithObject;
			}
			return spobjectType;
		}

		// Token: 0x06010053 RID: 65619 RVA: 0x00651E20 File Offset: 0x00650020
		public static Type GetObjectTypeFromXmlType(string xmlType)
		{
			Type type = null;
			if (xmlType == "SPSite")
			{
				type = typeof(SPSite);
			}
			else if (xmlType == "SPWeb")
			{
				type = typeof(SPWeb);
			}
			else if (xmlType == "SPList")
			{
				type = typeof(SPList);
			}
			else if (xmlType == "SPDocumentLibrary")
			{
				type = typeof(SPDocumentLibrary);
			}
			else if (xmlType == "SPPictureLibrary")
			{
				type = typeof(SPPictureLibrary);
			}
			else if (xmlType == "SPListItem")
			{
				type = typeof(SPListItem);
			}
			else if (xmlType == "SPAlert")
			{
				type = typeof(SPAlert);
			}
			else if (xmlType == "SPFolder")
			{
				type = typeof(SPFolder);
			}
			else if (xmlType == "SPFile")
			{
				type = typeof(SPFile);
			}
			else if (xmlType == "SPFeature")
			{
				type = typeof(SPFeature);
			}
			else if (xmlType == "Dictionary" || xmlType == "SPViewCollection" || xmlType == "SPWebPartCollection" || xmlType == "SPPersonalizationCollection" || xmlType == "SPAttachmentCollection" || xmlType == "SPFormCollection" || xmlType == "SPFieldCollection" || xmlType == "SPFileVersionCollection" || xmlType == "SPFileVersionEventCollection" || xmlType == "SPListItemVersionCollection" || xmlType == "SPFieldLinkCollection" || xmlType == "SPLinkCollection" || xmlType == "SPEventReceiverDefinitionCollection" || xmlType == "ListDeletedFields" || xmlType == "ListDeletedViews" || xmlType == "ListDeletedContentTypes" || xmlType == "SPUserResourceCollection" || xmlType == "SPUserCustomActionCollection" || xmlType == "DeploymentSharedWithEvents" || xmlType == "DeploymentSharedWithMembers" || xmlType == "SPCommentCollection" || xmlType == "SPActivityCollection")
			{
				type = typeof(ArrayList);
			}
			else if (xmlType == "DictionaryEntry")
			{
				type = typeof(DictionaryEntry);
			}
			else if (xmlType == "Fields")
			{
				type = typeof(ListItemFieldCollection);
			}
			else if (xmlType == "Field")
			{
				type = typeof(ListItemFieldValue);
			}
			else if (xmlType == "DeploymentUsers")
			{
				type = typeof(DeploymentUsers);
			}
			else if (xmlType == "DeploymentUserX")
			{
				type = typeof(DeploymentUserX);
			}
			else if (xmlType == "DeploymentGroups")
			{
				type = typeof(DeploymentGroups);
			}
			else if (xmlType == "DeploymentGroupX")
			{
				type = typeof(DeploymentGroupX);
			}
			else if (xmlType == "DeploymentRoles")
			{
				type = typeof(DeploymentRoles);
			}
			else if (xmlType == "DeploymentRoleX")
			{
				type = typeof(DeploymentRoleX);
			}
			else if (xmlType == "DeploymentRoleAssignments")
			{
				type = typeof(DeploymentRoleAssignments);
			}
			else if (xmlType == "DeploymentRoleAssignmentX")
			{
				type = typeof(DeploymentRoleAssignmentX);
			}
			else if (xmlType == "DeploymentWebStructure")
			{
				type = typeof(DeploymentWebStructure);
			}
			else if (xmlType == "SPContentType")
			{
				type = typeof(SPContentType);
			}
			else if (xmlType == "DeploymentFieldTemplate")
			{
				type = typeof(DeploymentFieldTemplate);
			}
			else if (xmlType == "Attachment")
			{
				type = typeof(SPAttachmentCollection);
			}
			else if (xmlType == "DeploymentSharedWithObject")
			{
				type = typeof(DeploymentSharedWithObject);
			}
			else if (xmlType == "DeploymentSharedWithEvent")
			{
				type = typeof(DeploymentSharedWithEvent);
			}
			else if (xmlType == "DeploymentSharedWithMember")
			{
				type = typeof(DeploymentSharedWithMember);
			}
			else if (xmlType == "SPComment")
			{
				type = typeof(SPComment);
			}
			else if (xmlType == "SPActivity")
			{
				type = typeof(SPActivity);
			}
			return type;
		}

		// Token: 0x06010054 RID: 65620 RVA: 0x006522D7 File Offset: 0x006504D7
		private static bool DirectParseElement(Type objectType)
		{
			return objectType == typeof(DeploymentWebStructure) || SecurityObjectSerializer.IsRootElement(objectType);
		}

		// Token: 0x06010055 RID: 65621 RVA: 0x006522F3 File Offset: 0x006504F3
		private static bool DirectParseSubElement(Type objectType, string xmlSubElementType)
		{
			return false;
		}

		// Token: 0x06010056 RID: 65622 RVA: 0x006522F6 File Offset: 0x006504F6
		private static bool ShouldParseElement(Type objectType)
		{
			return !(objectType == typeof(SPContentType));
		}

		// Token: 0x06010057 RID: 65623 RVA: 0x0065230C File Offset: 0x0065050C
		private bool ShouldParseSubElements(Type objectType, string xmlSubElementType)
		{
			return !(objectType == null) && !(xmlSubElementType == "SPViewCollection") && !(xmlSubElementType == "SPWebPartCollection") && !(xmlSubElementType == "SPPersonalizationCollection") && !(xmlSubElementType == "SPAttachmentCollection") && !(xmlSubElementType == "SPAlertCollection") && !(xmlSubElementType == "SPFormCollection") && !(xmlSubElementType == "SPListItemVersionCollection") && !(xmlSubElementType == "SPFieldCollection") && !(xmlSubElementType == "SPFieldLinkCollection") && !(xmlSubElementType == "SPXmlDocumentCollection") && !(xmlSubElementType == "ListItemFieldCollection") && !(xmlSubElementType == "SPFieldCollection") && !(xmlSubElementType == "SPLinkCollection") && !(xmlSubElementType == "SPContentTypeCollection") && !(xmlSubElementType == "SPEventReceiverDefinitionCollection") && !(xmlSubElementType == "ListDeletedFields") && !(xmlSubElementType == "ListDeletedViews") && !(xmlSubElementType == "ListDeletedContentTypes") && !(xmlSubElementType == "SPUserResourceCollection") && !(xmlSubElementType == "SPUserCustomActionCollection") && !(xmlSubElementType == "SPUserSolutionCollection") && !(xmlSubElementType == "SPFieldIndexCollection") && !(objectType == typeof(SPContentType)) && !(objectType == typeof(DeploymentFieldTemplate));
		}

		// Token: 0x06010058 RID: 65624 RVA: 0x00652498 File Offset: 0x00650698
		private static string GetElementName(Type objectType)
		{
			string text = string.Empty;
			if (objectType == typeof(SPSite))
			{
				text = "Site";
			}
			else if (objectType == typeof(SPWeb))
			{
				text = "Web";
			}
			else if (objectType == typeof(SPList))
			{
				text = "List";
			}
			else if (objectType == typeof(SPDocumentLibrary))
			{
				text = "DocumentLibrary";
			}
			else if (objectType == typeof(SPPictureLibrary))
			{
				text = "PictureLibrary";
			}
			else if (objectType == typeof(SPListItem))
			{
				text = "ListItem";
			}
			else if (objectType == typeof(SPAlert))
			{
				text = "Alert";
			}
			else if (objectType == typeof(SPViewStyle))
			{
				text = "ViewStyle";
			}
			else if (objectType == typeof(SPView))
			{
				text = "View";
			}
			else if (objectType == typeof(SPFolder))
			{
				text = "Folder";
			}
			else if (objectType == typeof(SPFile))
			{
				text = "File";
			}
			else if (objectType == typeof(SPFieldLink))
			{
				text = "FieldLink";
			}
			else if (objectType == typeof(Hashtable))
			{
				text = "Properties";
			}
			else if (objectType == typeof(DictionaryEntry))
			{
				text = "Property";
			}
			else if (objectType == typeof(DeploymentUsers))
			{
				text = "Users";
			}
			else if (objectType == typeof(DeploymentUserX))
			{
				text = "UserX";
			}
			else if (objectType == typeof(DeploymentGroups))
			{
				text = "Groups";
			}
			else if (objectType == typeof(DeploymentGroupX))
			{
				text = "GroupX";
			}
			else if (objectType == typeof(DeploymentRoles))
			{
				text = "Roles";
			}
			else if (objectType == typeof(DeploymentRoleX))
			{
				text = "RoleX";
			}
			else if (objectType == typeof(DeploymentRoleAssignments))
			{
				text = "RoleAssignments";
			}
			else if (objectType == typeof(DeploymentRoleAssignmentX))
			{
				text = "RoleAssignmentX";
			}
			else if (objectType == typeof(DeploymentWebStructure))
			{
				text = "WebStructure";
			}
			else if (objectType == typeof(SPContentType))
			{
				text = "ContentType";
			}
			else if (objectType == typeof(DeploymentFieldTemplate))
			{
				text = "FieldTemplate";
			}
			else if (objectType == typeof(SPFeature))
			{
				text = "Feature";
			}
			else if (objectType == typeof(DeploymentSharedWithObject))
			{
				text = "SharedWithObject";
			}
			else if (objectType == typeof(DeploymentSharedWithEvents))
			{
				text = "SharedWithEvents";
			}
			else if (objectType == typeof(DeploymentSharedWithEvent))
			{
				text = "SharedWithEvent";
			}
			else
			{
				if (!(objectType == typeof(DeploymentSharedWithMember)))
				{
					throw new InvalidOperationException();
				}
				text = "SharedWithMember";
			}
			return text;
		}

		// Token: 0x06010059 RID: 65625 RVA: 0x0065280C File Offset: 0x00650A0C
		private static string GetCollectionItemElementName(Type objectType)
		{
			string text = string.Empty;
			if (objectType == typeof(Hashtable))
			{
				text = "Property";
			}
			else if (objectType == typeof(SPAttachmentCollection))
			{
				text = "Attachment";
			}
			else if (objectType == typeof(SPFieldCollection))
			{
				text = "Field";
			}
			else if (objectType == typeof(SPFeature))
			{
				text = "Feature";
			}
			else if (objectType == typeof(SPFileVersionCollection))
			{
				text = "File";
			}
			else if (objectType == typeof(SPListItemVersionCollection))
			{
				text = "ListItem";
			}
			else if (objectType == typeof(SPContentTypeCollection))
			{
				text = "ContentType";
			}
			else if (objectType == typeof(SPFieldLinkCollection))
			{
				text = "FieldLink";
			}
			else if (objectType == typeof(SPViewCollection))
			{
				text = "View";
			}
			else if (objectType == typeof(DeploymentWebPartCollection))
			{
				text = "WebPart";
			}
			else if (objectType == typeof(SPPersonalizationCollection))
			{
				text = "Personalization";
			}
			else if (objectType == typeof(SPFormCollection))
			{
				text = "Form";
			}
			else if (objectType == typeof(SPEventReceiverDefinitionCollection))
			{
				text = "EventReceiver";
			}
			else if (objectType == typeof(SPAlertCollection))
			{
				text = "Alert";
			}
			else if (objectType == typeof(ListItemFieldCollection))
			{
				text = "Field";
			}
			else if (objectType == typeof(SPLinkCollection))
			{
				text = "Link";
			}
			else if (objectType == typeof(ListDeletedFields))
			{
				text = "DeletedField";
			}
			else if (objectType == typeof(ListDeletedViews))
			{
				text = "DeletedView";
			}
			else if (objectType == typeof(ListDeletedContentTypes))
			{
				text = "DeletedContentType";
			}
			else if (objectType == typeof(SPUserResourceCollection))
			{
				text = "Resource";
			}
			else if (objectType == typeof(SPUserCustomActionCollection))
			{
				text = "UserCustomAction";
			}
			else if (objectType == typeof(SPUserSolutionCollection))
			{
				text = "UserSolution";
			}
			else if (objectType == typeof(SPFileVersionEventCollection))
			{
				text = "VersionEvent";
			}
			else if (objectType == typeof(List<SolutionFileData>))
			{
				text = "SolutionFile";
			}
			else if (objectType == typeof(DeploymentSharedWithEvents))
			{
				text = "SharedWithEvent";
			}
			else if (objectType == typeof(List<DeploymentSharedWithMember>))
			{
				text = "SharedWithMember";
			}
			else if (objectType == typeof(SPCommentCollection))
			{
				text = "Comment";
			}
			else
			{
				if (!(objectType == typeof(SPActivityCollection)))
				{
					throw new InvalidOperationException();
				}
				text = "Activity";
			}
			return text;
		}

		// Token: 0x0601005A RID: 65626 RVA: 0x00652B44 File Offset: 0x00650D44
		protected void ReadEnvelope(DeploymentObject deployObject)
		{
			deployObject.Id = new Guid(this.m_xmlReader.GetAttribute("Id"));
			string attribute = this.m_xmlReader.GetAttribute("ObjectType");
			deployObject.Type = XmlFormatter.GetObjectTypeFromXmlType(attribute);
			deployObject.ObjectType = XmlFormatter.GetDeploymentObjectTypeFromSPObjectType(deployObject.Type);
			string text = this.m_xmlReader.GetAttribute("IsDeleted");
			if (text != null)
			{
				deployObject.IsDeleted = bool.Parse(text);
			}
			text = this.m_xmlReader.GetAttribute("IsSiteRename");
			if (text != null)
			{
				deployObject.IsSiteRename = bool.Parse(text);
			}
			text = this.m_xmlReader.GetAttribute("ParentWebId");
			if (text != null && text.Length > 0)
			{
				deployObject.ParentWebId = new Guid(text);
			}
			text = this.m_xmlReader.GetAttribute("ParentId");
			if (text != null && text.Length > 0)
			{
				deployObject.ParentId = new Guid(text);
			}
			deployObject.Path = SPResourcePath.FromDecodedUrl(this.m_xmlReader.GetAttribute("Url"));
			text = this.m_xmlReader.GetAttribute("ContentTypeId");
			if (text != null && deployObject.Type != typeof(DeploymentFieldTemplate))
			{
				deployObject.ContentTypeId = new SPContentTypeId(text);
			}
			deployObject.ParentWebPath = SPResourcePath.FromDecodedUrl(this.m_xmlReader.GetAttribute("ParentWebUrl"));
		}

		// Token: 0x0400A0EA RID: 41194
		private ISurrogateSelector m_surrogates;

		// Token: 0x0400A0EB RID: 41195
		private StreamingContext m_context;

		// Token: 0x0400A0EC RID: 41196
		private SerializationBinder m_binder;

		// Token: 0x0400A0ED RID: 41197
		private XmlTextWriter m_xmlWriter;

		// Token: 0x0400A0EE RID: 41198
		private XmlReader m_xmlReader;
	}
}
