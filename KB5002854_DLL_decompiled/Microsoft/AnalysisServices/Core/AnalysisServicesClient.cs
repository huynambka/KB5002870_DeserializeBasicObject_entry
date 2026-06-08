using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Xml;

namespace Microsoft.AnalysisServices.Core;

internal class AnalysisServicesClient : XmlaClient
{
	internal static class Defaults
	{
		public const WriteBackTableCreation Process_WriteBackTableCreation = WriteBackTableCreation.UseExisting;

		public const bool Backup_BackupRemotePartitions = false;

		public const bool Backup_ApplyCompression = true;

		public const bool Backup_AllowOverwrite = false;

		public const RestoreSecurity Restore_Security = RestoreSecurity.CopyAll;

		public const bool Restore_AllowOverwrite = false;

		public const RestoreDataSourceType Restore_DataSourceType = RestoreDataSourceType.Remote;

		public const SynchronizeSecurity Synchronize_SynchronizeSecurity = SynchronizeSecurity.CopyAll;

		public const bool Synchronize_ApplyCompression = false;
	}

	internal static class Xml
	{
		internal const string DiscoverXmlMetadata = "DISCOVER_XML_METADATA";

		internal const string DesignAggregations_DesignAggregationsElement = "DesignAggregations";

		internal const string DesignAggregations_TimeElement = "Time";

		internal const string DesignAggregations_StepsElement = "Steps";

		internal const string DesignAggregations_OptimizationElement = "Optimization";

		internal const string DesignAggregations_StorageElement = "Storage";

		internal const string DesignAggregations_MaterializeElement = "Materialize";

		internal const string DesignAggregations_QueriesElement = "Queries";

		internal const string DesignAggregations_QueryElement = "Query";

		internal const string DesignAggregations_AggregationsElement = "Aggregations";

		internal const string DesignAggregations_LastStepElement = "LastStep";

		internal const string NotifyTableChange_NotifyTableChangeElement = "NotifyTableChange";

		internal const string NotifyTableChange_TableNotificationsElement = "TableNotifications";

		internal const string NotifyTableChange_TableNotificationElement = "TableNotification";

		internal const string TableNotification_DbTableNameElement = "DbTableName";

		internal const string TableNotification_DbSchemaNameElement = "DbSchemaName";

		internal const string Parallel_Element = "Parallel";

		public const string Backup_BackupElement = "Backup";

		public const string Backup_FileElement = "File";

		public const string Backup_LocationsElement = "Locations";

		public const string Backup_LocationElement = "Location";

		public const string Backup_LocationFileElement = "File";

		public const string Backup_LocationDataSourceIDElement = "DataSourceID";

		public const string Backup_BackupRemotePartitionsElement = "BackupRemotePartitions";

		public const string Backup_ApplyCompressionElement = "ApplyCompression";

		public const string Backup_AllowOverwriteElement = "AllowOverwrite";

		public const string Backup_PasswordElement = "Password";

		public const string Restore_RestoreElement = "Restore";

		public const string Restore_FileElement = "File";

		public const string Restore_DatabaseNameElement = "DatabaseName";

		public const string Restore_SecurityElement = "Security";

		public const string Restore_AllowOverwriteElement = "AllowOverwrite";

		public const string Restore_LocationsElement = "Locations";

		public const string Restore_LocationElement = "Location";

		public const string Restore_LocationFileElement = "File";

		public const string Restore_LocationDataSourceIDElement = "DataSourceID";

		public const string Restore_LocationDataSourceTypeElement = "DataSourceType";

		public const string Restore_LocationConnectionStringElement = "ConnectionString";

		public const string Restore_FoldersElement = "Folders";

		public const string Restore_FolderElement = "Folder";

		public const string Restore_FolderOriginalElement = "Original";

		public const string Restore_FolderNewElement = "New";

		public const string Restore_PasswordElement = "Password";

		public const string Restore_DbStorageLocationElement = "DbStorageLocation";

		public const string Process_ProcessElement = "Process";

		public const string Process_TypeElement = "Type";

		public const string Process_WriteBackTableCreationElement = "WriteBackTableCreation";

		internal const string BeginTransactionElement = "BeginTransaction";

		internal const string CommitTransactionElement = "CommitTransaction";

		internal const string RollbackTransactionElement = "RollbackTransaction";

		internal const string Attach_AttachElement = "Attach";

		internal const string Attach_FolderElement = "Folder";

		internal const string Attach_ReadWriteModeElement = "ReadWriteMode";

		internal const string Attach_PasswordElement = "Password";

		internal const string Detach_DetachElement = "Detach";

		internal const string Detach_PasswordElement = "Password";

		internal const string Rename_RenameElement = "Rename";

