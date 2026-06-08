using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Comments;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017BC RID: 6076
	internal class ObjectSerializer
	{
		// Token: 0x0600FCA7 RID: 64679 RVA: 0x00636E8E File Offset: 0x0063508E
		private ObjectSerializer()
		{
		}

		// Token: 0x0600FCA8 RID: 64680 RVA: 0x00636E98 File Offset: 0x00635098
		public ObjectSerializer(DeploymentStreamingContext deploymentContext)
		{
			this.m_context = new StreamingContext(StreamingContextStates.File, deploymentContext);
			SurrogateSelector surrogateSelector = new SurrogateSelector();
			this.AddSerializationSurrogates(surrogateSelector, this.m_context);
			this.m_formatter = new XmlFormatter(surrogateSelector, this.m_context);
		}

		// Token: 0x17004DA8 RID: 19880
		// (get) Token: 0x0600FCA9 RID: 64681 RVA: 0x00636EDD File Offset: 0x006350DD
		public DeploymentStreamingContext DeploymentContext
		{
			get
			{
				return (DeploymentStreamingContext)this.m_context.Context;
			}
		}

		// Token: 0x17004DA9 RID: 19881
		// (get) Token: 0x0600FCAA RID: 64682 RVA: 0x00636EEF File Offset: 0x006350EF
		public IFormatter Formatter
		{
			get
			{
				return this.m_formatter;
			}
		}

		// Token: 0x0600FCAB RID: 64683 RVA: 0x00636EF7 File Offset: 0x006350F7
		public void Serialize(DeploymentObject deployObject, Stream serializationStream)
		{
			this.m_formatter.Serialize(serializationStream, deployObject);
		}

		// Token: 0x0600FCAC RID: 64684 RVA: 0x00636F08 File Offset: 0x00635108
		public DeploymentObject Deserialize(Stream serializationStream)
		{
			((ImportStreamingContext)this.m_formatter.Context.Context).XmlReader = ((ImportStreamingContext)this.DeploymentContext).XmlReader;
			return (DeploymentObject)this.m_formatter.Deserialize(serializationStream);
		}

		// Token: 0x0600FCAD RID: 64685 RVA: 0x00636F54 File Offset: 0x00635154
		private void AddSerializationSurrogates(SurrogateSelector selector, StreamingContext context)
		{
			selector.AddSurrogate(typeof(SPSite), context, new SiteSerializer());
			selector.AddSurrogate(typeof(SPWeb), context, new WebSerializer());
			ISerializationSurrogate serializationSurrogate = new SecurityObjectSerializer();
			selector.AddSurrogate(typeof(DeploymentUsers), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentUserX), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentGroups), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentGroupX), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentRoles), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentRoleX), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentRoleAssignments), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentRoleAssignmentX), context, serializationSurrogate);
			selector.AddSurrogate(typeof(DeploymentWebStructure), context, new WebStructureSerializer());
			selector.AddSurrogate(typeof(SPAttachmentCollection), context, new AttachmentsSerializer());
			ISerializationSurrogate serializationSurrogate2 = new ContentTypeSerializer();
			selector.AddSurrogate(typeof(SPContentTypeCollection), context, serializationSurrogate2);
			selector.AddSurrogate(typeof(SPContentType), context, serializationSurrogate2);
			selector.AddSurrogate(typeof(DeploymentFieldTemplate), context, new FieldTemplateSerializer());
			ISerializationSurrogate serializationSurrogate3 = new FieldLinkSerializer();
			selector.AddSurrogate(typeof(SPFieldLinkCollection), context, serializationSurrogate3);
			selector.AddSurrogate(typeof(SPFieldLink), context, serializationSurrogate3);
			selector.AddSurrogate(typeof(SPFeature), context, new FeatureSerializer());
			selector.AddSurrogate(typeof(SPList), context, new ListSerializer());
			selector.AddSurrogate(typeof(SPDocumentLibrary), context, new DocumentLibrarySerializer());
			selector.AddSurrogate(typeof(SPPictureLibrary), context, new PictureLibrarySerializer());
			ISerializationSurrogate serializationSurrogate4 = new DictionarySerializer();
			selector.AddSurrogate(typeof(Hashtable), context, serializationSurrogate4);
			selector.AddSurrogate(typeof(DictionaryEntry), context, serializationSurrogate4);
			ISerializationSurrogate serializationSurrogate5 = new ViewSerializer();
			selector.AddSurrogate(typeof(SPViewCollection), context, serializationSurrogate5);
			selector.AddSurrogate(typeof(SPView), context, serializationSurrogate5);
			ISerializationSurrogate serializationSurrogate6 = new WebPartSerializer();
			selector.AddSurrogate(typeof(DeploymentWebPartCollection), context, serializationSurrogate6);
			ISerializationSurrogate serializationSurrogate7 = new PersonalizationSerializer();
			selector.AddSurrogate(typeof(SPPersonalizationCollection), context, serializationSurrogate7);
			ISerializationSurrogate serializationSurrogate8 = new FormSerializer();
			selector.AddSurrogate(typeof(SPFormCollection), context, serializationSurrogate8);
			selector.AddSurrogate(typeof(SPForm), context, serializationSurrogate8);
			selector.AddSurrogate(typeof(SPFolder), context, new FolderSerializer());
			selector.AddSurrogate(typeof(SPFile), context, new FileSerializer());
			selector.AddSurrogate(typeof(SPFileVersionCollection), context, new FileVersionSerializer());
			selector.AddSurrogate(typeof(SPFileVersionEventCollection), context, new FileVersionEventSerializer());
			selector.AddSurrogate(typeof(SPListItem), context, new ListItemSerializer());
			selector.AddSurrogate(typeof(SPListItemVersionCollection), context, new ListItemVersionSerializer());
			selector.AddSurrogate(typeof(ListItemFieldCollection), context, new ListItemFieldCollection());
			selector.AddSurrogate(typeof(SPLinkCollection), context, new LinkSerializer());
			ISerializationSurrogate serializationSurrogate9 = new EventReceiverSerializer();
			selector.AddSurrogate(typeof(SPEventReceiverDefinitionCollection), context, serializationSurrogate9);
			selector.AddSurrogate(typeof(SPEventReceiverDefinition), context, serializationSurrogate9);
			selector.AddSurrogate(typeof(SPUserResourceCollection), context, new ResourceSerializer());
			ISerializationSurrogate serializationSurrogate10 = new UserSolutionSerializer();
			selector.AddSurrogate(typeof(SPUserSolution), context, serializationSurrogate10);
			ISerializationSurrogate serializationSurrogate11 = new ListDeletedFields();
			selector.AddSurrogate(typeof(ListDeletedFields), context, serializationSurrogate11);
			ISerializationSurrogate serializationSurrogate12 = new ListDeletedViews();
			selector.AddSurrogate(typeof(ListDeletedViews), context, serializationSurrogate12);
			ISerializationSurrogate serializationSurrogate13 = new ListDeletedContentTypes();
			selector.AddSurrogate(typeof(ListDeletedContentTypes), context, serializationSurrogate13);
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

		// Token: 0x04009BB5 RID: 39861
		private StreamingContext m_context;

		// Token: 0x04009BB6 RID: 39862
		private IFormatter m_formatter;
	}
}
