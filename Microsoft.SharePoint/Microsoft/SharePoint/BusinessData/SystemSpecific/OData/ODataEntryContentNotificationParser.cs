using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200388E RID: 14478
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class ODataEntryContentNotificationParser : NotificationParser
	{
		// Token: 0x06021831 RID: 137265 RVA: 0x00BB05F1 File Offset: 0x00BAE7F1
		internal ODataEntryContentNotificationParser()
		{
		}

		// Token: 0x1700A89D RID: 43165
		// (get) Token: 0x06021832 RID: 137266 RVA: 0x00BB05FC File Offset: 0x00BAE7FC
		public override Identity ChangedItemIdentity
		{
			get
			{
				return (this.ChangedEntityInstance != null) ? this.ChangedEntityInstance.GetIdentity() : null;
			}
		}

		// Token: 0x1700A89E RID: 43166
		// (get) Token: 0x06021833 RID: 137267 RVA: 0x00BB0621 File Offset: 0x00BAE821
		public override IEntityInstance ChangedEntityInstance
		{
			get
			{
				if (this.entityInstance == null)
				{
					this.entityInstance = this.ComputeChangedEntityInstance();
				}
				return this.entityInstance;
			}
		}

		// Token: 0x06021834 RID: 137268 RVA: 0x00BB0640 File Offset: 0x00BAE840
		private IEntityInstance ComputeChangedEntityInstance()
		{
			ULS.SendTraceTag(1343704U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.Verbose, "Start {0}.GetChangedEntityInstance", new object[] { base.GetType().ToString() });
			byte[] notificationMessageInlineContent = this.GetNotificationMessageInlineContent();
			IEntityInstance entityInstance;
			using (MemoryResponseMessage memoryResponseMessage = new MemoryResponseMessage(notificationMessageInlineContent))
			{
				string requestHeaderWithDefault = this.GetRequestHeaderWithDefault("DataServiceVersion", "2.0");
				memoryResponseMessage.SetHeader("DataServiceVersion", requestHeaderWithDefault);
				string requestHeaderWithDefault2 = this.GetRequestHeaderWithDefault("Content-Type", "application/atom+xml");
				memoryResponseMessage.SetHeader("Content-Type", requestHeaderWithDefault2);
				IEdmModel edmModel = null;
				try
				{
					edmModel = this.GetMetadataProvider(base.LobSystemInstance.GetLobSystem());
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2410049U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.Medium, "Getting MetadataProvider failed. Ignoring and proceeding without it. Exception = " + ex.ToString());
				}
				IParameter specificFinderReturnParameter = this.GetSpecificFinderReturnParameter(base.Entity);
				bool flag = edmModel == null;
				object obj = ODataLibHelper.ReadODataEntry(memoryResponseMessage, specificFinderReturnParameter, edmModel, flag);
				ULS.SendTraceTag(1343706U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.Verbose, "Fetched AdapterObject");
				IMethodInstance specificFinderMethodInstance = this.GetSpecificFinderMethodInstance(base.Entity);
				entityInstance = new AbstractEntityInstance(specificFinderMethodInstance, obj, base.LobSystemInstance);
			}
			return entityInstance;
		}

		// Token: 0x06021835 RID: 137269 RVA: 0x00BB0784 File Offset: 0x00BAE984
		private byte[] GetNotificationMessageInlineContent()
		{
			if (this.inlineEntityInstanceContent == null || this.notificationMetadata == null)
			{
				this.SplitNotificationByEntities(out this.notificationMetadata, out this.inlineEntityInstanceContent);
			}
			return this.inlineEntityInstanceContent;
		}

		// Token: 0x06021836 RID: 137270 RVA: 0x00BB07B0 File Offset: 0x00BAE9B0
		private IParameter GetSpecificFinderReturnParameter(IEntity entity)
		{
			IMethodInstance specificFinderMethodInstance = this.GetSpecificFinderMethodInstance(entity);
			IMethod method = specificFinderMethodInstance.GetMethod();
			IParameter parameter = null;
			foreach (IParameter parameter2 in method.GetParameters())
			{
				if (parameter2.Direction == DirectionType.Return)
				{
					parameter = parameter2;
					break;
				}
			}
			if (parameter == null)
			{
				ULS.SendTraceTag(1454539U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "ReturnParameter not found on SpecificFinder - {0}", new object[] { method.Name });
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs10"), specificFinderMethodInstance, "ReturnParameter", ExceptionHelper.Instance);
			}
			return parameter;
		}

		// Token: 0x06021837 RID: 137271 RVA: 0x00BB0868 File Offset: 0x00BAEA68
		private IMethodInstance GetSpecificFinderMethodInstance(IEntity entity)
		{
			INamedPropertyDictionary properties = entity.GetProperties();
			object obj = null;
			IMethodInstance methodInstance = null;
			if (properties.TryGetValue("NotificationDataFormatSpecificFinder", out obj))
			{
				string text = (string)obj;
				methodInstance = entity.GetMethodInstance(text, MethodInstanceType.SpecificFinder);
			}
			if (methodInstance == null)
			{
				methodInstance = EntityCommon.Instance.GetDefaultSpecificFinderMethodInstance(entity);
			}
			return methodInstance;
		}

		// Token: 0x06021838 RID: 137272 RVA: 0x00BB08B0 File Offset: 0x00BAEAB0
		private string GetRequestHeaderWithDefault(string headerName, string @default)
		{
			string text = null;
			if (base.NotificationHeaders != null)
			{
				text = base.NotificationHeaders.Get(headerName);
			}
			if (text == null)
			{
				text = @default;
			}
			return text;
		}

		// Token: 0x06021839 RID: 137273 RVA: 0x00BB08DC File Offset: 0x00BAEADC
		private IEdmModel GetMetadataProvider(ILobSystem lobSystem)
		{
			Uri odataMetadataUri = ODataConnectionFactory.GetODataMetadataUri(lobSystem);
			return ODataMetadataCache.Instance.GetODataMetadata(odataMetadataUri, lobSystem);
		}

		// Token: 0x0602183A RID: 137274 RVA: 0x00BB08FC File Offset: 0x00BAEAFC
		private void SplitNotificationByEntities(out byte[] notificationEntityMessage, out byte[] dataEntityMessage)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (MemoryStream memoryStream = new MemoryStream(base.NotificationMessage, false))
			{
				using (XmlReader xmlReader = XmlReader.Create(memoryStream))
				{
					xmlDocument.Load(xmlReader);
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
					xmlNamespaceManager.AddNamespace("a", "http://www.w3.org/2005/Atom");
					xmlNamespaceManager.AddNamespace("m", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
					XmlNode xmlNode = xmlDocument.SelectSingleNode("/a:entry/a:link/m:inline/a:entry", xmlNamespaceManager);
					if (xmlNode == null)
					{
						ULS.SendTraceTag(1857423U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.High, "Notification Message is in bad fromat");
						throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat", new object[0]));
					}
					dataEntityMessage = this.GetBytes(xmlNode);
					xmlDocument.DocumentElement.RemoveChild(xmlNode.ParentNode.ParentNode);
					notificationEntityMessage = this.GetBytes(xmlDocument.DocumentElement);
				}
			}
		}

		// Token: 0x0602183B RID: 137275 RVA: 0x00BB09F8 File Offset: 0x00BAEBF8
		private byte[] GetBytes(XmlNode node)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
				{
					Encoding = Encoding.UTF8
				}))
				{
					node.WriteTo(xmlWriter);
					xmlWriter.Flush();
				}
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0401B046 RID: 110662
		private const string ContentTypeHeader = "Content-Type";

		// Token: 0x0401B047 RID: 110663
		private const string DataServiceVersionHeader = "DataServiceVersion";

		// Token: 0x0401B048 RID: 110664
		private const string AtomContentType = "application/atom+xml";

		// Token: 0x0401B049 RID: 110665
		private const string DefaultDataServiceVersion = "2.0";

		// Token: 0x0401B04A RID: 110666
		private byte[] inlineEntityInstanceContent;

		// Token: 0x0401B04B RID: 110667
		private byte[] notificationMetadata;

		// Token: 0x0401B04C RID: 110668
		private IEntityInstance entityInstance;
	}
}
