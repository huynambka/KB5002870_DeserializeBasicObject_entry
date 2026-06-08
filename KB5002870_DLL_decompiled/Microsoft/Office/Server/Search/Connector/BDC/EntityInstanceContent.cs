using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class EntityInstanceContent : IDocumentContent
{
	private const string DocAclMetaPropsetGuid = "{2EDEBA9A-0FA8-4020-8A8B-30C3CDF34CCD}";

	private string culture;

	private List<IField> fields;

	private List<IStreamableField> streamableFields;

	private List<IText> inlineText;

	private List<IAttachment> inlineAttachments;

	private List<IAttachment> onDemandAttachments;

	private string title = string.Empty;

	private Uri displayUri;

	private DateTime? lastModifiedTimeStamp;

	private byte[] securityDescriptor;

	private bool usesPluggableAuthentication;

	private long? deletedCount;

	private Dictionary<string, object> excludedCrawledProperties;

	private string author;

	private string docaclmetaValue;

	private string docaclmetaFieldName;

	private ChangeLogCrawlRole changeLogCrawlRole;

	private IEntityInstance entityInstance;

	private INamingContainer namingContainer;

	internal long? DeletedCount => deletedCount;

	internal byte[] SecurityDescriptor => securityDescriptor;

	internal bool UsesPluggableAuthentication => usesPluggableAuthentication;

	internal DateTime? LastModifiedTime => lastModifiedTimeStamp;

	internal string Title => title;

	internal Uri DisplayUri => displayUri;

	internal string Author => author;

	public ChangeLogCrawlRole ChangeLogCrawlRole => changeLogCrawlRole;

	public IList<IField> Fields => fields;

	public IList<IStreamableField> StreamableFields => streamableFields;

	public IList<IText> InlineText => inlineText;

	public IList<IAttachment> InlineAttachments => inlineAttachments;

	public IList<IAttachment> OnDemandAttachments
	{
		get
		{
			InitializeAssociatedEntitiesAsAttachments();
			return onDemandAttachments;
		}
	}

	internal EntityInstanceContent(IEntityInstance entityInstance, IMethodInstance methodInstance, INamingContainer namingContainer)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		Util.EnsureNotNull("entityInstance", entityInstance);
		Util.EnsureNotNull("methodInstance", methodInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		this.entityInstance = entityInstance;
		this.namingContainer = namingContainer;
		excludedCrawledProperties = new Dictionary<string, object>();
		ULS.SendTraceTag(1698051193u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "Getting the contents of entity instance with ID " + entityInstance.GetIdentity());
		if ((int)methodInstance.MethodInstanceType == 2 || ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)methodInstance).GetProperties()).ContainsKey("UseClientCachingForSearch"))
		{
			string stringProperty = Util.GetStringProperty("Title", (IMetadataObject)(object)entityInstance.Entity);
			if (stringProperty != null)
			{
				title = Util.GetStringField(stringProperty, entityInstance, methodInstance);
				excludedCrawledProperties[stringProperty] = title;
			}
		}
		changeLogCrawlRole = ChangeLogCrawlRole.None;
		string stringProperty2 = Util.GetStringProperty("ChangeLogCrawlRole", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(stringProperty2))
		{
			changeLogCrawlRole = (ChangeLogCrawlRole)Util.GetPrimitiveField<int>(stringProperty2, entityInstance, methodInstance);
			excludedCrawledProperties[stringProperty2] = changeLogCrawlRole;
		}
		usesPluggableAuthentication = false;
		string stringProperty3 = Util.GetStringProperty("UsesPluggableAuthentication", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(stringProperty3))
		{
			usesPluggableAuthentication = Util.GetPrimitiveField<bool>(stringProperty3, entityInstance, methodInstance);
			excludedCrawledProperties[stringProperty3] = usesPluggableAuthentication;
		}
		string stringProperty4 = Util.GetStringProperty("WindowsSecurityDescriptorField", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(stringProperty4))
		{
			securityDescriptor = ((IFieldValueDictionary)entityInstance)[stringProperty4] as byte[];
			excludedCrawledProperties[stringProperty4] = securityDescriptor;
		}
		docaclmetaFieldName = Util.GetStringProperty("DocaclmetaField", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(docaclmetaFieldName))
		{
			docaclmetaValue = ((IFieldValueDictionary)entityInstance)[docaclmetaFieldName] as string;
			excludedCrawledProperties[docaclmetaFieldName] = docaclmetaValue;
		}
		string stringProperty5 = Util.GetStringProperty("CultureField", (IMetadataObject)(object)methodInstance);
		if (!string.IsNullOrEmpty(stringProperty5))
		{
			culture = Util.GetStringField(stringProperty5, entityInstance, methodInstance);
			excludedCrawledProperties[stringProperty5] = culture;
		}
		string stringProperty6 = Util.GetStringProperty("AuthorField", (IMetadataObject)(object)methodInstance);
		if (stringProperty6 != null)
		{
			author = Util.GetStringField(stringProperty6, entityInstance, methodInstance);
			excludedCrawledProperties[stringProperty6] = author;
		}
		string stringProperty7 = Util.GetStringProperty("LastModifiedTimeStampField", (IMetadataObject)(object)methodInstance);
		if (stringProperty7 != null)
		{
			lastModifiedTimeStamp = Util.GetPrimitiveField<DateTime>(stringProperty7, entityInstance, methodInstance);
			excludedCrawledProperties[stringProperty7] = lastModifiedTimeStamp;
		}
		string stringProperty8 = Util.GetStringProperty("DisplayUriField", (IMetadataObject)(object)methodInstance);
		string text = null;
		if (stringProperty8 != null)
		{
			text = Util.GetStringField(stringProperty8, entityInstance, methodInstance);
			excludedCrawledProperties[stringProperty8] = text;
		}
		displayUri = namingContainer.GetDisplayUri(entityInstance, text);
		string stringProperty9 = Util.GetStringProperty("DeletedCountField", (IMetadataObject)(object)methodInstance);
		if (stringProperty9 != null)
		{
			deletedCount = Util.GetPrimitiveField<long>(stringProperty9, entityInstance, methodInstance);
			excludedCrawledProperties[stringProperty9] = deletedCount;
		}
		InitializeInlineContent(entityInstance, namingContainer);
		InitializeStreamableFields(entityInstance);
	}

	internal EntityInstanceContent(Identity entityInstanceId, IEntity entity, ILobSystemInstance lobSystemInstance, SerializedEntityInstance serializedInstance, INamingContainer namingContainer)
	{
		Util.EnsureNotNull("serializedInstance", serializedInstance);
		Util.EnsureNotNull("lobSystemInstance", lobSystemInstance);
		Util.EnsureNotNull("namingContainer", namingContainer);
		Util.EnsureNotNull("entity", entity);
		IMethodInstance stereoType = Util.GetStereoType(entity, (MethodInstanceType)2, throwIfNotFound: true);
		entityInstance = entity.FindSpecific(entityInstanceId, ((IMetadataStruct)stereoType).Name, lobSystemInstance, false);
		this.namingContainer = namingContainer;
		inlineText = new List<IText>();
		fields = new List<IField>();
		inlineAttachments = new List<IAttachment>();
		if (serializedInstance.Fields != null)
		{
			SerializedField[] array = serializedInstance.Fields;
			foreach (SerializedField item in array)
			{
				fields.Add(item);
			}
		}
		if (serializedInstance.InlineText != null)
		{
			SerializedText[] array2 = serializedInstance.InlineText;
			foreach (SerializedText item2 in array2)
			{
				inlineText.Add(item2);
			}
		}
		if (serializedInstance.Attachments != null)
		{
			SerializedAttachment[] attachments = serializedInstance.Attachments;
			foreach (SerializedAttachment attachment in attachments)
			{
				inlineAttachments.Add(new InlineEntityAttachment(attachment, lobSystemInstance, namingContainer));
			}
		}
		if (serializedInstance.LastModifiedTimeSpecified)
		{
			lastModifiedTimeStamp = serializedInstance.LastModifiedTime;
		}
		if (serializedInstance.DeletedCountSpecified)
		{
			deletedCount = serializedInstance.DeletedCount;
		}
		if (!string.IsNullOrEmpty(serializedInstance.DisplayUri))
		{
			displayUri = new Uri(serializedInstance.DisplayUri);
		}
		title = serializedInstance.Title;
		author = serializedInstance.Author;
		changeLogCrawlRole = serializedInstance.ChangeLogCrawlRole;
		streamableFields = new List<IStreamableField>();
	}

	private void InitializeAssociatedEntitiesAsAttachments()
	{
		onDemandAttachments = new List<IAttachment>();
		IEntity entity = entityInstance.Entity;
		foreach (KeyValuePair<string, IAssociation> item in (IEnumerable<KeyValuePair<string, IAssociation>>)entity.GetSourceAssociations())
		{
			IAssociation value = item.Value;
			if (!value.IsBound)
			{
				continue;
			}
			IEntity destination = value.GetDestination();
			if (!Util.HasProperty("AttachmentAccessor", (IMetadataObject)(object)value))
			{
				continue;
			}
			IEntityInstanceEnumerator val = null;
			try
			{
				val = entityInstance.GetAssociatedInstances(value, ((IMethodInstance)value).GetFilters());
				while (((IEnumerator)val).MoveNext())
				{
					IEntityInstance current = ((IEnumerator<IEntityInstance>)val).Current;
					if (Util.HasProperty("DirectoryLink", (IMetadataObject)(object)value))
					{
						onDemandAttachments.Add(new InlineEntityAttachment(current, (IMethodInstance)(object)value, destination, current.LobSystemInstance, namingContainer));
					}
					else
					{
						onDemandAttachments.Add(new InlineEntityAttachment(current.GetIdentity(), destination, current.LobSystemInstance, namingContainer));
					}
				}
			}
			finally
			{
				if (val != null)
				{
					((ICloseable)val).Close();
				}
			}
		}
	}

	internal void InitializeStreamableFields(IEntityInstance entityInstance)
	{
		streamableFields = new List<IStreamableField>();
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)entityInstance.Entity).GetMethodInstances((MethodInstanceType)16);
		foreach (IStreamableFieldDescriptor item in (IEnumerable<IStreamableFieldDescriptor>)((IInstance)entityInstance).GetStreamableFields())
		{
			IMethodInstance metadataObject = ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances)[item.StreamAccessorName];
			string extension = null;
			string contentType = null;
			string stringProperty = Util.GetStringProperty("Extension", (IMetadataObject)(object)metadataObject);
			if (!string.IsNullOrEmpty(stringProperty))
			{
				extension = ((IFieldValueDictionary)entityInstance)[stringProperty] as string;
			}
			string stringProperty2 = Util.GetStringProperty("ContentType", (IMetadataObject)(object)metadataObject);
			if (!string.IsNullOrEmpty(stringProperty2))
			{
				contentType = ((IFieldValueDictionary)entityInstance)[stringProperty2] as string;
			}
			streamableFields.Add(new StreamableField(entityInstance, item, extension, contentType));
		}
	}

	private void InitializeInlineContent(IEntityInstance entityInstance, INamingContainer namingContainer)
	{
		fields = new List<IField>();
		inlineText = new List<IText>();
		inlineAttachments = new List<IAttachment>();
		ITypeDescriptor typeDescriptor = ((IInstance)entityInstance).TypeDescriptor;
		ProcessTypeDescriptor(((IMetadataStruct)typeDescriptor).Name, typeDescriptor, ((IInstance)entityInstance).AdapterObject, entityInstance.LobSystemInstance, namingContainer, entityInstance);
		fields.Add(new Field("EntityName", ((IMetadataStruct)entityInstance.Entity).Name, culture));
		fields.Add(new Field("EntityNamespace", ((IDataClass)entityInstance.Entity).Namespace, culture));
		if (!string.IsNullOrEmpty(docaclmetaValue))
		{
			CrawledProperty item = new CrawledProperty(propertySet: new Guid("{2EDEBA9A-0FA8-4020-8A8B-30C3CDF34CCD}"), name: "docaclmeta", value: docaclmetaValue, lcid: null);
			fields.Add(item);
		}
	}

	private void ProcessTypeDescriptor(string rootPath, ITypeDescriptor rootTypeDescriptor, object rootValue, ILobSystemInstance lobSystemInstance, INamingContainer namingContainer, IEntityInstance entityInstance)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)rootTypeDescriptor).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("SuppressCrawl"))
		{
			return;
		}
		IParameter parameter = rootTypeDescriptor.GetParameter();
		ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("RendererDefinition"))
		{
			fields.Add(new Field(rootPath, entityInstance.GetFormatted(rootPath)));
		}
		else
		{
			if (Util.IsPrimitive(rootTypeDescriptor) || rootValue == null)
			{
				return;
			}
			if (rootTypeDescriptor.IsCollection)
			{
				ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0];
				if (Util.IsPrimitive(val))
				{
					fields.Add(new Field(rootPath, rootValue, culture));
					return;
				}
				int collectionSize = parameter.TypeReflector.GetCollectionSize(rootTypeDescriptor, rootValue);
				for (int i = 0; i < collectionSize; i++)
				{
					string rootPath2 = Util.ComputePath(rootPath, i);
					object rootValue2 = parameter.TypeReflector.Get(val, rootTypeDescriptor, rootValue, i);
					ProcessTypeDescriptor(rootPath2, ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0], rootValue2, lobSystemInstance, namingContainer, entityInstance);
				}
				return;
			}
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Property"))
			{
				fields.Add(new CrawledProperty(rootTypeDescriptor, rootValue));
				return;
			}
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Text"))
			{
				inlineText.Add(new InlineText(rootTypeDescriptor, rootValue));
				return;
			}
			if (!((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("EntityName") || !((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("EntityNamespace"))
			{
				foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
				{
					string text = Util.ComputePath(rootPath, ((IMetadataStruct)item).Name);
					object obj = parameter.TypeReflector.Get(item, rootTypeDescriptor, rootValue);
					if (obj != null)
					{
						if (Util.IsPrimitive(item) && !excludedCrawledProperties.ContainsKey(text))
						{
							if (!((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)item).GetProperties()).ContainsKey("SuppressCrawl"))
							{
								fields.Add(new Field(text, obj, culture));
							}
						}
						else
						{
							ProcessTypeDescriptor(text, item, obj, lobSystemInstance, namingContainer, entityInstance);
						}
					}
				}
				return;
			}
			string stringProperty = Util.GetStringProperty("EntityName", (IMetadataObject)(object)rootTypeDescriptor);
			string stringProperty2 = Util.GetStringProperty("EntityNamespace", (IMetadataObject)(object)rootTypeDescriptor);
			INamespacedEntityDictionaryDictionary entities = lobSystemInstance.GetEntities();
			if (((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)entities).ContainsKey(stringProperty2))
			{
				INamedEntityDictionary val2 = ((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)entities)[stringProperty2];
				if (((IReadOnlyDictionary<string, IEntity>)(object)val2).ContainsKey(stringProperty))
				{
					IEntity attachmentEntity = ((IReadOnlyDictionary<string, IEntity>)(object)val2)[stringProperty];
					inlineAttachments.Add(new InlineEntityAttachment(rootTypeDescriptor, rootValue, attachmentEntity, lobSystemInstance, namingContainer));
				}
			}
		}
	}
}
