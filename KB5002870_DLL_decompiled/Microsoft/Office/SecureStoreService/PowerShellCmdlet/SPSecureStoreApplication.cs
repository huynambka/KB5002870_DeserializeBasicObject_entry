using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SPSecureStoreApplication
{
	private readonly TargetApplicationClaims claims;

	private readonly ReadOnlyCollection<TargetApplicationField> fields;

	private readonly ISecureStore privateProxy;

	private readonly TargetApplication targetApp;

	public TargetApplication TargetApplication => targetApp;

	public TargetApplicationClaims TargetApplicationClaims => claims;

	public ReadOnlyCollection<TargetApplicationField> TargetApplicationFields => fields;

	internal ISecureStore Proxy => privateProxy;

	private SPSecureStoreApplication(TargetApplication app, ISecureStore proxyPar)
	{
		targetApp = app;
		fields = new ReadOnlyCollection<TargetApplicationField>(proxyPar.GetApplicationFields(app.ApplicationId));
		claims = proxyPar.GetApplicationClaims(app.ApplicationId);
		privateProxy = proxyPar;
	}

	internal static SPSecureStoreApplication CreateApplication(TargetApplication targetApp, IList<TargetApplicationField> appFields, IList<SPClaim> administratorClaims, IList<SPClaim> ticketRedeemerClaims, IList<SPClaim> groupClaims, ISecureStore proxy)
	{
		TargetApplicationClaims applicationClaims = new TargetApplicationClaims(convert(administratorClaims), convert(groupClaims), convert(ticketRedeemerClaims));
		proxy.CreateApplication(targetApp, appFields, applicationClaims);
		return GetApplication(targetApp.ApplicationId, proxy);
	}

	internal static SPSecureStoreApplication[] GetAllApplications(ISecureStore proxyPar)
	{
		IList<TargetApplication> applications = proxyPar.GetApplications();
		SPSecureStoreApplication[] array = new SPSecureStoreApplication[applications.Count];
		int num = 0;
		foreach (TargetApplication item in applications)
		{
			array[num] = new SPSecureStoreApplication(item, proxyPar);
			num++;
		}
		return array;
	}

	internal static SPSecureStoreApplication GetApplication(string applicationId, ISecureStore proxyPar)
	{
		TargetApplication application = proxyPar.GetApplication(applicationId);
		return new SPSecureStoreApplication(application, proxyPar);
	}

	internal void DeleteApplication()
	{
		privateProxy.DeleteApplication(targetApp.ApplicationId);
	}

	internal void Update(bool adminClaimsSpecified, ICollection<SPClaim> adminClaims, bool ticketRedeemerClaimsSpecified, ICollection<SPClaim> ticketRedeemerClaims, bool groupClaimsSpecified, ICollection<SPClaim> groupClaims, TargetApplication newTargetApp, bool targetApplicationFieldsSpecified, IList<TargetApplicationField> newTargetApplicationFields)
	{
		if (newTargetApp != null && newTargetApp.ApplicationId != targetApp.ApplicationId)
		{
			throw new ArgumentException("Changing the application ID is not supported.");
		}
		TargetApplicationClaims applicationClaims = privateProxy.GetApplicationClaims(targetApp.ApplicationId);
		TargetApplicationClaims applicationClaims2 = new TargetApplicationClaims(adminClaimsSpecified ? convert(adminClaims) : applicationClaims.AdministratorClaims, groupClaimsSpecified ? convert(groupClaims) : applicationClaims.GroupClaims, ticketRedeemerClaimsSpecified ? convert(ticketRedeemerClaims) : applicationClaims.TicketRedeemerClaims);
		IList<TargetApplicationField> applicationFields = (targetApplicationFieldsSpecified ? newTargetApplicationFields : privateProxy.GetApplicationFields(targetApp.ApplicationId));
		TargetApplication application = ((newTargetApp == null) ? targetApp : newTargetApp);
		privateProxy.UpdateApplication(application, applicationFields, applicationClaims2);
	}

	private static IList<SecureStoreServiceClaim> convert(ICollection<SPClaim> input)
	{
		if (input == null)
		{
			return null;
		}
		List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>();
		foreach (SPClaim item in input)
		{
			list.Add(new SecureStoreServiceClaim(item));
		}
		return list;
	}
}
