using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Comments;

namespace Microsoft.SharePoint.Deployment;

internal class ObjectSerializer
{
	private StreamingContext m_context;

	private IFormatter m_formatter;

	public DeploymentStreamingContext DeploymentContext => (DeploymentStreamingContext)m_context.Context;

	public IFormatter Formatter => m_formatter;

	private ObjectSerializer()
	{
	}

	public ObjectSerializer(DeploymentStreamingContext deploymentContext)
	{
		m_context = new StreamingContext(StreamingContextStates.File, deploymentContext);
		SurrogateSelector surrogateSelector = new SurrogateSelector();
		AddSerializationSurrogates(surrogateSelector, m_context);
		m_formatter = new XmlFormatter(surrogateSelector, m_context);
	}

	public void Serialize(DeploymentObject deployObject, Stream serializationStream)
	{
		m_formatter.Serialize(serializationStream, deployObject);
	}

	public DeploymentObject Deserialize(Stream serializationStream)
	{
		((ImportStreamingContext)m_formatter.Context.Context).XmlReader = ((ImportStreamingContext)DeploymentContext).XmlReader;
		return (DeploymentObject)m_formatter.Deserialize(serializationStream);
	}

	private void AddSerializationSurrogates(SurrogateSelector selector, StreamingContext context)
	{
		selector.AddSurrogate(typeof(SPSite), context, new SiteSerializer());
		selector.AddSurrogate(typeof(SPWeb), context, new WebSerializer());
		ISerializationSurrogate surrogate = new SecurityObjectSerializer();
		selector.AddSurrogate(typeof(DeploymentUsers), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentUserX), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentGroups), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentGroupX), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentRoles), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentRoleX), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentRoleAssignments), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentRoleAssignmentX), context, surrogate);
		selector.AddSurrogate(typeof(DeploymentWebStructure), context, new WebStructureSerializer());
		selector.AddSurrogate(typeof(SPAttachmentCollection), context, new AttachmentsSerializer());
		ISerializationSurrogate surrogate2 = new ContentTypeSerializer();
		selector.AddSurrogate(typeof(SPContentTypeCollection), context, surrogate2);
		selector.AddSurrogate(typeof(SPContentType), context, surrogate2);
		selector.AddSurrogate(typeof(DeploymentFieldTemplate), context, new FieldTemplateSerializer());
		ISerializationSurrogate surrogate3 = new FieldLinkSerializer();
		selector.AddSurrogate(typeof(SPFieldLinkCollection), context, surrogate3);
		selector.AddSurrogate(typeof(SPFieldLink), context, surrogate3);
		selector.AddSurrogate(typeof(SPFeature), context, new FeatureSerializer());
		selector.AddSurrogate(typeof(SPList), context, new ListSerializer());
		selector.AddSurrogate(typeof(SPDocumentLibrary), context, new DocumentLibrarySerializer());
		selector.AddSurrogate(typeof(SPPictureLibrary), context, new PictureLibrarySerializer());
		ISerializationSurrogate surrogate4 = new DictionarySerializer();
		selector.AddSurrogate(typeof(Hashtable), context, surrogate4);
		selector.AddSurrogate(typeof(DictionaryEntry), context, surrogate4);
		ISerializationSurrogate surrogate5 = new ViewSerializer();
		selector.AddSurrogate(typeof(SPViewCollection), context, surrogate5);
		selector.AddSurrogate(typeof(SPView), context, surrogate5);
		ISerializationSurrogate surrogate6 = new WebPartSerializer();
		selector.AddSurrogate(typeof(DeploymentWebPartCollection), context, surrogate6);
		ISerializationSurrogate surrogate7 = new PersonalizationSerializer();
		selector.AddSurrogate(typeof(SPPersonalizationCollection), context, surrogate7);
		ISerializationSurrogate surrogate8 = new FormSerializer();
		selector.AddSurrogate(typeof(SPFormCollection), context, surrogate8);
		selector.AddSurrogate(typeof(SPForm), context, surrogate8);
		selector.AddSurrogate(typeof(SPFolder), context, new FolderSerializer());
		selector.AddSurrogate(typeof(SPFile), context, new FileSerializer());
		selector.AddSurrogate(typeof(SPFileVersionCollection), context, new FileVersionSerializer());
		selector.AddSurrogate(typeof(SPFileVersionEventCollection), context, new FileVersionEventSerializer());
		selector.AddSurrogate(typeof(SPListItem), context, new ListItemSerializer());
		selector.AddSurrogate(typeof(SPListItemVersionCollection), context, new ListItemVersionSerializer());
		selector.AddSurrogate(typeof(ListItemFieldCollection), context, new ListItemFieldCollection());
		selector.AddSurrogate(typeof(SPLinkCollection), context, new LinkSerializer());
		ISerializationSurrogate surrogate9 = new EventReceiverSerializer();
		selector.AddSurrogate(typeof(SPEventReceiverDefinitionCollection), context, surrogate9);
		selector.AddSurrogate(typeof(SPEventReceiverDefinition), context, surrogate9);
		selector.AddSurrogate(typeof(SPUserResourceCollection), context, new ResourceSerializer());
		ISerializationSurrogate surrogate10 = new UserSolutionSerializer();
		selector.AddSurrogate(typeof(SPUserSolution), context, surrogate10);
		ISerializationSurrogate surrogate11 = new ListDeletedFields();
		selector.AddSurrogate(typeof(ListDeletedFields), context, surrogate11);
		ISerializationSurrogate surrogate12 = new ListDeletedViews();
		selector.AddSurrogate(typeof(ListDeletedViews), context, surrogate12);
		ISerializationSurrogate surrogate13 = new ListDeletedContentTypes();
		selector.AddSurrogate(typeof(ListDeletedContentTypes), context, surrogate13);
		selector.AddSurrogate(typeof(SPUserCustomActionCollection), context, new UserCustomActionSerializer());
		selector.AddSurrogate(typeof(List<SolutionFileData>), context, new UserSolutionFileSerializer());
		selector.AddSurrogate(typeof(SPAlert), context, new AlertSerializer());
		selector.AddSurrogate(typeof(DeploymentSharedWithObject), context, new SharedWithObjectSerializer());
		selector.AddSurrogate(typeof(DeploymentSharedWithEvent), context, new SharedWithEventSerializer());
		selector.AddSurrogate(typeof(List<DeploymentSharedWithMember>), context, new SharedWithMemberSerializer());
		selector.AddSurrogate(typeof(DeploymentSharedWithMember), context, new SharedWithMemberSerializer());
		selector.AddSurrogate(typeof(SPCommentCollection), context, new ListItemCommentSerializer());
		selector.AddSurrogate(typeof(SPActivityCollection), context, new ListItemActivitySerializer());
	}
}
