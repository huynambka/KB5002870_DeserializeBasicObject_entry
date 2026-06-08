using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ProfileRedirect : SiteAdminPage
{
	public const string ApplicationParameterName = "Application";

	public const string EntityParameterName = "EntityName";

	public const string EntityNamespaceParameterName = "EntityNamespace";

	public const string ItemIdParameterName = "ItemId";

	public const string PersonParameterName = "Person";

	public const string DiscussionParameterName = "Discussion";

	protected PageLevelError PageLevelError;

	private IMetadataCatalog metadataCatalog;

	private IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = BdcUtility.GetMetadataCatalog();
			}
			return metadataCatalog;
		}
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_003b: Expected O, but got Unknown
		//IL_0189: Expected O, but got Unknown
		//IL_01ef: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "EntityNamespace");
			if (value != null)
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "EntityName");
				try
				{
					IEntity val = null;
					try
					{
						val = BdcUtility.GetEntity(MetadataCatalog, value, value2);
					}
					catch (MetadataObjectNotFoundException ex)
					{
						MetadataObjectNotFoundException ex2 = ex;
						ULS.SendTraceTag(959543418u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ProfileRedirect: Attempt to redirect to profile page for a non-existent entity. Error was: " + ((object)ex2).ToString());
						string stringErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6291), new object[2]
						{
							((IDataClass)val).Namespace,
							((IMetadataStruct)val).Name
						});
						ErrorUtils.RedirectToStandardErrorPage(stringErrorMessage);
						return;
					}
					if (!((IDataClass)val).ContainsDefaultAction())
					{
						string stringErrorMessage2 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6290), new object[2]
						{
							((IDataClass)val).Namespace,
							((IMetadataStruct)val).Name
						});
						ErrorUtils.RedirectToStandardErrorPage(stringErrorMessage2);
						return;
					}
					try
					{
						IAction defaultAction = ((IDataClass)val).GetDefaultAction();
						string value3 = SPRequestParameterUtility.GetValue<string>(base.Request, "ItemId");
						object[] array = null;
						IEntityInstance val2;
						if (EntityInstanceIdEncoder.IsEncodedIdentifier(value3))
						{
							array = EntityInstanceIdEncoder.DecodeEntityInstanceId(value3);
							val2 = val.FindSpecific(new Identity(array), ((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)((IDataClass)val).GetLobSystem().GetLobSystemInstances())[0].Value, false);
						}
						else
						{
							EntityInstanceReference val3 = EntityInstanceReference.Deserialize(value3, MetadataCatalog);
							val2 = val3.Materialize(false);
						}
						string parameterizedUrl = defaultAction.GetParameterizedUrl((IInstance)(object)val2);
						parameterizedUrl = BdcUtility.GetMappedUrl(parameterizedUrl);
						parameterizedUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl(parameterizedUrl);
						SPUtility.Redirect(parameterizedUrl, (SPRedirectFlags)66, Context);
						return;
					}
					catch (MetadataObjectNotFoundException ex3)
					{
						MetadataObjectNotFoundException ex4 = ex3;
						ULS.SendTraceTag(959543600u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ProfileRedirect: Attempt to access a nonexistent action. Error was: " + ((object)ex4).ToString());
						string stringErrorMessage3 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6293), new object[2]
						{
							((IDataClass)val).Namespace,
							((IMetadataStruct)val).Name
						});
						ErrorUtils.RedirectToStandardErrorPage(stringErrorMessage3);
						return;
					}
				}
				catch (MetadataException ex5)
				{
					MetadataException ex6 = ex5;
					ULS.SendTraceTag(959543601u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ProfileRedirect: Metadataexception while redirecting to the profile page. " + ((object)ex6).ToString());
					ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)6156));
					return;
				}
			}
			PageLevelError.ErrorTextLocId = (LocStringId)6294;
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (Exception ex8)
		{
			ULS.SendTraceTag(929593700u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "ProfileRedirect: Unknown exception occurred on the profile redirector page. " + ex8.ToString());
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)6161));
		}
	}
}
