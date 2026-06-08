using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F11 RID: 12049
	[ClientCallableType(Name = "LimitedWebPartManager", ServerTypeId = "{ac641ade-62df-49c9-af8e-abda6278e920}", SampleUrl = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPLimitedWebPartManager : IDisposable
	{
		// Token: 0x0601D205 RID: 119301 RVA: 0x009F7CC4 File Offset: 0x009F5EC4
		internal SPLimitedWebPartManager(SPWebPartManager manager)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("manager");
			}
			manager.ThrowIfManagerIsInvalid();
			this.m_manager = manager;
			this.m_disposed = false;
			if (!SPFarm.Joined || SPWebServiceInstance.LocalContent == null || SPWebServiceInstance.LocalContent.Status != SPObjectStatus.Online)
			{
				manager.DisableSafeControlsCheck = true;
			}
		}

		// Token: 0x1700968A RID: 38538
		// (get) Token: 0x0601D206 RID: 119302 RVA: 0x009F7D20 File Offset: 0x009F5F20
		internal SPWebPartManager WebPartManager
		{
			get
			{
				if (this.m_manager == null)
				{
					throw new SPException(SPResource.GetString("InvalidWebPartManager", new object[0]));
				}
				this.m_manager.ThrowIfManagerIsInvalid();
				return this.m_manager;
			}
		}

		// Token: 0x1700968B RID: 38539
		// (get) Token: 0x0601D207 RID: 119303 RVA: 0x009F7D51 File Offset: 0x009F5F51
		[ClientCallable]
		public PersonalizationScope Scope
		{
			get
			{
				return this.WebPartManager.Scope;
			}
		}

		// Token: 0x1700968C RID: 38540
		// (get) Token: 0x0601D208 RID: 119304 RVA: 0x009F7D5E File Offset: 0x009F5F5E
		public SPLimitedWebPartCollection WebParts
		{
			get
			{
				if (this.m_webParts == null)
				{
					this.m_webParts = new SPLimitedWebPartCollection(this);
				}
				return this.m_webParts;
			}
		}

		// Token: 0x1700968D RID: 38541
		// (get) Token: 0x0601D209 RID: 119305 RVA: 0x009F7D7A File Offset: 0x009F5F7A
		[ClientCallable(Name = "WebParts")]
		internal SPWebPartDefinitionCollection WebParts_Client
		{
			get
			{
				if (this.m_webPartDefs == null)
				{
					this.m_webPartDefs = new SPWebPartDefinitionCollection(this.WebParts);
				}
				return this.m_webPartDefs;
			}
		}

		// Token: 0x1700968E RID: 38542
		// (get) Token: 0x0601D20A RID: 119306 RVA: 0x009F7D9B File Offset: 0x009F5F9B
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = this.WebPartManager.Web;
				}
				return this.m_web;
			}
		}

		// Token: 0x1700968F RID: 38543
		// (get) Token: 0x0601D20B RID: 119307 RVA: 0x009F7DBC File Offset: 0x009F5FBC
		public string ServerRelativeUrl
		{
			get
			{
				return this.WebPartManager.ServerRelativeUrl;
			}
		}

		// Token: 0x17009690 RID: 38544
		// (get) Token: 0x0601D20C RID: 119308 RVA: 0x009F7DC9 File Offset: 0x009F5FC9
		public SPWebPartConnectionCollection SPWebPartConnections
		{
			get
			{
				return this.WebPartManager.SPDynamicConnections;
			}
		}

		// Token: 0x17009691 RID: 38545
		// (get) Token: 0x0601D20D RID: 119309 RVA: 0x009F7DD6 File Offset: 0x009F5FD6
		[ClientCallable]
		public bool HasPersonalizedParts
		{
			get
			{
				return this.WebPartManager.HasPersonalizedParts;
			}
		}

		// Token: 0x0601D20E RID: 119310 RVA: 0x009F7DE3 File Offset: 0x009F5FE3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (this.m_disposed)
			{
				return;
			}
			if (this.m_manager != null)
			{
				this.m_manager.Dispose();
			}
			this.m_webParts = null;
			this.m_webPartDefs = null;
			this.m_manager = null;
			this.m_disposed = true;
		}

		// Token: 0x0601D20F RID: 119311 RVA: 0x009F7E1D File Offset: 0x009F601D
		public string GetZoneID(WebPart webPart)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			return this.WebPartManager.GetZoneID(webPart);
		}

		// Token: 0x0601D210 RID: 119312 RVA: 0x009F7E37 File Offset: 0x009F6037
		public Guid GetStorageKey(WebPart webPart)
		{
			return this.WebPartManager.GetStorageKey(webPart);
		}

		// Token: 0x0601D211 RID: 119313 RVA: 0x009F7E45 File Offset: 0x009F6045
		public void AddWebPart(WebPart webPart, string zoneId, int zoneIndex)
		{
			this.AddWebPartInternal(webPart, zoneId, zoneIndex, false);
		}

		// Token: 0x0601D212 RID: 119314 RVA: 0x009F7E54 File Offset: 0x009F6054
		[ClientCallableMethod(Name = "AddWebPart", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		internal SPWebPartDefinition AddWebPart_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] WebPart webPart, [ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 64)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string zoneId, [ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int zoneIndex)
		{
			Guid guid = this.AddWebPartInternal(webPart, zoneId, zoneIndex, false);
			return new SPWebPartDefinition(guid, webPart, this);
		}

		// Token: 0x0601D213 RID: 119315 RVA: 0x009F7E74 File Offset: 0x009F6074
		internal Guid AddWebPartInternal(WebPart webPart, string zoneId, int zoneIndex, bool throwIfLocked)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (zoneIndex < 0)
			{
				throw new ArgumentOutOfRangeException("zoneIndex");
			}
			SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(webPart, zoneId, zoneIndex);
			return this.WebPartManager.AddWebPartInternal(spsupersetWebPart, throwIfLocked);
		}

		// Token: 0x0601D214 RID: 119316 RVA: 0x009F7EB5 File Offset: 0x009F60B5
		internal Guid AddWebPartInternal(WebPart webPart)
		{
			return this.AddWebPartInternal(webPart, true);
		}

		// Token: 0x0601D215 RID: 119317 RVA: 0x009F7EC0 File Offset: 0x009F60C0
		internal Guid AddWebPartInternal(WebPart webPart, bool throwIfLocked)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(webPart);
			return this.WebPartManager.AddWebPartInternal(spsupersetWebPart, throwIfLocked);
		}

		// Token: 0x0601D216 RID: 119318 RVA: 0x009F7EEF File Offset: 0x009F60EF
		internal void OnWebPartAdding(WebPartEventArgs eventArgs)
		{
		}

		// Token: 0x0601D217 RID: 119319 RVA: 0x009F7EF1 File Offset: 0x009F60F1
		internal void OnWebPartAdded(WebPartEventArgs eventArgs)
		{
			this.WebParts.Add(eventArgs.WebPart);
		}

		// Token: 0x0601D218 RID: 119320 RVA: 0x009F7F05 File Offset: 0x009F6105
		public void CloseWebPart(WebPart webPart)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			this.WebPartManager.SetIsClosed(webPart, true, true);
		}

		// Token: 0x0601D219 RID: 119321 RVA: 0x009F7F21 File Offset: 0x009F6121
		public void OpenWebPart(WebPart webPart)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			this.WebPartManager.SetIsClosed(webPart, false, true);
		}

		// Token: 0x0601D21A RID: 119322 RVA: 0x009F7F3D File Offset: 0x009F613D
		public void DeleteWebPart(WebPart webPart)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			this.WebPartManager.DeleteWebPartInternal(webPart);
		}

		// Token: 0x0601D21B RID: 119323 RVA: 0x009F7F57 File Offset: 0x009F6157
		internal void OnWebPartDeleting(WebPartCancelEventArgs cancelEventArgs)
		{
		}

		// Token: 0x0601D21C RID: 119324 RVA: 0x009F7F59 File Offset: 0x009F6159
		internal void OnWebPartDeleted(WebPartEventArgs eventArgs)
		{
			this.WebParts.Remove(eventArgs.WebPart);
		}

		// Token: 0x0601D21D RID: 119325 RVA: 0x009F7F6C File Offset: 0x009F616C
		public void ResetPersonalizationState(WebPart webPart)
		{
			this.WebPartManager.ResetPersonalizationState(webPart);
		}

		// Token: 0x0601D21E RID: 119326 RVA: 0x009F7F7A File Offset: 0x009F617A
		public void ResetAllPersonalizationState()
		{
			this.WebPartManager.ResetAllPersonalizationState();
		}

		// Token: 0x0601D21F RID: 119327 RVA: 0x009F7F88 File Offset: 0x009F6188
		public void ExportWebPart(WebPart webPart, XmlWriter writer)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			if ((this.Scope == PersonalizationScope.Shared && !this.WebPartManager.CustomizationMode) || (this.Scope == PersonalizationScope.User && !this.WebPartManager.PersonalizationMode))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("AccessDenied"));
			}
			if (EffectiveWebPartType.SharePoint == SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Export))
			{
				string webPartXml = this.WebPartManager.GetWebPartXml(webPart, true);
				using (StringReader stringReader = new StringReader(webPartXml))
				{
					if (writer != null)
					{
						writer.WriteStartDocument();
						XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlTextReader.MoveToContent();
						while (!xmlTextReader.EOF)
						{
							writer.WriteNode(xmlTextReader, false);
							xmlTextReader.Read();
						}
					}
					return;
				}
			}
			this.WebPartManager.ExportWebPartInternal(webPart, writer);
		}

		// Token: 0x0601D220 RID: 119328 RVA: 0x009F8060 File Offset: 0x009F6260
		[ClientCallableMethod(Name = "ExportWebPart")]
		internal string ExportWebPart_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] Guid webPartId)
		{
			string text = null;
			WebPart webPart = this.WebParts[webPartId];
			if (webPart != null)
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				this.ExportWebPart(webPart, new XmlTextWriter(stringWriter)
				{
					Formatting = Formatting.Indented
				});
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x0601D221 RID: 119329 RVA: 0x009F80A8 File Offset: 0x009F62A8
		[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.WebPartPages.WebPartPageUserException$0", ErrorType = typeof(WebPartPageUserException), Condition = "The provided Web Part markup is not in the .dwp or .webpart format.")]
		public WebPart ImportWebPart(XmlReader reader, out string errorMessage)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			return this.WebPartManager.ImportWebPart(reader, out errorMessage);
		}

		// Token: 0x0601D222 RID: 119330 RVA: 0x009F80C8 File Offset: 0x009F62C8
		[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.WebPartPages.WebPartPageUserException$0", ErrorType = typeof(WebPartPageUserException), Condition = "The provided Web Part markup is not in the .dwp or .webpart format.")]
		[ClientCallableMethod(Name = "ImportWebPart", ReturnObjectIdentity = true)]
		internal SPWebPartDefinition ImportWebPart_Client([ClientCallableConstraint(FixedId = "validxml", Type = ClientCallableConstraintType.Custom, Value = "It MUST be valid XML in the .dwp or .webpart format.")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string webPartXml)
		{
			string text;
			WebPart webPart = this.ImportWebPart(new XmlTextReader(new StringReader(webPartXml))
			{
				DtdProcessing = DtdProcessing.Prohibit
			}, out text);
			if (webPart == null)
			{
				throw new SPException(text);
			}
			Guid storageKey = this.GetStorageKey(webPart);
			return new SPWebPartDefinition(storageKey, webPart, this);
		}

		// Token: 0x0601D223 RID: 119331 RVA: 0x009F8110 File Offset: 0x009F6310
		public void MoveWebPart(WebPart webPart, string zoneID, int zoneIndex)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			if (zoneID == null)
			{
				throw new ArgumentNullException("zoneID");
			}
			if (zoneIndex < 0)
			{
				throw new ArgumentOutOfRangeException("zoneIndex");
			}
			this.WebPartManager.SetZoneID(webPart, zoneID, true);
			this.WebPartManager.SetZoneIndex(webPart, zoneIndex);
		}

		// Token: 0x0601D224 RID: 119332 RVA: 0x009F8164 File Offset: 0x009F6364
		public void SaveChanges(WebPart webPart)
		{
			Guid storageKey = this.WebPartManager.GetStorageKey(webPart);
			this.WebPartManager.SaveChanges(storageKey);
		}

		// Token: 0x0601D225 RID: 119333 RVA: 0x009F818C File Offset: 0x009F638C
		public void CacheInvalidate(WebPart webPart, Storage storage)
		{
			Guid storageKey = this.WebPartManager.GetStorageKey(webPart);
			this.WebPartManager.CacheWriteInternal(storageKey, null, storage, true);
		}

		// Token: 0x0601D226 RID: 119334 RVA: 0x009F81B5 File Offset: 0x009F63B5
		public ProviderConnectionPointCollection GetProviderConnectionPoints(WebPart webPart)
		{
			return this.WebPartManager.GetProviderConnectionPoints(webPart);
		}

		// Token: 0x0601D227 RID: 119335 RVA: 0x009F81C3 File Offset: 0x009F63C3
		public ConsumerConnectionPointCollection GetConsumerConnectionPoints(WebPart webPart)
		{
			return this.WebPartManager.GetConsumerConnectionPoints(webPart);
		}

		// Token: 0x0601D228 RID: 119336 RVA: 0x009F81D1 File Offset: 0x009F63D1
		public SPWebPartConnection SPConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint)
		{
			return this.SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, null);
		}

		// Token: 0x0601D229 RID: 119337 RVA: 0x009F81E0 File Offset: 0x009F63E0
		public SPWebPartConnection SPConnectWebParts(WebPart provider, ProviderConnectionPoint providerConnectionPoint, WebPart consumer, ConsumerConnectionPoint consumerConnectionPoint, WebPartTransformer transformer)
		{
			this.WebPartManager.ThrowIfNotOnPage(provider);
			this.WebPartManager.ThrowIfNotOnPage(consumer);
			SPWebPartConnection spwebPartConnection = this.WebPartManager.SPConnectWebParts(provider, providerConnectionPoint, consumer, consumerConnectionPoint, transformer);
			this.SaveChanges(spwebPartConnection.StorageWebPart);
			return spwebPartConnection;
		}

		// Token: 0x0601D22A RID: 119338 RVA: 0x009F8225 File Offset: 0x009F6425
		public void SPDisconnectWebParts(SPWebPartConnection spConnection)
		{
			this.WebPartManager.SPDisconnectWebParts(spConnection);
			this.SaveChanges(spConnection.StorageWebPart);
		}

		// Token: 0x0601D22B RID: 119339 RVA: 0x009F823F File Offset: 0x009F643F
		internal bool SupportsMobileRendering(WebPart webPart)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			return this.WebPartManager.HasMobileRenderingAdapter(webPart);
		}

		// Token: 0x0601D22C RID: 119340 RVA: 0x009F8259 File Offset: 0x009F6459
		internal string GetDisplayTitleInMobilePage(WebPart webPart, bool includeClosedWebParts)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			return this.WebPartManager.GetDisplayTitleInMobilePage(webPart, includeClosedWebParts);
		}

		// Token: 0x0601D22D RID: 119341 RVA: 0x009F8274 File Offset: 0x009F6474
		internal void CloseWebPartInMobilePage(WebPart webPart)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			this.WebPartManager.SetMobileIsClosed(webPart, true);
		}

		// Token: 0x0601D22E RID: 119342 RVA: 0x009F828F File Offset: 0x009F648F
		internal void OpenWebPartInMobilePage(WebPart webPart)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			this.WebPartManager.SetMobileIsClosed(webPart, false);
		}

		// Token: 0x0601D22F RID: 119343 RVA: 0x009F82AA File Offset: 0x009F64AA
		internal void MoveWebPartInMobilePage(WebPart webPart, uint zoneIndex)
		{
			this.WebPartManager.ThrowIfNotOnPage(webPart);
			this.WebPartManager.SetMobileZoneIndex(webPart, zoneIndex);
		}

		// Token: 0x04018793 RID: 100243
		private SPWebPartManager m_manager;

		// Token: 0x04018794 RID: 100244
		private SPLimitedWebPartCollection m_webParts;

		// Token: 0x04018795 RID: 100245
		private SPWebPartDefinitionCollection m_webPartDefs;

		// Token: 0x04018796 RID: 100246
		private bool m_disposed;

		// Token: 0x04018797 RID: 100247
		private SPWeb m_web;
	}
}
