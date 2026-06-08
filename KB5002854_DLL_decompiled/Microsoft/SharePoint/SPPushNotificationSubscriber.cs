using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "PushNotificationSubscriber", ServerTypeId = "{1489ADD2-5D3A-4de8-9445-49259462DCEB}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", PatchUpdateMethodClientName = "Update")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPushNotificationSubscriber
{
	private Guid m_deviceAppInstanceId;

	private string m_serviceToken;

	private SPUser m_user;

	private DateTime m_registrationTime;

	private DateTime m_lastModifiedTime;

	private int m_storeItemId;

	[ClientCallableProperty]
	public Guid DeviceAppInstanceId => m_deviceAppInstanceId;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty]
	public string ServiceToken
	{
		get
		{
			return m_serviceToken;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1644065u, ULSCat.msoulscat_WSS_General, "ServiceToken", typeof(ArgumentNullException));
			}
			m_serviceToken = value;
		}
	}

	[ClientCallableProperty]
	public SPUser User => m_user;

	[ClientCallableProperty]
	public DateTime RegistrationTimeStamp => m_registrationTime;

	[ClientCallableProperty]
	public DateTime LastModifiedTimeStamp => m_lastModifiedTime;

	internal SPWeb ParentWeb { get; private set; }

	[ClientCallableProperty]
	public string CustomArgs { get; set; }

	internal string CanonicalId => SPObjectFactory.GetPushNotificationSubscriberCanonicalId(this);

	[ClientCallableProperty]
	public string SubscriberType { get; set; }

	internal int StoreItemId => m_storeItemId;

	[ClientCallableMethod]
	public void Update()
	{
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(ParentWeb);
		sPPushNotificationSubscriberProvider.UpdateSubscriber(this);
	}

	internal SPPushNotificationSubscriber(SPWeb web, string subscriberType, Guid deviceAppInstanceId, string serviceToken, SPUser user, string customArgs, int storeItemId, DateTime registrationTime, DateTime lastModifiedTime)
	{
		ParentWeb = web;
		SubscriberType = subscriberType;
		m_deviceAppInstanceId = deviceAppInstanceId;
		ServiceToken = serviceToken;
		m_user = user;
		m_registrationTime = registrationTime;
		m_lastModifiedTime = lastModifiedTime;
		CustomArgs = customArgs;
		m_storeItemId = storeItemId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Web '{0}', DeviceAppInstanceId '{1}'", new object[2] { ParentWeb.Url, DeviceAppInstanceId });
	}
}