		internal const string Rename_FixUpExpressionsAttribute = "FixUpExpressions";

		internal const string Rename_DatabaseIDElement = "DatabaseID";

		internal const string Rename_TableIDElement = "TableID";

		internal const string Rename_ColumnIDElement = "ColumnID";

		internal const string Rename_MeasureNameElement = "ScriptMeasureName";

		internal const string Rename_NameElement = "Name";

		internal const string Synchronize_SynchronizeElement = "Synchronize";

		internal const string Synchronize_SourceElement = "Source";

		internal const string Synchronize_ConnectionStringElement = "ConnectionString";

		internal const string Synchronize_DatabaseIDElement = "DatabaseID";

		internal const string Synchronize_SynchronizeSecurityElement = "SynchronizeSecurity";

		internal const string Synchronize_ApplyCompressionElement = "ApplyCompression";

		internal const string ObjectReferenceElement = "ObjectReference";
	}

	internal const int MaxParallelDefault = -1;

	internal const string ObjectElement = "Object";

	internal const string ParentObjectElement = "ParentObject";

	internal const string DeleteElement = "Delete";

	internal const string IgnoreFailuresAttribute = "IgnoreFailures";

	internal const bool IgnoreFailuresDefault = false;

	internal const string SubscribeElement = "Subscribe";

	internal const string TraceIdElement = "TraceID";

