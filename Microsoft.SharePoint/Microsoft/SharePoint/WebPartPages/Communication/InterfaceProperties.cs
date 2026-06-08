using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E0C RID: 11788
	internal class InterfaceProperties
	{
		// Token: 0x17009448 RID: 37960
		// (get) Token: 0x0601C8AF RID: 116911 RVA: 0x009BF2B8 File Offset: 0x009BD4B8
		// (set) Token: 0x0601C8B0 RID: 116912 RVA: 0x009BF2C0 File Offset: 0x009BD4C0
		public string InterfaceName
		{
			get
			{
				return this.interfaceName;
			}
			set
			{
				this.interfaceName = value;
			}
		}

		// Token: 0x17009449 RID: 37961
		// (get) Token: 0x0601C8B1 RID: 116913 RVA: 0x009BF2C9 File Offset: 0x009BD4C9
		// (set) Token: 0x0601C8B2 RID: 116914 RVA: 0x009BF2D1 File Offset: 0x009BD4D1
		public string InterfaceTypeName
		{
			get
			{
				return this.interfaceTypeName;
			}
			set
			{
				this.interfaceTypeName = value;
			}
		}

		// Token: 0x1700944A RID: 37962
		// (get) Token: 0x0601C8B3 RID: 116915 RVA: 0x009BF2DA File Offset: 0x009BD4DA
		// (set) Token: 0x0601C8B4 RID: 116916 RVA: 0x009BF2E2 File Offset: 0x009BD4E2
		internal bool IsV2Type
		{
			get
			{
				return this.m_isV2Type;
			}
			set
			{
				this.m_isV2Type = value;
			}
		}

		// Token: 0x1700944B RID: 37963
		// (get) Token: 0x0601C8B5 RID: 116917 RVA: 0x009BF2EB File Offset: 0x009BD4EB
		// (set) Token: 0x0601C8B6 RID: 116918 RVA: 0x009BF2F3 File Offset: 0x009BD4F3
		internal Type BaseType
		{
			get
			{
				return this.baseType;
			}
			set
			{
				this.baseType = value;
			}
		}

		// Token: 0x1700944C RID: 37964
		// (get) Token: 0x0601C8B7 RID: 116919 RVA: 0x009BF2FC File Offset: 0x009BD4FC
		// (set) Token: 0x0601C8B8 RID: 116920 RVA: 0x009BF304 File Offset: 0x009BD504
		internal bool IsProvider
		{
			get
			{
				return this.isProvider;
			}
			set
			{
				this.isProvider = value;
			}
		}

		// Token: 0x1700944D RID: 37965
		// (get) Token: 0x0601C8B9 RID: 116921 RVA: 0x009BF30D File Offset: 0x009BD50D
		// (set) Token: 0x0601C8BA RID: 116922 RVA: 0x009BF315 File Offset: 0x009BD515
		public bool IsVisible
		{
			get
			{
				return this.isVisible;
			}
			set
			{
				this.isVisible = value;
			}
		}

		// Token: 0x1700944E RID: 37966
		// (get) Token: 0x0601C8BB RID: 116923 RVA: 0x009BF31E File Offset: 0x009BD51E
		// (set) Token: 0x0601C8BC RID: 116924 RVA: 0x009BF326 File Offset: 0x009BD526
		public int MaxConnections
		{
			get
			{
				return this.maxConnections;
			}
			set
			{
				this.maxConnections = value;
			}
		}

		// Token: 0x1700944F RID: 37967
		// (get) Token: 0x0601C8BD RID: 116925 RVA: 0x009BF32F File Offset: 0x009BD52F
		// (set) Token: 0x0601C8BE RID: 116926 RVA: 0x009BF337 File Offset: 0x009BD537
		public ConnectionRunAt RunAtOptions
		{
			get
			{
				return this.runAtOptions;
			}
			set
			{
				this.runAtOptions = value;
			}
		}

		// Token: 0x17009450 RID: 37968
		// (get) Token: 0x0601C8BF RID: 116927 RVA: 0x009BF340 File Offset: 0x009BD540
		// (set) Token: 0x0601C8C0 RID: 116928 RVA: 0x009BF348 File Offset: 0x009BD548
		public object InterfaceObject
		{
			get
			{
				return this.interfaceObject;
			}
			set
			{
				this.interfaceObject = value;
			}
		}

		// Token: 0x17009451 RID: 37969
		// (get) Token: 0x0601C8C1 RID: 116929 RVA: 0x009BF351 File Offset: 0x009BD551
		// (set) Token: 0x0601C8C2 RID: 116930 RVA: 0x009BF359 File Offset: 0x009BD559
		public string MenuLabel
		{
			get
			{
				return this.menuLabel;
			}
			set
			{
				this.menuLabel = value;
			}
		}

		// Token: 0x17009452 RID: 37970
		// (get) Token: 0x0601C8C3 RID: 116931 RVA: 0x009BF362 File Offset: 0x009BD562
		// (set) Token: 0x0601C8C4 RID: 116932 RVA: 0x009BF36A File Offset: 0x009BD56A
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x17009453 RID: 37971
		// (get) Token: 0x0601C8C5 RID: 116933 RVA: 0x009BF373 File Offset: 0x009BD573
		// (set) Token: 0x0601C8C6 RID: 116934 RVA: 0x009BF37B File Offset: 0x009BD57B
		public string InterfaceClientReference
		{
			get
			{
				return this.interfaceClientReference;
			}
			set
			{
				this.interfaceClientReference = value;
			}
		}

		// Token: 0x17009454 RID: 37972
		// (get) Token: 0x0601C8C7 RID: 116935 RVA: 0x009BF384 File Offset: 0x009BD584
		// (set) Token: 0x0601C8C8 RID: 116936 RVA: 0x009BF38C File Offset: 0x009BD58C
		internal int ConnectionCount
		{
			get
			{
				return this.connectionCount;
			}
			set
			{
				this.connectionCount = value;
			}
		}

		// Token: 0x17009455 RID: 37973
		// (get) Token: 0x0601C8C9 RID: 116937 RVA: 0x009BF395 File Offset: 0x009BD595
		// (set) Token: 0x0601C8CA RID: 116938 RVA: 0x009BF39D File Offset: 0x009BD59D
		public bool AllowCrossPageConnection
		{
			get
			{
				return this.m_allowCrossPageConnection;
			}
			set
			{
				if (this.IsCrossPageCompatibleType && (this.runAtOptions == ConnectionRunAt.Server || this.runAtOptions == ConnectionRunAt.ServerAndClient))
				{
					this.m_allowCrossPageConnection = value;
					return;
				}
				this.m_allowCrossPageConnection = false;
			}
		}

		// Token: 0x17009456 RID: 37974
		// (get) Token: 0x0601C8CB RID: 116939 RVA: 0x009BF3C8 File Offset: 0x009BD5C8
		public bool IsCrossPageCompatibleType
		{
			get
			{
				return this.m_isCrossPageCompatibleType;
			}
		}

		// Token: 0x17009457 RID: 37975
		// (get) Token: 0x0601C8CC RID: 116940 RVA: 0x009BF3D0 File Offset: 0x009BD5D0
		internal ConnectionPoint ConnectionPoint
		{
			get
			{
				return this.m_connectionPoint;
			}
		}

		// Token: 0x0601C8CD RID: 116941 RVA: 0x009BF3F8 File Offset: 0x009BD5F8
		internal static bool ContainsInvalidConnectionChars(string interfaceName)
		{
			char[] array = new char[]
			{
				'<', '>', '&', '"', '\'', '\\', ',', ';', '\0', '\n',
				'\a', '\b', '\r', '\t', '\f', '\v'
			};
			return interfaceName.IndexOfAny(array) != -1;
		}

		// Token: 0x0601C8CE RID: 116942 RVA: 0x009BF428 File Offset: 0x009BD628
		internal InterfaceProperties(string interfaceName, string interfaceTypeName, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string label, string description)
			: this(interfaceName, interfaceTypeName, maxConnections, runAtOptions, interfaceObject, interfaceClientReference, label, description, false)
		{
		}

		// Token: 0x0601C8CF RID: 116943 RVA: 0x009BF44C File Offset: 0x009BD64C
		internal InterfaceProperties(string interfaceName, string interfaceTypeName, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string label, string description, bool allowCrossPageConnection)
		{
			this.isVisible = true;
			this.maxConnections = 1;
			base..ctor();
			this.m_isV2Type = true;
			this.InterfaceName = interfaceName;
			this.InterfaceTypeName = interfaceTypeName;
			this.MaxConnections = maxConnections;
			this.RunAtOptions = runAtOptions;
			this.InterfaceObject = interfaceObject;
			this.InterfaceClientReference = interfaceClientReference;
			this.MenuLabel = label;
			this.Description = description;
			switch (interfaceTypeName)
			{
			case "IRowConsumer":
				this.IsProvider = false;
				this.BaseType = typeof(IV2Row);
				goto IL_02D1;
			case "IRowProvider":
				this.IsProvider = true;
				this.BaseType = typeof(IV2Row);
				this.m_isCrossPageCompatibleType = true;
				goto IL_02D1;
			case "ICellConsumer":
				this.IsProvider = false;
				this.BaseType = typeof(IV2Cell);
				goto IL_02D1;
			case "ICellProvider":
				this.IsProvider = true;
				this.BaseType = typeof(IV2Cell);
				goto IL_02D1;
			case "IFilterConsumer":
				this.IsProvider = false;
				this.BaseType = typeof(IV2Filter);
				this.m_isCrossPageCompatibleType = true;
				goto IL_02D1;
			case "IFilterProvider":
				this.IsProvider = true;
				this.BaseType = typeof(IV2Filter);
				this.m_isCrossPageCompatibleType = true;
				goto IL_02D1;
			case "IListConsumer":
				this.IsProvider = false;
				this.BaseType = typeof(IV2List);
				goto IL_02D1;
			case "IListProvider":
				this.IsProvider = true;
				this.BaseType = typeof(IV2List);
				goto IL_02D1;
			case "IParametersInConsumer":
				this.IsProvider = false;
				this.BaseType = typeof(IV2ParametersIn);
				this.m_isCrossPageCompatibleType = true;
				goto IL_02D1;
			case "IParametersInProvider":
				this.IsProvider = true;
				this.BaseType = typeof(IV2ParametersIn);
				this.m_isCrossPageCompatibleType = true;
				goto IL_02D1;
			case "IParametersOutConsumer":
				this.IsProvider = false;
				this.BaseType = typeof(IV2ParametersOut);
				goto IL_02D1;
			case "IParametersOutProvider":
				this.IsProvider = true;
				this.BaseType = typeof(IV2ParametersOut);
				this.m_isCrossPageCompatibleType = true;
				goto IL_02D1;
			}
			this.BaseType = null;
			IL_02D1:
			this.AllowCrossPageConnection = allowCrossPageConnection;
		}

		// Token: 0x0601C8D0 RID: 116944 RVA: 0x009BF734 File Offset: 0x009BD934
		internal InterfaceProperties(WebPart webPart, ConnectionPoint connectionPoint)
		{
			this.isVisible = true;
			this.maxConnections = 1;
			base..ctor();
			this.m_connectionPoint = connectionPoint;
			this.InterfaceName = connectionPoint.ID;
			this.InterfaceTypeName = connectionPoint.InterfaceType.FullName.ToString();
			this.MaxConnections = (connectionPoint.AllowsMultipleConnections ? (-1) : 1);
			this.RunAtOptions = ConnectionRunAt.Server;
			this.InterfaceObject = webPart;
			this.InterfaceClientReference = null;
			this.IsProvider = connectionPoint is ProviderConnectionPoint;
			if (this.IsProvider)
			{
				this.MenuLabel = WebPartPageResource.GetString("CommunicationMenuLabelSendDataTo", new object[] { connectionPoint.DisplayName });
			}
			else
			{
				this.MenuLabel = WebPartPageResource.GetString("CommunicationMenuLabelReceiveDataFrom", new object[] { connectionPoint.DisplayName });
			}
			this.Description = string.Empty;
			this.BaseType = connectionPoint.InterfaceType;
			if (connectionPoint.InterfaceType == typeof(IWebPartRow))
			{
				if (this.IsProvider)
				{
					this.m_isCrossPageCompatibleType = true;
				}
			}
			else if (connectionPoint.InterfaceType == typeof(IWebPartParameters))
			{
				this.m_isCrossPageCompatibleType = true;
			}
			this.AllowCrossPageConnection = true;
		}

		// Token: 0x0601C8D1 RID: 116945 RVA: 0x009BF864 File Offset: 0x009BDA64
		internal void ValidateV2InterfaceProperties(WebPart wp)
		{
			if (!this.propertiesValidated)
			{
				if (this.InterfaceName == null)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationNullInterfaceName", new object[] { WebPart.GetEffectiveTitleUnencoded(wp) }), true);
				}
				if (this.InterfaceName.Length == 0)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationEmptyInterfaceName", new object[] { WebPart.GetEffectiveTitleUnencoded(wp) }), true);
				}
				if (InterfaceProperties.ContainsInvalidConnectionChars(this.InterfaceName))
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInvalidInterfaceName", new object[] { WebPart.GetEffectiveTitleUnencoded(wp) }), true);
				}
				if (!ConnectionRuntime.IsV2SupportedInterface(this.BaseType))
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationUnsupportedInterface", new object[]
					{
						WebPart.GetEffectiveTitleUnencoded(wp),
						this.InterfaceTypeName
					}), true);
				}
				if (this.MenuLabel == null || this.MenuLabel.Length == 0)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationMissingInterfaceMenuLabel", new object[]
					{
						this.InterfaceName,
						WebPart.GetEffectiveTitleUnencoded(wp)
					}), true);
				}
				if (this.Description == null || this.Description.Length == 0)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationMissingInterfaceDescription", new object[]
					{
						this.InterfaceName,
						WebPart.GetEffectiveTitleUnencoded(wp)
					}), true);
				}
				if (this.RunAtOptions == ConnectionRunAt.None)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInvalidConnectionRunAt", new object[]
					{
						this.InterfaceName,
						WebPart.GetEffectiveTitleUnencoded(wp)
					}), true);
				}
				if (this.MaxConnections != -1 && this.MaxConnections != 1)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInvalidMaxConnectionProperty", new object[]
					{
						this.InterfaceName,
						WebPart.GetEffectiveTitleUnencoded(wp)
					}), true);
				}
				if ((this.InterfaceClientReference == null || this.InterfaceClientReference.Length == 0) && this.RunAtOptions != ConnectionRunAt.Server)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInterfaceClientReferenceNullOrEmpty", new object[] { WebPart.GetEffectiveTitleUnencoded(wp) }), true);
				}
				if (this.InterfaceObject == null && this.RunAtOptions != ConnectionRunAt.Client)
				{
					throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationCouldNotFindInterfaceObjectError", new object[]
					{
						this.InterfaceName,
						WebPart.GetEffectiveTitleUnencoded(wp),
						this.InterfaceTypeName
					}), true);
				}
				this.propertiesValidated = true;
			}
		}

		// Token: 0x04017C9E RID: 97438
		private string interfaceName;

		// Token: 0x04017C9F RID: 97439
		private string interfaceTypeName;

		// Token: 0x04017CA0 RID: 97440
		private Type baseType;

		// Token: 0x04017CA1 RID: 97441
		private bool m_isV2Type;

		// Token: 0x04017CA2 RID: 97442
		private bool isProvider;

		// Token: 0x04017CA3 RID: 97443
		private bool isVisible;

		// Token: 0x04017CA4 RID: 97444
		private int maxConnections;

		// Token: 0x04017CA5 RID: 97445
		private ConnectionRunAt runAtOptions;

		// Token: 0x04017CA6 RID: 97446
		private object interfaceObject;

		// Token: 0x04017CA7 RID: 97447
		private string menuLabel;

		// Token: 0x04017CA8 RID: 97448
		private string description;

		// Token: 0x04017CA9 RID: 97449
		private int connectionCount;

		// Token: 0x04017CAA RID: 97450
		private bool propertiesValidated;

		// Token: 0x04017CAB RID: 97451
		private string interfaceClientReference;

		// Token: 0x04017CAC RID: 97452
		private bool m_allowCrossPageConnection;

		// Token: 0x04017CAD RID: 97453
		private bool m_isCrossPageCompatibleType;

		// Token: 0x04017CAE RID: 97454
		private ConnectionPoint m_connectionPoint;
	}
}
