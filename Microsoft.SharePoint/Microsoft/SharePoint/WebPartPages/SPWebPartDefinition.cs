using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02001721 RID: 5921
	[ClientCallableType(Name = "WebPartDefinition", ServerTypeId = "{44bf1024-6127-432a-8e3d-fb317fb4541e}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts/getbyid({webpartdefid})")]
	internal class SPWebPartDefinition
	{
		// Token: 0x0600F4F5 RID: 62709 RVA: 0x005FC1C4 File Offset: 0x005FA3C4
		internal SPWebPartDefinition(Guid id, WebPart webPart, SPLimitedWebPartManager webPartManager)
		{
			this.m_id = id;
			this.m_webPart = webPart;
			this.m_webPartManager = webPartManager;
		}

		// Token: 0x17004B8C RID: 19340
		// (get) Token: 0x0600F4F6 RID: 62710 RVA: 0x005FC1E1 File Offset: 0x005FA3E1
		[ClientCallable]
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17004B8D RID: 19341
		// (get) Token: 0x0600F4F7 RID: 62711 RVA: 0x005FC1E9 File Offset: 0x005FA3E9
		[ClientCallable]
		public WebPart WebPart
		{
			get
			{
				return this.m_webPart;
			}
		}

		// Token: 0x17004B8E RID: 19342
		// (get) Token: 0x0600F4F8 RID: 62712 RVA: 0x005FC1F4 File Offset: 0x005FA3F4
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string ZoneId
		{
			get
			{
				if (!SPKillSwitch.IsActivated(new Guid("ebc002ab-2d78-45cc-aed4-de45a7058467"), "11/23/2015", "SPPPLAT_WebPartDefinition_ZoneId"))
				{
					try
					{
						return this.m_webPartManager.GetZoneID(this.m_webPart);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17338840U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There was an error retrieving the ZoneID from the WebPartDefinition: {0}", new object[] { ex.Message });
					}
				}
				return null;
			}
		}

		// Token: 0x0600F4F9 RID: 62713 RVA: 0x005FC270 File Offset: 0x005FA470
		[ClientCallable]
		public void SaveWebPartChanges()
		{
			this.m_webPartManager.SaveChanges(this.WebPart);
		}

		// Token: 0x0600F4FA RID: 62714 RVA: 0x005FC283 File Offset: 0x005FA483
		[ClientCallable]
		public void CloseWebPart()
		{
			this.m_webPartManager.CloseWebPart(this.WebPart);
		}

		// Token: 0x0600F4FB RID: 62715 RVA: 0x005FC296 File Offset: 0x005FA496
		[ClientCallable]
		public void OpenWebPart()
		{
			this.m_webPartManager.OpenWebPart(this.WebPart);
		}

		// Token: 0x0600F4FC RID: 62716 RVA: 0x005FC2A9 File Offset: 0x005FA4A9
		[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.WebPartPages.WebPartPageUserException$0", ErrorType = typeof(WebPartPageUserException), Condition = "The current user does not have sufficient permissions to delete the Web Part.")]
		[ClientCallable]
		public void DeleteWebPart()
		{
			this.m_webPartManager.DeleteWebPart(this.WebPart);
		}

		// Token: 0x0600F4FD RID: 62717 RVA: 0x005FC2BC File Offset: 0x005FA4BC
		[ClientCallable]
		public void MoveWebPartTo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 64)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string zoneID, [ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int zoneIndex)
		{
			this.m_webPartManager.MoveWebPart(this.WebPart, zoneID, zoneIndex);
		}

		// Token: 0x17004B8F RID: 19343
		// (get) Token: 0x0600F4FE RID: 62718 RVA: 0x005FC2D1 File Offset: 0x005FA4D1
		internal SPLimitedWebPartManager LimitedWebPartManager
		{
			get
			{
				return this.m_webPartManager;
			}
		}

		// Token: 0x17004B90 RID: 19344
		// (get) Token: 0x0600F4FF RID: 62719 RVA: 0x005FC2D9 File Offset: 0x005FA4D9
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetWebPartDefinitionCanonicalId(this);
			}
		}

		// Token: 0x04009821 RID: 38945
		private Guid m_id;

		// Token: 0x04009822 RID: 38946
		private WebPart m_webPart;

		// Token: 0x04009823 RID: 38947
		private SPLimitedWebPartManager m_webPartManager;
	}
}
