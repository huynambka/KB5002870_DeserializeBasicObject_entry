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

namespace Microsoft.SharePoint.Deployment;

internal class XmlFormatter : Formatter
{
	private ISurrogateSelector m_surrogates;

	private StreamingContext m_context;

	private SerializationBinder m_binder;

	private XmlTextWriter m_xmlWriter;

	private XmlReader m_xmlReader;

	public override ISurrogateSelector SurrogateSelector
	{
		get
		{
			return m_surrogates;
		}
		set
		{
			m_surrogates = value;
		}
	}

	public override StreamingContext Context
	{
		get
		{
			return m_context;
		}
		set
		{
			m_context = value;
		}
	}

	public override SerializationBinder Binder
	{
		get
		{
			if (m_binder == null)
			{
				m_binder = new XmlSerializationBinder();
			}
			return m_binder;
		}
		set
		{
			m_binder = value;
		}
	}

	public event EventHandler<SPObjectBeforeDeserializeEventArgs> BeforeDeserialize;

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
		m_surrogates = surrogates;
		m_context = context;
	}

	public override void Serialize(Stream serializationStream, object topLevelObject)
	{
		ExportObject exportObject = (ExportObject)topLevelObject;
		m_xmlWriter = ((ExportStreamingContext)m_context.Context).XmlWriter;
		if (!exportObject.IsDeleted && !exportObject.IsSiteRename)
		{
			SerializeObject(exportObject, null, null, bNeedEnvelope: true);
		}
		else
		{
			if (!string.IsNullOrEmpty(exportObject.Url))
			{
				SPLoggerObject loggerObject = new SPLoggerObject(exportObject.ObjectType.ToString(), SPUtility.GetUrlFileName(exportObject.Url));
				if (exportObject.IsDeleted)
				{
					((ExportStreamingContext)m_context.Context).Settings.Logger.Log(DeploymentLogSeverity.Progress, loggerObject, SPResource.GetString("ExportDeleteObjectEvent", exportObject.Url));
				}
				else if (exportObject.IsSiteRename)
				{
					((ExportStreamingContext)m_context.Context).Settings.Logger.Log(DeploymentLogSeverity.Progress, loggerObject, SPResource.GetString("ExportSiteRenameObjectEvent", exportObject.Url));
				}
			}
			StartEnvelope(m_xmlWriter, exportObject);
			CloseEnvelope(m_xmlWriter);
			if (exportObject.ObjectType == SPObjectType.List)
			{
				ExportObjectManager objectManager = ((ExportStreamingContext)m_context.Context).ObjectManager;
				objectManager.ListToRootFolderMap.Add(exportObject.Id, exportObject.Url);
			}
		}
		if (exportObject.SPObject != null && exportObject.SPObject is SPWeb)
		{
			((SPWeb)exportObject.SPObject).Dispose();
		}
	}

	internal void OnBeforeDeserialize(SPObjectBeforeDeserializeEventArgs e)
	{
		if (this.BeforeDeserialize != null)
		{
			this.BeforeDeserialize(this, e);
		}
	}

	public override object Deserialize(Stream serializationStream)
	{
		DeploymentObject deploymentObject = new DeploymentObject();
		m_xmlReader = ((ImportStreamingContext)m_context.Context).XmlReader;
		ReadEnvelope(deploymentObject);
		if (this.BeforeDeserialize != null)
		{
			OnBeforeDeserialize(new SPObjectBeforeDeserializeEventArgs(deploymentObject.Id));
		}
		string attribute = m_xmlReader.GetAttribute("ObjectType");
		using (new SPImportUsageMonitoredScope("import", ((ImportStreamingContext)m_context.Context).Site.ID, deploymentObject))
		{
			deploymentObject.Type = GetObjectTypeFromXmlType(attribute);
			if (deploymentObject.IsDeleted)
			{
				DeserializeDeletedObject(deploymentObject);
			}
			else if (deploymentObject.IsSiteRename)
			{
				DeserializeSiteRenameObject(deploymentObject);
			}
			else
			{
				m_xmlReader.ReadToDescendant(GetElementName(deploymentObject.Type));
				deploymentObject.SPObject = DeserializeObject(deploymentObject.Type, isChildObject: false, deploymentObject);
			}
			return deploymentObject;
		}
	}

	private void SerializeObject(object obj, ISerializationSurrogate surrogate, string elementName, bool bNeedEnvelope)
	{
		object obj2 = null;
		Type type = null;
		if (obj is ExportObject { SPObject: var sPObject } exportObject)
		{
			type = ((sPObject == null) ? exportObject.Type : sPObject.GetType());
			ULS.SendTraceTag(20992841u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Serializing [{0}] [{1}] [{2}]. Parent id [{3}].", type.Name, exportObject.Id.ToString(), exportObject.Url, exportObject.ParentId.ToString());
		}
		else
		{
			obj2 = obj;
			type = obj2.GetType();
		}
		if (surrogate == null)
		{
			ISurrogateSelector selector = null;
			surrogate = m_surrogates.GetSurrogate(type, m_context, out selector);
		}
		if (string.IsNullOrEmpty(elementName))
		{
			elementName = GetElementName(type);
		}
		if (surrogate == null)
		{
			return;
		}
		SerializationInfo serializationInfo = new SerializationInfo(type, new FormatterConverter());
		try
		{
			surrogate.GetObjectData(obj, serializationInfo, m_context);
		}
		catch (Exception ex)
		{
			if (ex is SqlException)
			{
				throw;
			}
			if (surrogate is DeploymentSerializationSurrogate { LoggerObject: not null } deploymentSerializationSurrogate)
			{
				((ExportStreamingContext)m_context.Context).Settings.Logger.Log(DeploymentLogSeverity.Error, deploymentSerializationSurrogate.LoggerObject, ex, throwNewException: false);
			}
			throw;
		}
		if (serializationInfo.MemberCount <= 0)
		{
			return;
		}
		if (bNeedEnvelope)
		{
			StartEnvelope(m_xmlWriter, (ExportObject)obj);
		}
		m_xmlWriter.WriteStartElement(elementName, "urn:deployment-manifest-schema");
		SerializationInfoEnumerator enumerator = serializationInfo.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializationEntry current = enumerator.Current;
			if (current.Value != null)
			{
				if (current.ObjectType == typeof(string))
				{
					WriteString((string)current.Value, current.Name);
				}
				else if (current.ObjectType == typeof(XmlString))
				{
					WriteRawXml((XmlString)current.Value, current.Name);
				}
				else if (current.Value is byte[])
				{
					WriteByteArray((byte[])current.Value, current.Name);
				}
				else if (current.Value is IEnumerable)
				{
					WriteArray(current.Value, current.Name, current.ObjectType);
				}
				else if (current.Value is ExportObject)
				{
					SerializeObject(current.Value, null, null, bNeedEnvelope: false);
				}
				else
				{
					WriteMember(current.Name, current.Value);
				}
			}
		}
		m_xmlWriter.WriteEndElement();
		if (bNeedEnvelope)
		{
			CloseEnvelope(m_xmlWriter);
		}
	}

	private object DeserializeObject(string xmlType, bool isChildObject)
	{
		Type type = GetObjectTypeFromXmlType(xmlType);
		if (type == null)
		{
			type = Binder.BindToType(null, xmlType);
		}
		return DeserializeObject(type, isChildObject, null);
	}

	private object DeserializeObject(Type objectType, bool isChildObject, DeploymentObject envelope)
	{
		if (objectType != null && !isChildObject)
		{
			ULS.SendTraceTag(18129536u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Deserializing [{0}] [{1}] [{2}]. Parent id [{3}].", objectType.Name, envelope.Id.ToString(), envelope.Url, envelope.ParentId.ToString());
		}
		object obj = null;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (DirectParseElement(objectType))
		{
			obj = ParseObjectDirect(envelope, objectType);
		}
		else if (objectType == typeof(ArrayList))
		{
			obj = ParseCollection(objectType, isChildObject);
		}
		else if (objectType != null)
		{
			obj = ParseObject(objectType, isChildObject);
		}
		else
		{
			obj = m_xmlReader.ReadOuterXml();
			obj = ((string)obj).Replace("xmlns=\"urn:deployment-manifest-schema\"", "");
		}
		stopwatch.Stop();
		if (objectType != null && !isChildObject)
		{
			long totalTime = (long)stopwatch.Elapsed.TotalMilliseconds;
			SPImportSettings settings = ((ImportStreamingContext)m_context.Context).Settings;
			settings.Logger.Statistics.IncrementObjectStats(objectType.Name, totalTime);
		}
		return obj;
	}

	private object ParseCollection(Type objectType, bool isChildObject)
	{
		ArrayList arrayList = new ArrayList();
		if (!m_xmlReader.IsEmptyElement)
		{
			string name = m_xmlReader.Name;
			m_xmlReader.Read();
			string name2 = m_xmlReader.Name;
			while (m_xmlReader.Name == name2)
			{
				string xmlType = string.Empty;
				if (m_xmlReader.SchemaInfo.SchemaType.Name != null)
				{
					xmlType = m_xmlReader.SchemaInfo.SchemaType.Name;
				}
				object value = DeserializeObject(xmlType, isChildObject);
				arrayList.Add(value);
			}
			if (name.Equals("Versions") && name2.Equals("File"))
			{
				SPImportSettings settings = ((ImportStreamingContext)m_context.Context).Settings;
				settings.Logger.Statistics.IncrementObjectAccumulatedVersions(typeof(SPFile).Name, arrayList.Count);
			}
			m_xmlReader.Read();
		}
		else
		{
			m_xmlReader.Read();
		}
		return arrayList;
	}

	private object ParseObjectDirect(object objParent, Type objectType)
	{
		ISurrogateSelector selector = null;
		ISerializationSurrogate surrogate = m_surrogates.GetSurrogate(objectType, m_context, out selector);
		SerializationInfo objectData = new SerializationInfo(objectType, new FormatterConverter());
		return CallSetObjectData(objParent, objectData, surrogate, selector);
	}

	private static bool CallPreSubElement(Type objectType)
	{
		if (!(objectType == typeof(SPSite)))
		{
			return objectType == typeof(SPWeb);
		}
		return true;
	}

	private static bool CallPostSubElement(Type objectType)
	{
		return true;
	}

	private object ParseObject(Type objectType, bool isChildObject)
	{
		string name = m_xmlReader.Name;
		bool flag = CallPreSubElement(objectType);
		bool flag2 = CallPostSubElement(objectType);
		_ = m_xmlReader.IsEmptyElement;
		object obj = null;
		SerializationInfo serializationInfo = new SerializationInfo(objectType, new FormatterConverter());
		if (ShouldParseElement(objectType))
		{
			if (m_xmlReader.MoveToFirstAttribute())
			{
				do
				{
					serializationInfo.AddValue(m_xmlReader.Name, m_xmlReader.ReadContentAsObject());
				}
				while (m_xmlReader.MoveToNextAttribute());
			}
			if (flag)
			{
				CommonInfo.SetPreSubElement(serializationInfo);
				ISurrogateSelector selector = null;
				ISerializationSurrogate surrogate = m_surrogates.GetSurrogate(objectType, m_context, out selector);
				obj = CallSetObjectData(obj, serializationInfo, surrogate, selector);
			}
			bool flag3 = m_xmlReader.Read();
			while (flag3 && m_xmlReader.NodeType != XmlNodeType.EndElement && m_xmlReader.Name != name)
			{
				string name2 = m_xmlReader.Name;
				string text = string.Empty;
				object obj2 = null;
				if (m_xmlReader.SchemaInfo.SchemaType.Name != null)
				{
					text = m_xmlReader.SchemaInfo.SchemaType.Name;
				}
				if (DirectParseSubElement(objectType, text))
				{
					obj2 = ParseObjectDirect(obj, GetObjectTypeFromXmlType(text));
				}
				else if (ShouldParseSubElements(objectType, text))
				{
					obj2 = DeserializeObject(text, isChildObject: true);
				}
				else
				{
					obj2 = m_xmlReader.ReadOuterXml();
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
					ISurrogateSelector selector2 = null;
					ISerializationSurrogate surrogate2 = m_surrogates.GetSurrogate(objectType, m_context, out selector2);
					obj = CallSetObjectData(obj, serializationInfo, surrogate2, selector2);
				}
			}
		}
		else
		{
			obj = m_xmlReader.ReadOuterXml();
			obj = ((string)obj).Replace("xmlns=\"urn:deployment-manifest-schema\"", "");
			serializationInfo.AddValue(name, obj);
			ISurrogateSelector selector3 = null;
			ISerializationSurrogate surrogate3 = m_surrogates.GetSurrogate(objectType, m_context, out selector3);
			obj = CallSetObjectData(obj, serializationInfo, surrogate3, selector3);
		}
		if (m_xmlReader.Name == name && m_xmlReader.NodeType == XmlNodeType.EndElement)
		{
			m_xmlReader.Read();
		}
		return obj;
	}

	private void DeserializeDeletedObject(DeploymentObject deployObject)
	{
		ISurrogateSelector selector = null;
		ISerializationSurrogate surrogate = m_surrogates.GetSurrogate(deployObject.Type, m_context, out selector);
		SerializationInfo objectData = new SerializationInfo(deployObject.Type, new FormatterConverter());
		CallSetObjectData(deployObject, objectData, surrogate, selector);
		m_xmlReader.Read();
	}

	private void DeserializeSiteRenameObject(DeploymentObject deployObject)
	{
		ISurrogateSelector selector = null;
		ISerializationSurrogate surrogate = m_surrogates.GetSurrogate(deployObject.Type, m_context, out selector);
		SerializationInfo objectData = new SerializationInfo(deployObject.Type, new FormatterConverter());
		CallSetObjectData(deployObject, objectData, surrogate, selector);
		m_xmlReader.Read();
	}

	private object CallSetObjectData(object obj, SerializationInfo objectData, ISerializationSurrogate surrogate, ISurrogateSelector selector)
	{
		if (surrogate == null)
		{
			throw new ArgumentNullException("surrogate");
		}
		SPImportSettings settings = ((ImportStreamingContext)m_context.Context).Settings;
		try
		{
			ImportObjectManager objectManager = ((ImportStreamingContext)m_context.Context).ObjectManager;
			objectManager.EnableRetry();
			object result;
			do
			{
				objectManager.ClearRetryState();
				result = surrogate.SetObjectData(obj, objectData, m_context, selector);
			}
			while (objectManager.ShouldRetry());
			return result;
		}
		catch (Exception ex)
		{
			if (surrogate is DeploymentSerializationSurrogate { LoggerObject: not null } deploymentSerializationSurrogate)
			{
				if (SPUtility.IsSaveConflictException(ex))
				{
					return null;
				}
				settings.Logger.Log(DeploymentLogSeverity.Error, deploymentSerializationSurrogate.LoggerObject, ex, throwNewException: false);
				if (!settings.HaltOnNonfatalError && (deploymentSerializationSurrogate is ListItemSerializer || deploymentSerializationSurrogate is FileSerializer || deploymentSerializationSurrogate is UserSolutionSerializer) && !DeploymentLogger.IsCatastrophicSystemError(ex) && !DeploymentLogger.IsQuotaError(ex))
				{
					return null;
				}
			}
			throw;
		}
		finally
		{
			ImportObjectManager objectManager2 = ((ImportStreamingContext)m_context.Context).ObjectManager;
			objectManager2.DisableRetry();
		}
	}

	public static void StartEnvelope(XmlTextWriter xw, ExportObject exportObject)
	{
		xw.WriteStartElement("SPObject", "urn:deployment-manifest-schema");
		xw.WriteAttributeString("Id", exportObject.Id.ToString());
		xw.WriteAttributeString("ObjectType", GetXmlTypeFromSPObjectType(exportObject.Type));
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
			_ = exportObject.ContentTypeId;
			xw.WriteAttributeString("ContentTypeId", exportObject.ContentTypeId.ToString());
		}
		if (exportObject.IsSiteRename)
		{
			xw.WriteStartAttribute("IsSiteRename");
			xw.WriteValue(exportObject.IsSiteRename);
			xw.WriteEndAttribute();
		}
	}

	public static void CloseEnvelope(XmlTextWriter xw)
	{
		xw.WriteEndElement();
	}

	protected override void WriteArray(object array, string name, Type objectType)
	{
		ISurrogateSelector selector = null;
		ISerializationSurrogate serializationSurrogate = null;
		serializationSurrogate = m_surrogates.GetSurrogate(objectType, m_context, out selector);
		string collectionItemElementName = GetCollectionItemElementName(objectType);
		m_xmlWriter.WriteStartElement(name, "urn:deployment-manifest-schema");
		foreach (object item in (IEnumerable)array)
		{
			SerializeObject(item, serializationSurrogate, collectionItemElementName, bNeedEnvelope: false);
		}
		m_xmlWriter.WriteEndElement();
	}

	public static void WriteBoolean(XmlWriter xw, bool value, string name)
	{
		xw.WriteStartAttribute(name);
		xw.WriteValue(value);
		xw.WriteEndAttribute();
	}

	protected override void WriteBoolean(bool value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteByte(byte value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected void WriteByteArray(byte[] value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteChar(char value, string name)
	{
		m_xmlWriter.WriteAttributeString(name, value.ToString());
	}

	protected override void WriteDateTime(DateTime value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteDecimal(decimal value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteDouble(double value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteInt16(short value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteInt32(int value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteInt64(long value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteObjectRef(object obj, string name, Type objectType)
	{
		if (!(objectType == typeof(DBNull)))
		{
			SerializeObject(obj, null, null, bNeedEnvelope: false);
		}
	}

	protected override void WriteSByte(sbyte value, string name)
	{
		m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
	}

	protected override void WriteSingle(float value, string name)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(value);
		m_xmlWriter.WriteEndAttribute();
	}

	protected override void WriteTimeSpan(TimeSpan value, string name)
	{
		m_xmlWriter.WriteAttributeString(name, value.ToString());
	}

	protected override void WriteUInt16(ushort value, string name)
	{
		m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
	}

	protected override void WriteUInt32(uint value, string name)
	{
		m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
	}

	protected override void WriteUInt64(ulong value, string name)
	{
		m_xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
	}

	protected override void WriteValueType(object obj, string name, Type tp1)
	{
		m_xmlWriter.WriteStartAttribute(name);
		m_xmlWriter.WriteValue(obj.ToString());
		m_xmlWriter.WriteEndAttribute();
	}

	private void WriteString(string value, string name)
	{
		m_xmlWriter.WriteAttributeString(name, value);
	}

	protected void WriteRawXml(XmlString xml, string name)
	{
		if (xml.Type == XmlStringType.Fragment || xml.Type == XmlStringType.CData)
		{
			m_xmlWriter.WriteStartElement(name, "urn:deployment-manifest-schema");
		}
		if (xml.Type == XmlStringType.CData)
		{
			m_xmlWriter.WriteCData(xml.InnerString);
		}
		else
		{
			m_xmlWriter.WriteRaw(xml.InnerString);
		}
		if (xml.Type == XmlStringType.Fragment || xml.Type == XmlStringType.CData)
		{
			m_xmlWriter.WriteEndElement();
		}
	}

	public static string GetXmlTypeFromSPObjectType(Type objectType)
	{
		string empty = string.Empty;
		if (objectType == typeof(SPSite))
		{
			return "SPSite";
		}
		if (objectType == typeof(SPWeb))
		{
			return "SPWeb";
		}
		if (objectType == typeof(SPList))
		{
			return "SPList";
		}
		if (objectType == typeof(SPDocumentLibrary))
		{
			return "SPDocumentLibrary";
		}
		if (objectType == typeof(SPPictureLibrary))
		{
			return "SPPictureLibrary";
		}
		if (objectType == typeof(SPListItem))
		{
			return "SPListItem";
		}
		if (objectType == typeof(SPFolder))
		{
			return "SPFolder";
		}
		if (objectType == typeof(SPFile))
		{
			return "SPFile";
		}
		if (objectType == typeof(SPAlert))
		{
			return "SPAlert";
		}
		if (objectType == typeof(SPFeature))
		{
			return "SPFeature";
		}
		if (objectType == typeof(DeploymentWebStructure))
		{
			return "DeploymentWebStructure";
		}
		if (objectType == typeof(DeploymentUsers))
		{
			return "DeploymentUsers";
		}
		if (objectType == typeof(DeploymentUserX))
		{
			return "DeploymentUserX";
		}
		if (objectType == typeof(DeploymentGroups))
		{
			return "DeploymentGroups";
		}
		if (objectType == typeof(DeploymentGroupX))
		{
			return "DeploymentGroupX";
		}
		if (objectType == typeof(DeploymentRoles))
		{
			return "DeploymentRoles";
		}
		if (objectType == typeof(DeploymentRoleX))
		{
			return "DeploymentRoleX";
		}
		if (objectType == typeof(DeploymentRoleAssignments))
		{
			return "DeploymentRoleAssignments";
		}
		if (objectType == typeof(DeploymentRoleAssignmentX))
		{
			return "DeploymentRoleAssignmentX";
		}
		if (objectType == typeof(SPContentType))
		{
			return "SPContentType";
		}
		if (objectType == typeof(DeploymentFieldTemplate))
		{
			return "DeploymentFieldTemplate";
		}
		if (objectType == typeof(DeploymentSharedWithObject))
		{
			return "DeploymentSharedWithObject";
		}
		throw new InvalidOperationException();
	}

	public static SPObjectType GetDeploymentObjectTypeFromSPObjectType(Type objectType)
	{
		if (objectType == typeof(SPSite))
		{
			return SPObjectType.Min;
		}
		if (objectType == typeof(SPWeb))
		{
			return SPObjectType.Web;
		}
		if (objectType == typeof(SPList) || objectType == typeof(SPDocumentLibrary) || objectType == typeof(SPPictureLibrary))
		{
			return SPObjectType.List;
		}
		if (objectType == typeof(SPListItem))
		{
			return SPObjectType.ListItem;
		}
		if (objectType == typeof(SPAlert))
		{
			return SPObjectType.Alert;
		}
		if (objectType == typeof(SPFolder))
		{
			return SPObjectType.Folder;
		}
		if (objectType == typeof(SPFile))
		{
			return SPObjectType.File;
		}
		if (objectType == typeof(SPFeature))
		{
			return SPObjectType.Feature;
		}
		if (objectType == typeof(DeploymentWebStructure))
		{
			return SPObjectType.WebStructure;
		}
		if (objectType == typeof(SPContentType))
		{
			return SPObjectType.ContentType;
		}
		if (objectType == typeof(DeploymentFieldTemplate))
		{
			return SPObjectType.Field;
		}
		if (objectType == typeof(DeploymentUsers))
		{
			return SPObjectType.Users;
		}
		if (objectType == typeof(DeploymentUserX))
		{
			return SPObjectType.UserX;
		}
		if (objectType == typeof(DeploymentGroups))
		{
			return SPObjectType.Groups;
		}
		if (objectType == typeof(DeploymentGroupX))
		{
			return SPObjectType.GroupX;
		}
		if (objectType == typeof(DeploymentRoles))
		{
			return SPObjectType.Roles;
		}
		if (objectType == typeof(DeploymentRoleX))
		{
			return SPObjectType.RoleX;
		}
		if (objectType == typeof(DeploymentRoleAssignments))
		{
			return SPObjectType.RoleAssignments;
		}
		if (objectType == typeof(DeploymentRoleAssignmentX))
		{
			return SPObjectType.RoleAssignmentX;
		}
		if (objectType == typeof(DeploymentSharedWithObject))
		{
			return SPObjectType.SharedWithObject;
		}
		throw new InvalidOperationException();
	}

	public static Type GetObjectTypeFromXmlType(string xmlType)
	{
		Type result = null;
		switch (xmlType)
		{
		case "SPSite":
			result = typeof(SPSite);
			break;
		case "SPWeb":
			result = typeof(SPWeb);
			break;
		case "SPList":
			result = typeof(SPList);
			break;
		case "SPDocumentLibrary":
			result = typeof(SPDocumentLibrary);
			break;
		case "SPPictureLibrary":
			result = typeof(SPPictureLibrary);
			break;
		case "SPListItem":
			result = typeof(SPListItem);
			break;
		case "SPAlert":
			result = typeof(SPAlert);
			break;
		case "SPFolder":
			result = typeof(SPFolder);
			break;
		case "SPFile":
			result = typeof(SPFile);
			break;
		case "SPFeature":
			result = typeof(SPFeature);
			break;
		case "Dictionary":
		case "SPViewCollection":
		case "SPWebPartCollection":
		case "SPPersonalizationCollection":
		case "SPAttachmentCollection":
		case "SPFormCollection":
		case "SPFieldCollection":
		case "SPFileVersionCollection":
		case "SPFileVersionEventCollection":
		case "SPListItemVersionCollection":
		case "SPFieldLinkCollection":
		case "SPLinkCollection":
		case "SPEventReceiverDefinitionCollection":
		case "ListDeletedFields":
		case "ListDeletedViews":
		case "ListDeletedContentTypes":
		case "SPUserResourceCollection":
		case "SPUserCustomActionCollection":
		case "DeploymentSharedWithEvents":
		case "DeploymentSharedWithMembers":
		case "SPCommentCollection":
		case "SPActivityCollection":
			result = typeof(ArrayList);
			break;
		case "DictionaryEntry":
			result = typeof(DictionaryEntry);
			break;
		case "Fields":
			result = typeof(ListItemFieldCollection);
			break;
		case "Field":
			result = typeof(ListItemFieldValue);
			break;
		case "DeploymentUsers":
			result = typeof(DeploymentUsers);
			break;
		case "DeploymentUserX":
			result = typeof(DeploymentUserX);
			break;
		case "DeploymentGroups":
			result = typeof(DeploymentGroups);
			break;
		case "DeploymentGroupX":
			result = typeof(DeploymentGroupX);
			break;
		case "DeploymentRoles":
			result = typeof(DeploymentRoles);
			break;
		case "DeploymentRoleX":
			result = typeof(DeploymentRoleX);
			break;
		case "DeploymentRoleAssignments":
			result = typeof(DeploymentRoleAssignments);
			break;
		case "DeploymentRoleAssignmentX":
			result = typeof(DeploymentRoleAssignmentX);
			break;
		case "DeploymentWebStructure":
			result = typeof(DeploymentWebStructure);
			break;
		case "SPContentType":
			result = typeof(SPContentType);
			break;
		case "DeploymentFieldTemplate":
			result = typeof(DeploymentFieldTemplate);
			break;
		case "Attachment":
			result = typeof(SPAttachmentCollection);
			break;
		case "DeploymentSharedWithObject":
			result = typeof(DeploymentSharedWithObject);
			break;
		case "DeploymentSharedWithEvent":
			result = typeof(DeploymentSharedWithEvent);
			break;
		case "DeploymentSharedWithMember":
			result = typeof(DeploymentSharedWithMember);
			break;
		case "SPComment":
			result = typeof(SPComment);
			break;
		case "SPActivity":
			result = typeof(SPActivity);
			break;
		}
		return result;
	}

	private static bool DirectParseElement(Type objectType)
	{
		if (!(objectType == typeof(DeploymentWebStructure)))
		{
			return SecurityObjectSerializer.IsRootElement(objectType);
		}
		return true;
	}

	private static bool DirectParseSubElement(Type objectType, string xmlSubElementType)
	{
		return false;
	}

	private static bool ShouldParseElement(Type objectType)
	{
		return !(objectType == typeof(SPContentType));
	}

	private bool ShouldParseSubElements(Type objectType, string xmlSubElementType)
	{
		if (!(objectType == null) && !(xmlSubElementType == "SPViewCollection") && !(xmlSubElementType == "SPWebPartCollection") && !(xmlSubElementType == "SPPersonalizationCollection") && !(xmlSubElementType == "SPAttachmentCollection") && !(xmlSubElementType == "SPAlertCollection") && !(xmlSubElementType == "SPFormCollection") && !(xmlSubElementType == "SPListItemVersionCollection") && !(xmlSubElementType == "SPFieldCollection"))
		{
			switch (xmlSubElementType)
			{
			default:
				if (!(objectType == typeof(SPContentType)))
				{
					return !(objectType == typeof(DeploymentFieldTemplate));
				}
				break;
			case "SPFieldLinkCollection":
			case "SPXmlDocumentCollection":
			case "ListItemFieldCollection":
			case "SPFieldCollection":
			case "SPLinkCollection":
			case "SPContentTypeCollection":
			case "SPEventReceiverDefinitionCollection":
			case "ListDeletedFields":
			case "ListDeletedViews":
			case "ListDeletedContentTypes":
			case "SPUserResourceCollection":
			case "SPUserCustomActionCollection":
			case "SPUserSolutionCollection":
			case "SPFieldIndexCollection":
				break;
			}
		}
		return false;
	}

	private static string GetElementName(Type objectType)
	{
		string empty = string.Empty;
		if (objectType == typeof(SPSite))
		{
			return "Site";
		}
		if (objectType == typeof(SPWeb))
		{
			return "Web";
		}
		if (objectType == typeof(SPList))
		{
			return "List";
		}
		if (objectType == typeof(SPDocumentLibrary))
		{
			return "DocumentLibrary";
		}
		if (objectType == typeof(SPPictureLibrary))
		{
			return "PictureLibrary";
		}
		if (objectType == typeof(SPListItem))
		{
			return "ListItem";
		}
		if (objectType == typeof(SPAlert))
		{
			return "Alert";
		}
		if (objectType == typeof(SPViewStyle))
		{
			return "ViewStyle";
		}
		if (objectType == typeof(SPView))
		{
			return "View";
		}
		if (objectType == typeof(SPFolder))
		{
			return "Folder";
		}
		if (objectType == typeof(SPFile))
		{
			return "File";
		}
		if (objectType == typeof(SPFieldLink))
		{
			return "FieldLink";
		}
		if (objectType == typeof(Hashtable))
		{
			return "Properties";
		}
		if (objectType == typeof(DictionaryEntry))
		{
			return "Property";
		}
		if (objectType == typeof(DeploymentUsers))
		{
			return "Users";
		}
		if (objectType == typeof(DeploymentUserX))
		{
			return "UserX";
		}
		if (objectType == typeof(DeploymentGroups))
		{
			return "Groups";
		}
		if (objectType == typeof(DeploymentGroupX))
		{
			return "GroupX";
		}
		if (objectType == typeof(DeploymentRoles))
		{
			return "Roles";
		}
		if (objectType == typeof(DeploymentRoleX))
		{
			return "RoleX";
		}
		if (objectType == typeof(DeploymentRoleAssignments))
		{
			return "RoleAssignments";
		}
		if (objectType == typeof(DeploymentRoleAssignmentX))
		{
			return "RoleAssignmentX";
		}
		if (objectType == typeof(DeploymentWebStructure))
		{
			return "WebStructure";
		}
		if (objectType == typeof(SPContentType))
		{
			return "ContentType";
		}
		if (objectType == typeof(DeploymentFieldTemplate))
		{
			return "FieldTemplate";
		}
		if (objectType == typeof(SPFeature))
		{
			return "Feature";
		}
		if (objectType == typeof(DeploymentSharedWithObject))
		{
			return "SharedWithObject";
		}
		if (objectType == typeof(DeploymentSharedWithEvents))
		{
			return "SharedWithEvents";
		}
		if (objectType == typeof(DeploymentSharedWithEvent))
		{
			return "SharedWithEvent";
		}
		if (objectType == typeof(DeploymentSharedWithMember))
		{
			return "SharedWithMember";
		}
		throw new InvalidOperationException();
	}

	private static string GetCollectionItemElementName(Type objectType)
	{
		string empty = string.Empty;
		if (objectType == typeof(Hashtable))
		{
			return "Property";
		}
		if (objectType == typeof(SPAttachmentCollection))
		{
			return "Attachment";
		}
		if (objectType == typeof(SPFieldCollection))
		{
			return "Field";
		}
		if (objectType == typeof(SPFeature))
		{
			return "Feature";
		}
		if (objectType == typeof(SPFileVersionCollection))
		{
			return "File";
		}
		if (objectType == typeof(SPListItemVersionCollection))
		{
			return "ListItem";
		}
		if (objectType == typeof(SPContentTypeCollection))
		{
			return "ContentType";
		}
		if (objectType == typeof(SPFieldLinkCollection))
		{
			return "FieldLink";
		}
		if (objectType == typeof(SPViewCollection))
		{
			return "View";
		}
		if (objectType == typeof(DeploymentWebPartCollection))
		{
			return "WebPart";
		}
		if (objectType == typeof(SPPersonalizationCollection))
		{
			return "Personalization";
		}
		if (objectType == typeof(SPFormCollection))
		{
			return "Form";
		}
		if (objectType == typeof(SPEventReceiverDefinitionCollection))
		{
			return "EventReceiver";
		}
		if (objectType == typeof(SPAlertCollection))
		{
			return "Alert";
		}
		if (objectType == typeof(ListItemFieldCollection))
		{
			return "Field";
		}
		if (objectType == typeof(SPLinkCollection))
		{
			return "Link";
		}
		if (objectType == typeof(ListDeletedFields))
		{
			return "DeletedField";
		}
		if (objectType == typeof(ListDeletedViews))
		{
			return "DeletedView";
		}
		if (objectType == typeof(ListDeletedContentTypes))
		{
			return "DeletedContentType";
		}
		if (objectType == typeof(SPUserResourceCollection))
		{
			return "Resource";
		}
		if (objectType == typeof(SPUserCustomActionCollection))
		{
			return "UserCustomAction";
		}
		if (objectType == typeof(SPUserSolutionCollection))
		{
			return "UserSolution";
		}
		if (objectType == typeof(SPFileVersionEventCollection))
		{
			return "VersionEvent";
		}
		if (objectType == typeof(List<SolutionFileData>))
		{
			return "SolutionFile";
		}
		if (objectType == typeof(DeploymentSharedWithEvents))
		{
			return "SharedWithEvent";
		}
		if (objectType == typeof(List<DeploymentSharedWithMember>))
		{
			return "SharedWithMember";
		}
		if (objectType == typeof(SPCommentCollection))
		{
			return "Comment";
		}
		if (objectType == typeof(SPActivityCollection))
		{
			return "Activity";
		}
		throw new InvalidOperationException();
	}

	protected void ReadEnvelope(DeploymentObject deployObject)
	{
		deployObject.Id = new Guid(m_xmlReader.GetAttribute("Id"));
		string attribute = m_xmlReader.GetAttribute("ObjectType");
		deployObject.Type = GetObjectTypeFromXmlType(attribute);
		deployObject.ObjectType = GetDeploymentObjectTypeFromSPObjectType(deployObject.Type);
		string attribute2 = m_xmlReader.GetAttribute("IsDeleted");
		if (attribute2 != null)
		{
			deployObject.IsDeleted = bool.Parse(attribute2);
		}
		attribute2 = m_xmlReader.GetAttribute("IsSiteRename");
		if (attribute2 != null)
		{
			deployObject.IsSiteRename = bool.Parse(attribute2);
		}
		attribute2 = m_xmlReader.GetAttribute("ParentWebId");
		if (attribute2 != null && attribute2.Length > 0)
		{
			deployObject.ParentWebId = new Guid(attribute2);
		}
		attribute2 = m_xmlReader.GetAttribute("ParentId");
		if (attribute2 != null && attribute2.Length > 0)
		{
			deployObject.ParentId = new Guid(attribute2);
		}
		deployObject.Path = SPResourcePath.FromDecodedUrl(m_xmlReader.GetAttribute("Url"));
		attribute2 = m_xmlReader.GetAttribute("ContentTypeId");
		if (attribute2 != null && deployObject.Type != typeof(DeploymentFieldTemplate))
		{
			deployObject.ContentTypeId = new SPContentTypeId(attribute2);
		}
		deployObject.ParentWebPath = SPResourcePath.FromDecodedUrl(m_xmlReader.GetAttribute("ParentWebUrl"));
	}
}
