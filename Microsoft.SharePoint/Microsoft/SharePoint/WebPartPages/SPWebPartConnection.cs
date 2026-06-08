using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF0 RID: 12016
	[ParseChildren(true, "SPTransformers")]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPWebPartConnection
	{
		// Token: 0x0601D0FE RID: 119038 RVA: 0x009F54CC File Offset: 0x009F36CC
		public SPWebPartConnection()
		{
			this._isStatic = true;
			this._isShared = true;
		}

		// Token: 0x17009622 RID: 38434
		// (get) Token: 0x0601D0FF RID: 119039 RVA: 0x009F54E9 File Offset: 0x009F36E9
		// (set) Token: 0x0601D100 RID: 119040 RVA: 0x009F54FF File Offset: 0x009F36FF
		[DefaultValue("")]
		public string CrossPageConnectionID
		{
			get
			{
				if (this._crossPageConnectionID == null)
				{
					return string.Empty;
				}
				return this._crossPageConnectionID;
			}
			set
			{
				this._crossPageConnectionID = value;
			}
		}

		// Token: 0x17009623 RID: 38435
		// (get) Token: 0x0601D101 RID: 119041 RVA: 0x009F5508 File Offset: 0x009F3708
		// (set) Token: 0x0601D102 RID: 119042 RVA: 0x009F551E File Offset: 0x009F371E
		[DefaultValue("")]
		public string SourcePageUrl
		{
			get
			{
				if (this._sourcePageUrl == null)
				{
					return string.Empty;
				}
				return this._sourcePageUrl;
			}
			set
			{
				if (this.TargetPageUrl.Length > 0 && !string.IsNullOrEmpty(value))
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_TargetUrlAlreadyExists"));
				}
				this._sourcePageUrl = value;
			}
		}

		// Token: 0x17009624 RID: 38436
		// (get) Token: 0x0601D103 RID: 119043 RVA: 0x009F554D File Offset: 0x009F374D
		// (set) Token: 0x0601D104 RID: 119044 RVA: 0x009F5563 File Offset: 0x009F3763
		[DefaultValue("")]
		public string TargetPageUrl
		{
			get
			{
				if (this._targetPageUrl == null)
				{
					return string.Empty;
				}
				return this._targetPageUrl;
			}
			set
			{
				if (this.SourcePageUrl.Length > 0 && !string.IsNullOrEmpty(value))
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_SourceUrlAlreadyExists"));
				}
				this._targetPageUrl = value;
			}
		}

		// Token: 0x17009625 RID: 38437
		// (get) Token: 0x0601D105 RID: 119045 RVA: 0x009F5592 File Offset: 0x009F3792
		// (set) Token: 0x0601D106 RID: 119046 RVA: 0x009F55A8 File Offset: 0x009F37A8
		[DefaultValue("")]
		public string CrossPageSchema
		{
			get
			{
				if (this._crossPageSchema == null)
				{
					return string.Empty;
				}
				return this._crossPageSchema;
			}
			set
			{
				this._crossPageSchema = value;
			}
		}

		// Token: 0x17009626 RID: 38438
		// (get) Token: 0x0601D107 RID: 119047 RVA: 0x009F55B4 File Offset: 0x009F37B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public WebPart Consumer
		{
			get
			{
				this.EnsureCrossPageProxy();
				if (this._consumer == null && !this._consumerIsNotAuthorized)
				{
					if (this.ConsumerID.Length == 0)
					{
						throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_ConsumerIDNotSet"));
					}
					if (this._manager != null)
					{
						this._consumer = this._manager.FindWebPartByID(this.ConsumerID);
						if (this._consumer != null && !this._manager.IsAuthorized(this._consumer))
						{
							this._consumerIsNotAuthorized = true;
							this._consumer = null;
						}
					}
				}
				return this._consumer;
			}
		}

		// Token: 0x17009627 RID: 38439
		// (get) Token: 0x0601D108 RID: 119048 RVA: 0x009F5644 File Offset: 0x009F3844
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ConsumerConnectionPoint ConsumerConnectionPoint
		{
			get
			{
				this.EnsureCrossPageProxy();
				if (this._consumerConnectionPoint == null)
				{
					WebPart consumer = this.Consumer;
					if (consumer != null && this._manager != null)
					{
						this._consumerConnectionPoint = this._manager.GetConsumerConnectionPoints(consumer)[this.ConsumerConnectionPointID];
					}
				}
				return this._consumerConnectionPoint;
			}
		}

		// Token: 0x17009628 RID: 38440
		// (get) Token: 0x0601D109 RID: 119049 RVA: 0x009F5694 File Offset: 0x009F3894
		// (set) Token: 0x0601D10A RID: 119050 RVA: 0x009F56AF File Offset: 0x009F38AF
		[DefaultValue("default")]
		public string ConsumerConnectionPointID
		{
			get
			{
				if (string.IsNullOrEmpty(this._consumerConnectionPointID))
				{
					return "default";
				}
				return this._consumerConnectionPointID;
			}
			set
			{
				this._consumerConnectionPointID = value;
			}
		}

		// Token: 0x17009629 RID: 38441
		// (get) Token: 0x0601D10B RID: 119051 RVA: 0x009F56B8 File Offset: 0x009F38B8
		// (set) Token: 0x0601D10C RID: 119052 RVA: 0x009F56CE File Offset: 0x009F38CE
		[DefaultValue("")]
		public string ConsumerID
		{
			get
			{
				if (this._consumerID == null)
				{
					return string.Empty;
				}
				return this._consumerID;
			}
			set
			{
				this._consumerID = value;
			}
		}

		// Token: 0x1700962A RID: 38442
		// (get) Token: 0x0601D10D RID: 119053 RVA: 0x009F56D7 File Offset: 0x009F38D7
		// (set) Token: 0x0601D10E RID: 119054 RVA: 0x009F56DF File Offset: 0x009F38DF
		internal bool Deleted
		{
			get
			{
				return this._deleted;
			}
			set
			{
				this._deleted = value;
			}
		}

		// Token: 0x1700962B RID: 38443
		// (get) Token: 0x0601D10F RID: 119055 RVA: 0x009F56E8 File Offset: 0x009F38E8
		// (set) Token: 0x0601D110 RID: 119056 RVA: 0x009F56FE File Offset: 0x009F38FE
		[DefaultValue("")]
		public string ID
		{
			get
			{
				if (this._id == null)
				{
					return string.Empty;
				}
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x1700962C RID: 38444
		// (get) Token: 0x0601D111 RID: 119057 RVA: 0x009F5707 File Offset: 0x009F3907
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x1700962D RID: 38445
		// (get) Token: 0x0601D112 RID: 119058 RVA: 0x009F570F File Offset: 0x009F390F
		internal bool IsCrossPageDisabled
		{
			get
			{
				this.EnsureCrossPageProxy();
				return this._isCrossPageDisabled;
			}
		}

		// Token: 0x1700962E RID: 38446
		// (get) Token: 0x0601D113 RID: 119059 RVA: 0x009F571D File Offset: 0x009F391D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsShared
		{
			get
			{
				return this._isShared;
			}
		}

		// Token: 0x1700962F RID: 38447
		// (get) Token: 0x0601D114 RID: 119060 RVA: 0x009F5725 File Offset: 0x009F3925
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsStatic
		{
			get
			{
				return this._isStatic;
			}
		}

		// Token: 0x17009630 RID: 38448
		// (get) Token: 0x0601D115 RID: 119061 RVA: 0x009F572D File Offset: 0x009F392D
		// (set) Token: 0x0601D116 RID: 119062 RVA: 0x009F5735 File Offset: 0x009F3935
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				this._isEnabled = value;
			}
		}

		// Token: 0x17009631 RID: 38449
		// (get) Token: 0x0601D117 RID: 119063 RVA: 0x009F5740 File Offset: 0x009F3940
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPart Provider
		{
			get
			{
				this.EnsureCrossPageProxy();
				if (this._provider == null && !this._providerIsNotAuthorized)
				{
					if (this.ProviderID.Length == 0)
					{
						throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_ProviderIDNotSet"));
					}
					if (this._manager != null)
					{
						this._provider = this._manager.FindWebPartByID(this.ProviderID);
						if (this._provider != null && !this._manager.IsAuthorized(this._provider))
						{
							this._providerIsNotAuthorized = true;
							this._provider = null;
						}
					}
				}
				return this._provider;
			}
		}

		// Token: 0x17009632 RID: 38450
		// (get) Token: 0x0601D118 RID: 119064 RVA: 0x009F57D0 File Offset: 0x009F39D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ProviderConnectionPoint ProviderConnectionPoint
		{
			get
			{
				this.EnsureCrossPageProxy();
				if (this._providerConnectionPoint == null)
				{
					WebPart provider = this.Provider;
					if (provider != null && this._manager != null)
					{
						this._providerConnectionPoint = this._manager.GetProviderConnectionPoints(provider)[this.ProviderConnectionPointID];
					}
				}
				return this._providerConnectionPoint;
			}
		}

		// Token: 0x17009633 RID: 38451
		// (get) Token: 0x0601D119 RID: 119065 RVA: 0x009F5820 File Offset: 0x009F3A20
		// (set) Token: 0x0601D11A RID: 119066 RVA: 0x009F583B File Offset: 0x009F3A3B
		[DefaultValue("default")]
		public string ProviderConnectionPointID
		{
			get
			{
				if (string.IsNullOrEmpty(this._providerConnectionPointID))
				{
					return "default";
				}
				return this._providerConnectionPointID;
			}
			set
			{
				this._providerConnectionPointID = value;
			}
		}

		// Token: 0x17009634 RID: 38452
		// (get) Token: 0x0601D11B RID: 119067 RVA: 0x009F5844 File Offset: 0x009F3A44
		// (set) Token: 0x0601D11C RID: 119068 RVA: 0x009F585A File Offset: 0x009F3A5A
		[DefaultValue("")]
		public string ProviderID
		{
			get
			{
				if (this._providerID == null)
				{
					return string.Empty;
				}
				return this._providerID;
			}
			set
			{
				this._providerID = value;
			}
		}

		// Token: 0x17009635 RID: 38453
		// (get) Token: 0x0601D11D RID: 119069 RVA: 0x009F5863 File Offset: 0x009F3A63
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WebPartTransformer Transformer
		{
			get
			{
				if (this._transformers == null || this._transformers.Count == 0)
				{
					return null;
				}
				return this._transformers[0];
			}
		}

		// Token: 0x17009636 RID: 38454
		// (get) Token: 0x0601D11E RID: 119070 RVA: 0x009F5888 File Offset: 0x009F3A88
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPWebPartTransformerCollection SPTransformers
		{
			get
			{
				if (this._transformers == null)
				{
					this._transformers = new SPWebPartTransformerCollection();
				}
				return this._transformers;
			}
		}

		// Token: 0x17009637 RID: 38455
		// (get) Token: 0x0601D11F RID: 119071 RVA: 0x009F58A3 File Offset: 0x009F3AA3
		internal SPWebPartManager SPWebPartManager
		{
			get
			{
				return this._manager;
			}
		}

		// Token: 0x17009638 RID: 38456
		// (get) Token: 0x0601D120 RID: 119072 RVA: 0x009F58AC File Offset: 0x009F3AAC
		internal ConnectionAgent ConnectionAgent
		{
			get
			{
				if (this._connectionAgent == null && this._manager != null)
				{
					if (this.IsProviderV2Interface && this.IsConsumerAspInterface)
					{
						this._connectionAgent = ((WebPart)this.Provider).GetConnectionAgentByInterfaceName(this.ProviderConnectionPointID);
					}
					else if (this.IsProviderAspInterface && this.IsConsumerV2Interface)
					{
						this._connectionAgent = ((WebPart)this.Consumer).GetConnectionAgentByInterfaceName(this.ConsumerConnectionPointID);
					}
				}
				return this._connectionAgent;
			}
		}

		// Token: 0x17009639 RID: 38457
		// (get) Token: 0x0601D121 RID: 119073 RVA: 0x009F5929 File Offset: 0x009F3B29
		internal bool IsConnectionAgentProvider
		{
			get
			{
				if (!this._isConnectionAgentProviderChecked)
				{
					if (this.IsProviderV2Interface && this.IsConsumerAspInterface)
					{
						this._isConnectionAgentProvider = true;
					}
					this._isConnectionAgentProviderChecked = true;
				}
				return this._isConnectionAgentProvider;
			}
		}

		// Token: 0x1700963A RID: 38458
		// (get) Token: 0x0601D123 RID: 119075 RVA: 0x009F5960 File Offset: 0x009F3B60
		// (set) Token: 0x0601D122 RID: 119074 RVA: 0x009F5957 File Offset: 0x009F3B57
		internal Connection V2Connection
		{
			get
			{
				return this._v2connection;
			}
			set
			{
				this._v2connection = value;
			}
		}

		// Token: 0x1700963B RID: 38459
		// (get) Token: 0x0601D124 RID: 119076 RVA: 0x009F5968 File Offset: 0x009F3B68
		internal bool IsProviderV2Interface
		{
			get
			{
				if (!this._isProviderV2InterfaceChecked)
				{
					this._isProviderV2Interface = this._manager.IsV2Interface(this.Provider, this.ProviderConnectionPointID);
					this._isProviderV2InterfaceChecked = true;
				}
				return this._isProviderV2Interface;
			}
		}

		// Token: 0x1700963C RID: 38460
		// (get) Token: 0x0601D125 RID: 119077 RVA: 0x009F599C File Offset: 0x009F3B9C
		internal bool IsConsumerV2Interface
		{
			get
			{
				if (!this._isConsumerV2InterfaceChecked)
				{
					this._isConsumerV2Interface = this._manager.IsV2Interface(this.Consumer, this.ConsumerConnectionPointID);
					this._isConsumerV2InterfaceChecked = true;
				}
				return this._isConsumerV2Interface;
			}
		}

		// Token: 0x1700963D RID: 38461
		// (get) Token: 0x0601D126 RID: 119078 RVA: 0x009F59D0 File Offset: 0x009F3BD0
		internal bool IsProviderAspInterface
		{
			get
			{
				if (!this._isProviderAspInterfaceChecked)
				{
					if (this.IsProviderCrossPageProxy)
					{
						this._isProviderAspInterface = true;
					}
					else
					{
						this._isProviderAspInterface = this._manager.IsAspInterface(this.Provider, this.ProviderConnectionPointID);
					}
					this._isProviderAspInterfaceChecked = true;
				}
				return this._isProviderAspInterface;
			}
		}

		// Token: 0x1700963E RID: 38462
		// (get) Token: 0x0601D127 RID: 119079 RVA: 0x009F5A20 File Offset: 0x009F3C20
		internal bool IsConsumerAspInterface
		{
			get
			{
				if (!this._isConsumerAspInterfaceChecked)
				{
					if (this.IsConsumerCrossPageProxy)
					{
						this._isConsumerAspInterface = true;
					}
					else
					{
						this._isConsumerAspInterface = this._manager.IsAspInterface(this.Consumer, this.ConsumerConnectionPointID);
					}
					this._isConsumerAspInterfaceChecked = true;
				}
				return this._isConsumerAspInterface;
			}
		}

		// Token: 0x1700963F RID: 38463
		// (get) Token: 0x0601D128 RID: 119080 RVA: 0x009F5A70 File Offset: 0x009F3C70
		internal bool IsCrossPage
		{
			get
			{
				return this.SourcePageUrl.Length > 0 || this.TargetPageUrl.Length > 0;
			}
		}

		// Token: 0x17009640 RID: 38464
		// (get) Token: 0x0601D129 RID: 119081 RVA: 0x009F5A90 File Offset: 0x009F3C90
		internal bool IsConsumerCrossPageProxy
		{
			get
			{
				return this.TargetPageUrl.Length > 0;
			}
		}

		// Token: 0x17009641 RID: 38465
		// (get) Token: 0x0601D12A RID: 119082 RVA: 0x009F5AA0 File Offset: 0x009F3CA0
		internal bool IsProviderCrossPageProxy
		{
			get
			{
				return this.SourcePageUrl.Length > 0;
			}
		}

		// Token: 0x17009642 RID: 38466
		// (get) Token: 0x0601D12B RID: 119083 RVA: 0x009F5AB0 File Offset: 0x009F3CB0
		internal bool IsProviderStorageWebPart
		{
			get
			{
				return this.TargetPageUrl.Length > 0;
			}
		}

		// Token: 0x17009643 RID: 38467
		// (get) Token: 0x0601D12C RID: 119084 RVA: 0x009F5AC3 File Offset: 0x009F3CC3
		internal WebPart StorageWebPart
		{
			get
			{
				if (this.TargetPageUrl.Length <= 0)
				{
					return this.Consumer;
				}
				return this.Provider;
			}
		}

		// Token: 0x0601D12D RID: 119085 RVA: 0x009F5AE0 File Offset: 0x009F3CE0
		internal void Activate()
		{
			if (!SPKillSwitch.IsActivated(SPWebPartConnection.c_LogConnectionKilLSwitch, "9/30/2017", "Instrumentation for classic versus modern"))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				if (this.Consumer != null)
				{
					dictionary.Add("Consumer", this.Consumer.ToString());
				}
				if (this.Provider != null)
				{
					dictionary.Add("Provider", this.Provider.ToString());
				}
				dictionary.Add("IsCrossPage", this.IsCrossPage);
				dictionary.Add("ConsumerId", this.ConsumerConnectionPointID);
				dictionary.Add("ProviderId", this.ProviderConnectionPointID);
				SPUserEngagement.WriteLog("WebpartConnection", dictionary);
			}
			this.SPTransformers.SetReadOnly();
			this.EnsureCrossPageProxy();
			if (this.IsCrossPageDisabled)
			{
				return;
			}
			WebPart provider = this.Provider;
			WebPart consumer = this.Consumer;
			Control control = null;
			Control control2 = null;
			if (this.IsProviderV2Interface && this.IsConsumerV2Interface)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPWebPartConnection_NotSupportV2ToV2", new object[] { this.ProviderID, this.ProviderConnectionPointID, this.ConsumerID, this.ConsumerConnectionPointID }));
			}
			if (this.IsProviderV2Interface && this.IsConsumerAspInterface)
			{
				control = this.ConnectionAgent;
				control2 = SPWebPartManager.ToControl(consumer);
				this.ConnectionAgent.AspWebParts[this] = this.Consumer;
				this.ConnectionAgent.AspConnectionPointIDs[this] = this.ConsumerConnectionPointID;
			}
			else if (this.IsProviderAspInterface && this.IsConsumerV2Interface)
			{
				control = SPWebPartManager.ToControl(provider);
				control2 = this.ConnectionAgent;
				this.ConnectionAgent.AspWebParts[this] = this.Provider;
				this.ConnectionAgent.AspConnectionPointIDs[this] = this.ProviderConnectionPointID;
			}
			else if (this.IsProviderAspInterface && this.IsConsumerAspInterface)
			{
				control = SPWebPartManager.ToControl(provider);
				control2 = SPWebPartManager.ToControl(consumer);
			}
			ProviderConnectionPoint providerConnectionPoint = this.ProviderConnectionPoint;
			if (!providerConnectionPoint.GetEnabled(control))
			{
				this._manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", new object[] { providerConnectionPoint.DisplayName, provider.DisplayTitle }));
				return;
			}
			ConsumerConnectionPoint consumerConnectionPoint = this.ConsumerConnectionPoint;
			if (!consumerConnectionPoint.GetEnabled(control2))
			{
				this._manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_DisabledConnectionPoint", new object[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle }));
				return;
			}
			if (!this._manager.GetWebPartIsClosed(provider) && !this._manager.GetWebPartIsClosed(consumer))
			{
				WebPartTransformer transformer = this.Transformer;
				if (transformer == null)
				{
					if (providerConnectionPoint.InterfaceType == consumerConnectionPoint.InterfaceType)
					{
						ConnectionInterfaceCollection secondaryInterfaces = providerConnectionPoint.GetSecondaryInterfaces(control);
						if (consumerConnectionPoint.SupportsConnection(control2, secondaryInterfaces))
						{
							object @object = providerConnectionPoint.GetObject(control);
							consumerConnectionPoint.SetObject(control2, @object);
							this._isActive = true;
							return;
						}
						if (provider != null && consumer != null)
						{
							this._manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_IncompatibleSecondaryInterfaces", new object[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle, providerConnectionPoint.DisplayName, provider.DisplayTitle }));
							return;
						}
					}
					else if (provider != null && consumer != null)
					{
						this._manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_NoCommonInterface", new object[] { providerConnectionPoint.DisplayName, provider.DisplayTitle, consumerConnectionPoint.DisplayName, consumer.DisplayTitle }));
						return;
					}
				}
				else
				{
					Type type = transformer.GetType();
					if (!this._manager.AvailableTransformers.Contains(type))
					{
						string text;
						if (HttpContext.Current != null && HttpContext.Current.IsCustomErrorEnabled)
						{
							text = WebPartPageResource.GetString("SPWebPartConnection_TransformerNotAvailable");
						}
						else
						{
							text = WebPartPageResource.GetString("SPWebPartConnection_TransformerNotAvailable", new object[] { type.FullName });
						}
						this._manager.SetConnectErrorMessageInternal(consumer, text);
					}
					Type consumerType = WebPartTransformerAttribute.GetConsumerType(type);
					Type providerType = WebPartTransformerAttribute.GetProviderType(type);
					if (providerConnectionPoint.InterfaceType == consumerType && providerType == consumerConnectionPoint.InterfaceType)
					{
						if (consumerConnectionPoint.SupportsConnection(control2, new ConnectionInterfaceCollection()))
						{
							object object2 = providerConnectionPoint.GetObject(control);
							object obj = transformer.Transform(object2);
							consumerConnectionPoint.SetObject(control2, obj);
							this._isActive = true;
							return;
						}
						if (consumer != null)
						{
							this._manager.SetConnectErrorMessageInternal(consumer, WebPartPageResource.GetString("SPWebPartConnection_ConsumerRequiresSecondaryInterfaces", new object[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle }));
							return;
						}
					}
					else
					{
						if (providerConnectionPoint.InterfaceType != consumerType)
						{
							string text2;
							if (HttpContext.Current != null && HttpContext.Current.IsCustomErrorEnabled)
							{
								text2 = WebPartPageResource.GetString("SPWebPartConnection_IncompatibleProviderTransformer", new object[] { providerConnectionPoint.DisplayName, provider.ID });
							}
							else
							{
								text2 = WebPartPageResource.GetString("SPWebPartConnection_IncompatibleProviderTransformerWithType", new object[] { providerConnectionPoint.DisplayName, provider.ID, type.FullName });
							}
							this._manager.SetConnectErrorMessageInternal(consumer, text2);
							return;
						}
						string text3;
						if (HttpContext.Current != null && HttpContext.Current.IsCustomErrorEnabled)
						{
							text3 = WebPartPageResource.GetString("SPWebPartConnection_IncompatibleConsumerTransformerWithType", new object[] { consumerConnectionPoint.DisplayName, consumer.DisplayTitle });
						}
						else
						{
							text3 = WebPartPageResource.GetString("SPWebPartConnection_IncompatibleConsumerTransformerWithType", new object[] { type.FullName, consumerConnectionPoint.DisplayName, consumer.DisplayTitle });
						}
						this._manager.SetConnectErrorMessageInternal(consumer, text3);
					}
				}
			}
		}

		// Token: 0x0601D12E RID: 119086 RVA: 0x009F60B5 File Offset: 0x009F42B5
		internal bool ConflictsWith(SPWebPartConnection otherSPConnection)
		{
			return this.ConflictsWithConsumer(otherSPConnection) || this.ConflictsWithProvider(otherSPConnection);
		}

		// Token: 0x0601D12F RID: 119087 RVA: 0x009F60C9 File Offset: 0x009F42C9
		internal bool ConflictsWithConsumer(SPWebPartConnection otherSPConnection)
		{
			return !this.ConsumerConnectionPoint.AllowsMultipleConnections && this.Consumer == otherSPConnection.Consumer && this.ConsumerConnectionPoint == otherSPConnection.ConsumerConnectionPoint;
		}

		// Token: 0x0601D130 RID: 119088 RVA: 0x009F60F6 File Offset: 0x009F42F6
		internal bool ConflictsWithProvider(SPWebPartConnection otherSPConnection)
		{
			return !this.ProviderConnectionPoint.AllowsMultipleConnections && this.Provider == otherSPConnection.Provider && this.ProviderConnectionPoint == otherSPConnection.ProviderConnectionPoint;
		}

		// Token: 0x0601D131 RID: 119089 RVA: 0x009F6123 File Offset: 0x009F4323
		private void EnsureCrossPageProxy()
		{
			if (!this._ensureCrossPageProxyCalled)
			{
				if (this.TargetPageUrl.Length > 0)
				{
					this.CreateAspCrossPageSource();
				}
				else if (this.SourcePageUrl.Length > 0)
				{
					this.CreateAspCrossPageTarget();
				}
				this._ensureCrossPageProxyCalled = true;
			}
		}

		// Token: 0x0601D132 RID: 119090 RVA: 0x009F6160 File Offset: 0x009F4360
		private void CreateAspCrossPageSource()
		{
			SPWeb web = this._manager.Web;
			Uri fullUrl = this._manager.FullUrl;
			Uri uri = new Uri(fullUrl, this.TargetPageUrl);
			if (!uri.OriginalString.StartsWith("unsaved://") && !SPUtility.RedirectValidate(uri.OriginalString, web))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageSameSite"));
			}
			this._consumer = SPWebPartManager.GetAspCrossPageSource(this);
			this._consumerConnectionPoint = this._manager.GetDirectConsumerConnectionPoints(this._consumer)["Parameters"];
		}

		// Token: 0x0601D133 RID: 119091 RVA: 0x009F61F0 File Offset: 0x009F43F0
		private void CreateAspCrossPageTarget()
		{
			string aspCrossPageQueryString = this._manager.AspCrossPageQueryString;
			if (string.IsNullOrEmpty(aspCrossPageQueryString))
			{
				this._isCrossPageDisabled = true;
				return;
			}
			string[] array = aspCrossPageQueryString.Split(new char[] { ':' });
			if (array[0] == this.ID)
			{
				this._provider = SPWebPartManager.GetAspCrossPageTarget(this);
				this._providerConnectionPoint = this._manager.GetDirectProviderConnectionPoints(this._provider)["Parameters"];
				return;
			}
			this._isCrossPageDisabled = true;
		}

		// Token: 0x0601D134 RID: 119092 RVA: 0x009F6274 File Offset: 0x009F4474
		internal void SetIsShared(bool isShared)
		{
			this._isShared = isShared;
		}

		// Token: 0x0601D135 RID: 119093 RVA: 0x009F627D File Offset: 0x009F447D
		internal void SetIsStatic(bool isStatic)
		{
			this._isStatic = isStatic;
		}

		// Token: 0x0601D136 RID: 119094 RVA: 0x009F6286 File Offset: 0x009F4486
		internal void SetIsEnabled(bool isEnabled)
		{
			this._isEnabled = isEnabled;
		}

		// Token: 0x0601D137 RID: 119095 RVA: 0x009F628F File Offset: 0x009F448F
		internal void SetTransformer(WebPartTransformer transformer)
		{
			if (this.SPTransformers.Count == 0)
			{
				this.SPTransformers.Add(transformer);
				return;
			}
			this.SPTransformers[0] = transformer;
		}

		// Token: 0x0601D138 RID: 119096 RVA: 0x009F62B9 File Offset: 0x009F44B9
		internal void SetWebPartManager(SPWebPartManager spwpm)
		{
			this._manager = spwpm;
		}

		// Token: 0x0601D139 RID: 119097 RVA: 0x009F62C2 File Offset: 0x009F44C2
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x0601D13A RID: 119098 RVA: 0x009F62D0 File Offset: 0x009F44D0
		internal static PropertyDescriptorCollection CreateSchemaFromStringArrays(ArrayList fieldNameList, ArrayList fieldDisplayNameList, ArrayList fieldDescriptionList)
		{
			string[] array = null;
			if (fieldNameList != null && fieldNameList.Count > 0)
			{
				array = new string[fieldNameList.Count];
				fieldNameList.CopyTo(array);
			}
			string[] array2 = null;
			if (fieldDisplayNameList != null && fieldDisplayNameList.Count > 0)
			{
				array2 = new string[fieldDisplayNameList.Count];
				fieldDisplayNameList.CopyTo(array2);
			}
			string[] array3 = null;
			if (fieldDescriptionList != null && fieldDescriptionList.Count > 0)
			{
				array3 = new string[fieldDescriptionList.Count];
				fieldDescriptionList.CopyTo(array3);
			}
			return SPWebPartConnection.CreateSchemaFromStringArrays(array, array2, array3);
		}

		// Token: 0x0601D13B RID: 119099 RVA: 0x009F6348 File Offset: 0x009F4548
		internal static PropertyDescriptorCollection CreateSchemaFromStringArrays(string[] fieldNames, string[] fieldDisplayNames, string[] fieldDescriptions)
		{
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			DataTable dataTable = null;
			SPWebPartConnection.CreateSchemaAndTableFromStringArrays(fieldNames, fieldDisplayNames, fieldDescriptions, out propertyDescriptorCollection, out dataTable);
			return propertyDescriptorCollection;
		}

		// Token: 0x0601D13C RID: 119100 RVA: 0x009F6368 File Offset: 0x009F4568
		internal static void CreateSchemaAndTableFromStringArrays(string[] fieldNames, string[] fieldDisplayNames, string[] fieldDescriptions, out PropertyDescriptorCollection props, out DataTable table)
		{
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			props = new PropertyDescriptorCollection(null);
			table = new DataTable();
			table.Locale = CultureInfo.InvariantCulture;
			if (fieldNames != null && fieldNames.Length > 0)
			{
				for (int i = 0; i < fieldNames.Length; i++)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.ColumnName = fieldNames[i];
					table.Columns.Add(dataColumn);
				}
				DataRow dataRow = table.NewRow();
				table.Rows.Add(dataRow);
				propertyDescriptorCollection = TypeDescriptor.GetProperties(table.DefaultView[0]);
				table.Clear();
				for (int j = 0; j < fieldNames.Length; j++)
				{
					string text = null;
					if (fieldDisplayNames != null && j < fieldDisplayNames.Length)
					{
						text = fieldDisplayNames[j];
					}
					SPPropertyDescriptor sppropertyDescriptor = new SPPropertyDescriptor(propertyDescriptorCollection[j], text);
					props.Add(sppropertyDescriptor);
				}
			}
		}

		// Token: 0x0601D13D RID: 119101 RVA: 0x009F6448 File Offset: 0x009F4648
		private static void SerializeSchemaXml(PropertyDescriptor property, XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (encoding == ConnectionEncoding.HtmlEncode)
			{
				if (property != null)
				{
					xmlWriter.WriteRaw("<Property ");
					xmlWriter.WriteRaw("Name='" + SPWebPartConnection.Encode(SPWebPartConnection.Encode(property.Name, encoding), encoding) + "' ");
					if (property.DisplayName != null && property.DisplayName.Length > 0)
					{
						xmlWriter.WriteRaw("DisplayName='" + SPWebPartConnection.Encode(SPWebPartConnection.Encode(property.DisplayName, encoding), encoding) + "' ");
					}
					if (property.Description != null && property.Description.Length > 0)
					{
						xmlWriter.WriteRaw("Description='" + SPWebPartConnection.Encode(SPWebPartConnection.Encode(property.Description, encoding), encoding) + "' ");
					}
					xmlWriter.WriteRaw("></Property>");
					return;
				}
			}
			else if (encoding == ConnectionEncoding.ConnectionEncode && property != null)
			{
				xmlWriter.WriteStartElement("Property");
				xmlWriter.WriteAttributeString("Name", SPWebPartConnection.Encode(property.Name, encoding));
				if (property.DisplayName != null && property.DisplayName.Length > 0)
				{
					xmlWriter.WriteAttributeString("DisplayName", SPWebPartConnection.Encode(property.DisplayName, encoding));
				}
				if (property.Description != null && property.Description.Length > 0)
				{
					xmlWriter.WriteAttributeString("Description", SPWebPartConnection.Encode(property.Description, encoding));
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601D13E RID: 119102 RVA: 0x009F65A8 File Offset: 0x009F47A8
		internal static void SerializeSchemaXml(PropertyDescriptorCollection properties, XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (encoding == ConnectionEncoding.HtmlEncode)
			{
				if (properties != null && properties.Count > 0)
				{
					xmlWriter.WriteRaw("<Properties>");
					foreach (object obj in properties)
					{
						PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
						SPWebPartConnection.SerializeSchemaXml(propertyDescriptor, xmlWriter, encoding);
					}
					xmlWriter.WriteRaw("</Properties>");
					return;
				}
			}
			else if (encoding == ConnectionEncoding.ConnectionEncode && properties != null && properties.Count > 0)
			{
				xmlWriter.WriteStartElement("Properties");
				foreach (object obj2 in properties)
				{
					PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)obj2;
					SPWebPartConnection.SerializeSchemaXml(propertyDescriptor2, xmlWriter, encoding);
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601D13F RID: 119103 RVA: 0x009F6698 File Offset: 0x009F4898
		internal static bool DeserializeSchemaXml(string schemaString, out PropertyDescriptorCollection schema)
		{
			schema = new PropertyDescriptorCollection(null);
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			if (!string.IsNullOrEmpty(schemaString))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaString));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				if (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "Properties")
				{
					while (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "Property")
					{
						if (!xmlTextReader.MoveToAttribute("Name"))
						{
							return false;
						}
						arrayList.Add(xmlTextReader.Value);
						if (xmlTextReader.MoveToAttribute("DisplayName"))
						{
							arrayList2.Add(xmlTextReader.Value);
						}
						else
						{
							arrayList2.Add(string.Empty);
						}
						if (xmlTextReader.MoveToAttribute("Description"))
						{
							arrayList3.Add(xmlTextReader.Value);
						}
						else
						{
							arrayList3.Add(string.Empty);
						}
						xmlTextReader.MoveToElement();
					}
					if (arrayList.Count > 0)
					{
						schema = SPWebPartConnection.CreateSchemaFromStringArrays(arrayList, arrayList2, arrayList3);
					}
				}
			}
			return true;
		}

		// Token: 0x0601D140 RID: 119104 RVA: 0x009F67BC File Offset: 0x009F49BC
		internal static string Encode(string connectionParam, ConnectionEncoding encoding)
		{
			string text = connectionParam;
			switch (encoding)
			{
			case ConnectionEncoding.HtmlEncode:
				text = SPHttpUtility.HtmlEncode(text);
				break;
			case ConnectionEncoding.ConnectionEncode:
				if (text != null)
				{
					text = text.Replace("%", Uri.HexEscape('%'));
					text = text.Replace(",", Uri.HexEscape(','));
					text = text.Replace(";", Uri.HexEscape(';'));
				}
				break;
			}
			return text;
		}

		// Token: 0x0601D141 RID: 119105 RVA: 0x009F6823 File Offset: 0x009F4A23
		internal static bool IsCrossPageCompatibleType(Type connectionType, bool isProvider)
		{
			return (isProvider && connectionType == typeof(IWebPartRow)) || connectionType == typeof(IWebPartParameters);
		}

		// Token: 0x04018732 RID: 100146
		private const string DefaultID = "default";

		// Token: 0x04018733 RID: 100147
		private string _consumerConnectionPointID;

		// Token: 0x04018734 RID: 100148
		private ConsumerConnectionPoint _consumerConnectionPoint;

		// Token: 0x04018735 RID: 100149
		private string _consumerID;

		// Token: 0x04018736 RID: 100150
		private WebPart _consumer;

		// Token: 0x04018737 RID: 100151
		private bool _consumerIsNotAuthorized;

		// Token: 0x04018738 RID: 100152
		private bool _deleted;

		// Token: 0x04018739 RID: 100153
		private bool _isCrossPageDisabled;

		// Token: 0x0401873A RID: 100154
		private bool _ensureCrossPageProxyCalled;

		// Token: 0x0401873B RID: 100155
		private string _id;

		// Token: 0x0401873C RID: 100156
		private bool _isActive;

		// Token: 0x0401873D RID: 100157
		private bool _isShared;

		// Token: 0x0401873E RID: 100158
		private bool _isStatic;

		// Token: 0x0401873F RID: 100159
		private bool _isEnabled = true;

		// Token: 0x04018740 RID: 100160
		private string _providerConnectionPointID;

		// Token: 0x04018741 RID: 100161
		private ProviderConnectionPoint _providerConnectionPoint;

		// Token: 0x04018742 RID: 100162
		private string _providerID;

		// Token: 0x04018743 RID: 100163
		private WebPart _provider;

		// Token: 0x04018744 RID: 100164
		private bool _providerIsNotAuthorized;

		// Token: 0x04018745 RID: 100165
		private SPWebPartTransformerCollection _transformers;

		// Token: 0x04018746 RID: 100166
		private SPWebPartManager _manager;

		// Token: 0x04018747 RID: 100167
		private string _crossPageConnectionID;

		// Token: 0x04018748 RID: 100168
		private string _sourcePageUrl;

		// Token: 0x04018749 RID: 100169
		private string _targetPageUrl;

		// Token: 0x0401874A RID: 100170
		private string _crossPageSchema;

		// Token: 0x0401874B RID: 100171
		private ConnectionAgent _connectionAgent;

		// Token: 0x0401874C RID: 100172
		private bool _isConnectionAgentProvider;

		// Token: 0x0401874D RID: 100173
		private bool _isConnectionAgentProviderChecked;

		// Token: 0x0401874E RID: 100174
		private Connection _v2connection;

		// Token: 0x0401874F RID: 100175
		private bool _isProviderV2InterfaceChecked;

		// Token: 0x04018750 RID: 100176
		private bool _isConsumerV2InterfaceChecked;

		// Token: 0x04018751 RID: 100177
		private bool _isProviderAspInterfaceChecked;

		// Token: 0x04018752 RID: 100178
		private bool _isConsumerAspInterfaceChecked;

		// Token: 0x04018753 RID: 100179
		private bool _isProviderV2Interface;

		// Token: 0x04018754 RID: 100180
		private bool _isConsumerV2Interface;

		// Token: 0x04018755 RID: 100181
		private bool _isProviderAspInterface;

		// Token: 0x04018756 RID: 100182
		private bool _isConsumerAspInterface;

		// Token: 0x04018757 RID: 100183
		private static readonly Guid c_LogConnectionKilLSwitch = new Guid("04913042-1432-4AB7-9D79-FD63DA9D49E1");
	}
}
