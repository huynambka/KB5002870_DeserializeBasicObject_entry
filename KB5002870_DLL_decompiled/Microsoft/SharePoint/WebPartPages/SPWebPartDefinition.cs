using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.WebPartPages;

[ClientCallableType(Name = "WebPartDefinition", ServerTypeId = "{44bf1024-6127-432a-8e3d-fb317fb4541e}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/getfilebyserverrelativeurl({FileRelativeUrl})/GetLimitedWebPartManager({PersonalizationScopeId})/WebParts/getbyid({webpartdefid})")]
internal class SPWebPartDefinition
{
	private Guid m_id;

	private System.Web.UI.WebControls.WebParts.WebPart m_webPart;

	private SPLimitedWebPartManager m_webPartManager;

	[ClientCallable]
	public Guid Id => m_id;

	[ClientCallable]
	public System.Web.UI.WebControls.WebParts.WebPart WebPart => m_webPart;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string ZoneId
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("ebc002ab-2d78-45cc-aed4-de45a7058467"), "11/23/2015", "SPPPLAT_WebPartDefinition_ZoneId"))
			{
				try
				{
					return m_webPartManager.GetZoneID(m_webPart);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17338840u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "There was an error retrieving the ZoneID from the WebPartDefinition: {0}", ex.Message);
				}
			}
			return null;
		}
	}

	internal SPLimitedWebPartManager LimitedWebPartManager => m_webPartManager;

	internal string CanonicalId => SPObjectFactory.GetWebPartDefinitionCanonicalId(this);

	internal SPWebPartDefinition(Guid id, System.Web.UI.WebControls.WebParts.WebPart webPart, SPLimitedWebPartManager webPartManager)
	{
		m_id = id;
		m_webPart = webPart;
		m_webPartManager = webPartManager;
	}

	[ClientCallable]
	public void SaveWebPartChanges()
	{
		m_webPartManager.SaveChanges(WebPart);
	}

	[ClientCallable]
	public void CloseWebPart()
	{
		m_webPartManager.CloseWebPart(WebPart);
	}

	[ClientCallable]
	public void OpenWebPart()
	{
		m_webPartManager.OpenWebPart(WebPart);
	}

	[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.WebPartPages.WebPartPageUserException$0", ErrorType = typeof(WebPartPageUserException), Condition = "The current user does not have sufficient permissions to delete the Web Part.")]
	[ClientCallable]
	public void DeleteWebPart()
	{
		m_webPartManager.DeleteWebPart(WebPart);
	}

	[ClientCallable]
	public void MoveWebPartTo([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 64)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string zoneID, [ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)] int zoneIndex)
	{
		m_webPartManager.MoveWebPart(WebPart, zoneID, zoneIndex);
	}
}