	public static void WriteCreate(XmlWriter output, IMajorObject parent, IMajorObject obj, ObjectExpansion expansion, bool allowOverwrite, JaXmlSerializer serializer)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Create", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (allowOverwrite)
		{
			output.WriteAttributeString("AllowOverwrite", XmlConvert.ToString(allowOverwrite));
		}
		if (parent != null && !(parent is Server))
		{
			output.WriteStartElement("ParentObject");
			parent.WriteRef(output);
			output.WriteEndElement();
		}
		output.WriteStartElement("ObjectDefinition");
		try
		{
			((MajorObject)obj).internalState = MajorObjectState.Saving;
			serializer.SerializeComponent(output, obj.BaseType, obj);
		}
		finally
		{
			((MajorObject)obj).internalState = MajorObjectState.Ready;
		}
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteAlter(XmlWriter output, IMajorObject obj, ObjectExpansion expansion, bool allowCreate, JaXmlSerializer serializer)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Alter", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (allowCreate)
		{
			output.WriteAttributeString("AllowCreate", "true");
		}
		output.WriteAttributeString("ObjectExpansion", (expansion == ObjectExpansion.Full) ? "ExpandFull" : "ObjectProperties");
		output.WriteStartElement("Object");
		obj.WriteRef(output);
		output.WriteEndElement();
		output.WriteStartElement("ObjectDefinition");
		try
		{
			((MajorObject)obj).internalState = MajorObjectState.Saving;
			serializer.SerializeComponent(output, obj.BaseType, obj);
		}
		finally
		{
			((MajorObject)obj).internalState = MajorObjectState.Ready;
		}
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteDelete(XmlWriter output, IMajorObject obj, bool ignoreFailures)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Delete", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (ignoreFailures)
		{
			output.WriteAttributeString("IgnoreFailures", XmlConvert.ToString(ignoreFailures));
		}
		output.WriteStartElement("Object");
		obj.WriteRef(output);
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteProcess(XmlWriter output, IMajorObject obj, ProcessType type, IBinding source, ErrorConfiguration errorConfig, WriteBackTableCreation writebackOption, JaXmlSerializer serializer)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Process", "http://schemas.microsoft.com/analysisservices/2003/engine");
		output.WriteElementString("Type", type.ToString());
		output.WriteStartElement("Object");
		obj.WriteRef(output);
		output.WriteEndElement();
		if (source != null)
		{
			output.WriteStartElement("Bindings");
			output.WriteStartElement("Binding");
			obj.WriteRef(output);
			output.WriteStartElement("Source");
			output.WriteAttributeString("type", "http://www.w3.org/2001/XMLSchema-instance", source.GetType().Name);
			if (!(source is IQueryBinding))
			{
				throw new NotImplementedException();
			}
			output.WriteElementString("DataSourceID", ((IQueryBinding)source).DataSourceID);
			output.WriteElementString("QueryDefinition", ((IQueryBinding)source).QueryDefinition);
			output.WriteEndElement();
			output.WriteEndElement();
			output.WriteEndElement();
		}
		if (errorConfig != null)
		{
			serializer.Serialize(output, errorConfig);
		}
		if (writebackOption != WriteBackTableCreation.UseExisting)
		{
			output.WriteElementString("WriteBackTableCreation", writebackOption.ToString());
		}
		output.WriteEndElement();
	}

	public AnalysisServicesClient()
	{
	}

	public AnalysisServicesClient(StringCollection log)
		: base(log)
	{
	}

	public void Create(IMajorObject parent, IMajorObject obj, ObjectExpansion expansion, ImpactDetailCollection impact, bool allowOverwrite, XmlaWarningCollection warnings, JaXmlSerializer serializer)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteCreate(writer, parent, obj, expansion, allowOverwrite, serializer);
			WriteEndCommand(null != impact, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		CopyXmlaWarnings(SendExecuteAndReadResponse(impact, expectEmptyResults: true, throwIfError: true), warnings);
	}

	internal void WriteCreate(IMajorObject obj, ObjectExpansion expansion, bool allowOverwrite, JaXmlSerializer serializer)
	{
		WriteCreate(writer, (IMajorObject)obj.Parent, obj, expansion, allowOverwrite, serializer);
	}

	internal void WriteAlter(IMajorObject obj, ObjectExpansion expansion, bool allowCreate, JaXmlSerializer serializer)
	{
		WriteAlter(writer, obj, expansion, allowCreate, serializer);
	}

	public void Alter(IMajorObject obj, ObjectExpansion expansion, ImpactDetailCollection impact, bool allowCreate, XmlaWarningCollection warnings, JaXmlSerializer serializer)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteAlter(writer, obj, expansion, allowCreate, serializer);
			WriteEndCommand(null != impact, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		CopyXmlaWarnings(SendExecuteAndReadResponse(impact, expectEmptyResults: true, throwIfError: true), warnings);
	}

	public void Alter(IMajorObject[] objects, ImpactDetailCollection impact, bool transactional, JaXmlSerializer serializer)
	{
		CheckConnection();
		if (objects == null)
		{
			throw new ArgumentNullException("objects");
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteStartBatch(transactional, processAffected: false, skipVolatileObjects: false);
			foreach (IMajorObject obj in objects)
			{
				WriteAlter(writer, obj, ObjectExpansion.Full, allowCreate: true, serializer);
			}
			WriteEndBatch();
			WriteEndCommand(null != impact, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(impact, expectEmptyResults: true, throwIfError: true);
	}

	public void Delete(IMajorObject obj, ImpactDetailCollection impact, bool ignoreFailures)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteDelete(writer, obj, ignoreFailures);
			WriteEndCommand(null != impact, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(impact, expectEmptyResults: true, throwIfError: true);
	}

	public void Process(IMajorObject obj, ProcessType type, IBinding source, ErrorConfiguration errorConfig, WriteBackTableCreation writebackOption, ImpactDetailCollection impact, XmlaWarningCollection warnings, JaXmlSerializer serializer)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteProcess(writer, obj, type, source, errorConfig, writebackOption, serializer);
			WriteEndCommand(null != impact, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		CopyXmlaWarnings(SendExecuteAndReadResponse(impact, expectEmptyResults: true, throwIfError: true), warnings);
	}

	public MajorObject Discover(IMajorObject obj, ObjectExpansion expansion, JaXmlSerializer serializer)
	{
		CheckConnection();
		bool flag = base.CaptureXml;
		base.CaptureXml = false;
		try
		{
			try
			{
				string xmlaFromObjectExpansion = GetXmlaFromObjectExpansion(expansion);
				StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"");
				WriteStartDiscover("DISCOVER_XML_METADATA", null);
				writer.WriteStartElement("Restrictions");
				writer.WriteStartElement("RestrictionList");
				if (!(obj is Server))
				{
					obj.WriteRef(writer);
				}
				writer.WriteElementString("ObjectExpansion", xmlaFromObjectExpansion);
				writer.WriteEndElement();
				writer.WriteEndElement();
				WriteEndDiscover(base.ConnectionInfo.ExtendedProperties);
				EndMessage();
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
			SendMessage(endReceivalIfException: true, readSession: false, readNamespaceCompatibility: false);
			try
			{
				reader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
				reader.ReadStartElement("return");
				reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
				if (reader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
				{
					reader.Skip();
				}
				if (!reader.IsStartElement())
				{
					EndReceival();
					return null;
				}
				reader.ReadStartElement("row");
				if (reader.IsStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset") && reader.IsEmptyElement)
				{
					EndReceival();
					return null;
				}
				reader.ReadStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset");
				XmlaClient.CheckForRowsetError(reader, new XmlaResult(), throwIfError: true);
				try
				{
					obj = (IMajorObject)serializer.DeserializeComponent(null, reader, obj.BaseType);
				}
				catch (XmlSerializationException)
				{
					XmlaClient.CheckForException(reader, new XmlaResult(), throwIfError: true);
					throw;
				}
				XmlaClient.CheckEndElement(reader, "METADATA");
				reader.ReadEndElement();
				reader.ReadEndElement();
				XmlaClient.CheckForException(reader, new XmlaResult(), throwIfError: true);
				if (reader.IsStartElement("Messages", "urn:schemas-microsoft-com:xml-analysis:exception"))
				{
					XmlaClient.ReadXmlaMessages(reader, new XmlaMessageCollection());
				}
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				XmlaClient.CheckEndElement(reader, "Envelope");
				reader.ReadEndElement();
				EndReceival();
				return (MajorObject)obj;
			}
			catch (IOException innerException2)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
			}
			catch (XmlException innerException3)
			{
				EndReceival();
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException3);
			}
			catch
			{
				EndReceival();
				throw;
			}
		}
		finally
		{
			base.CaptureXml = flag;
		}
	}

	protected static string GetXmlaFromObjectExpansion(ObjectExpansion expansion)
	{
		return expansion switch
		{
			ObjectExpansion.Full => "ExpandFull", 
			ObjectExpansion.Partial => "ExpandObject", 
			ObjectExpansion.ObjectProperties => "ObjectProperties", 
			ObjectExpansion.ReferenceOnly => "ReferenceOnly", 
			_ => "ExpandObject", 
		};
	}

	protected virtual void ReadImpact(XmlReader reader, ImpactDetailCollection impacts)
	{
		reader.Skip();
	}

	public DateTime GetLastSchemaUpdate(IMajorObject obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		bool flag = base.CaptureXml;
		base.CaptureXml = false;
		try
		{
			try
			{
				StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"");
				WriteStartDiscover("DISCOVER_XML_METADATA", null);
				writer.WriteStartElement("Restrictions");
				writer.WriteStartElement("RestrictionList");
				if (!(obj is Server))
				{
					obj.WriteRef(writer);
				}
				writer.WriteElementString("ObjectExpansion", "ReferenceOnly");
				writer.WriteEndElement();
				writer.WriteEndElement();
				WriteEndDiscover(base.ConnectionInfo.ExtendedProperties);
				EndMessage();
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
			try
			{
				SendMessage(endReceivalIfException: true, readSession: false, readNamespaceCompatibility: false);
				try
				{
					reader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
					reader.ReadStartElement("return");
					reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
					if (reader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
					{
						reader.Skip();
					}
					reader.MoveToContent();
					if (reader.NodeType == XmlNodeType.EndElement)
					{
						return DateTime.MinValue;
					}
					reader.ReadStartElement("row");
					if (reader.IsStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset") && reader.IsEmptyElement)
					{
						return DateTime.MinValue;
					}
					reader.ReadStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset");
					XmlaClient.CheckForRowsetError(reader, new XmlaResult(), throwIfError: true);
					reader.ReadStartElement();
					while (reader.IsStartElement())
					{
						if (reader.IsStartElement("LastSchemaUpdate"))
						{
							return XmlConvert.ToDateTime(reader.ReadElementString(), XmlDateTimeSerializationMode.Utc).ToLocalTime();
						}
						reader.Skip();
					}
					return DateTime.MinValue;
				}
				finally
				{
					EndReceival();
				}
			}
			catch (XmlException innerException2)
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
			}
			catch (IOException innerException3)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
			}
		}
		finally
		{
			base.CaptureXml = flag;
		}
	}

	internal void RefreshStateAndLastProcessed(ProcessableMajorObject obj)
	{
		CheckConnection();
		if (base.CaptureXml)
		{
			return;
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"");
			WriteStartDiscover("DISCOVER_XML_METADATA", null);
			writer.WriteStartElement("Restrictions");
			writer.WriteStartElement("RestrictionList");
			((IMajorObject)obj).WriteRef(writer);
			writer.WriteElementString("ObjectExpansion", "ReferenceOnly");
			writer.WriteEndElement();
			writer.WriteEndElement();
			WriteEndDiscover(base.ConnectionInfo.ExtendedProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		try
		{
			SendMessage(endReceivalIfException: true, readSession: false, readNamespaceCompatibility: false);
			try
			{
				reader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
				reader.ReadStartElement("return");
				reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
				if (reader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
				{
					reader.Skip();
				}
				reader.ReadStartElement("row");
				if (reader.IsStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset") && reader.IsEmptyElement)
				{
					throw new AmoException(SR.ObjectDoesNotExistOrYouDontHaveReadPermissions);
				}
				reader.ReadStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset");
				XmlaClient.CheckForRowsetError(reader, new XmlaResult(), throwIfError: true);
				reader.ReadStartElement();
				while (reader.IsStartElement())
				{
					if (reader.IsStartElement("State"))
					{
						obj.State = (AnalysisState)Enum.Parse(typeof(AnalysisState), reader.ReadElementString());
					}
					else if (reader.IsStartElement("LastProcessed"))
					{
						obj.LastProcessed = XmlConvert.ToDateTime(reader.ReadElementString(), XmlDateTimeSerializationMode.Utc).ToLocalTime();
					}
					else
					{
						reader.Skip();
					}
				}
			}
			finally
			{
				EndReceival();
			}
		}
		catch (XmlException innerException2)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
		}
		catch (IOException innerException3)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
		}
	}

	public void Backup(Database database, string file, bool allowOverwrite, bool backupRemotePartitions, ICollection locations, bool applyCompression, string password)
	{
		CheckConnection();
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Backup", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteStartElement("Object");
			((IMajorObject)database).WriteRef(writer);
			writer.WriteEndElement();
			writer.WriteElementString("File", file);
			if (allowOverwrite)
			{
				writer.WriteElementString("AllowOverwrite", XmlConvert.ToString(allowOverwrite));
			}
			if (backupRemotePartitions)
			{
				writer.WriteElementString("BackupRemotePartitions", XmlConvert.ToString(backupRemotePartitions));
			}
			if (locations != null && locations.Count > 0)
			{
				writer.WriteStartElement("Locations");
				foreach (BackupLocation location in locations)
				{
					writer.WriteStartElement("Location");
					if (location.File != null)
					{
						writer.WriteElementString("File", location.File);
					}
					if (location.DataSourceID != null)
					{
						writer.WriteElementString("DataSourceID", location.DataSourceID);
					}
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (!applyCompression)
			{
				writer.WriteElementString("ApplyCompression", XmlConvert.ToString(applyCompression));
			}
			if (password != null)
			{
				writer.WriteElementString("Password", password);
			}
			writer.WriteEndElement();
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(null, expectEmptyResults: true, throwIfError: true);
	}

	internal void Restore(string file, string databaseName, bool allowOverwrite, ICollection locations, RestoreSecurity security, string password, string dbStorageLocation, ReadWriteMode readWriteMode)
	{
		CheckConnection();
		databaseName = Utils.Trim(databaseName);
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Restore", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteElementString("File", file);
			if (databaseName != null)
			{
				writer.WriteElementString("DatabaseName", databaseName);
			}
			if (allowOverwrite)
			{
				writer.WriteElementString("AllowOverwrite", XmlConvert.ToString(allowOverwrite));
			}
			if (readWriteMode != ReadWriteMode.ReadWrite)
			{
				writer.WriteElementString("ReadWriteMode", "http://schemas.microsoft.com/analysisservices/2008/engine/100", readWriteMode.ToString());
			}
			if (locations != null && locations.Count > 0)
			{
				writer.WriteStartElement("Locations");
				foreach (RestoreLocation location in locations)
				{
					writer.WriteStartElement("Location");
					if (location.File != null)
					{
						writer.WriteElementString("File", location.File);
					}
					if (location.DataSourceID != null)
					{
						writer.WriteElementString("DataSourceID", location.DataSourceID);
					}
					if (location.DataSourceType != RestoreDataSourceType.Remote)
					{
						writer.WriteElementString("DataSourceType", location.DataSourceType.ToString());
					}
					if (location.ConnectionString != null)
					{
						writer.WriteElementString("ConnectionString", location.ConnectionString);
					}
					if (location.Folders.Count > 0)
					{
						writer.WriteStartElement("Folders");
						foreach (RestoreFolder item in (IEnumerable)location.Folders)
						{
							writer.WriteStartElement("Folder");
							if (item.Original != null)
							{
								writer.WriteElementString("Original", item.Original);
							}
							if (item.New != null)
							{
								writer.WriteElementString("New", item.New);
							}
							writer.WriteEndElement();
						}
						writer.WriteEndElement();
					}
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (security != RestoreSecurity.CopyAll)
			{
				writer.WriteElementString("Security", security.ToString());
			}
			if (password != null)
			{
				writer.WriteElementString("Password", password);
			}
			if (!string.IsNullOrEmpty(dbStorageLocation))
			{
				writer.WriteElementString("DbStorageLocation", "http://schemas.microsoft.com/analysisservices/2008/engine/100/100", dbStorageLocation);
			}
			writer.WriteEndElement();
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(null, expectEmptyResults: true, throwIfError: true);
	}

	internal void Attach(string folder, ReadWriteMode readWriteMode, string password)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Attach", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteElementString("Folder", folder);
			writer.WriteElementString("ReadWriteMode", "http://schemas.microsoft.com/analysisservices/2008/engine/100", readWriteMode.ToString());
			if (!string.IsNullOrEmpty(password))
			{
				writer.WriteElementString("Password", password);
			}
			writer.WriteEndElement();
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(null, expectEmptyResults: true, throwIfError: true);
	}

	internal void Detach(Database db, string password)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Detach", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteStartElement("Object");
			((IMajorObject)db).WriteRef(writer);
			writer.WriteEndElement();
			if (!string.IsNullOrEmpty(password))
			{
				writer.WriteElementString("Password", password);
			}
			writer.WriteEndElement();
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(null, expectEmptyResults: true, throwIfError: true);
	}

	internal void BeginTransaction()
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteElementString("BeginTransaction", "http://schemas.microsoft.com/analysisservices/2003/engine", string.Empty);
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	internal void RollbackTransaction()
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteElementString("RollbackTransaction", "http://schemas.microsoft.com/analysisservices/2003/engine", string.Empty);
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	internal void CommitTransaction()
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteElementString("CommitTransaction", "http://schemas.microsoft.com/analysisservices/2003/engine", string.Empty);
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	public XmlReader Subscribe(string traceId)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Subscribe", "http://schemas.microsoft.com/analysisservices/2003/engine");
			if (traceId != null)
			{
				writer.WriteStartElement("Object");
				writer.WriteElementString("TraceID", traceId);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		try
		{
			if (!captureXml)
			{
				return SendMessage(endReceivalIfException: true, readSession: false, readNamespaceCompatibility: false);
			}
			return null;
		}
		catch (XmlException innerException2)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
		}
		catch (IOException innerException3)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
		}
	}

	internal void RenameTable(string databaseId, string dimensionId, string name, FixUpExpressions fixupExpressions)
	{
		ListDictionary objectReference = CreateTableObjectReference(databaseId, dimensionId, name);
		Rename(objectReference, name, fixupExpressions);
	}

	internal void RenameTableColumn(string databaseId, string dimensionId, string dimensionAttributeId, string name, FixUpExpressions fixupExpressions)
	{
		ListDictionary objectReference = CreateColumnObjectReference(databaseId, dimensionId, dimensionAttributeId, name);
		Rename(objectReference, name, fixupExpressions);
	}

	internal void RenameScriptMeasure(string databaseId, string dimensionId, string scriptMeasureName, string name, FixUpExpressions fixupExpressions)
	{
		ListDictionary objectReference = CreateScriptMeasureObjectReference(databaseId, dimensionId, scriptMeasureName, name);
		Rename(objectReference, name, fixupExpressions);
	}

	internal static void WriteRenameTable(XmlWriter output, string databaseId, string dimensionId, string name, FixUpExpressions fixupExpressions)
	{
		ListDictionary objectReference = CreateTableObjectReference(databaseId, dimensionId, name);
		WriteRename(output, objectReference, name, fixupExpressions);
	}

	internal static void WriteRenameTableColumn(XmlWriter output, string databaseId, string dimensionId, string dimensionAttributeId, string name, FixUpExpressions fixupExpressions)
	{
		ListDictionary objectReference = CreateColumnObjectReference(databaseId, dimensionId, dimensionAttributeId, name);
		WriteRename(output, objectReference, name, fixupExpressions);
	}

	internal static void WriteRenameScriptMeasure(XmlWriter output, string databaseId, string dimensionId, string measureName, string name, FixUpExpressions fixupExpressions)
	{
		ListDictionary objectReference = CreateScriptMeasureObjectReference(databaseId, dimensionId, measureName, name);
		WriteRename(output, objectReference, name, fixupExpressions);
	}

	private static ListDictionary CreateTableObjectReference(string databaseId, string dimensionId, string name)
	{
		if (string.IsNullOrEmpty(databaseId))
		{
			throw new ArgumentException("databaseId");
		}
		if (string.IsNullOrEmpty(dimensionId))
		{
			throw new ArgumentException("dimensionId");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name");
		}
		ListDictionary listDictionary = new ListDictionary();
		listDictionary.Add("DatabaseID", databaseId);
		listDictionary.Add("TableID", dimensionId);
		return listDictionary;
	}

	private static ListDictionary CreateColumnObjectReference(string databaseId, string dimensionId, string dimensionAttributeId, string name)
	{
		if (string.IsNullOrEmpty(databaseId))
		{
			throw new ArgumentException("databaseId");
		}
		if (string.IsNullOrEmpty(dimensionId))
		{
			throw new ArgumentException("dimensionId");
		}
		if (string.IsNullOrEmpty(dimensionAttributeId))
		{
			throw new ArgumentException("dimensionAttributeId");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name");
		}
		ListDictionary listDictionary = new ListDictionary();
		listDictionary.Add("DatabaseID", databaseId);
		listDictionary.Add("TableID", dimensionId);
		listDictionary.Add("ColumnID", dimensionAttributeId);
		return listDictionary;
	}

	private static ListDictionary CreateScriptMeasureObjectReference(string databaseId, string dimensionId, string scriptMeasureName, string name)
	{
		if (string.IsNullOrEmpty(databaseId))
		{
			throw new ArgumentException("databaseId");
		}
		if (string.IsNullOrEmpty(dimensionId))
		{
			throw new ArgumentException("dimensionId");
		}
		if (string.IsNullOrEmpty(scriptMeasureName))
		{
			throw new ArgumentException("scriptMeasureName");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name");
		}
		ListDictionary listDictionary = new ListDictionary();
		listDictionary.Add("DatabaseID", databaseId);
		listDictionary.Add("TableID", dimensionId);
		listDictionary.Add("ScriptMeasureName", scriptMeasureName);
		return listDictionary;
	}

	private void Rename(IDictionary objectReference, string newName, FixUpExpressions fixupExpressions)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteRename(writer, objectReference, newName, fixupExpressions);
			WriteEndCommand(analyzeImpact: false, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: true, throwIfError: true);
	}

	private static void WriteRename(XmlWriter output, IDictionary objectReference, string name, FixUpExpressions fixupExpressions)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (objectReference == null)
		{
			throw new ArgumentNullException("objectReference");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name");
		}
		output.WriteStartElement("Rename", "http://schemas.microsoft.com/analysisservices/2003/engine");
		switch (fixupExpressions)
		{
		case FixUpExpressions.Enabled:
			output.WriteAttributeString("FixUpExpressions", XmlConvert.ToString(value: true));
			break;
		case FixUpExpressions.Disabled:
			output.WriteAttributeString("FixUpExpressions", XmlConvert.ToString(value: false));
			break;
		}
		output.WriteStartElement("ObjectReference");
		foreach (DictionaryEntry item in objectReference)
		{
			output.WriteStartElement(item.Key.ToString());
			output.WriteString(item.Value.ToString());
			output.WriteEndElement();
		}
		output.WriteEndElement();
		output.WriteStartElement("Name");
		output.WriteString(name);
		output.WriteEndElement();
		output.WriteEndElement();
	}

	internal void Synchronize(string databaseID, string connectionString, SynchronizeSecurity synchronizeSecurity, bool applyCompression)
	{
		CheckConnection();
		databaseID = Utils.Trim(databaseID);
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Synchronize", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteStartElement("Source");
			writer.WriteElementString("ConnectionString", connectionString);
			writer.WriteStartElement("Object");
			writer.WriteElementString("DatabaseID", databaseID);
			writer.WriteEndElement();
			writer.WriteEndElement();
			if (synchronizeSecurity != SynchronizeSecurity.CopyAll)
			{
				writer.WriteElementString("SynchronizeSecurity", synchronizeSecurity.ToString());
			}
			if (applyCompression)
			{
				writer.WriteElementString("ApplyCompression", XmlConvert.ToString(applyCompression));
			}
			writer.WriteEndElement();
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(null, expectEmptyResults: true, throwIfError: true);
	}

	internal XmlaResultCollection Execute(string command)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteCommandText(command);
			WriteEndCommand(base.IsConnected ? base.ConnectionInfo.ExtendedProperties : null, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		return SendExecuteAndReadResponse(skipResults: false, throwIfError: false);
	}

	internal XmlaResultCollection Execute(StringCollection commands, bool transactional, bool parallel, bool processAffected, bool skipVolatileObjects)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteStartBatch(transactional, processAffected, skipVolatileObjects);
			if (parallel)
			{
				writer.WriteStartElement("Parallel", "http://schemas.microsoft.com/analysisservices/2003/engine");
			}
			int i = 0;
			for (int count = commands.Count; i < count; i++)
			{
				WriteCommandText(commands[i]);
			}
			if (parallel)
			{
				writer.WriteEndElement();
			}
			WriteEndBatch();
			WriteEndCommand(analyzeImpact: false, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		return SendExecuteAndReadResponse(skipResults: false, throwIfError: false);
	}

	public XmlaResultCollection Execute(string command, ImpactDetailCollection impactResult)
	{
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteCommandText(command);
			WriteEndCommand(null != impactResult, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		return SendExecuteAndReadResponse(impactResult, expectEmptyResults: false, throwIfError: false);
	}

	internal void CopyXmlaWarnings(XmlaResultCollection xmlaResults, XmlaWarningCollection xmlaWarnings)
	{
		if (xmlaResults == null || xmlaWarnings == null)
		{
			return;
		}
		foreach (XmlaResult item in (IEnumerable)xmlaResults)
		{
			foreach (XmlaMessage item2 in (IEnumerable)item.Messages)
			{
				if (item2 is XmlaWarning)
				{
					xmlaWarnings.Add((XmlaWarning)item2);
				}
			}
		}
	}

	internal XmlaResultCollection SendExecuteAndReadResponse(ImpactDetailCollection impacts, bool expectEmptyResults, bool throwIfError)
	{
		XmlaResultCollection xmlaResultCollection = new XmlaResultCollection();
		if (captureXml)
		{
			EndRequest();
			return null;
		}
		if (impacts == null)
		{
			xmlaResultCollection = SendExecuteAndReadResponse(skipResults: true, throwIfError: false);
			if (throwIfError && xmlaResultCollection.ContainsErrors)
			{
				throw new OperationException(xmlaResultCollection);
			}
			return xmlaResultCollection;
		}
		SendMessage(endReceivalIfException: true, readSession: false, readNamespaceCompatibility: false);
		XmlaResult xmlaResult = new XmlaResult();
		xmlaResultCollection.Add(xmlaResult);
		try
		{
			if (!XmlaClient.CheckForError(reader, xmlaResult, throwIfError: false))
			{
				reader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
				if (reader.IsStartElement("return") || reader.IsStartElement("return", "urn:schemas-microsoft-com:xml-analysis"))
				{
					if (reader.IsStartElement("return"))
					{
						reader.ReadStartElement("return");
					}
					else
					{
						reader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
					}
					if (reader.IsStartElement("results"))
					{
						if (reader.IsEmptyElement)
						{
							reader.Skip();
						}
						else
						{
							reader.ReadStartElement("results");
							while (reader.IsStartElement())
							{
								if (reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty"))
								{
									if (reader.IsEmptyElement)
									{
										reader.Skip();
										continue;
									}
									reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty");
									XmlaClient.CheckForError(reader, xmlaResult, throwIfError: false);
									reader.ReadEndElement();
								}
								else if (!XmlaClient.CheckForError(reader, xmlaResult, throwIfError: false))
								{
									ReadImpact(reader, impacts);
								}
							}
							XmlaClient.CheckEndElement(reader, "results");
							reader.ReadEndElement();
						}
					}
					else
					{
						ReadImpact(reader, impacts);
					}
					XmlaClient.CheckEndElement(reader, "return");
					reader.ReadEndElement();
				}
				XmlaClient.CheckEndElement(reader, "ExecuteResponse");
				reader.ReadEndElement();
			}
			XmlaClient.CheckEndElement(reader, "Body");
			reader.ReadEndElement();
			XmlaClient.CheckEndElement(reader, "Envelope");
			reader.ReadEndElement();
			EndReceival();
		}
		catch (XmlException innerException)
		{
			EndReceival();
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch
		{
			CloseAll();
			throw;
		}
		if (throwIfError && xmlaResultCollection.ContainsErrors)
		{
			throw new OperationException(xmlaResultCollection);
		}
		return xmlaResultCollection;
	}

	internal XmlaResultCollection SendMessageSkipResults()
	{
		return SendExecuteAndReadResponse(skipResults: true, throwIfError: false);
	}

	internal void WriteEndCommand(bool analyzeImpact, IDictionary commandProperties)
	{
		CheckConnection();
		try
		{
			if (captureXml)
			{
				return;
			}
			if (!analyzeImpact)
			{
				WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
				return;
			}
			if (commandProperties == null)
			{
				commandProperties = new ListDictionary();
			}
			commandProperties.Add("ImpactAnalysis", 1);
			WriteEndCommand(base.ConnectionInfo.ExtendedProperties, commandProperties, null);
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	internal XmlReader SendRequest(string action, Stream requestStream)
	{
		if (requestStream == null)
		{
			throw new ArgumentNullException("requestStream");
		}
		if (!requestStream.CanRead)
		{
			throw new ArgumentException(XmlaSR.XmlaClient_SendRequest_RequestStreamCannotBeRead);
		}
		StartRequest(action);
		try
		{
			char[] buffer = new char[4096];
			StreamReader streamReader = new StreamReader(requestStream, detectEncodingFromByteOrderMarks: true);
			int count;
			while ((count = streamReader.Read(buffer, 0, 4096)) > 0)
			{
				writer.WriteRaw(buffer, 0, count);
			}
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		return EndRequest();
	}

	internal XmlReader SendRequest(string action, TextReader request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		StartRequest(action);
		try
		{
			char[] buffer = new char[4096];
			int count;
			while ((count = request.Read(buffer, 0, 4096)) > 0)
			{
				writer.WriteRaw(buffer, 0, count);
			}
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		return EndRequest();
	}
}
